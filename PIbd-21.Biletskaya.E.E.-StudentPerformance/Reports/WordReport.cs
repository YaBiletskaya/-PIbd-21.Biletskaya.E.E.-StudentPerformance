using Microsoft.Extensions.Logging;
using PIbd_21.Biletskaya.E.E._StudentPerformance.Builders;
using PIbd_21.Biletskaya.E.E._StudentPerformance.Entities.Enums;
using PIbd_21.Biletskaya.E.E._StudentPerformance.Repositories;


namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Reports;

public class WordReport
{
    private readonly IFacultyRepository _facultyRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly IDisciplineRepository _disciplineRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ILogger _logger;

    public WordReport(
        IFacultyRepository facultyRepository,
        IDepartmentRepository departmentRepository,
        ITeacherRepository teacherRepository,
        IDisciplineRepository disciplineRepository,
        IStudentRepository studentRepository,
        ILogger logger)
    {
        _facultyRepository = facultyRepository;
        _departmentRepository = departmentRepository;
        _teacherRepository = teacherRepository;
        _disciplineRepository = disciplineRepository;
        _studentRepository = studentRepository;
        _logger = logger;
    }

    public void Generate(
        string filePath,
        bool faculties,
        bool departments,
        bool teachers,
        bool disciplines,
        bool students)
    {
        _logger.LogInformation(
            "Начато формирование Word-отчета. Факультеты: {Faculties}, Кафедры: {Departments}, Преподаватели: {Teachers}, Дисциплины: {Disciplines}, Студенты: {Students}",
            faculties, departments, teachers, disciplines, students);

        try
        {
            if (!faculties && !departments && !teachers &&
                !disciplines && !students)
            {
                throw new ArgumentException(
                    "Не выбрано ни одного справочника.");
            }

            using WordBuilder builder = new WordBuilder(filePath);

            builder.AddTitle("Отчет по справочникам");
            builder.AddText(
                $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

            if (faculties)
            {
                var data = _facultyRepository.ReadAll()
                    .Select(item => new[]
                    {
                            item.Id.ToString(),
                            item.Name,
                            item.DeanFullName
                    })
                    .ToList();

                AddSection(
                    builder,
                    "Факультеты",
                    new[] { "ID", "Название", "ФИО декана" },
                    data,
                    new[] { 1000, 4000, 4000 });
            }

            if (departments)
            {
                var data = _departmentRepository.ReadAll()
                    .Select(item => new[]
                    {
                            item.Id.ToString(),
                            item.Name,
                            item.HeadFullName,
                            item.FacultyId.ToString()
                    })
                    .ToList();

                AddSection(
                    builder,
                    "Кафедры",
                    new[] { "ID", "Название", "Заведующий", "ID факультета" },
                    data,
                    new[] { 1000, 3000, 3500, 1500 });
            }

            if (teachers)
            {
                var data = _teacherRepository.ReadAll()
                    .Select(item => new[]
                    {
                            item.Id.ToString(),
                            item.LastName,
                            item.FirstName,
                            item.MiddleName,
                            item.AcademicDegree,
                            GetPositionName(item.Position)
                    })
                    .ToList();

                AddSection(
                    builder,
                    "Преподаватели",
                    new[]
                    {
                            "ID",
                            "Фамилия",
                            "Имя",
                            "Отчество",
                            "Ученая степень",
                            "Должность"
                    },
                    data,
                    new[] { 700, 1800, 1300, 1600, 1800, 1800 });
            }

            if (disciplines)
            {
                var data = _disciplineRepository.ReadAll()
                    .Select(item => new[]
                    {
                            item.Id.ToString(),
                            item.Name,
                            item.Hours.ToString(),
                            item.Credits.ToString()
                    })
                    .ToList();

                AddSection(
                    builder,
                    "Дисциплины",
                    new[] { "ID", "Название", "Часы", "Кредиты" },
                    data,
                    new[] { 1000, 4000, 2000, 2000 });
            }

            if (students)
            {
                var data = _studentRepository.ReadAll()
                    .Select(item => new[]
                    {
                            item.Id.ToString(),
                            item.LastName,
                            item.FirstName,
                            item.MiddleName,
                            item.StudentNumber,
                            item.BirthDate.ToString("dd.MM.yyyy"),
                            item.StreamName,
                            item.GroupName,
                            item.AdmissionYear.ToString(),
                            item.DepartmentId.ToString()
                    })
                    .ToList();

                AddSection(
                    builder,
                    "Студенты",
                    new[]
                    {
                            "ID",
                            "Фамилия",
                            "Имя",
                            "Отчество",
                            "Номер студента",
                            "Дата рождения",
                            "Поток",
                            "Группа",
                            "Год поступления",
                            "ID кафедры"
                    },
                    data,
                    new[]
                    {
                            500, 1200, 900, 1100, 1300,
                            1100, 900, 900, 900, 900
                    });
            }

            builder.Save();

            _logger.LogInformation(
                "Word-отчет успешно сформирован. Файл: {FilePath}",
                filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ошибка формирования Word-отчета. Файл: {FilePath}",
                filePath);

            throw;
        }
    }
    private string GetPositionName(TeacherPosition position)
    {
        return position switch
        {
            TeacherPosition.None => "Не указана",
            TeacherPosition.Assistant => "Ассистент",
            TeacherPosition.Lecturer => "Преподаватель",
            TeacherPosition.SeniorLecturer => "Старший преподаватель",
            TeacherPosition.AssociateProfessor => "Доцент",
            TeacherPosition.Professor => "Профессор",
            TeacherPosition.HeadOfDepartment => "Заведующий кафедрой",
            _ => "Не указана"
        };
    }

    private void AddSection(
        WordBuilder builder,
        string title,
        IEnumerable<string> headers,
        IEnumerable<IEnumerable<string>> rows,
        IEnumerable<int> widths)
    {
        List<IEnumerable<string>> data = rows.ToList();

        builder.AddTitle(title);

        builder.AddText(
            $"Количество записей: {data.Count}");

        if (data.Count == 0)
        {
            builder.AddText("Записи отсутствуют.");
            return;
        }

        builder.AddTable(headers, data, widths);
    }
}
using PIbd_21.Biletskaya.E.E._StudentPerformance.Reports;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Forms
{
    public partial class WordReportForm : Form
    {
        private readonly WordReport _report;
        private readonly ILogger _logger;

        public WordReportForm(
            WordReport report,
            ILogger logger)
        {
            InitializeComponent();

            _report = report;
            _logger = logger;

            checkBoxFaculties.Checked = true;
            checkBoxDepartments.Checked = true;
            checkBoxTeachers.Checked = true;
            checkBoxDisciplines.Checked = true;
            checkBoxStudents.Checked = true;

            buttonGenerate.Click += buttonGenerate_Click;
            buttonClose.Click += buttonClose_Click;
        }

        private void buttonGenerate_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Документ Word (*.docx)|*.docx";
            dialog.DefaultExt = "docx";
            dialog.AddExtension = true;
            dialog.FileName = "Отчет_по_справочникам.docx";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _report.Generate(
                    dialog.FileName,
                    checkBoxFaculties.Checked,
                    checkBoxDepartments.Checked,
                    checkBoxTeachers.Checked,
                    checkBoxDisciplines.Checked,
                    checkBoxStudents.Checked);

                MessageBox.Show(
                    "Word-отчет успешно сформирован!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка формирования Word-отчета через форму");

                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}

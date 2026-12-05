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
    public partial class ExcelReportForm : Form
    {
        private readonly ExcelReport _report;
        private readonly ILogger _logger;

        public ExcelReportForm(ExcelReport report, ILogger logger)
        {
            InitializeComponent();

            _report = report;
            _logger = logger;

            dateTimePickerStart.Value = DateTime.Today.AddMonths(-1);
            dateTimePickerEnd.Value = DateTime.Today;

            buttonGenerate.Click += buttonGenerate_Click;
            buttonClose.Click += buttonClose_Click;

            comboBoxEntity.Items.Add("Преподаватель");
            comboBoxEntity.Items.Add("Дисциплина");
            comboBoxEntity.Items.Add("Кафедра");

            comboBoxEntity.SelectedIndex = 0;
        }

        private void buttonGenerate_Click(object? sender, EventArgs e)
        {
            DateTime startDate = dateTimePickerStart.Value.Date;
            DateTime endDate = dateTimePickerEnd.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show(
                    "Начальная дата не может быть позже конечной даты!",
                    "Некорректный период",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Файл Excel (*.xlsx)|*.xlsx";
            dialog.DefaultExt = "xlsx";
            dialog.AddExtension = true;
            dialog.FileName = comboBoxEntity.SelectedIndex switch
            {
                0 => "Отчет_по_Преподавателям.xlsx",
                1 => "Отчет_по_Дисциплинам.xlsx",
                2 => "Отчет_по_Кафедрам.xlsx",
                _ => "Отчет.xlsx"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _report.Generate( 
                    comboBoxEntity.SelectedItem!.ToString()!,
                    startDate,
                    endDate,
                    dialog.FileName);

                MessageBox.Show(
                    "Excel-отчет успешно сформирован!",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка формирования Excel-отчета через форму");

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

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
    public partial class PdfReportForm : Form
    {
        private readonly PdfReport _report;
        private readonly ILogger _logger;

        public PdfReportForm(PdfReport report, ILogger logger)
        {
            InitializeComponent();

            _report = report;
            _logger = logger;

            dateTimePickerReport.Value = DateTime.Today;

            buttonGenerate.Click += buttonGenerate_Click;
            buttonClose.Click += buttonClose_Click;
        }

        private void buttonGenerate_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "PDF-файл (*.pdf)|*.pdf";
            dialog.DefaultExt = "pdf";
            dialog.AddExtension = true;
            dialog.FileName = "Отчет_об_успеваемости.pdf";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _report.Generate(
                    dateTimePickerReport.Value,
                    dialog.FileName);

                MessageBox.Show(
                    "PDF-отчет успешно сформирован!",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка формирования PDF-отчета через форму");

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

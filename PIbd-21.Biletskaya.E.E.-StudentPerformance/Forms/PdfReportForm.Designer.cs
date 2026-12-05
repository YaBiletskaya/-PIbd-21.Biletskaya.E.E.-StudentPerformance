namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Forms
{
    partial class PdfReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dateTimePickerReport = new DateTimePicker();
            labelReportDate = new Label();
            buttonClose = new Button();
            buttonGenerate = new Button();
            SuspendLayout();
            // 
            // dateTimePickerReport
            // 
            dateTimePickerReport.Format = DateTimePickerFormat.Short;
            dateTimePickerReport.Location = new Point(12, 53);
            dateTimePickerReport.Name = "dateTimePickerReport";
            dateTimePickerReport.Size = new Size(250, 27);
            dateTimePickerReport.TabIndex = 3;
            // 
            // labelReportDate
            // 
            labelReportDate.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelReportDate.Location = new Point(12, 25);
            labelReportDate.Name = "labelReportDate";
            labelReportDate.Size = new Size(146, 25);
            labelReportDate.TabIndex = 2;
            labelReportDate.Text = "Дата отчета:";
            // 
            // buttonClose
            // 
            buttonClose.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonClose.Location = new Point(142, 95);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(107, 52);
            buttonClose.TabIndex = 10;
            buttonClose.Text = "Закрыть";
            buttonClose.UseVisualStyleBackColor = true;
            // 
            // buttonGenerate
            // 
            buttonGenerate.Font = new Font("Arial Narrow", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonGenerate.Location = new Point(18, 95);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(118, 52);
            buttonGenerate.TabIndex = 9;
            buttonGenerate.Text = "Сформировать отчет";
            buttonGenerate.UseVisualStyleBackColor = true;
            // 
            // PdfReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(281, 173);
            Controls.Add(buttonClose);
            Controls.Add(buttonGenerate);
            Controls.Add(dateTimePickerReport);
            Controls.Add(labelReportDate);
            Name = "PdfReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Пдф отчет";
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dateTimePickerReport;
        private Label labelReportDate;
        private Button buttonClose;
        private Button buttonGenerate;
    }
}
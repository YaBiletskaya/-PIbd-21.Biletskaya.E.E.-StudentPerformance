namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Forms
{
    partial class ExcelReportForm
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
            labelStartDate = new Label();
            dateTimePickerStart = new DateTimePicker();
            labelEndDate = new Label();
            dateTimePickerEnd = new DateTimePicker();
            buttonClose = new Button();
            buttonGenerate = new Button();
            labelEntity = new Label();
            comboBoxEntity = new ComboBox();
            SuspendLayout();
            // 
            // labelStartDate
            // 
            labelStartDate.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelStartDate.Location = new Point(12, 25);
            labelStartDate.Name = "labelStartDate";
            labelStartDate.Size = new Size(146, 25);
            labelStartDate.TabIndex = 0;
            labelStartDate.Text = "Начальная дата:";
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Format = DateTimePickerFormat.Short;
            dateTimePickerStart.Location = new Point(12, 53);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(146, 27);
            dateTimePickerStart.TabIndex = 1;
            // 
            // labelEndDate
            // 
            labelEndDate.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelEndDate.Location = new Point(12, 102);
            labelEndDate.Name = "labelEndDate";
            labelEndDate.Size = new Size(146, 25);
            labelEndDate.TabIndex = 2;
            labelEndDate.Text = "Конечная дата:";
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Format = DateTimePickerFormat.Short;
            dateTimePickerEnd.Location = new Point(12, 139);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(146, 27);
            dateTimePickerEnd.TabIndex = 3;
            // 
            // buttonClose
            // 
            buttonClose.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonClose.Location = new Point(145, 197);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(107, 52);
            buttonClose.TabIndex = 8;
            buttonClose.Text = "Закрыть";
            buttonClose.UseVisualStyleBackColor = true;
            // 
            // buttonGenerate
            // 
            buttonGenerate.Font = new Font("Arial Narrow", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonGenerate.Location = new Point(21, 197);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(118, 52);
            buttonGenerate.TabIndex = 7;
            buttonGenerate.Text = "Сформировать отчет";
            buttonGenerate.UseVisualStyleBackColor = true;
            // 
            // labelEntity
            // 
            labelEntity.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelEntity.Location = new Point(174, 74);
            labelEntity.Name = "labelEntity";
            labelEntity.Size = new Size(206, 25);
            labelEntity.TabIndex = 9;
            labelEntity.Text = "Выберите справочник:";
            // 
            // comboBoxEntity
            // 
            comboBoxEntity.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEntity.FormattingEnabled = true;
            comboBoxEntity.Location = new Point(203, 102);
            comboBoxEntity.Name = "comboBoxEntity";
            comboBoxEntity.Size = new Size(151, 28);
            comboBoxEntity.TabIndex = 10;
            // 
            // ExcelReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(391, 262);
            Controls.Add(comboBoxEntity);
            Controls.Add(labelEntity);
            Controls.Add(buttonClose);
            Controls.Add(buttonGenerate);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(labelEndDate);
            Controls.Add(dateTimePickerStart);
            Controls.Add(labelStartDate);
            Name = "ExcelReportForm";
            Text = "Эксель отчет";
            ResumeLayout(false);
        }

        #endregion

        private Label labelStartDate;
        private DateTimePicker dateTimePickerStart;
        private Label labelEndDate;
        private DateTimePicker dateTimePickerEnd;
        private Button buttonClose;
        private Button buttonGenerate;
        private Label labelEntity;
        private ComboBox comboBoxEntity;
    }
}
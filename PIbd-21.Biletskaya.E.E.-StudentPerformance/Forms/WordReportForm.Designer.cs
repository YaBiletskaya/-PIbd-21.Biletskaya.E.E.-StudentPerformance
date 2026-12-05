namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Forms
{
    partial class WordReportForm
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
            checkBoxFaculties = new CheckBox();
            checkBoxDepartments = new CheckBox();
            checkBoxTeachers = new CheckBox();
            checkBoxDisciplines = new CheckBox();
            checkBoxStudents = new CheckBox();
            buttonGenerate = new Button();
            buttonClose = new Button();
            SuspendLayout();
            // 
            // checkBoxFaculties
            // 
            checkBoxFaculties.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            checkBoxFaculties.Location = new Point(65, 21);
            checkBoxFaculties.Name = "checkBoxFaculties";
            checkBoxFaculties.Size = new Size(126, 30);
            checkBoxFaculties.TabIndex = 0;
            checkBoxFaculties.Text = "Факультеты";
            checkBoxFaculties.UseVisualStyleBackColor = true;
            // 
            // checkBoxDepartments
            // 
            checkBoxDepartments.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            checkBoxDepartments.Location = new Point(65, 51);
            checkBoxDepartments.Name = "checkBoxDepartments";
            checkBoxDepartments.Size = new Size(126, 30);
            checkBoxDepartments.TabIndex = 1;
            checkBoxDepartments.Text = "Кафедры";
            checkBoxDepartments.UseVisualStyleBackColor = true;
            // 
            // checkBoxTeachers
            // 
            checkBoxTeachers.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            checkBoxTeachers.Location = new Point(65, 81);
            checkBoxTeachers.Name = "checkBoxTeachers";
            checkBoxTeachers.Size = new Size(163, 30);
            checkBoxTeachers.TabIndex = 2;
            checkBoxTeachers.Text = "Преподаватели";
            checkBoxTeachers.UseVisualStyleBackColor = true;
            // 
            // checkBoxDisciplines
            // 
            checkBoxDisciplines.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            checkBoxDisciplines.Location = new Point(65, 111);
            checkBoxDisciplines.Name = "checkBoxDisciplines";
            checkBoxDisciplines.Size = new Size(150, 30);
            checkBoxDisciplines.TabIndex = 3;
            checkBoxDisciplines.Text = "Дисциплины";
            checkBoxDisciplines.UseVisualStyleBackColor = true;
            // 
            // checkBoxStudents
            // 
            checkBoxStudents.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            checkBoxStudents.Location = new Point(65, 141);
            checkBoxStudents.Name = "checkBoxStudents";
            checkBoxStudents.Size = new Size(126, 30);
            checkBoxStudents.TabIndex = 4;
            checkBoxStudents.Text = "Студенты";
            checkBoxStudents.UseVisualStyleBackColor = true;
            // 
            // buttonGenerate
            // 
            buttonGenerate.Font = new Font("Arial Narrow", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonGenerate.Location = new Point(12, 198);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(118, 52);
            buttonGenerate.TabIndex = 5;
            buttonGenerate.Text = "Сформировать отчет";
            buttonGenerate.UseVisualStyleBackColor = true;
            // 
            // buttonClose
            // 
            buttonClose.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonClose.Location = new Point(136, 198);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(107, 52);
            buttonClose.TabIndex = 6;
            buttonClose.Text = "Закрыть";
            buttonClose.UseVisualStyleBackColor = true;
            // 
            // WordReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(255, 266);
            Controls.Add(buttonClose);
            Controls.Add(buttonGenerate);
            Controls.Add(checkBoxStudents);
            Controls.Add(checkBoxDisciplines);
            Controls.Add(checkBoxTeachers);
            Controls.Add(checkBoxDepartments);
            Controls.Add(checkBoxFaculties);
            Name = "WordReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ворд отчет";
            ResumeLayout(false);
        }

        #endregion

        private CheckBox checkBoxFaculties;
        private CheckBox checkBoxDepartments;
        private CheckBox checkBoxTeachers;
        private CheckBox checkBoxDisciplines;
        private CheckBox checkBoxStudents;
        private Button buttonGenerate;
        private Button buttonClose;
    }
}
namespace MonitoringExams
{
    partial class CreateExams
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxSubject = new TextBox();
            dateTimePickerDate = new DateTimePicker();
            buttonCreate = new Button();
            button1 = new Button();
            dateTimePickerTime = new DateTimePicker();
            listViewExams = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            SuspendLayout();
            // 
            // textBoxSubject
            // 
            textBoxSubject.Location = new Point(68, 68);
            textBoxSubject.Name = "textBoxSubject";
            textBoxSubject.Size = new Size(200, 23);
            textBoxSubject.TabIndex = 0;
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Location = new Point(68, 132);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(200, 23);
            dateTimePickerDate.TabIndex = 1;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(0, 0);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(75, 23);
            buttonCreate.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(102, 293);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Сохранить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dateTimePickerTime
            // 
            dateTimePickerTime.CustomFormat = "HH:mm";
            dateTimePickerTime.Format = DateTimePickerFormat.Custom;
            dateTimePickerTime.Location = new Point(86, 205);
            dateTimePickerTime.Name = "dateTimePickerTime";
            dateTimePickerTime.ShowUpDown = true;
            dateTimePickerTime.Size = new Size(150, 23);
            dateTimePickerTime.TabIndex = 3;
            // 
            // listViewExams
            // 
            listViewExams.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listViewExams.FullRowSelect = true;
            listViewExams.GridLines = true;
            listViewExams.Location = new Point(323, 63);
            listViewExams.Name = "listViewExams";
            listViewExams.Size = new Size(465, 165);
            listViewExams.TabIndex = 4;
            listViewExams.UseCompatibleStateImageBehavior = false;
            listViewExams.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Название";
            columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Дата";
            columnHeader2.Width = 150;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Время";
            columnHeader3.Width = 150;
            // 
            // CreateExams
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listViewExams);
            Controls.Add(dateTimePickerTime);
            Controls.Add(button1);
            Controls.Add(dateTimePickerDate);
            Controls.Add(textBoxSubject);
            Name = "CreateExams";
            Text = "Form1";
            FormClosed += CreateExams_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxSubject;
        private DateTimePicker dateTimePickerDate;
        private Button buttonCreate;
        private Button button1;
        private DateTimePicker dateTimePickerTime;
        private ListView listViewExams;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
    }
}

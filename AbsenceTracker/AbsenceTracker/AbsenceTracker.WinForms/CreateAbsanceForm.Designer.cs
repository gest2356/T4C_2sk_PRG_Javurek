namespace AbsenceTracker.WinForms
{
    partial class CreateAbsanceForm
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
            textBox_Subject = new TextBox();
            numericUpDown_HoursAmount = new NumericUpDown();
            dateTimePicker_AbsenceDate = new DateTimePicker();
            button_Create = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_HoursAmount).BeginInit();
            SuspendLayout();
            // 
            // textBox_Subject
            // 
            textBox_Subject.Location = new Point(130, 33);
            textBox_Subject.Name = "textBox_Subject";
            textBox_Subject.Size = new Size(100, 23);
            textBox_Subject.TabIndex = 0;
            // 
            // numericUpDown_HoursAmount
            // 
            numericUpDown_HoursAmount.Location = new Point(149, 88);
            numericUpDown_HoursAmount.Name = "numericUpDown_HoursAmount";
            numericUpDown_HoursAmount.Size = new Size(120, 23);
            numericUpDown_HoursAmount.TabIndex = 1;
            // 
            // dateTimePicker_AbsenceDate
            // 
            dateTimePicker_AbsenceDate.Location = new Point(150, 148);
            dateTimePicker_AbsenceDate.Name = "dateTimePicker_AbsenceDate";
            dateTimePicker_AbsenceDate.Size = new Size(200, 23);
            dateTimePicker_AbsenceDate.TabIndex = 2;
            // 
            // button_Create
            // 
            button_Create.Location = new Point(155, 190);
            button_Create.Name = "button_Create";
            button_Create.Size = new Size(75, 23);
            button_Create.TabIndex = 3;
            button_Create.Text = "Vytvořit";
            button_Create.UseVisualStyleBackColor = true;
            button_Create.Click += button_Create_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 88);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 4;
            label1.Text = "počet hodin";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(72, 36);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 5;
            label2.Text = "Předmět";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(92, 154);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 6;
            label3.Text = "Date";
            label3.Click += label3_Click;
            // 
            // CreateAbsanceForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(411, 245);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button_Create);
            Controls.Add(dateTimePicker_AbsenceDate);
            Controls.Add(numericUpDown_HoursAmount);
            Controls.Add(textBox_Subject);
            Name = "CreateAbsanceForm";
            Text = "CreateAbsanceForm";
            ((System.ComponentModel.ISupportInitialize)numericUpDown_HoursAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox_Subject;
        private NumericUpDown numericUpDown_HoursAmount;
        private DateTimePicker dateTimePicker_AbsenceDate;
        private Button button_Create;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
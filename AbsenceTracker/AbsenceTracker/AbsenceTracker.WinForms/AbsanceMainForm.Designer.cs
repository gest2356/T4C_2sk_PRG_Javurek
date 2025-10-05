namespace AbsenceTracker.WinForms
{
    partial class AbsanceMainForm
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
            dataGridView_AbsenceGrid = new DataGridView();
            button_Create = new Button();
            button_Export = new Button();
            button_Inport = new Button();
            openFileDialog_inport = new OpenFileDialog();
            saveFileDialog_export = new SaveFileDialog();
            button_Stats = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView_AbsenceGrid).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_AbsenceGrid
            // 
            dataGridView_AbsenceGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_AbsenceGrid.Location = new Point(47, 12);
            dataGridView_AbsenceGrid.Name = "dataGridView_AbsenceGrid";
            dataGridView_AbsenceGrid.Size = new Size(740, 319);
            dataGridView_AbsenceGrid.TabIndex = 0;
            // 
            // button_Create
            // 
            button_Create.Location = new Point(67, 351);
            button_Create.Name = "button_Create";
            button_Create.Size = new Size(75, 23);
            button_Create.TabIndex = 1;
            button_Create.Text = "Vytvořit ";
            button_Create.UseVisualStyleBackColor = true;
            button_Create.Click += button_Create_Click;
            // 
            // button_Export
            // 
            button_Export.Location = new Point(605, 337);
            button_Export.Name = "button_Export";
            button_Export.Size = new Size(75, 23);
            button_Export.TabIndex = 2;
            button_Export.Text = "Export";
            button_Export.UseVisualStyleBackColor = true;
            button_Export.Click += button_Export_Click;
            // 
            // button_Inport
            // 
            button_Inport.Location = new Point(686, 337);
            button_Inport.Name = "button_Inport";
            button_Inport.Size = new Size(75, 23);
            button_Inport.TabIndex = 3;
            button_Inport.Text = "Inport";
            button_Inport.UseVisualStyleBackColor = true;
            button_Inport.Click += button_Inport_Click;
            // 
            // openFileDialog_inport
            // 
            openFileDialog_inport.FileName = "openFileDialog1";
            openFileDialog_inport.FileOk += openFileDialog1_FileOk;
            // 
            // button_Stats
            // 
            button_Stats.Location = new Point(524, 337);
            button_Stats.Name = "button_Stats";
            button_Stats.Size = new Size(75, 23);
            button_Stats.TabIndex = 4;
            button_Stats.Text = "Statistiky";
            button_Stats.UseVisualStyleBackColor = true;
            button_Stats.Click += button_Stats_Click;
            // 
            // AbsanceMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(858, 411);
            Controls.Add(button_Stats);
            Controls.Add(button_Inport);
            Controls.Add(button_Export);
            Controls.Add(button_Create);
            Controls.Add(dataGridView_AbsenceGrid);
            Name = "AbsanceMainForm";
            Text = "AbsanceMainForm";
            Load += AbsanceMainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_AbsenceGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView_AbsenceGrid;
        private Button button_Create;
        private Button button_Export;
        private Button button_Inport;
        private OpenFileDialog openFileDialog_inport;
        private SaveFileDialog saveFileDialog_export;
        private Button button_Stats;
    }
}
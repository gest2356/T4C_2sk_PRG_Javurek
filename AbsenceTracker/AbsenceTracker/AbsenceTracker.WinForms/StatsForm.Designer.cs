namespace AbsenceTracker.WinForms
{
    partial class StatsForm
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
            pictureBox_Draw = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox_Draw).BeginInit();
            SuspendLayout();
            // 
            // pictureBox_Draw
            // 
            pictureBox_Draw.Location = new Point(2, 5);
            pictureBox_Draw.Name = "pictureBox_Draw";
            pictureBox_Draw.Size = new Size(790, 443);
            pictureBox_Draw.TabIndex = 0;
            pictureBox_Draw.TabStop = false;
            pictureBox_Draw.Paint += pictureBox_Draw_Paint;
            // 
            // StatsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox_Draw);
            Name = "StatsForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox_Draw).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox_Draw;
    }
}
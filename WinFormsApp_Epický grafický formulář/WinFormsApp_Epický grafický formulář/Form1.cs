namespace WinFormsApp_Epický_grafický_formulář
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.DrawEllipse(Pens.Black, pictureBox1.Width /2 -200, pictureBox1.Height/2 -200, 400, 400);

            g.FillPie(Brushes.Black, pictureBox1.Width / 2 - 25, pictureBox1.Height / 2 - 25, 50, 50, 0, 360);

            Font font = new Font("Bahnschrift", 15);



            g.DrawString("12", font,Brushes.Black ,pictureBox1.Width / 2 -10, pictureBox1.Height / 2 - 220);

            g.DrawString("6", font, Brushes.Black, pictureBox1.Width / 2 - 10, pictureBox1.Height / 2 + 205);

            g.DrawString("3", font, Brushes.Black, pictureBox1.Width / 2 + 210, pictureBox1.Height / 2 - 10);

            g.DrawString("9", font, Brushes.Black, pictureBox1.Width / 2 - 220, pictureBox1.Height / 2 - 10);


            g.TranslateTransform(pictureBox1.Width / 2, pictureBox1.Height / 2);

            g.FillRectangle(Brushes.Black, -5, 0, 20, 150);

            g.RotateTransform(180);

            g.FillRectangle(Brushes.Black, -5,0 , 10, 180);



            
        }
    }
}

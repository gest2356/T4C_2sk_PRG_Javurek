using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AbsenceTracker.WinForms
{
    public partial class StatsForm : Form
    {
        public StatsForm(List<AbsenceEntry> entries)
        {
            InitializeComponent();
            Entries = entries;
        }

        public List<AbsenceEntry> Entries { get; }

        private void pictureBox_Draw_Paint(object sender, PaintEventArgs e)
        {
            
            Graphics g = e.Graphics;


            var groups = Entries.GroupBy(x => x.Subject).OrderByDescending(g => g.Sum(x => x.HourAmount)).ToList();
            //var groupsOrderd = groups.OrderBy(s => s.)


            int barWidth = 20;
            int SpaceBerweenBars = 20;
            int startX = 100;
            int startY = 500;
            int grafHight = 400;
            int grafWidth = 600;
            int maxHours = groups.Max(g => g.Sum(x => x.HourAmount));
            int fontPadding = 15;

            int hightPerUnit = (int)Math.Round((double)grafHight / maxHours);

            g.TranslateTransform(startX, startY);

            g.DrawLine(Pens.Black, 0,0,0 , grafHight * -1);

            g.DrawLine(Pens.Black, 0,0,grafWidth,0);


            int BarStart = 0;
            foreach (var group in groups)
            {
                string subject = group.Key;
                int hours = group.Sum(x => x.HourAmount);

                int barHight = hours * hightPerUnit;

                BarStart += SpaceBerweenBars;

                g.FillRectangle(Brushes.MintCream, BarStart, barHight * -1, barWidth, barHight);

                g.DrawString($"{subject}", SystemFonts.MenuFont, Brushes.Black, BarStart, 20);

                g.DrawString($"{hours}", SystemFonts.MenuFont, Brushes.Black, BarStart, (barHight * -1) - fontPadding);
                BarStart += barWidth;
            }



            /* mrki verze 

            
            int pading = 50;
            int spaceBetweenBars = 20;
            int barWidth = 60;
            int chartHight = 400;
            int chartWidth = 400;

            int textPadding = 20;

            int axiesTick = 20;

            int startX = pading + axiesTick;
            int startY = pictureBox_Draw.Height - pading - axiesTick;

            // axi X
            g.DrawLine(Pens.Black, startX - axiesTick, startY, pictureBox_Draw.Width - pading, startY);

            // axi Y
            g.DrawLine(Pens.Black, startX, startY + axiesTick, startX, pading);

            var groups = Entries.GroupBy(x => x.Subject).ToList();

            int maxHours = groups.Max(g => g.Sum(x => x.HourAmount));

            int hightPerUnit = (startY - pading) / maxHours;

            Font font = new Font("Bahnschrift", 10);

            foreach (var group in groups)
            {
                string subject = group.Key;
                int totalHours = group.Sum(x => x.HourAmount);


                startX += spaceBetweenBars;

                g.DrawString($"{subject}", font, Brushes.Black, startX, startY + textPadding);


                int barHeight = totalHours * hightPerUnit;

                g.DrawString($"{totalHours}", font, Brushes.Black, startX,(startY - barHeight) - textPadding );

                g.FillRectangle(Brushes.Red, startX, startY - barHeight, barWidth, barHeight);

                startX += barWidth;


            }            

*/
            /*
           TextureBrush textureBrush = new TextureBrush(Resource1.favicon__1_);

            g.FillRectangle(textureBrush, 100,100,50,99);
            */
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AbsenceTracker.WinForms
{
    public class AbsenceEntryCSVExporter
    {
        public void Export(List<AbsenceEntry>  enteris, string path)
        {
            using (StreamWriter writer = new StreamWriter(path)) 
            {
               foreach (AbsenceEntry entry in enteris)
               {
                    writer.WriteLine($"{entry.Subject};{entry.HourAmount};{entry.AbsenceDate}");
               }
                writer.Close();
            }
            
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsenceTracker.WinForms
{
    public class AbsanceEntryCSVInporter
    {
        public List<AbsenceEntry> inport(string path)
        {
            List<AbsenceEntry> absenceEntries = new List<AbsenceEntry>();
            
            using (StreamReader reader = new StreamReader(path)) 
            {

                while (!reader.EndOfStream ){ 
                    string line = reader.ReadLine();

                    string[] parts = line.Split(";");

                    string subject = parts[0];
                    int hourAmount = Convert.ToInt32(parts[1]);
                    DateTime time = Convert.ToDateTime( parts[2]) ;

                    AbsenceEntry TempAbsence = new AbsenceEntry(subject, time, hourAmount);

                    absenceEntries.Add(TempAbsence);
                }


            }
            
            return absenceEntries;
        }
    }
}

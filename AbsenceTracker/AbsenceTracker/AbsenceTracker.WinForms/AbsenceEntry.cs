using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsenceTracker.WinForms
{
    public class AbsenceEntry
    {
        /// <summary>
        /// specific school subject
        /// </summary>
        public string Subject { get; set; }
        /// <summary>
        /// Number of school hours
        /// </summary>
        public DateTime AbsenceDate { get; set; }
        /// <summary>
        /// the date of the absence
        /// </summary>
        public int HourAmount { get; set; }

        public AbsenceEntry(string subject, DateTime absenceDate, int hourAmount)
        {
            Subject = subject;
            AbsenceDate = absenceDate;
            HourAmount = hourAmount;
        }
    }
}

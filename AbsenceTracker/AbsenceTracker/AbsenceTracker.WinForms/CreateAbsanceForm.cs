using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AbsenceTracker.WinForms
{
    public partial class CreateAbsanceForm : Form
    {
        public CreateAbsanceForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button_Create_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK; 

        }

        public AbsenceEntry GetEntry()
        {
            AbsenceEntry entry = new AbsenceEntry(textBox_Subject.Text, dateTimePicker_AbsenceDate.Value ,(int)numericUpDown_HoursAmount.Value);

            return entry;
        }

    }
}

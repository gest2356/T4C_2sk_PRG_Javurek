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
    public partial class AbsanceMainForm : Form
    {
        private BindingList<AbsenceEntry> Enterys { get; set; }
        public AbsanceMainForm()
        {
            InitializeComponent();
            Enterys = new BindingList<AbsenceEntry>();
            dataGridView_AbsenceGrid.DataSource = Enterys;
        }

        private void AbsanceMainForm_Load(object sender, EventArgs e)
        {

        }

        private void button_Create_Click(object sender, EventArgs e)
        {
            CreateAbsanceForm form = new CreateAbsanceForm();
            DialogResult result = form.ShowDialog();
            if (result == DialogResult.OK)
            {
                AbsenceEntry entry = form.GetEntry();
                Enterys.Add(entry);
            }

        }

        private void button_Export_Click(object sender, EventArgs e)
        {
            DialogResult result = saveFileDialog_export.ShowDialog();
            if (result == DialogResult.OK)
            {
                AbsenceEntryCSVExporter export = new AbsenceEntryCSVExporter();
                export.Export(Enterys.ToList(), saveFileDialog_export.FileName);
            }
        }

        private void button_Inport_Click(object sender, EventArgs e)
        {
            DialogResult result = openFileDialog_inport.ShowDialog();
            if (result == DialogResult.OK)
            {
                AbsanceEntryCSVInporter inporter = new AbsanceEntryCSVInporter();
                List<AbsenceEntry> entries = inporter.inport(openFileDialog_inport.FileName);

                Enterys = new BindingList<AbsenceEntry>(entries);
                dataGridView_AbsenceGrid.DataSource = Enterys;
            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void button_Stats_Click(object sender, EventArgs e)
        {
            StatsForm statsForm = new StatsForm(Enterys.ToList());
            statsForm.ShowDialog();
        }
    }
}

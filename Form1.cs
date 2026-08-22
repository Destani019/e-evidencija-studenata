using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
namespace EEvidencijaStudenata
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UcitajStudente();
            UcitajPredmete();
            UcitajStudenteUCombo();
            UcitajPredmeteUCombo();
            UcitajPrisustva();
            UcitajRokove();
            PopuniGrafikon();
            UcitajRokoveUComboPrijava();
            UcitajStudentePredmeteUComboPrijava();
        }
        private void UcitajStudente()
        {
            dgvStudenti.DataSource = Database.UcitajStudente();
        }

        private void btnDodajStudenta_Click(object sender, EventArgs e)
        {
            string ime = txtIme.Text.Trim();
            string prezime = txtPrezime.Text.Trim();
            string indeks = txtIndeks.Text.Trim();

            if (ime != "" && prezime != "" && indeks != "")
            {
                Database.DodajStudenta(ime, prezime, indeks);
                UcitajStudente();
                txtIme.Clear();
                txtPrezime.Clear();
                txtIndeks.Clear();
            }
            else
            {
                MessageBox.Show("Popunite sva polja za dodavanje studenta.");
            }
        }
        private void UcitajPredmete()
        {
            dgvPredmeti.DataSource = Database.UcitajPredmete();
        }

        private void btnDodajPredmet_Click(object sender, EventArgs e)
        {
            string naziv = txtNazivPredmeta.Text.Trim();
            string profesor = txtProfesor.Text.Trim();
            int godina = (int)numGodina.Value;

            if (naziv != "" && profesor != "")
            {
                Database.DodajPredmet(naziv, profesor, godina);
                UcitajPredmete();
                txtNazivPredmeta.Clear();
                txtProfesor.Clear();
                numGodina.Value = 1;
            }
            else
            {
                MessageBox.Show("Popunite sva polja za dodavanje predmeta.");
            }
        }
        private void UcitajStudenteUCombo()
        {
            DataTable dt = Database.UcitajStudente();
            cmbStudentPrisustvo.DataSource = dt;
            cmbStudentPrisustvo.DisplayMember = "Ime";
            cmbStudentPrisustvo.ValueMember = "Id";
        }

        private void UcitajPredmeteUCombo()
        {
            DataTable dt = Database.UcitajPredmete();
            cmbPredmetPrisustvo.DataSource = dt;
            cmbPredmetPrisustvo.DisplayMember = "Naziv";
            cmbPredmetPrisustvo.ValueMember = "Id";
        }

        private void UcitajPrisustva()
        {
            dgvPrisustvo.DataSource = Database.UcitajPrisustva();
        }

        private void btnDodajPrisustvo_Click(object sender, EventArgs e)
        {
            if (cmbStudentPrisustvo.SelectedValue != null && cmbPredmetPrisustvo.SelectedValue != null)
            {
                int studentId = Convert.ToInt32(cmbStudentPrisustvo.SelectedValue);
                int predmetId = Convert.ToInt32(cmbPredmetPrisustvo.SelectedValue);
                string datum = dtpPrisustvo.Value.ToString("yyyy-MM-dd");
                bool prisutan = chkPrisutan.Checked;

                Database.DodajPrisustvo(studentId, predmetId, datum, prisutan);
                UcitajPrisustva();
            }
            else
            {
                MessageBox.Show("Izaberite studenta i predmet");
            }
        }
        private void UcitajRokove()
        {
            dgvRokovi.DataSource = Database.UcitajRokove();
        }

        private void btnDodajRok_Click(object sender, EventArgs e)
        {
            string naziv = txtNazivRoka.Text.Trim();
            string datum = dtpRokDatum.Value.ToString("yyyy-MM-dd");

            if (naziv != "")
            {
                Database.DodajRok(naziv, datum);
                UcitajRokove();
                txtNazivRoka.Clear();
            }
            else
            {
                MessageBox.Show("Unesite naziv roka.");
            }
        }

        private void btnOsveziGrafik_Click(object sender, EventArgs e)
        {
            PopuniGrafikon();
        }
        private void PopuniGrafikon()
        {
            DataTable dt = Database.BrojPrijavaPoStudentu(); 

            chartPrijave.Series.Clear();
            chartPrijave.ChartAreas[0].AxisX.Title = "Student";
            chartPrijave.ChartAreas[0].AxisY.Title = "Broj prijava";

            Series serija = new Series("Prijave");
            serija.ChartType = SeriesChartType.Column;

            foreach (DataRow row in dt.Rows)
            {
                string student = row["Student"].ToString();
                int broj = Convert.ToInt32(row["BrojPrijava"]);
                serija.Points.AddXY(student, broj);
            }

            chartPrijave.Series.Add(serija);
        }
        private void UcitajRokoveUComboPrijava()
        {
            cmbRokPrijava.DataSource = Database.UcitajRokove();
            cmbRokPrijava.DisplayMember = "Naziv";
            cmbRokPrijava.ValueMember = "Id";
        }

        private void UcitajStudentePredmeteUComboPrijava()
        {
            cmbStudentPrijava.DataSource = Database.UcitajStudente();
            cmbStudentPrijava.DisplayMember = "Ime";
            cmbStudentPrijava.ValueMember = "Id";

            cmbPredmetPrijava.DataSource = Database.UcitajPredmete();
            cmbPredmetPrijava.DisplayMember = "Naziv";
            cmbPredmetPrijava.ValueMember = "Id";
        }
        private void UcitajPrijave()
        {
            dgvPrijave.DataSource = Database.UcitajPrijave();
        }
        private void btnPrijaviIspit_Click(object sender, EventArgs e)
        {
            if (cmbStudentPrijava.SelectedValue != null &&
                cmbPredmetPrijava.SelectedValue != null &&
                cmbRokPrijava.SelectedValue != null)
            {
                int studentId = Convert.ToInt32(cmbStudentPrijava.SelectedValue);
                int predmetId = Convert.ToInt32(cmbPredmetPrijava.SelectedValue);
                int rokId = Convert.ToInt32(cmbRokPrijava.SelectedValue);

                Database.DodajPrijavu(studentId, predmetId, rokId);
                UcitajPrijave();
            }
            else
            {
                MessageBox.Show("Izaberi studenta,predmet i rok");
            }
        }
    }
}

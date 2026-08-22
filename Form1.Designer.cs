namespace EEvidencijaStudenata
{
    partial class Form1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.grpStudenti = new System.Windows.Forms.GroupBox();
            this.dgvStudenti = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnDodajStudenta = new System.Windows.Forms.Button();
            this.txtIndeks = new System.Windows.Forms.TextBox();
            this.txtPrezime = new System.Windows.Forms.TextBox();
            this.txtIme = new System.Windows.Forms.TextBox();
            this.grpPredmeti = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvPredmeti = new System.Windows.Forms.DataGridView();
            this.btnDodajPredmet = new System.Windows.Forms.Button();
            this.numGodina = new System.Windows.Forms.NumericUpDown();
            this.txtProfesor = new System.Windows.Forms.TextBox();
            this.txtNazivPredmeta = new System.Windows.Forms.TextBox();
            this.grpPrisustva = new System.Windows.Forms.GroupBox();
            this.btnDodajPrisustvo = new System.Windows.Forms.Button();
            this.chkPrisutan = new System.Windows.Forms.CheckBox();
            this.dtpPrisustvo = new System.Windows.Forms.DateTimePicker();
            this.cmbPredmetPrisustvo = new System.Windows.Forms.ComboBox();
            this.cmbStudentPrisustvo = new System.Windows.Forms.ComboBox();
            this.dgvPrisustvo = new System.Windows.Forms.DataGridView();
            this.grpRokovi = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvRokovi = new System.Windows.Forms.DataGridView();
            this.btnDodajRok = new System.Windows.Forms.Button();
            this.dtpRokDatum = new System.Windows.Forms.DateTimePicker();
            this.txtNazivRoka = new System.Windows.Forms.TextBox();
            this.grpPrijava = new System.Windows.Forms.GroupBox();
            this.dgvPrijave = new System.Windows.Forms.DataGridView();
            this.chartPrijave = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.grpGrafikon = new System.Windows.Forms.GroupBox();
            this.btnOsveziGrafik = new System.Windows.Forms.Button();
            this.cmbStudentPrijava = new System.Windows.Forms.ComboBox();
            this.cmbPredmetPrijava = new System.Windows.Forms.ComboBox();
            this.cmbRokPrijava = new System.Windows.Forms.ComboBox();
            this.btnPrijaviIspit = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.grpStudenti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudenti)).BeginInit();
            this.grpPredmeti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPredmeti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGodina)).BeginInit();
            this.grpPrisustva.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrisustvo)).BeginInit();
            this.grpRokovi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRokovi)).BeginInit();
            this.grpPrijava.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrijave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPrijave)).BeginInit();
            this.grpGrafikon.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpStudenti
            // 
            this.grpStudenti.Controls.Add(this.dgvStudenti);
            this.grpStudenti.Controls.Add(this.label3);
            this.grpStudenti.Controls.Add(this.label2);
            this.grpStudenti.Controls.Add(this.label1);
            this.grpStudenti.Controls.Add(this.btnDodajStudenta);
            this.grpStudenti.Controls.Add(this.txtIndeks);
            this.grpStudenti.Controls.Add(this.txtPrezime);
            this.grpStudenti.Controls.Add(this.txtIme);
            this.grpStudenti.Location = new System.Drawing.Point(22, 12);
            this.grpStudenti.Name = "grpStudenti";
            this.grpStudenti.Size = new System.Drawing.Size(355, 228);
            this.grpStudenti.TabIndex = 0;
            this.grpStudenti.TabStop = false;
            this.grpStudenti.Text = "Студенти";
            // 
            // dgvStudenti
            // 
            this.dgvStudenti.AllowUserToAddRows = false;
            this.dgvStudenti.AllowUserToDeleteRows = false;
            this.dgvStudenti.AllowUserToResizeRows = false;
            this.dgvStudenti.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudenti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudenti.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvStudenti.Location = new System.Drawing.Point(3, 174);
            this.dgvStudenti.Name = "dgvStudenti";
            this.dgvStudenti.ReadOnly = true;
            this.dgvStudenti.RowHeadersVisible = false;
            this.dgvStudenti.RowHeadersWidth = 51;
            this.dgvStudenti.RowTemplate.Height = 24;
            this.dgvStudenti.Size = new System.Drawing.Size(349, 51);
            this.dgvStudenti.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Indeks";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Prezime";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Ime";
            // 
            // btnDodajStudenta
            // 
            this.btnDodajStudenta.Location = new System.Drawing.Point(159, 144);
            this.btnDodajStudenta.Name = "btnDodajStudenta";
            this.btnDodajStudenta.Size = new System.Drawing.Size(157, 23);
            this.btnDodajStudenta.TabIndex = 3;
            this.btnDodajStudenta.Text = "Dodaj studenta";
            this.btnDodajStudenta.UseVisualStyleBackColor = true;
            this.btnDodajStudenta.Click += new System.EventHandler(this.btnDodajStudenta_Click);
            // 
            // txtIndeks
            // 
            this.txtIndeks.Location = new System.Drawing.Point(159, 101);
            this.txtIndeks.Name = "txtIndeks";
            this.txtIndeks.Size = new System.Drawing.Size(157, 22);
            this.txtIndeks.TabIndex = 2;
            // 
            // txtPrezime
            // 
            this.txtPrezime.Location = new System.Drawing.Point(159, 60);
            this.txtPrezime.Name = "txtPrezime";
            this.txtPrezime.Size = new System.Drawing.Size(157, 22);
            this.txtPrezime.TabIndex = 1;
            // 
            // txtIme
            // 
            this.txtIme.Location = new System.Drawing.Point(159, 21);
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(157, 22);
            this.txtIme.TabIndex = 0;
            // 
            // grpPredmeti
            // 
            this.grpPredmeti.Controls.Add(this.label6);
            this.grpPredmeti.Controls.Add(this.label5);
            this.grpPredmeti.Controls.Add(this.label4);
            this.grpPredmeti.Controls.Add(this.dgvPredmeti);
            this.grpPredmeti.Controls.Add(this.btnDodajPredmet);
            this.grpPredmeti.Controls.Add(this.numGodina);
            this.grpPredmeti.Controls.Add(this.txtProfesor);
            this.grpPredmeti.Controls.Add(this.txtNazivPredmeta);
            this.grpPredmeti.Location = new System.Drawing.Point(402, 12);
            this.grpPredmeti.Name = "grpPredmeti";
            this.grpPredmeti.Size = new System.Drawing.Size(371, 228);
            this.grpPredmeti.TabIndex = 1;
            this.grpPredmeti.TabStop = false;
            this.grpPredmeti.Text = "Predmet";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 107);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Godina";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Profesor:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Naziv:";
            // 
            // dgvPredmeti
            // 
            this.dgvPredmeti.AllowUserToAddRows = false;
            this.dgvPredmeti.AllowUserToDeleteRows = false;
            this.dgvPredmeti.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPredmeti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPredmeti.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvPredmeti.Location = new System.Drawing.Point(3, 168);
            this.dgvPredmeti.MultiSelect = false;
            this.dgvPredmeti.Name = "dgvPredmeti";
            this.dgvPredmeti.ReadOnly = true;
            this.dgvPredmeti.RowHeadersVisible = false;
            this.dgvPredmeti.RowHeadersWidth = 51;
            this.dgvPredmeti.RowTemplate.Height = 24;
            this.dgvPredmeti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPredmeti.Size = new System.Drawing.Size(365, 57);
            this.dgvPredmeti.TabIndex = 6;
            // 
            // btnDodajPredmet
            // 
            this.btnDodajPredmet.Location = new System.Drawing.Point(114, 142);
            this.btnDodajPredmet.Name = "btnDodajPredmet";
            this.btnDodajPredmet.Size = new System.Drawing.Size(120, 23);
            this.btnDodajPredmet.TabIndex = 5;
            this.btnDodajPredmet.Text = "Dodaj predmet";
            this.btnDodajPredmet.UseVisualStyleBackColor = true;
            this.btnDodajPredmet.Click += new System.EventHandler(this.btnDodajPredmet_Click);
            // 
            // numGodina
            // 
            this.numGodina.Location = new System.Drawing.Point(114, 101);
            this.numGodina.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numGodina.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numGodina.Name = "numGodina";
            this.numGodina.Size = new System.Drawing.Size(120, 22);
            this.numGodina.TabIndex = 4;
            this.numGodina.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtProfesor
            // 
            this.txtProfesor.Location = new System.Drawing.Point(114, 59);
            this.txtProfesor.Name = "txtProfesor";
            this.txtProfesor.Size = new System.Drawing.Size(175, 22);
            this.txtProfesor.TabIndex = 3;
            // 
            // txtNazivPredmeta
            // 
            this.txtNazivPredmeta.Location = new System.Drawing.Point(114, 26);
            this.txtNazivPredmeta.Name = "txtNazivPredmeta";
            this.txtNazivPredmeta.Size = new System.Drawing.Size(175, 22);
            this.txtNazivPredmeta.TabIndex = 2;
            // 
            // grpPrisustva
            // 
            this.grpPrisustva.Controls.Add(this.btnDodajPrisustvo);
            this.grpPrisustva.Controls.Add(this.chkPrisutan);
            this.grpPrisustva.Controls.Add(this.dtpPrisustvo);
            this.grpPrisustva.Controls.Add(this.cmbPredmetPrisustvo);
            this.grpPrisustva.Controls.Add(this.cmbStudentPrisustvo);
            this.grpPrisustva.Controls.Add(this.dgvPrisustvo);
            this.grpPrisustva.Location = new System.Drawing.Point(22, 278);
            this.grpPrisustva.Name = "grpPrisustva";
            this.grpPrisustva.Size = new System.Drawing.Size(355, 274);
            this.grpPrisustva.TabIndex = 2;
            this.grpPrisustva.TabStop = false;
            this.grpPrisustva.Text = "Prisustvo";
            // 
            // btnDodajPrisustvo
            // 
            this.btnDodajPrisustvo.Location = new System.Drawing.Point(14, 102);
            this.btnDodajPrisustvo.Name = "btnDodajPrisustvo";
            this.btnDodajPrisustvo.Size = new System.Drawing.Size(119, 31);
            this.btnDodajPrisustvo.TabIndex = 7;
            this.btnDodajPrisustvo.Text = "Dodaj Prisustvo";
            this.btnDodajPrisustvo.UseVisualStyleBackColor = true;
            this.btnDodajPrisustvo.Click += new System.EventHandler(this.btnDodajPrisustvo_Click);
            // 
            // chkPrisutan
            // 
            this.chkPrisutan.AutoSize = true;
            this.chkPrisutan.Location = new System.Drawing.Point(132, 63);
            this.chkPrisutan.Name = "chkPrisutan";
            this.chkPrisutan.Size = new System.Drawing.Size(77, 20);
            this.chkPrisutan.TabIndex = 6;
            this.chkPrisutan.Text = "Prisutan";
            this.chkPrisutan.UseVisualStyleBackColor = true;
            // 
            // dtpPrisustvo
            // 
            this.dtpPrisustvo.CalendarForeColor = System.Drawing.Color.Chocolate;
            this.dtpPrisustvo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPrisustvo.Location = new System.Drawing.Point(14, 61);
            this.dtpPrisustvo.Name = "dtpPrisustvo";
            this.dtpPrisustvo.Size = new System.Drawing.Size(112, 22);
            this.dtpPrisustvo.TabIndex = 5;
            // 
            // cmbPredmetPrisustvo
            // 
            this.cmbPredmetPrisustvo.FormattingEnabled = true;
            this.cmbPredmetPrisustvo.Location = new System.Drawing.Point(132, 21);
            this.cmbPredmetPrisustvo.Name = "cmbPredmetPrisustvo";
            this.cmbPredmetPrisustvo.Size = new System.Drawing.Size(114, 24);
            this.cmbPredmetPrisustvo.TabIndex = 4;
            // 
            // cmbStudentPrisustvo
            // 
            this.cmbStudentPrisustvo.FormattingEnabled = true;
            this.cmbStudentPrisustvo.Location = new System.Drawing.Point(14, 21);
            this.cmbStudentPrisustvo.Name = "cmbStudentPrisustvo";
            this.cmbStudentPrisustvo.Size = new System.Drawing.Size(112, 24);
            this.cmbStudentPrisustvo.TabIndex = 3;
            // 
            // dgvPrisustvo
            // 
            this.dgvPrisustvo.AllowUserToAddRows = false;
            this.dgvPrisustvo.AllowUserToDeleteRows = false;
            this.dgvPrisustvo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrisustvo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrisustvo.Location = new System.Drawing.Point(14, 139);
            this.dgvPrisustvo.MultiSelect = false;
            this.dgvPrisustvo.Name = "dgvPrisustvo";
            this.dgvPrisustvo.ReadOnly = true;
            this.dgvPrisustvo.RowHeadersVisible = false;
            this.dgvPrisustvo.RowHeadersWidth = 51;
            this.dgvPrisustvo.RowTemplate.Height = 24;
            this.dgvPrisustvo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrisustvo.Size = new System.Drawing.Size(324, 103);
            this.dgvPrisustvo.TabIndex = 8;
            // 
            // grpRokovi
            // 
            this.grpRokovi.Controls.Add(this.label8);
            this.grpRokovi.Controls.Add(this.label7);
            this.grpRokovi.Controls.Add(this.dgvRokovi);
            this.grpRokovi.Controls.Add(this.btnDodajRok);
            this.grpRokovi.Controls.Add(this.dtpRokDatum);
            this.grpRokovi.Controls.Add(this.txtNazivRoka);
            this.grpRokovi.Location = new System.Drawing.Point(412, 289);
            this.grpRokovi.Name = "grpRokovi";
            this.grpRokovi.Size = new System.Drawing.Size(270, 251);
            this.grpRokovi.TabIndex = 3;
            this.grpRokovi.TabStop = false;
            this.grpRokovi.Text = "Ispitni rokovi";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(29, 64);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 16);
            this.label8.TabIndex = 6;
            this.label8.Text = "Datum:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(26, 27);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 16);
            this.label7.TabIndex = 5;
            this.label7.Text = "Naziv roka:";
            // 
            // dgvRokovi
            // 
            this.dgvRokovi.AllowUserToAddRows = false;
            this.dgvRokovi.AllowUserToDeleteRows = false;
            this.dgvRokovi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRokovi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRokovi.Location = new System.Drawing.Point(9, 128);
            this.dgvRokovi.MultiSelect = false;
            this.dgvRokovi.Name = "dgvRokovi";
            this.dgvRokovi.ReadOnly = true;
            this.dgvRokovi.RowHeadersVisible = false;
            this.dgvRokovi.RowHeadersWidth = 51;
            this.dgvRokovi.RowTemplate.Height = 24;
            this.dgvRokovi.Size = new System.Drawing.Size(255, 85);
            this.dgvRokovi.TabIndex = 4;
            // 
            // btnDodajRok
            // 
            this.btnDodajRok.Location = new System.Drawing.Point(106, 91);
            this.btnDodajRok.Name = "btnDodajRok";
            this.btnDodajRok.Size = new System.Drawing.Size(137, 23);
            this.btnDodajRok.TabIndex = 2;
            this.btnDodajRok.Text = "Dodaj rok";
            this.btnDodajRok.UseVisualStyleBackColor = true;
            this.btnDodajRok.Click += new System.EventHandler(this.btnDodajRok_Click);
            // 
            // dtpRokDatum
            // 
            this.dtpRokDatum.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRokDatum.Location = new System.Drawing.Point(106, 59);
            this.dtpRokDatum.Name = "dtpRokDatum";
            this.dtpRokDatum.Size = new System.Drawing.Size(137, 22);
            this.dtpRokDatum.TabIndex = 1;
            // 
            // txtNazivRoka
            // 
            this.txtNazivRoka.Location = new System.Drawing.Point(106, 21);
            this.txtNazivRoka.Name = "txtNazivRoka";
            this.txtNazivRoka.Size = new System.Drawing.Size(138, 22);
            this.txtNazivRoka.TabIndex = 0;
            // 
            // grpPrijava
            // 
            this.grpPrijava.Controls.Add(this.label11);
            this.grpPrijava.Controls.Add(this.label10);
            this.grpPrijava.Controls.Add(this.label9);
            this.grpPrijava.Controls.Add(this.btnPrijaviIspit);
            this.grpPrijava.Controls.Add(this.cmbRokPrijava);
            this.grpPrijava.Controls.Add(this.cmbPredmetPrijava);
            this.grpPrijava.Controls.Add(this.cmbStudentPrijava);
            this.grpPrijava.Controls.Add(this.dgvPrijave);
            this.grpPrijava.Location = new System.Drawing.Point(737, 299);
            this.grpPrijava.Name = "grpPrijava";
            this.grpPrijava.Size = new System.Drawing.Size(391, 290);
            this.grpPrijava.TabIndex = 4;
            this.grpPrijava.TabStop = false;
            this.grpPrijava.Text = "Prijava ispita";
            // 
            // dgvPrijave
            // 
            this.dgvPrijave.AllowUserToAddRows = false;
            this.dgvPrijave.AllowUserToDeleteRows = false;
            this.dgvPrijave.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrijave.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvPrijave.Location = new System.Drawing.Point(3, 161);
            this.dgvPrijave.Name = "dgvPrijave";
            this.dgvPrijave.ReadOnly = true;
            this.dgvPrijave.RowHeadersVisible = false;
            this.dgvPrijave.RowHeadersWidth = 51;
            this.dgvPrijave.RowTemplate.Height = 24;
            this.dgvPrijave.Size = new System.Drawing.Size(385, 126);
            this.dgvPrijave.TabIndex = 0;
            // 
            // chartPrijave
            // 
            chartArea3.Name = "ChartArea1";
            this.chartPrijave.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartPrijave.Legends.Add(legend3);
            this.chartPrijave.Location = new System.Drawing.Point(19, 59);
            this.chartPrijave.Name = "chartPrijave";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartPrijave.Series.Add(series3);
            this.chartPrijave.Size = new System.Drawing.Size(298, 222);
            this.chartPrijave.TabIndex = 5;
            this.chartPrijave.Text = "chartPrijave";
            this.chartPrijave.Click += new System.EventHandler(this.btnOsveziGrafik_Click);
            // 
            // grpGrafikon
            // 
            this.grpGrafikon.Controls.Add(this.btnOsveziGrafik);
            this.grpGrafikon.Controls.Add(this.chartPrijave);
            this.grpGrafikon.Location = new System.Drawing.Point(779, 12);
            this.grpGrafikon.Name = "grpGrafikon";
            this.grpGrafikon.Size = new System.Drawing.Size(343, 281);
            this.grpGrafikon.TabIndex = 6;
            this.grpGrafikon.TabStop = false;
            this.grpGrafikon.Text = "chartPrijave";
            // 
            // btnOsveziGrafik
            // 
            this.btnOsveziGrafik.Location = new System.Drawing.Point(104, 29);
            this.btnOsveziGrafik.Name = "btnOsveziGrafik";
            this.btnOsveziGrafik.Size = new System.Drawing.Size(152, 23);
            this.btnOsveziGrafik.TabIndex = 6;
            this.btnOsveziGrafik.Text = "Osvezi grafik";
            this.btnOsveziGrafik.UseVisualStyleBackColor = true;
            this.btnOsveziGrafik.Click += new System.EventHandler(this.btnOsveziGrafik_Click);
            // 
            // cmbStudentPrijava
            // 
            this.cmbStudentPrijava.FormattingEnabled = true;
            this.cmbStudentPrijava.Location = new System.Drawing.Point(168, 24);
            this.cmbStudentPrijava.Name = "cmbStudentPrijava";
            this.cmbStudentPrijava.Size = new System.Drawing.Size(121, 24);
            this.cmbStudentPrijava.TabIndex = 1;
            // 
            // cmbPredmetPrijava
            // 
            this.cmbPredmetPrijava.FormattingEnabled = true;
            this.cmbPredmetPrijava.Location = new System.Drawing.Point(168, 57);
            this.cmbPredmetPrijava.Name = "cmbPredmetPrijava";
            this.cmbPredmetPrijava.Size = new System.Drawing.Size(121, 24);
            this.cmbPredmetPrijava.TabIndex = 2;
            // 
            // cmbRokPrijava
            // 
            this.cmbRokPrijava.FormattingEnabled = true;
            this.cmbRokPrijava.Location = new System.Drawing.Point(168, 88);
            this.cmbRokPrijava.Name = "cmbRokPrijava";
            this.cmbRokPrijava.Size = new System.Drawing.Size(121, 24);
            this.cmbRokPrijava.TabIndex = 3;
            // 
            // btnPrijaviIspit
            // 
            this.btnPrijaviIspit.Location = new System.Drawing.Point(168, 121);
            this.btnPrijaviIspit.Name = "btnPrijaviIspit";
            this.btnPrijaviIspit.Size = new System.Drawing.Size(121, 23);
            this.btnPrijaviIspit.TabIndex = 4;
            this.btnPrijaviIspit.Text = "Prijavi";
            this.btnPrijaviIspit.UseVisualStyleBackColor = true;
            this.btnPrijaviIspit.Click += new System.EventHandler(this.btnPrijaviIspit_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(67, 24);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 16);
            this.label9.TabIndex = 5;
            this.label9.Text = "Student";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(67, 57);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(58, 16);
            this.label10.TabIndex = 6;
            this.label10.Text = "Predmet";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(67, 93);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(32, 16);
            this.label11.TabIndex = 7;
            this.label11.Text = "Rok";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1231, 626);
            this.Controls.Add(this.grpGrafikon);
            this.Controls.Add(this.grpPrijava);
            this.Controls.Add(this.grpRokovi);
            this.Controls.Add(this.grpPrisustva);
            this.Controls.Add(this.grpPredmeti);
            this.Controls.Add(this.grpStudenti);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "Form1";
            this.Text = "Form1";
            this.grpStudenti.ResumeLayout(false);
            this.grpStudenti.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudenti)).EndInit();
            this.grpPredmeti.ResumeLayout(false);
            this.grpPredmeti.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPredmeti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGodina)).EndInit();
            this.grpPrisustva.ResumeLayout(false);
            this.grpPrisustva.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrisustvo)).EndInit();
            this.grpRokovi.ResumeLayout(false);
            this.grpRokovi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRokovi)).EndInit();
            this.grpPrijava.ResumeLayout(false);
            this.grpPrijava.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrijave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPrijave)).EndInit();
            this.grpGrafikon.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpStudenti;
        private System.Windows.Forms.TextBox txtIndeks;
        private System.Windows.Forms.TextBox txtPrezime;
        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDodajStudenta;
        private System.Windows.Forms.GroupBox grpPredmeti;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvPredmeti;
        private System.Windows.Forms.Button btnDodajPredmet;
        private System.Windows.Forms.NumericUpDown numGodina;
        private System.Windows.Forms.TextBox txtProfesor;
        private System.Windows.Forms.TextBox txtNazivPredmeta;
        private System.Windows.Forms.GroupBox grpPrisustva;
        private System.Windows.Forms.ComboBox cmbStudentPrisustvo;
        private System.Windows.Forms.ComboBox cmbPredmetPrisustvo;
        private System.Windows.Forms.DataGridView dgvStudenti;
        private System.Windows.Forms.Button btnDodajPrisustvo;
        private System.Windows.Forms.CheckBox chkPrisutan;
        private System.Windows.Forms.DateTimePicker dtpPrisustvo;
        private System.Windows.Forms.DataGridView dgvPrisustvo;
        private System.Windows.Forms.GroupBox grpRokovi;
        private System.Windows.Forms.Button btnDodajRok;
        private System.Windows.Forms.DateTimePicker dtpRokDatum;
        private System.Windows.Forms.TextBox txtNazivRoka;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvRokovi;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox grpPrijava;
        private System.Windows.Forms.DataGridView dgvPrijave;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPrijave;
        private System.Windows.Forms.GroupBox grpGrafikon;
        private System.Windows.Forms.Button btnOsveziGrafik;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnPrijaviIspit;
        private System.Windows.Forms.ComboBox cmbRokPrijava;
        private System.Windows.Forms.ComboBox cmbPredmetPrijava;
        private System.Windows.Forms.ComboBox cmbStudentPrijava;
    }
}


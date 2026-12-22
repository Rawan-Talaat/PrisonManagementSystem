namespace PrisonManagementSystem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSystem = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.lblMinistry = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlPrisonerData = new System.Windows.Forms.Panel();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.cmbCrimeReason = new System.Windows.Forms.ComboBox();
            this.dtpEntryDate = new System.Windows.Forms.DateTimePicker();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblCrimeReason = new System.Windows.Forms.Label();
            this.lblEntryDate = new System.Windows.Forms.Label();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.txtNationalID = new System.Windows.Forms.TextBox();
            this.lblNationalID = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvPrisoners = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNationalID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCrimeReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntryDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblPrisonerCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblAverageDuration = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlPrisonerData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrisoners)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(212)))), ((int)(((byte)(244)))));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuReports,
            this.menuHelp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(655, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuFile
            // 
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(52, 24);
            this.menuFile.Text = "ملف";
            // 
            // menuReports
            // 
            this.menuReports.Name = "menuReports";
            this.menuReports.Size = new System.Drawing.Size(58, 24);
            this.menuReports.Text = "تقارير";
            // 
            // menuHelp
            // 
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(74, 24);
            this.menuHelp.Text = "مساعدة";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(69)))), ((int)(((byte)(125)))));
            this.pnlHeader.Controls.Add(this.lblSystem);
            this.pnlHeader.Controls.Add(this.lblCountry);
            this.pnlHeader.Controls.Add(this.lblMinistry);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Location = new System.Drawing.Point(0, 31);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(656, 109);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblSystem
            // 
            this.lblSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(239)))));
            this.lblSystem.Location = new System.Drawing.Point(352, 77);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(190, 32);
            this.lblSystem.TabIndex = 3;
            this.lblSystem.Text = "نظام تسجيل بيانات النزلاء\n";
            // 
            // lblCountry
            // 
            this.lblCountry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(239)))));
            this.lblCountry.Location = new System.Drawing.Point(352, 15);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(190, 23);
            this.lblCountry.TabIndex = 2;
            this.lblCountry.Text = "جمهورية مصر العربية";
            // 
            // lblMinistry
            // 
            this.lblMinistry.Font = new System.Drawing.Font("Segoe UI Variable Display", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinistry.ForeColor = System.Drawing.Color.White;
            this.lblMinistry.Location = new System.Drawing.Point(370, 38);
            this.lblMinistry.Name = "lblMinistry";
            this.lblMinistry.Size = new System.Drawing.Size(174, 39);
            this.lblMinistry.TabIndex = 1;
            this.lblMinistry.Text = "وزارة الداخلية";
            this.lblMinistry.Click += new System.EventHandler(this.lblMinistry_Click);
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(550, 15);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(94, 79);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // pnlPrisonerData
            // 
            this.pnlPrisonerData.BackColor = System.Drawing.Color.White;
            this.pnlPrisonerData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPrisonerData.Controls.Add(this.numDuration);
            this.pnlPrisonerData.Controls.Add(this.cmbCrimeReason);
            this.pnlPrisonerData.Controls.Add(this.dtpEntryDate);
            this.pnlPrisonerData.Controls.Add(this.dtpBirthDate);
            this.pnlPrisonerData.Controls.Add(this.lblDuration);
            this.pnlPrisonerData.Controls.Add(this.lblCrimeReason);
            this.pnlPrisonerData.Controls.Add(this.lblEntryDate);
            this.pnlPrisonerData.Controls.Add(this.lblBirthDate);
            this.pnlPrisonerData.Controls.Add(this.txtNationalID);
            this.pnlPrisonerData.Controls.Add(this.lblNationalID);
            this.pnlPrisonerData.Controls.Add(this.txtName);
            this.pnlPrisonerData.Controls.Add(this.lblName);
            this.pnlPrisonerData.Location = new System.Drawing.Point(21, 158);
            this.pnlPrisonerData.Name = "pnlPrisonerData";
            this.pnlPrisonerData.Size = new System.Drawing.Size(608, 125);
            this.pnlPrisonerData.TabIndex = 2;
            // 
            // numDuration
            // 
            this.numDuration.Location = new System.Drawing.Point(86, 89);
            this.numDuration.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDuration.Name = "numDuration";
            this.numDuration.Size = new System.Drawing.Size(160, 27);
            this.numDuration.TabIndex = 11;
            this.numDuration.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cmbCrimeReason
            // 
            this.cmbCrimeReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCrimeReason.FormattingEnabled = true;
            this.cmbCrimeReason.Location = new System.Drawing.Point(361, 89);
            this.cmbCrimeReason.Name = "cmbCrimeReason";
            this.cmbCrimeReason.Size = new System.Drawing.Size(160, 28);
            this.cmbCrimeReason.TabIndex = 10;
            // 
            // dtpEntryDate
            // 
            this.dtpEntryDate.CustomFormat = "dd/MM/yyyy\n";
            this.dtpEntryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEntryDate.Location = new System.Drawing.Point(88, 56);
            this.dtpEntryDate.Name = "dtpEntryDate";
            this.dtpEntryDate.Size = new System.Drawing.Size(160, 27);
            this.dtpEntryDate.TabIndex = 9;
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.CustomFormat = "dd/MM/yyyy\n";
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirthDate.Location = new System.Drawing.Point(361, 56);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(160, 27);
            this.dtpBirthDate.TabIndex = 8;
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.ForeColor = System.Drawing.Color.Black;
            this.lblDuration.Location = new System.Drawing.Point(252, 92);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(80, 20);
            this.lblDuration.TabIndex = 7;
            this.lblDuration.Text = "المدة (سنوات)\n";
            this.lblDuration.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCrimeReason
            // 
            this.lblCrimeReason.ForeColor = System.Drawing.Color.Black;
            this.lblCrimeReason.Location = new System.Drawing.Point(522, 86);
            this.lblCrimeReason.Name = "lblCrimeReason";
            this.lblCrimeReason.Size = new System.Drawing.Size(81, 22);
            this.lblCrimeReason.TabIndex = 6;
            this.lblCrimeReason.Text = "سبب الحبس";
            this.lblCrimeReason.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCrimeReason.Click += new System.EventHandler(this.lblCrimeReason_Click);
            // 
            // lblEntryDate
            // 
            this.lblEntryDate.AutoSize = true;
            this.lblEntryDate.ForeColor = System.Drawing.Color.Black;
            this.lblEntryDate.Location = new System.Drawing.Point(258, 56);
            this.lblEntryDate.Name = "lblEntryDate";
            this.lblEntryDate.Size = new System.Drawing.Size(74, 20);
            this.lblEntryDate.TabIndex = 5;
            this.lblEntryDate.Text = "تاريخ الدخول\n";
            this.lblEntryDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.BackColor = System.Drawing.Color.White;
            this.lblBirthDate.ForeColor = System.Drawing.Color.Black;
            this.lblBirthDate.Location = new System.Drawing.Point(522, 56);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.Size = new System.Drawing.Size(81, 20);
            this.lblBirthDate.TabIndex = 4;
            this.lblBirthDate.Text = "تاريخ الميلاد\n";
            this.lblBirthDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtNationalID
            // 
            this.txtNationalID.Font = new System.Drawing.Font("Segoe UI Variable Display", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNationalID.Location = new System.Drawing.Point(88, 15);
            this.txtNationalID.Name = "txtNationalID";
            this.txtNationalID.Size = new System.Drawing.Size(160, 30);
            this.txtNationalID.TabIndex = 3;
            this.txtNationalID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblNationalID
            // 
            this.lblNationalID.ForeColor = System.Drawing.Color.Black;
            this.lblNationalID.Location = new System.Drawing.Point(245, 15);
            this.lblNationalID.Name = "lblNationalID";
            this.lblNationalID.Size = new System.Drawing.Size(110, 32);
            this.lblNationalID.TabIndex = 2;
            this.lblNationalID.Text = "الرقم القومي\n";
            this.lblNationalID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI Variable Display", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(361, 12);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(160, 30);
            this.txtName.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.ForeColor = System.Drawing.Color.Black;
            this.lblName.Location = new System.Drawing.Point(548, 12);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(55, 32);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "الاسم";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(95)))), ((int)(((byte)(164)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Variable Display", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(21, 299);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 31);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "إضافة";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(139)))), ((int)(((byte)(210)))));
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI Variable Display", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.Location = new System.Drawing.Point(102, 299);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 31);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "تعديل";
            this.btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(186)))), ((int)(((byte)(228)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Variable Display", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(69)))), ((int)(((byte)(110)))));
            this.btnSearch.Location = new System.Drawing.Point(554, 299);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 31);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "بحث";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(95)))), ((int)(((byte)(164)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Variable Display", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(183, 299);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 31);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "حذف";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(382, 303);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(158, 27);
            this.txtSearch.TabIndex = 8;
            // 
            // dgvPrisoners
            // 
            this.dgvPrisoners.AllowUserToAddRows = false;
            this.dgvPrisoners.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(251)))));
            this.dgvPrisoners.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPrisoners.BackgroundColor = System.Drawing.Color.LightSteelBlue;
            this.dgvPrisoners.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(95)))), ((int)(((byte)(164)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPrisoners.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPrisoners.ColumnHeadersHeight = 34;
            this.dgvPrisoners.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colName,
            this.colNationalID,
            this.colCrimeReason,
            this.colEntryDate,
            this.colDuration});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(139)))), ((int)(((byte)(210)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPrisoners.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPrisoners.EnableHeadersVisualStyles = false;
            this.dgvPrisoners.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(210)))), ((int)(((byte)(230)))));
            this.dgvPrisoners.Location = new System.Drawing.Point(21, 344);
            this.dgvPrisoners.MultiSelect = false;
            this.dgvPrisoners.Name = "dgvPrisoners";
            this.dgvPrisoners.ReadOnly = true;
            this.dgvPrisoners.RowHeadersVisible = false;
            this.dgvPrisoners.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            this.dgvPrisoners.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvPrisoners.RowTemplate.Height = 33;
            this.dgvPrisoners.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrisoners.Size = new System.Drawing.Size(608, 202);
            this.dgvPrisoners.TabIndex = 9;
            this.dgvPrisoners.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrisoners_CellContentClick);
            // 
            // colName
            // 
            this.colName.HeaderText = "الاسم";
            this.colName.MinimumWidth = 6;
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colName.Width = 115;
            // 
            // colNationalID
            // 
            this.colNationalID.HeaderText = "الرقم القومي";
            this.colNationalID.MinimumWidth = 6;
            this.colNationalID.Name = "colNationalID";
            this.colNationalID.ReadOnly = true;
            this.colNationalID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colNationalID.Width = 125;
            // 
            // colCrimeReason
            // 
            this.colCrimeReason.HeaderText = "سبب الحبس";
            this.colCrimeReason.MinimumWidth = 6;
            this.colCrimeReason.Name = "colCrimeReason";
            this.colCrimeReason.ReadOnly = true;
            this.colCrimeReason.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCrimeReason.Width = 125;
            // 
            // colEntryDate
            // 
            this.colEntryDate.HeaderText = "تاريخ الدخول";
            this.colEntryDate.MinimumWidth = 6;
            this.colEntryDate.Name = "colEntryDate";
            this.colEntryDate.ReadOnly = true;
            this.colEntryDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colEntryDate.Width = 125;
            // 
            // colDuration
            // 
            this.colDuration.HeaderText = "المدة";
            this.colDuration.MinimumWidth = 6;
            this.colDuration.Name = "colDuration";
            this.colDuration.ReadOnly = true;
            this.colDuration.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDuration.Width = 125;
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.SteelBlue;
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblPrisonerCount,
            this.lblAverageDuration});
            this.statusStrip1.Location = new System.Drawing.Point(0, 595);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(655, 26);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 10;
            this.statusStrip1.Text = "statusStrip1";
            this.statusStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.statusStrip1_ItemClicked);
            // 
            // lblPrisonerCount
            // 
            this.lblPrisonerCount.Name = "lblPrisonerCount";
            this.lblPrisonerCount.Size = new System.Drawing.Size(75, 20);
            this.lblPrisonerCount.Text = "عدد النزلاء:";
            // 
            // lblAverageDuration
            // 
            this.lblAverageDuration.Name = "lblAverageDuration";
            this.lblAverageDuration.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblAverageDuration.Size = new System.Drawing.Size(565, 20);
            this.lblAverageDuration.Spring = true;
            this.lblAverageDuration.Text = "متوسط مدة الحكم:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(655, 621);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.dgvPrisoners);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.pnlPrisonerData);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام تسجيل بيانات النزلاء";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlPrisonerData.ResumeLayout(false);
            this.pnlPrisonerData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrisoners)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuReports;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblMinistry;
        private System.Windows.Forms.Label lblSystem;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.Panel pnlPrisonerData;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblNationalID;
        private System.Windows.Forms.TextBox txtNationalID;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label lblCrimeReason;
        private System.Windows.Forms.Label lblEntryDate;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.DateTimePicker dtpEntryDate;
        private System.Windows.Forms.ComboBox cmbCrimeReason;
        private System.Windows.Forms.NumericUpDown numDuration;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvPrisoners;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNationalID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCrimeReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEntryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblPrisonerCount;
        private System.Windows.Forms.ToolStripStatusLabel lblAverageDuration;
    }
}


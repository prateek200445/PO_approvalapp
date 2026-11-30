namespace ERP
{
    partial class FrmFIBCDespatchEntry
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFIBCDespatchEntry));
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.BtnUpdate = new System.Windows.Forms.Button();
            this.BtnDelete = new System.Windows.Forms.Button();
            this.BtnSave = new System.Windows.Forms.Button();
            this.BtnInit = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.comboCompanyName = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.comboPartyName = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.SysDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPartyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MarketingOrdNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BuyerOrdNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BailNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BailPcs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BailWt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PalatWt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTransId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCoverWt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrintLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.selectCheckBailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label3 = new System.Windows.Forms.Label();
            this.txtInvNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtVehicleNumber = new System.Windows.Forms.TextBox();
            this.txtExciseNo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.comboInternalCompny = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.button2 = new System.Windows.Forms.Button();
            this.TxtColor = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.TxtPrintLale = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.TxtContainer = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.comboWareHouseTo = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.comboPartyName1 = new ERP.CheckedComboBox();
            this.TxtBailCover = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.TxtPackingList = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.btnload = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.TxtTotalPcs = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.TxtTotalNetwt = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.dtlbailtransfer = new System.Windows.Forms.GroupBox();
            this.btnbailtransfer = new System.Windows.Forms.Button();
            this.label18 = new System.Windows.Forms.Label();
            this.comboMktInvNo = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.combobuyerordno = new System.Windows.Forms.ComboBox();
            this.combotrfpartyname = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.chkbailtransfer = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.dtlbailtransfer.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView2
            // 
            this.dataGridView2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView2.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(30, 571);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.Size = new System.Drawing.Size(1871, 168);
            this.dataGridView2.TabIndex = 18;
            this.dataGridView2.DoubleClick += new System.EventHandler(this.dataGridView2_DoubleClick);
            // 
            // BtnUpdate
            // 
            this.BtnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnUpdate.Enabled = false;
            this.BtnUpdate.Image = ((System.Drawing.Image)(resources.GetObject("BtnUpdate.Image")));
            this.BtnUpdate.Location = new System.Drawing.Point(290, 514);
            this.BtnUpdate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnUpdate.Name = "BtnUpdate";
            this.BtnUpdate.Size = new System.Drawing.Size(128, 46);
            this.BtnUpdate.TabIndex = 14;
            this.BtnUpdate.UseVisualStyleBackColor = true;
            this.BtnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);
            // 
            // BtnDelete
            // 
            this.BtnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnDelete.Enabled = false;
            this.BtnDelete.Image = ((System.Drawing.Image)(resources.GetObject("BtnDelete.Image")));
            this.BtnDelete.Location = new System.Drawing.Point(434, 514);
            this.BtnDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnDelete.Name = "BtnDelete";
            this.BtnDelete.Size = new System.Drawing.Size(112, 46);
            this.BtnDelete.TabIndex = 15;
            this.BtnDelete.UseVisualStyleBackColor = true;
            this.BtnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // BtnSave
            // 
            this.BtnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnSave.Image = ((System.Drawing.Image)(resources.GetObject("BtnSave.Image")));
            this.BtnSave.Location = new System.Drawing.Point(166, 514);
            this.BtnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(112, 46);
            this.BtnSave.TabIndex = 13;
            this.BtnSave.UseVisualStyleBackColor = true;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // BtnInit
            // 
            this.BtnInit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnInit.Image = ((System.Drawing.Image)(resources.GetObject("BtnInit.Image")));
            this.BtnInit.Location = new System.Drawing.Point(30, 514);
            this.BtnInit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnInit.Name = "BtnInit";
            this.BtnInit.Size = new System.Drawing.Size(128, 46);
            this.BtnInit.TabIndex = 0;
            this.BtnInit.UseVisualStyleBackColor = true;
            this.BtnInit.Click += new System.EventHandler(this.BtnInit_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label12.Location = new System.Drawing.Point(1174, 68);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(52, 20);
            this.label12.TabIndex = 55;
            this.label12.Text = "Date :";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(1240, 63);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(178, 26);
            this.dateTimePicker1.TabIndex = 3;
            // 
            // comboCompanyName
            // 
            this.comboCompanyName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCompanyName.Enabled = false;
            this.comboCompanyName.FormattingEnabled = true;
            this.comboCompanyName.Location = new System.Drawing.Point(160, 62);
            this.comboCompanyName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboCompanyName.Name = "comboCompanyName";
            this.comboCompanyName.Size = new System.Drawing.Size(384, 28);
            this.comboCompanyName.TabIndex = 1;
            this.comboCompanyName.SelectedIndexChanged += new System.EventHandler(this.comboCompanyName_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label2.Location = new System.Drawing.Point(24, 68);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 20);
            this.label2.TabIndex = 54;
            this.label2.Text = "Company Name :";
            // 
            // textBox2
            // 
            this.textBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Enabled = false;
            this.textBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.ForeColor = System.Drawing.Color.Black;
            this.textBox2.Location = new System.Drawing.Point(18, 15);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(1887, 33);
            this.textBox2.TabIndex = 417;
            this.textBox2.TabStop = false;
            this.textBox2.Text = "FIBC DESPATCH ENTRY";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // comboPartyName
            // 
            this.comboPartyName.FormattingEnabled = true;
            this.comboPartyName.Location = new System.Drawing.Point(693, 62);
            this.comboPartyName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboPartyName.Name = "comboPartyName";
            this.comboPartyName.Size = new System.Drawing.Size(470, 28);
            this.comboPartyName.TabIndex = 2;
            this.comboPartyName.SelectedIndexChanged += new System.EventHandler(this.comboPartyName_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label1.Location = new System.Drawing.Point(584, 68);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 20);
            this.label1.TabIndex = 419;
            this.label1.Text = "Party Name :";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.SysDate,
            this.colPartyName,
            this.MarketingOrdNo,
            this.BuyerOrdNo,
            this.BailNo,
            this.BailPcs,
            this.BailWt,
            this.PalatWt,
            this.ColTransId,
            this.ColCoverWt,
            this.colPrintLabel,
            this.colColor});
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView1.Location = new System.Drawing.Point(33, 260);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1877, 245);
            this.dataGridView1.TabIndex = 12;
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "#";
            this.Column1.Name = "Column1";
            this.Column1.Width = 30;
            // 
            // SysDate
            // 
            this.SysDate.HeaderText = "SysDate";
            this.SysDate.Name = "SysDate";
            // 
            // colPartyName
            // 
            this.colPartyName.HeaderText = "PartyName";
            this.colPartyName.Name = "colPartyName";
            // 
            // MarketingOrdNo
            // 
            this.MarketingOrdNo.HeaderText = "MarketingOrdNo";
            this.MarketingOrdNo.Name = "MarketingOrdNo";
            // 
            // BuyerOrdNo
            // 
            this.BuyerOrdNo.HeaderText = "BuyerOrdNo";
            this.BuyerOrdNo.Name = "BuyerOrdNo";
            // 
            // BailNo
            // 
            this.BailNo.HeaderText = "BailNo";
            this.BailNo.Name = "BailNo";
            // 
            // BailPcs
            // 
            this.BailPcs.HeaderText = "BailPcs";
            this.BailPcs.Name = "BailPcs";
            // 
            // BailWt
            // 
            this.BailWt.HeaderText = "BailWt";
            this.BailWt.Name = "BailWt";
            // 
            // PalatWt
            // 
            this.PalatWt.HeaderText = "PalatWt";
            this.PalatWt.Name = "PalatWt";
            // 
            // ColTransId
            // 
            this.ColTransId.HeaderText = "TransId";
            this.ColTransId.Name = "ColTransId";
            // 
            // ColCoverWt
            // 
            this.ColCoverWt.HeaderText = "Cover Wt";
            this.ColCoverWt.Name = "ColCoverWt";
            // 
            // colPrintLabel
            // 
            this.colPrintLabel.HeaderText = "Print Label";
            this.colPrintLabel.Name = "colPrintLabel";
            // 
            // colColor
            // 
            this.colColor.HeaderText = "Colour";
            this.colColor.Name = "colColor";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.selectCheckBailToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(217, 34);
            // 
            // selectCheckBailToolStripMenuItem
            // 
            this.selectCheckBailToolStripMenuItem.Name = "selectCheckBailToolStripMenuItem";
            this.selectCheckBailToolStripMenuItem.Size = new System.Drawing.Size(216, 30);
            this.selectCheckBailToolStripMenuItem.Text = "Select/Check Bail";
            this.selectCheckBailToolStripMenuItem.Click += new System.EventHandler(this.selectCheckBailToolStripMenuItem_Click_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label3.Location = new System.Drawing.Point(58, 111);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 20);
            this.label3.TabIndex = 54;
            this.label3.Text = "Invoice No :";
            // 
            // txtInvNo
            // 
            this.txtInvNo.Location = new System.Drawing.Point(160, 105);
            this.txtInvNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtInvNo.Name = "txtInvNo";
            this.txtInvNo.Size = new System.Drawing.Size(176, 26);
            this.txtInvNo.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label4.Location = new System.Drawing.Point(1070, 108);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 20);
            this.label4.TabIndex = 54;
            this.label4.Text = "Remarks :";
            // 
            // txtRemarks
            // 
            this.txtRemarks.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRemarks.Location = new System.Drawing.Point(1161, 103);
            this.txtRemarks.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(258, 66);
            this.txtRemarks.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label5.Location = new System.Drawing.Point(554, 111);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 20);
            this.label5.TabIndex = 54;
            this.label5.Text = "Vehicle Number :";
            // 
            // txtVehicleNumber
            // 
            this.txtVehicleNumber.Location = new System.Drawing.Point(693, 105);
            this.txtVehicleNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtVehicleNumber.Name = "txtVehicleNumber";
            this.txtVehicleNumber.Size = new System.Drawing.Size(242, 26);
            this.txtVehicleNumber.TabIndex = 6;
            // 
            // txtExciseNo
            // 
            this.txtExciseNo.Location = new System.Drawing.Point(446, 105);
            this.txtExciseNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtExciseNo.Name = "txtExciseNo";
            this.txtExciseNo.Size = new System.Drawing.Size(97, 26);
            this.txtExciseNo.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label6.Location = new System.Drawing.Point(351, 111);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 20);
            this.label6.TabIndex = 422;
            this.label6.Text = "Excise No :";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(33, 186);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(179, 24);
            this.checkBox1.TabIndex = 9;
            this.checkBox1.Text = "Is Internal Despatch";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // comboInternalCompny
            // 
            this.comboInternalCompny.FormattingEnabled = true;
            this.comboInternalCompny.Location = new System.Drawing.Point(213, 183);
            this.comboInternalCompny.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboInternalCompny.Name = "comboInternalCompny";
            this.comboInternalCompny.Size = new System.Drawing.Size(722, 28);
            this.comboInternalCompny.TabIndex = 10;
            this.comboInternalCompny.Visible = false;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label7.Location = new System.Drawing.Point(1086, 528);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 20);
            this.label7.TabIndex = 427;
            this.label7.Text = "Data from :";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker2.Location = new System.Drawing.Point(1184, 522);
            this.dateTimePicker2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(124, 26);
            this.dateTimePicker2.TabIndex = 16;
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.Location = new System.Drawing.Point(1326, 514);
            this.button2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(90, 46);
            this.button2.TabIndex = 17;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // TxtColor
            // 
            this.TxtColor.Location = new System.Drawing.Point(160, 145);
            this.TxtColor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TxtColor.Name = "TxtColor";
            this.TxtColor.Size = new System.Drawing.Size(176, 26);
            this.TxtColor.TabIndex = 7;
            this.TxtColor.Leave += new System.EventHandler(this.TxtColor_Leave);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label8.Location = new System.Drawing.Point(100, 151);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 20);
            this.label8.TabIndex = 429;
            this.label8.Text = "Color :";
            // 
            // TxtPrintLale
            // 
            this.TxtPrintLale.Location = new System.Drawing.Point(693, 145);
            this.TxtPrintLale.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TxtPrintLale.Name = "TxtPrintLale";
            this.TxtPrintLale.Size = new System.Drawing.Size(242, 26);
            this.TxtPrintLale.TabIndex = 8;
            this.TxtPrintLale.Visible = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label9.Location = new System.Drawing.Point(591, 151);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(92, 20);
            this.label9.TabIndex = 431;
            this.label9.Text = "Print Lable :";
            this.label9.Visible = false;
            // 
            // TxtContainer
            // 
            this.TxtContainer.Location = new System.Drawing.Point(1161, 182);
            this.TxtContainer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TxtContainer.Name = "TxtContainer";
            this.TxtContainer.Size = new System.Drawing.Size(258, 26);
            this.TxtContainer.TabIndex = 11;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label10.Location = new System.Drawing.Point(1040, 186);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(110, 20);
            this.label10.TabIndex = 433;
            this.label10.Text = "Container No :";
            // 
            // comboWareHouseTo
            // 
            this.comboWareHouseTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboWareHouseTo.FormattingEnabled = true;
            this.comboWareHouseTo.Items.AddRange(new object[] {
            "FROM ITEM MASTER"});
            this.comboWareHouseTo.Location = new System.Drawing.Point(693, 146);
            this.comboWareHouseTo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboWareHouseTo.Name = "comboWareHouseTo";
            this.comboWareHouseTo.Size = new System.Drawing.Size(242, 28);
            this.comboWareHouseTo.TabIndex = 434;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(582, 151);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(99, 20);
            this.label11.TabIndex = 435;
            this.label11.Text = "Warehouse :";
            // 
            // comboPartyName1
            // 
            this.comboPartyName1.CheckOnClick = true;
            this.comboPartyName1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboPartyName1.DropDownHeight = 1;
            this.comboPartyName1.IntegralHeight = false;
            this.comboPartyName1.Location = new System.Drawing.Point(694, 62);
            this.comboPartyName1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboPartyName1.MaxDropDownItems = 10;
            this.comboPartyName1.Name = "comboPartyName1";
            this.comboPartyName1.Size = new System.Drawing.Size(470, 27);
            this.comboPartyName1.TabIndex = 436;
            this.comboPartyName1.ValueSeparator = ",";
            this.comboPartyName1.Leave += new System.EventHandler(this.comboPartyName1_Leave);
            // 
            // TxtBailCover
            // 
            this.TxtBailCover.Location = new System.Drawing.Point(446, 145);
            this.TxtBailCover.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TxtBailCover.Name = "TxtBailCover";
            this.TxtBailCover.Size = new System.Drawing.Size(97, 26);
            this.TxtBailCover.TabIndex = 439;
            this.TxtBailCover.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label13.Location = new System.Drawing.Point(356, 151);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(82, 20);
            this.label13.TabIndex = 440;
            this.label13.Text = "Cover Wt :";
            this.label13.Visible = false;
            // 
            // TxtPackingList
            // 
            this.TxtPackingList.Enabled = false;
            this.TxtPackingList.Location = new System.Drawing.Point(213, 222);
            this.TxtPackingList.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TxtPackingList.Name = "TxtPackingList";
            this.TxtPackingList.Size = new System.Drawing.Size(253, 26);
            this.TxtPackingList.TabIndex = 441;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label14.Location = new System.Drawing.Point(82, 226);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(126, 20);
            this.label14.TabIndex = 442;
            this.label14.Text = "Packing List No :";
            // 
            // btnload
            // 
            this.btnload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnload.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnload.Location = new System.Drawing.Point(945, 97);
            this.btnload.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnload.Name = "btnload";
            this.btnload.Size = new System.Drawing.Size(116, 46);
            this.btnload.TabIndex = 443;
            this.btnload.Text = "Load Bails";
            this.btnload.UseVisualStyleBackColor = false;
            this.btnload.Visible = false;
            this.btnload.Click += new System.EventHandler(this.btnload_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnRefresh.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(555, 514);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(124, 46);
            this.btnRefresh.TabIndex = 444;
            this.btnRefresh.Text = "Re-Number";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Visible = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // TxtTotalPcs
            // 
            this.TxtTotalPcs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.TxtTotalPcs.Location = new System.Drawing.Point(796, 522);
            this.TxtTotalPcs.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TxtTotalPcs.Name = "TxtTotalPcs";
            this.TxtTotalPcs.ReadOnly = true;
            this.TxtTotalPcs.Size = new System.Drawing.Size(126, 26);
            this.TxtTotalPcs.TabIndex = 445;
            this.TxtTotalPcs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label15
            // 
            this.label15.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label15.Location = new System.Drawing.Point(732, 526);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(52, 20);
            this.label15.TabIndex = 446;
            this.label15.Text = "Total :";
            // 
            // TxtTotalNetwt
            // 
            this.TxtTotalNetwt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.TxtTotalNetwt.Location = new System.Drawing.Point(933, 522);
            this.TxtTotalNetwt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TxtTotalNetwt.Name = "TxtTotalNetwt";
            this.TxtTotalNetwt.ReadOnly = true;
            this.TxtTotalNetwt.Size = new System.Drawing.Size(126, 26);
            this.TxtTotalNetwt.TabIndex = 447;
            this.TxtTotalNetwt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(478, 222);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(154, 35);
            this.button1.TabIndex = 448;
            this.button1.Text = "Update Inv No";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(658, 222);
            this.button3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(154, 35);
            this.button3.TabIndex = 449;
            this.button3.Text = "Update Internal ";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // dtlbailtransfer
            // 
            this.dtlbailtransfer.Controls.Add(this.btnbailtransfer);
            this.dtlbailtransfer.Controls.Add(this.label18);
            this.dtlbailtransfer.Controls.Add(this.comboMktInvNo);
            this.dtlbailtransfer.Controls.Add(this.label17);
            this.dtlbailtransfer.Controls.Add(this.combobuyerordno);
            this.dtlbailtransfer.Controls.Add(this.combotrfpartyname);
            this.dtlbailtransfer.Controls.Add(this.label16);
            this.dtlbailtransfer.Location = new System.Drawing.Point(1435, 79);
            this.dtlbailtransfer.Name = "dtlbailtransfer";
            this.dtlbailtransfer.Size = new System.Drawing.Size(475, 178);
            this.dtlbailtransfer.TabIndex = 450;
            this.dtlbailtransfer.TabStop = false;
            this.dtlbailtransfer.Text = "Details";
            this.dtlbailtransfer.Visible = false;
            // 
            // btnbailtransfer
            // 
            this.btnbailtransfer.Location = new System.Drawing.Point(316, 143);
            this.btnbailtransfer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnbailtransfer.Name = "btnbailtransfer";
            this.btnbailtransfer.Size = new System.Drawing.Size(154, 29);
            this.btnbailtransfer.TabIndex = 450;
            this.btnbailtransfer.Text = "Transfer Bail";
            this.btnbailtransfer.UseVisualStyleBackColor = true;
            this.btnbailtransfer.Click += new System.EventHandler(this.btnbailtransfer_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(11, 103);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(79, 40);
            this.label18.TabIndex = 5;
            this.label18.Text = "Marketing\r\nOrd No";
            // 
            // comboMktInvNo
            // 
            this.comboMktInvNo.FormattingEnabled = true;
            this.comboMktInvNo.Location = new System.Drawing.Point(117, 112);
            this.comboMktInvNo.Name = "comboMktInvNo";
            this.comboMktInvNo.Size = new System.Drawing.Size(353, 28);
            this.comboMktInvNo.TabIndex = 4;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(7, 70);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(104, 20);
            this.label17.TabIndex = 3;
            this.label17.Text = "Buyer Ord No";
            // 
            // combobuyerordno
            // 
            this.combobuyerordno.FormattingEnabled = true;
            this.combobuyerordno.Location = new System.Drawing.Point(117, 67);
            this.combobuyerordno.Name = "combobuyerordno";
            this.combobuyerordno.Size = new System.Drawing.Size(353, 28);
            this.combobuyerordno.TabIndex = 2;
            this.combobuyerordno.SelectedIndexChanged += new System.EventHandler(this.combobuyerordno_SelectedIndexChanged);
            // 
            // combotrfpartyname
            // 
            this.combotrfpartyname.FormattingEnabled = true;
            this.combotrfpartyname.Location = new System.Drawing.Point(104, 23);
            this.combotrfpartyname.Name = "combotrfpartyname";
            this.combotrfpartyname.Size = new System.Drawing.Size(366, 28);
            this.combotrfpartyname.TabIndex = 1;
            this.combotrfpartyname.SelectedIndexChanged += new System.EventHandler(this.combotrfpartyname_SelectedIndexChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(7, 26);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(91, 20);
            this.label16.TabIndex = 0;
            this.label16.Text = "Party Name";
            // 
            // chkbailtransfer
            // 
            this.chkbailtransfer.AutoSize = true;
            this.chkbailtransfer.Location = new System.Drawing.Point(1435, 56);
            this.chkbailtransfer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkbailtransfer.Name = "chkbailtransfer";
            this.chkbailtransfer.Size = new System.Drawing.Size(141, 24);
            this.chkbailtransfer.TabIndex = 451;
            this.chkbailtransfer.Text = "Is Bail Transfer";
            this.chkbailtransfer.UseVisualStyleBackColor = true;
            this.chkbailtransfer.CheckedChanged += new System.EventHandler(this.chkbailtransfer_CheckedChanged);
            // 
            // FrmFIBCDespatchEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1924, 745);
            this.Controls.Add(this.chkbailtransfer);
            this.Controls.Add(this.dtlbailtransfer);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.TxtTotalNetwt);
            this.Controls.Add(this.TxtTotalPcs);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnload);
            this.Controls.Add(this.TxtPackingList);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.TxtBailCover);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.comboPartyName1);
            this.Controls.Add(this.comboWareHouseTo);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.TxtContainer);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.TxtPrintLale);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.TxtColor);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.comboInternalCompny);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.txtExciseNo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.txtVehicleNumber);
            this.Controls.Add(this.txtInvNo);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.comboPartyName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.BtnUpdate);
            this.Controls.Add(this.BtnDelete);
            this.Controls.Add(this.BtnSave);
            this.Controls.Add(this.BtnInit);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.comboCompanyName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmFIBCDespatchEntry";
            this.Text = "FIBC DESPATCH";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmFIBCDespatchEntry_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.dtlbailtransfer.ResumeLayout(false);
            this.dtlbailtransfer.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button BtnUpdate;
        private System.Windows.Forms.Button BtnDelete;
        private System.Windows.Forms.Button BtnSave;
        private System.Windows.Forms.Button BtnInit;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.ComboBox comboCompanyName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.ComboBox comboPartyName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtInvNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtVehicleNumber;
        private System.Windows.Forms.TextBox txtExciseNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.ComboBox comboInternalCompny;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem selectCheckBailToolStripMenuItem;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox TxtColor;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox TxtPrintLale;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox TxtContainer;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboWareHouseTo;
        private System.Windows.Forms.Label label11;
        private CheckedComboBox comboPartyName1;
        private System.Windows.Forms.TextBox TxtBailCover;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox TxtPackingList;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnload;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn SysDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn MarketingOrdNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn BuyerOrdNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn BailNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn BailPcs;
        private System.Windows.Forms.DataGridViewTextBoxColumn BailWt;
        private System.Windows.Forms.DataGridViewTextBoxColumn PalatWt;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTransId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCoverWt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrintLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colColor;
        private System.Windows.Forms.TextBox TxtTotalPcs;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox TxtTotalNetwt;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.GroupBox dtlbailtransfer;
        private System.Windows.Forms.CheckBox chkbailtransfer;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox combotrfpartyname;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox combobuyerordno;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.ComboBox comboMktInvNo;
        private System.Windows.Forms.Button btnbailtransfer;
    }
}


namespace ERP
{
    partial class FrmMRNCancellationReuest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMRNCancellationReuest));
            this.comboCompanyName = new System.Windows.Forms.ComboBox();
            this.label30 = new System.Windows.Forms.Label();
            this.dateModificationDate = new System.Windows.Forms.DateTimePicker();
            this.label29 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textReasonforModification = new System.Windows.Forms.TextBox();
            this.buttonInitialize = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.comboMRNNo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboReportType = new System.Windows.Forms.ComboBox();
            this.buttonViewMRN = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.comboInwrads = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.comboyr = new System.Windows.Forms.ComboBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboCompanyName
            // 
            this.comboCompanyName.Enabled = false;
            this.comboCompanyName.FormattingEnabled = true;
            this.comboCompanyName.Location = new System.Drawing.Point(188, 53);
            this.comboCompanyName.Name = "comboCompanyName";
            this.comboCompanyName.Size = new System.Drawing.Size(197, 21);
            this.comboCompanyName.TabIndex = 0;
            this.comboCompanyName.SelectedIndexChanged += new System.EventHandler(this.comboCompanyName_SelectedIndexChanged);
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(83, 56);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(102, 15);
            this.label30.TabIndex = 206;
            this.label30.Text = "Company Name :";
            // 
            // dateModificationDate
            // 
            this.dateModificationDate.Enabled = false;
            this.dateModificationDate.Location = new System.Drawing.Point(708, 53);
            this.dateModificationDate.Name = "dateModificationDate";
            this.dateModificationDate.Size = new System.Drawing.Size(156, 20);
            this.dateModificationDate.TabIndex = 2;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(667, 55);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(39, 15);
            this.label29.TabIndex = 205;
            this.label29.Text = "Date :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(429, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(190, 18);
            this.label2.TabIndex = 207;
            this.label2.Text = "Reason for Cancellation";
            // 
            // textReasonforModification
            // 
            this.textReasonforModification.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textReasonforModification.Location = new System.Drawing.Point(56, 152);
            this.textReasonforModification.Multiline = true;
            this.textReasonforModification.Name = "textReasonforModification";
            this.textReasonforModification.Size = new System.Drawing.Size(932, 73);
            this.textReasonforModification.TabIndex = 7;
            // 
            // buttonInitialize
            // 
            this.buttonInitialize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonInitialize.Image = ((System.Drawing.Image)(resources.GetObject("buttonInitialize.Image")));
            this.buttonInitialize.Location = new System.Drawing.Point(358, 240);
            this.buttonInitialize.Name = "buttonInitialize";
            this.buttonInitialize.Size = new System.Drawing.Size(85, 30);
            this.buttonInitialize.TabIndex = 8;
            this.buttonInitialize.UseVisualStyleBackColor = true;
            this.buttonInitialize.Click += new System.EventHandler(this.buttonInitialize_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDelete.Image = ((System.Drawing.Image)(resources.GetObject("buttonDelete.Image")));
            this.buttonDelete.Location = new System.Drawing.Point(619, 240);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(85, 30);
            this.buttonDelete.TabIndex = 11;
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonUpdate
            // 
            this.buttonUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonUpdate.Image = ((System.Drawing.Image)(resources.GetObject("buttonUpdate.Image")));
            this.buttonUpdate.Location = new System.Drawing.Point(530, 240);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new System.Drawing.Size(85, 30);
            this.buttonUpdate.TabIndex = 10;
            this.buttonUpdate.UseVisualStyleBackColor = true;
            this.buttonUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSave.Image = ((System.Drawing.Image)(resources.GetObject("buttonSave.Image")));
            this.buttonSave.Location = new System.Drawing.Point(449, 240);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 30);
            this.buttonSave.TabIndex = 9;
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(398, 87);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 15);
            this.label4.TabIndex = 215;
            this.label4.Text = "Select MRN No :";
            // 
            // comboMRNNo
            // 
            this.comboMRNNo.FormattingEnabled = true;
            this.comboMRNNo.Location = new System.Drawing.Point(498, 84);
            this.comboMRNNo.Name = "comboMRNNo";
            this.comboMRNNo.Size = new System.Drawing.Size(153, 21);
            this.comboMRNNo.TabIndex = 4;
            this.comboMRNNo.SelectedIndexChanged += new System.EventHandler(this.comboMRNNo_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(69, 86);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 15);
            this.label5.TabIndex = 217;
            this.label5.Text = "Select Report Type :";
            // 
            // comboReportType
            // 
            this.comboReportType.FormattingEnabled = true;
            this.comboReportType.Items.AddRange(new object[] {
            "GENERAL",
            "RAW MATERIAL",
            "JOB IN",
            "JOB OUT",
            "OTHER"});
            this.comboReportType.Location = new System.Drawing.Point(188, 84);
            this.comboReportType.Name = "comboReportType";
            this.comboReportType.Size = new System.Drawing.Size(197, 21);
            this.comboReportType.TabIndex = 3;
            this.comboReportType.SelectedIndexChanged += new System.EventHandler(this.comboReportType_SelectedIndexChanged);
            // 
            // buttonViewMRN
            // 
            this.buttonViewMRN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonViewMRN.Image = ((System.Drawing.Image)(resources.GetObject("buttonViewMRN.Image")));
            this.buttonViewMRN.Location = new System.Drawing.Point(903, 77);
            this.buttonViewMRN.Name = "buttonViewMRN";
            this.buttonViewMRN.Size = new System.Drawing.Size(85, 30);
            this.buttonViewMRN.TabIndex = 6;
            this.buttonViewMRN.UseVisualStyleBackColor = true;
            this.buttonViewMRN.Click += new System.EventHandler(this.buttonViewMRN_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(416, 56);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 15);
            this.label6.TabIndex = 220;
            this.label6.Text = "Select SI No :";
            // 
            // comboInwrads
            // 
            this.comboInwrads.FormattingEnabled = true;
            this.comboInwrads.Location = new System.Drawing.Point(498, 53);
            this.comboInwrads.Name = "comboInwrads";
            this.comboInwrads.Size = new System.Drawing.Size(153, 21);
            this.comboInwrads.TabIndex = 1;
            this.comboInwrads.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(25, 286);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(972, 186);
            this.dataGridView1.TabIndex = 12;
            this.dataGridView1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseDoubleClick);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(668, 86);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(38, 15);
            this.label7.TabIndex = 265;
            this.label7.Text = "Year :";
            // 
            // comboyr
            // 
            this.comboyr.FormattingEnabled = true;
            this.comboyr.Location = new System.Drawing.Point(708, 84);
            this.comboyr.Name = "comboyr";
            this.comboyr.Size = new System.Drawing.Size(156, 21);
            this.comboyr.TabIndex = 5;
            this.comboyr.SelectedIndexChanged += new System.EventHandler(this.comboyr_SelectedIndexChanged);
            // 
            // textBox2
            // 
            this.textBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Enabled = false;
            this.textBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(25, 12);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(972, 25);
            this.textBox2.TabIndex = 429;
            this.textBox2.TabStop = false;
            this.textBox2.Text = "MRN CANCELLATION REQUEST";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // FrmMRNCancellationReuest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1032, 482);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.comboyr);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.comboInwrads);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.buttonViewMRN);
            this.Controls.Add(this.comboReportType);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboMRNNo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.buttonInitialize);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonUpdate);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.textReasonforModification);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboCompanyName);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.dateModificationDate);
            this.Controls.Add(this.label29);
            this.Name = "FrmMRNCancellationReuest";
            this.Text = "MRN Cancellation";
            this.TopMost = true;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMRNModificationReuest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboCompanyName;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.DateTimePicker dateModificationDate;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textReasonforModification;
        private System.Windows.Forms.Button buttonInitialize;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonUpdate;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboMRNNo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboReportType;
        private System.Windows.Forms.Button buttonViewMRN;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboInwrads;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboyr;
        private System.Windows.Forms.TextBox textBox2;
    }
}
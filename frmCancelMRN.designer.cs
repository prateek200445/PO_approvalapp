namespace ERP
{
    partial class frmCancelMRN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCancelMRN));
            this.comboCompanyName = new System.Windows.Forms.ComboBox();
            this.label66 = new System.Windows.Forms.Label();
            this.comboReportType = new System.Windows.Forms.ComboBox();
            this.label40 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.comboMRNo = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboPONo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.comboSubCategory = new System.Windows.Forms.ComboBox();
            this.label57 = new System.Windows.Forms.Label();
            this.comboCategory = new System.Windows.Forms.ComboBox();
            this.label58 = new System.Windows.Forms.Label();
            this.comboInwards = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnUnCancel = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.comboBoxYear = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboCompanyName
            // 
            this.comboCompanyName.FormattingEnabled = true;
            this.comboCompanyName.Location = new System.Drawing.Point(149, 66);
            this.comboCompanyName.Name = "comboCompanyName";
            this.comboCompanyName.Size = new System.Drawing.Size(191, 21);
            this.comboCompanyName.TabIndex = 0;
            this.comboCompanyName.SelectedIndexChanged += new System.EventHandler(this.comboCompanyName_SelectedIndexChanged);
            // 
            // label66
            // 
            this.label66.AutoSize = true;
            this.label66.Location = new System.Drawing.Point(61, 70);
            this.label66.Name = "label66";
            this.label66.Size = new System.Drawing.Size(88, 13);
            this.label66.TabIndex = 270;
            this.label66.Text = "Company Name :";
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
            this.comboReportType.Location = new System.Drawing.Point(460, 66);
            this.comboReportType.Name = "comboReportType";
            this.comboReportType.Size = new System.Drawing.Size(201, 21);
            this.comboReportType.TabIndex = 1;
            this.comboReportType.SelectedIndexChanged += new System.EventHandler(this.comboReportType_SelectedIndexChanged);
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(386, 70);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(72, 13);
            this.label40.TabIndex = 268;
            this.label40.Text = "Report Type :";
            // 
            // button1
            // 
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(366, 167);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(80, 30);
            this.button1.TabIndex = 8;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // comboMRNo
            // 
            this.comboMRNo.FormattingEnabled = true;
            this.comboMRNo.Location = new System.Drawing.Point(149, 131);
            this.comboMRNo.Name = "comboMRNo";
            this.comboMRNo.Size = new System.Drawing.Size(191, 21);
            this.comboMRNo.TabIndex = 6;
            this.comboMRNo.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(111, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 263;
            this.label1.Text = "MRN :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // comboPONo
            // 
            this.comboPONo.FormattingEnabled = true;
            this.comboPONo.Location = new System.Drawing.Point(459, 131);
            this.comboPONo.Name = "comboPONo";
            this.comboPONo.Size = new System.Drawing.Size(202, 21);
            this.comboPONo.TabIndex = 7;
            this.comboPONo.SelectedIndexChanged += new System.EventHandler(this.comboPONo_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(413, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 271;
            this.label2.Text = "PO No :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(713, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 274;
            this.label3.Text = "Year :";
            // 
            // comboSubCategory
            // 
            this.comboSubCategory.FormattingEnabled = true;
            this.comboSubCategory.Items.AddRange(new object[] {
            "GENERAL",
            "RAWMATERIAL"});
            this.comboSubCategory.Location = new System.Drawing.Point(754, 97);
            this.comboSubCategory.Name = "comboSubCategory";
            this.comboSubCategory.Size = new System.Drawing.Size(136, 21);
            this.comboSubCategory.TabIndex = 5;
            this.comboSubCategory.SelectedIndexChanged += new System.EventHandler(this.comboSubCategory_SelectedIndexChanged);
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label57.Location = new System.Drawing.Point(671, 101);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(77, 13);
            this.label57.TabIndex = 308;
            this.label57.Text = "Sub-Category :";
            // 
            // comboCategory
            // 
            this.comboCategory.FormattingEnabled = true;
            this.comboCategory.Location = new System.Drawing.Point(460, 97);
            this.comboCategory.Name = "comboCategory";
            this.comboCategory.Size = new System.Drawing.Size(201, 21);
            this.comboCategory.TabIndex = 4;
            this.comboCategory.SelectedIndexChanged += new System.EventHandler(this.comboCategory_SelectedIndexChanged);
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label58.Location = new System.Drawing.Point(403, 101);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(55, 13);
            this.label58.TabIndex = 307;
            this.label58.Text = "Category :";
            // 
            // comboInwards
            // 
            this.comboInwards.FormattingEnabled = true;
            this.comboInwards.Location = new System.Drawing.Point(149, 97);
            this.comboInwards.Name = "comboInwards";
            this.comboInwards.Size = new System.Drawing.Size(191, 21);
            this.comboInwards.TabIndex = 3;
            this.comboInwards.SelectedIndexChanged += new System.EventHandler(this.comboInwards_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(54, 101);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 13);
            this.label4.TabIndex = 309;
            this.label4.Text = "Store Inwards No :";
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(18, 212);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(873, 262);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseDoubleClick);
            // 
            // btnUnCancel
            // 
            this.btnUnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnUnCancel.Image")));
            this.btnUnCancel.Location = new System.Drawing.Point(460, 167);
            this.btnUnCancel.Name = "btnUnCancel";
            this.btnUnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnUnCancel.TabIndex = 9;
            this.btnUnCancel.UseVisualStyleBackColor = true;
            this.btnUnCancel.Click += new System.EventHandler(this.btnUnCancel_Click);
            // 
            // textBox2
            // 
            this.textBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Enabled = false;
            this.textBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(18, 10);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(873, 25);
            this.textBox2.TabIndex = 429;
            this.textBox2.TabStop = false;
            this.textBox2.Text = "PRINT MRN WITH PO";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // comboBoxYear
            // 
            this.comboBoxYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxYear.FormattingEnabled = true;
            this.comboBoxYear.Location = new System.Drawing.Point(754, 66);
            this.comboBoxYear.Name = "comboBoxYear";
            this.comboBoxYear.Size = new System.Drawing.Size(136, 21);
            this.comboBoxYear.TabIndex = 430;
            // 
            // frmCancelMRN
            // 
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(912, 486);
            this.Controls.Add(this.comboBoxYear);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.btnUnCancel);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.comboInwards);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.comboSubCategory);
            this.Controls.Add(this.label57);
            this.Controls.Add(this.comboCategory);
            this.Controls.Add(this.label58);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboPONo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboCompanyName);
            this.Controls.Add(this.label66);
            this.Controls.Add(this.comboReportType);
            this.Controls.Add(this.label40);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.comboMRNo);
            this.Controls.Add(this.label1);
            this.Name = "frmCancelMRN";
            this.Text = "PrintMRN withPO";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmPrintMRNwithPO_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboCompanyName;
        private System.Windows.Forms.Label label66;
        private System.Windows.Forms.ComboBox comboReportType;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox comboMRNo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboPONo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboSubCategory;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.ComboBox comboCategory;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.ComboBox comboInwards;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnUnCancel;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.ComboBox comboBoxYear;
    }
}
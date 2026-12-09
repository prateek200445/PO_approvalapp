using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ERP
{
    public partial class frmUpdateAccounHeadofMRN : Form
    {
        public frmUpdateAccounHeadofMRN()
        {
            InitializeComponent();
            Tools.CallFunction.Form_Load(Form_Load, this.Name);
        }

        private void Form_Load()
        {
            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                //Database.myreader = Database.GetExecuteReaderCommand("select name from factoryinfo order by name desc");
                //while (Database.myreader.Read())
                //    comboCompanyName.Items.Add(Database.myreader[0].ToString());
                //Database.myreader.Close();

                DataTable dt = AccountCommonFunction.GetCompanyList(true);
                comboCompanyName.Items.Clear();
                for (int i = 0; i <= dt.Rows.Count - 1; i++)
                {
                    comboCompanyName.Items.Add(dt.Rows[i][1].ToString().Trim());
                }

                Database.Closeconnection();
            }
            dateFrom.Format = DateTimePickerFormat.Custom;
            dateTo.Format = DateTimePickerFormat.Custom;
            dateTimeCourierDate.Format = DateTimePickerFormat.Custom;

            dateFrom.CustomFormat = "dd/MM/yyyy";
            dateTo.CustomFormat = "dd/MM/yyyy";
            dateTimeCourierDate.CustomFormat = "dd/MM/yyyy";

            comboCompanyName.Text = frmDefaultVale.CompanyName;
            fillData();
        }


        void fillData()
        {

            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {

                Database.myadapter = Database.GetAdapterCommand("select LedgerName from ledgermaster where ismrn = 'yes'");
                DataTable dt = new DataTable();
                Database.myadapter.Fill(dt);

                AccountHead.DataSource = dt;
                AccountHead.ValueMember = dt.Columns[0].ColumnName.ToString();
                AccountHead.DisplayMember = dt.Columns[0].ColumnName.ToString();
            }

        }


        private void frmSendMRNtoHO_Load(object sender, EventArgs e)
        {
        }

        private void BindGrid()
        {
            try
            {
                string DateFrom = dateFrom.Value.ToString("MM/dd/yyyy");
                DateTime dtto = dateTo.Value;
                dtto = dtto.AddDays(1);

                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {

                   // dataGridView1.DataSource = null;
                    dataGridView1.Rows.Clear();

                    object obj = Database.GetExecuteScalarCommand_return("select Count(*) from storeinwardspayment where ReportType = '"
                     + comboReportType.Text + "' and sysdate between '" + DateFrom
                     + "' and '" + dtto.ToString() + "' and CompanyName = '" + comboCompanyName.Text
                     + "'");
                    int count = Convert.ToInt32(obj);
                    if (count > 0)
                        dataGridView1.Rows.Add(count);

                    int i = 0;
                    Database.myreader = Database.GetExecuteReaderCommand("select Srno,Mrno,CONVERT(VARCHAR, sysdate, 103) 'Date',partyname,BillNo,BillAmount,SendTo from storeinwardspayment where ReportType = '"
                              + comboReportType.Text + "' and sysdate between '" + DateFrom
                              + "' and '" + dtto.ToString() + "' and CompanyName = '" + comboCompanyName.Text
                              + "' order by sysdate");
                    while (Database.myreader.Read())
                    {
                        dataGridView1.Rows[i].Cells[0].Value = Database.myreader[0].ToString();
                        dataGridView1.Rows[i].Cells[1].Value = Database.myreader[1].ToString();
                        dataGridView1.Rows[i].Cells[2].Value = Database.myreader[2].ToString();
                        dataGridView1.Rows[i].Cells[3].Value = Database.myreader[3].ToString();
                        dataGridView1.Rows[i].Cells[4].Value = Database.myreader[4].ToString();
                        dataGridView1.Rows[i].Cells[5].Value = Database.myreader[5].ToString();
                        dataGridView1.Rows[i].Cells[6].Value = Database.myreader[6].ToString();
                        i++;
                    }
                    Database.myreader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void comboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void dateFrom_ValueChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void dateTo_ValueChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void comboCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                Database.OpenConnection(Utility.MaterialConnectionString);
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    Database.GetExecuteNonQueryCommand("update storeinwardspayment set SendTo = '"
                        + dataGridView1.Rows[i].Cells[6].Value.ToString() + "' where srno = '"
                     + dataGridView1.Rows[i].Cells[0].Value.ToString() + "'");
                }
                Database.Closeconnection();

                MessageBox.Show("Save Successfully");
                Utility.UserInformation("Save", FrmMain.UserName, "Status of Storeinwards changed");
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
            finally
            {
                Cursor = Cursors.Arrow;
            }
        }

        private void checkAll_CheckedChanged(object sender, EventArgs e)
        {
            //if (checkAll.Checked)
            //{
            //    for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            //    {
            //        dataGridView1.Rows[i].Cells[6].Value = "yes";
            //    }
            //}
            //else
            //{
            //    for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            //    {
            //        dataGridView1.Rows[i].Cells[6].Value = "no";
            //    }
            //}
        }

    }
}
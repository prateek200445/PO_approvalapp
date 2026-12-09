using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ERP
{
    public partial class FrmStoreInwardsBillDateChange : Form
    {
        public FrmStoreInwardsBillDateChange()
        {
            InitializeComponent();
            Tools.CallFunction.Form_Load(Form_Load, this.Name);
        }

        private void Form_Load()
        {
            try
            {
                dateTimePicker1.Format = DateTimePickerFormat.Custom;
                dateTimePicker1.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();

                dateTimePicker2.Format = DateTimePickerFormat.Custom;
                dateTimePicker2.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();

                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select distinct(CompanyName) from StoreInwardsBilldateMaster where name='"
                        + FrmMain.UserName + "'  order by companyName");
                    while (Database.myreader.Read())
                    {
                        comboCompanyName.Items.Add(Database.myreader[0].ToString());
                    }
                    Database.myreader.Close();
                    comboCompanyName.Text = frmDefaultVale.CompanyName;

                    if (FrmMain.IsAdmin)
                    {
                        comboCompanyName.Items.Clear();
                        Database.myreader = Database.GetExecuteReaderCommand("select distinct name from factoryinfo");
                        while (Database.myreader.Read())
                        {
                            comboCompanyName.Items.Add(Database.myreader[0].ToString());
                        }
                        Database.myreader.Close();

                    }


                    Database.myreader = Database.GetExecuteReaderCommand("select yr from yearmaster order by srno desc");
                    while (Database.myreader.Read())
                        comboyr.Items.Add(Database.myreader[0].ToString());
                    Database.myreader.Close();
                    comboyr.Text = frmDefaultVale.Year;

                    if (comboCompanyName.Items.Count > 0)
                        comboCompanyName.SelectedIndex = 0;
                }
                Database.Closeconnection();

            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void FrmStoreInwardsBillDateChange_Load(object sender, EventArgs e)
        {
        }

        private void comboCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //combosrno.Items.Clear();
                //Combomrnno.Items.Clear();

                combosrno.DataSource = null;
                Combomrnno.DataSource = null;
                if (comboCompanyName.Text.Length == 0) return;
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    DataTable dt = Database.GetDataTable("select distinct SrNo,mrno from storeinwardspayment where CompanyName='"
                        + comboCompanyName.Text + "' and Yr='" + comboyr.Text + "' order by SrNo desc");
                    combosrno.DataSource = dt;
                    combosrno.DisplayMember = "SrNo";
                    combosrno.ValueMember = "SrNo";

                    Combomrnno.DataSource = dt;
                    Combomrnno.DisplayMember = "mrno";
                    Combomrnno.ValueMember = "mrno";

                    //Database.myreader = Database.GetExecuteReaderCommand("select distinct SrNo,mrno from storeinwardspayment where CompanyName='"
                    //    + comboCompanyName.Text + "' and Yr='" + comboyr.Text + "' order by SrNo desc");
                    //while (Database.myreader.Read())
                    //{
                    //    combosrno.Items.Add(Database.myreader[0].ToString());
                    //    Combomrnno.Items.Add(Database.myreader[1].ToString());
                    //}
                    //Database.myreader.Close();
                    //Database.myreader = Database.GetExecuteReaderCommand("select distinct mrno  from storeinwardspayment where CompanyName='"
                    //  + comboCompanyName.Text + "' and Yr='" + comboyr.Text + "' order by mrno desc");
                    //while (Database.myreader.Read())
                    //{
                        
                    //}
                    Database.myreader.Close();
                    if (combosrno.Items.Count > 0)
                        combosrno.SelectedIndex = 0;
                }

                Database.Closeconnection();
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void combosrno_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                dateTimePicker1.Value = System.DateTime.Now;
                dateTimePicker2.Value = System.DateTime.Now;
                string mrnno = "";
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select isnull(BillDate,'1900-01-01 00:00:00')  as BillDate,isnull(ChallanDate,'1900-01-01 00:00:00') as ChallanDate,mrno  from storeinwardspayment where SrNo='" + combosrno.Text + "'  and CompanyName='"
                        + comboCompanyName.Text + "' and Yr='" + comboyr.Text + "'");
                    if (Database.myreader.Read())
                    {
                        dateTimePicker1.Value = (DateTime)Database.myreader[0];
                        dateTimePicker2.Value = (DateTime)Database.myreader[1];
                        mrnno = Database.myreader[2].ToString();
                    }
                    Database.myreader.Close();
                }
                Database.Closeconnection();
                Combomrnno.Text = mrnno;
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            try
            {
                bool isallow = false;
                if (!combosrno.Items.Contains(combosrno.Text) || !Combomrnno.Items.Contains(Combomrnno.Text))
                    MessageBox.Show("Please Enter Proper SR No OR MRN    No");
                else
                {
                    if (Database.OpenConnection(Utility.MaterialConnectionString))
                    {

                        DialogResult drs = MessageBox.Show("Do you want to Update ", "Update",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (drs.CompareTo(DialogResult.Yes) == 0)
                        {
                            if (Database.GetExecuteNonQueryCommand("UPDATE storeinwardspayment SET BillDate='" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "',ChallanDate='" + dateTimePicker2.Value.ToString("yyyy-MM-dd") + "' where SrNo='" + combosrno.Text + "'  and CompanyName='"
                                   + comboCompanyName.Text + "' and Yr='" + comboyr.Text + "'"))
                            {
                                isallow = true;
                                MessageBox.Show("Billdate and Challandate for " + combosrno.Text + " is Updated successfully");
                            }
                        }
                    }

                    Database.Closeconnection();

                    if (isallow)
                    {
                        string from = "";
                        string EmailTo = "";
                        string Subject = "";
                        string EmailCC = "";
                        if (Database.OpenConnection(Utility.MaterialConnectionString))
                        {
                            Subject = "<html><body>  &nbsp; " + "Dear Sir," + "</body></html>&nbsp;"
                                                             + "<html><body> </body></html>&nbsp;<br><br><b> " + comboCompanyName.Text
                                                            + "</b><HTML><body><color = blue><br><br> <b><table align=left width=1000 border=2 bgcolor= Beige >  <tr> <td align=center bgcolor=Tan>MRN No</td>  <td align=center bgcolor=Tan>MRN Date</td> <td align=center bgcolor=Tan>Party Name</td> <td align=center bgcolor=Tan>Bill Amount</td>  <td align=center bgcolor=Tan>Bill No</td> <td align=center bgcolor=Tan> Bill Date</td>  <td align=center bgcolor=Tan>Challan Date</td></td> </tr> "
                                        + Environment.NewLine;
                            Database.myreader = Database.GetExecuteReaderCommand("select CONVERT(varchar, ChallanDate,103)'ChallanDate' ,BillNo,CONVERT(varchar, BillDate,103)'BillDate',BillAMount,PartyName,MRNo,CONVERT(varchar, Sysdate,103) 'MrnDate' from StoreInwardsPayment where  SrNo='" + combosrno.Text + "'");
                            if (Database.myreader.Read())
                            {
                                Subject += "<tr> <td align=center>" + Database.myreader["MRNo"].ToString() + "</td>";
                                Subject += "<td align=center>" + Database.myreader["MRnDate"].ToString() + "</td>";
                                Subject += "<td align=center>" + Database.myreader["PartyName"].ToString() + "</td>";
                                Subject += "<td align=center>" + Double.Parse(Database.myreader["BillAMount"].ToString()).ToString("#,##0") + "</td>";
                                Subject += "<td align=center>" + Database.myreader["BillNo"].ToString() + "</td>";
                                Subject += "<td align=center>" + Database.myreader["BillDate"].ToString() + "</td>";
                                Subject += "<td align=center>" + Database.myreader["ChallanDate"].ToString() + "</td></tr>";

                            }
                            Database.myreader.Close();

                            Database.myreader = Database.GetExecuteReaderCommand("select loginname from storeinwardspayment where srno='" + combosrno.Text + "'");

                            if (Database.myreader.Read())
                            {
                                EmailCC = Database.myreader[0].ToString();
                            }
                            Database.myreader.Close();


                        }
                        Database.Closeconnection();

                        if (Database.OpenConnection(UtilityPayroll.ConnectionString))
                        {
                            Database.myreader = Database.GetExecuteReaderCommand(" select email from LoginRights where Name='" + FrmMain.UserName + "'");
                            if (Database.myreader.Read())
                            {
                                from = Database.myreader[0].ToString();
                            }
                            Database.myreader.Close();

                            Database.myreader = Database.GetExecuteReaderCommand(" select email from LoginRights where Name='" + EmailCC + "'");
                            if (Database.myreader.Read())
                            {
                                EmailCC = Database.myreader[0].ToString();
                            }
                            Database.myreader.Close();

                            Subject += "</Table><br><br><br></body></HTML>  <html><body align=left  > "
                                             + "<br><table width=1000> <Tr><td></td></tr></Table><b>This is system generated mail.</b></body></html>";
                            if (!EmailCC.Contains("@"))
                                EmailCC = "erp@champalalgroup.com";


                            EmailTo = "cfo@champalalgroup.com";
                            // EmailTo = "erp@champalalgroup.com";
                            //z  EmailCC = "rikin@champalalgroup.com";
                            FrmSendMail.SendAnEmail_HTML(EmailTo, EmailCC, "erp@champalalgroup.com", "Bill Date Approved"
                                 , Subject, from, false, "");
                        }
                        Database.Closeconnection();
                        Utility.UserInformation("Update", FrmMain.UserName, "Billdate and Challandate for " + combosrno.Text + " is Updated successfully");

                    }
                }

            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void Combomrnno_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                dateTimePicker1.Value = System.DateTime.Now;
                dateTimePicker2.Value = System.DateTime.Now;
                string srno = "";
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select isnull(BillDate,'1900-01-01 00:00:00')  as BillDate,isnull(ChallanDate,'1900-01-01 00:00:00') as ChallanDate,SrNo  from storeinwardspayment where mrno='" + Combomrnno.Text + "'  and CompanyName='"
                        + comboCompanyName.Text + "' and Yr='" + comboyr.Text + "'");
                    if (Database.myreader.Read())
                    {
                        dateTimePicker1.Value = (DateTime) Database.myreader[0];
                        dateTimePicker2.Value = (DateTime)Database.myreader[1];
                        srno = Database.myreader[2].ToString();
                    }
                    Database.myreader.Close();
                }
                Database.Closeconnection();
                combosrno.Text = srno;
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }


    }
}

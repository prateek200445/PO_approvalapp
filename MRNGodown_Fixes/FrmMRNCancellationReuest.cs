// =============================================================================
// MRN-GODOWN COPY — do not compile next to original.
// Replace FrmMRNCancellationReuest.cs after review. Search tag: MRN-GODOWN
// Run StoreInwardsPayment_GodownName.sql on MaterialProcessing before this copy.
//
// RULE: a cancellation request is blocked only when the book that holds the qty
// would go below zero. Store Department uses Item.StkInHand. Any other godown
// uses WareHouse.StkInHand. This form does not post stock. frmCancelMRN does.
//
// LINE MAP (this copy), every MRN-GODOWN mark:
//   232    string mrnGodown = GodownOfInward(comboInwrads.Text); // MRN-GODOWN
//   240    stkinhand = false; // MRN-GODOWN
//   532    // MRN-GODOWN helper: reverse the book stored on StoreInwardsPayment.GodownName.
// =============================================================================
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace ERP
{
    public partial class FrmMRNCancellationReuest : Form
    {
        int SrNo = 0;
        string status = "";
        filter.filterData filterData;

        public FrmMRNCancellationReuest()
        {
            InitializeComponent();
            Tools.CallFunction.Form_Load(Form_Load, this.Name);
        }

        private void Form_Load()
        {
            filterData = new filter.filterData(dataGridView1);
            try
            {
                //comboyr.Text = "09-10";
                dateModificationDate.Format = DateTimePickerFormat.Custom;
                dateModificationDate.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();


                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select name from factoryinfo");
                    while (Database.myreader.Read())
                        comboCompanyName.Items.Add(Database.myreader[0].ToString());
                    Database.myreader.Close();

                    Database.myreader = Database.GetExecuteReaderCommand("select yr from yearmaster order by srno desc");
                    while (Database.myreader.Read())
                        comboyr.Items.Add(Database.myreader[0].ToString());
                    Database.myreader.Close();
                    Database.Closeconnection();
                }
                comboyr.Text = frmDefaultVale.Year;
                comboCompanyName.Text = frmDefaultVale.CompanyName;
                comboReportType.SelectedIndex = 0;

                buttonDelete.Enabled = false;
                buttonUpdate.Enabled = false;
                //   BindGrid();
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void BindGrid()
        {
            if (Database.OpenConnection_Adapter(Utility.MaterialConnectionString))
            {
                Database.myadapter = Database.GetAdapterCommand("select CompanyName,RequestDate, "
                + " ReportType,MRNNo,StoreinwardNo,ReasonforCancellation,Loginname,srno,status, "
                + " (SELECT STUFF(  ( SELECT  ', ' + [Name] FROM (SELECT ApprovalName +'-' + Status as Name FROM MRNCancelationHODApproval A where  a.SINo=StoreinwardNo ) AS T FOR XML PATH('')),1,1,'')) AS HODApproval , "
                + " (SELECT STUFF(  (	SELECT  ', ' + [Name] FROM (SELECT ApprovalName +'-' + Status as Name FROM MRNCancelationHOApproval A where  a.SINo=StoreinwardNo) AS T FOR XML PATH('')),1,1,'')) AS HoApproval "
                + " from MRNCancellationRequest where companyname = '" + comboCompanyName.Text + "' order by srno desc");
                DataSet dataset1 = new DataSet();
                Database.myadapter.Fill(dataset1, "MRNCancellationRequest");

                BindingSource datasource = new BindingSource(dataset1.Tables[0], null);
                dataGridView1.DataSource = datasource;
                foreach (DataGridViewColumn col in this.dataGridView1.Columns)
                {
                    try
                    {
                        if (col.Name.ToLower().Contains("date"))
                        {
                            dataGridView1.Columns[col.Index].DefaultCellStyle.Format = mmCommonFunction.ERPDateSettings();
                        }
                    }
                    catch
                    {

                    }
                }
            }
        }

        private void FrmMRNModificationReuest_Load(object sender, EventArgs e)
        {
        }

        private void comboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboInwrads.Items.Clear();
            comboInwrads.Text = "";
            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                Database.myreader = Database.GetExecuteReaderCommand("select distinct(Srno) from storeinwardspayment where companyname = '"
                 + comboCompanyName.Text + "' and yr = '" + comboyr.Text + "' order by srno desc");
                while (Database.myreader.Read())
                    comboInwrads.Items.Add(Database.myreader[0].ToString());
                Database.myreader.Close();
                Database.Closeconnection();
            }
            if (comboInwrads.Items.Count > 0)
                comboInwrads.SelectedIndex = 0;

            BindGrid();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboMRNNo.Items.Clear();
            comboMRNNo.Text = "";
            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                Database.myreader = Database.GetExecuteReaderCommand("select distinct(mrno) from storeinwardspayment where companyname = '"
                 + comboCompanyName.Text + "' and srno = '" + comboInwrads.Text + "'");
                while (Database.myreader.Read())
                    comboMRNNo.Items.Add(Database.myreader[0].ToString());
                Database.myreader.Close();
                Database.Closeconnection();
            }
            if (comboMRNNo.Items.Count > 0)
                comboMRNNo.SelectedIndex = 0;

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            
            try
            {
                #region Check with Already Accounting Entry done
                bool IsBillPaymentEntryDone = false;
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {

                    DateTime MRNDate = Utility.nullDate;
                    MRNDate = Convert.ToDateTime(Database.GetExecuteNonQueryCommand_retrun("select distinct sysdate from storeinwardsPayment where SrNo='"
                        + comboInwrads.Text + "' "));

                    Database.myreader = Database.GetExecuteReaderCommand("SELECT * FROM BillPaymentEntry b WHERE B.MRNno='" + comboMRNNo.Text
                        + "' and MRNDate='" + MRNDate.ToString("yyyy-MM-dd") + "'");
                    if (Database.myreader.Read())
                        IsBillPaymentEntryDone = true;
                    Database.myreader.Close();

                    if (IsBillPaymentEntryDone)
                    {
                        MessageBox.Show("Billpayment Entry is already generated against this MRN.This MRN cannot be Modified");
                        return;
                    }


                    string strsql = "select COUNT(*) from ( select StoreInwardNo from PurchaseVoucher where StoreInwardNo='" + comboInwrads.Text + "' and companyname='" +
                        comboCompanyName.Text + "' " + " union select inwardno from Journal where  companyname='" + comboCompanyName.Text + "' AND InwardNo='" +
                        comboInwrads.Text + "') A ";
                    int reccount = (int)Database.GetExecuteNonQueryCommand_retrun(strsql);
                    if (reccount > 0)
                    {
                        MessageBox.Show("Accounting Entry is already Done.\nYou can't change MRN Entry");
                        return;
                    }
                }
                #endregion

                bool stkinhand = true;
                bool flag = true;
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {

                    Database.myreader = Database.GetExecuteReaderCommand("select distinct(sino) from MRNCancelationHODApproval where sino='"
                        + comboInwrads.Text + " '");
                    if (Database.myreader.Read())
                        flag = false;
                    Database.myreader.Close();
                    Database.Closeconnection();

                }
                if (flag == true)
                {

                    if (textReasonforModification.Text == "")
                        MessageBox.Show("Please enter value in Reason for Cancellation");
                    else
                    {

                        ArrayList ArrItemcode = new ArrayList();
                        ArrayList ArrAccepedQty = new ArrayList();
                        ArrayList ArrPONo = new ArrayList();
                        ArrayList ArrIndentSubcode = new ArrayList();
                        ArrayList Arrpurchasetransid = new ArrayList();
                        ArrayList ArrStkinhand = new ArrayList();
                        Database.OpenConnection(Utility.MaterialConnectionString);

                        Database.myreader = Database.GetExecuteReaderCommand("select Itemcode,AcceptedQty,Pono,IndentSubcode,purchasetransid from StoreInwards where srno = '"
                            + comboInwrads.Text + "'");
                        while (Database.myreader.Read())
                        {
                            ArrItemcode.Add(Database.myreader[0].ToString());
                            ArrAccepedQty.Add(Database.myreader[1].ToString());
                            ArrPONo.Add(Database.myreader[2].ToString());
                            ArrIndentSubcode.Add(Database.myreader[3].ToString());
                            Arrpurchasetransid.Add(Database.myreader[4].ToString());
                        }
                        Database.myreader.Close();

                        string mrnGodown = GodownOfInward(comboInwrads.Text); // MRN-GODOWN
                        for (int i = 0; i < ArrItemcode.Count; i++)
                        {
                            if (stkinhand)
                            {
                                double left = BookOnHand(ArrItemcode[i].ToString(), mrnGodown) - Convert.ToDouble(ArrAccepedQty[i].ToString());
                                ArrStkinhand.Add(left.ToString());
                                if (left < 0)
                                    stkinhand = false; // MRN-GODOWN
                            }
                        }
                        Database.Closeconnection();
                        if (stkinhand)
                        {

                            DialogResult drs = MessageBox.Show("Do you want to save ", "Save",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                            if (drs.CompareTo(DialogResult.Yes) == 0)
                            {
                                int srno = 0;

                                if (Database.OpenConnection(Utility.MaterialConnectionString))
                                {
                                    Database.myreader = Database.GetExecuteReaderCommand("select srno from MRNCancellationRequest order by srno desc");
                                    if (Database.myreader.Read())
                                        srno = Convert.ToInt32(Database.myreader[0].ToString());
                                    Database.myreader.Close();
                                    srno = srno + 1;

                                    Database.myadapter = Database.GetAdapterCommand("select * from MRNCancellationRequest");
                                    DataSet dataset1 = new DataSet();
                                    Database.myadapter.Fill(dataset1, "MRNCancellationRequest");

                                    DataRow dr = dataset1.Tables[0].NewRow();
                                    dr[0] = comboCompanyName.Text;
                                    dr[1] = dateModificationDate.Value.ToString(Tools.ToolsCommonFunction.ERPDBDateSettings());
                                    dr[2] = comboReportType.Text;
                                    dr[3] = comboMRNNo.Text;
                                    dr[4] = comboInwrads.Text;
                                    dr[5] = textReasonforModification.Text;

                                    dr[6] = FrmMain.UserName;
                                    dr[7] = srno;
                                    dr[8] = "Pending";

                                    dataset1.Tables[0].Rows.Add(dr);
                                    Database.mycmdBuilder = Database.GetCmdBuilderCommand(Database.myadapter);
                                    int x = Database.myadapter.Update(dataset1.Tables[0]);
                                    if (x > 0)
                                        MessageBox.Show("Following MRN Cancellation request are saved successfully and MRN is = "
                                            + comboMRNNo.Text);
                                    Utility.UserInformation("Save", FrmMain.UserName, "MRN Cancellation request with srno "
                                        + srno.ToString() + " is added successfully");
                                    BindGrid();
                                    AllocateWorkOrder(comboInwrads.Text);

                                }
                            }
                        }
                        else
                            MessageBox.Show("You can not be cancel MRN, Its Already Outwarded");
                    }
                }
                else
                {
                    MessageBox.Show("MRN is already in process..!!");
                }
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void AllocateWorkOrder(string WorkOrderNo)
        {

            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                Database.GetExecuteNonQueryCommand("delete from MRNCancelationHODApproval where SINo = '" + WorkOrderNo + "'");
                Database.GetExecuteNonQueryCommand("delete from MRNCancelationHODApproval where SINo = '" + WorkOrderNo + "'");
                Database.Closeconnection();
            }



            if (WorkOrderNo != "")
            {
                ArrayList ArrApproveName = new ArrayList();
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select HODName from mrnmodificationHODAllocation where  companyname = '"
                                 + comboCompanyName.Text + "'");
                    while (Database.myreader.Read())
                        ArrApproveName.Add(Database.myreader[0].ToString());
                    Database.myreader.Close();
                    Database.Closeconnection();
                }

                for (int i = 0; i < ArrApproveName.Count; i++)
                {
                    string EmailFrom = "";
                    string EmailTo = "";
                    if (Database.OpenConnection(Utility.MaterialConnectionString))
                    {
                        Database.GetExecuteNonQueryCommand("insert into MRNCancelationHODApproval values('" + comboCompanyName.Text
                         + "','" + comboMRNNo.Text + "','" + comboInwrads.Text + "','Pending','" +
                         dateModificationDate.Value.ToString("yyyy-MM-dd")
                         + "','" + ArrApproveName[i].ToString() + "')");
                        Database.Closeconnection();
                    }
                    if (Database.OpenConnection(UtilityPayroll.ConnectionString))
                    {
                        Database.myreader = Database.GetExecuteReaderCommand("select email from loginRights where name = '"
                                      + FrmMain.UserName + "'");
                        if (Database.myreader.Read())
                            EmailFrom = Database.myreader[0].ToString();
                        Database.myreader.Close();

                        Database.myreader = Database.GetExecuteReaderCommand("select email from loginRights where name = '"
                                      + ArrApproveName[i].ToString() + "'");
                        if (Database.myreader.Read())
                            EmailTo = Database.myreader[0].ToString();
                        Database.myreader.Close();

                    }
                    string sunbect = " Please Approved following MRN " + comboMRNNo.Text + " with srno " + comboInwrads.Text;
                    FrmSendMail.SendAnEmail(EmailTo, "", "", sunbect, "", EmailFrom, false, "");
                }
            }
        }


        private void comboMRNNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string srno = "";
            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                Database.myreader = Database.GetExecuteReaderCommand("select distinct(srno) from storeinwardspayment where companyname = '"
                 + comboCompanyName.Text + "' and mrno = '" + comboMRNNo.Text + "' and yr = '" + comboyr.Text + "' order by srno desc");
                while (Database.myreader.Read())
                    srno = Database.myreader[0].ToString();
                Database.myreader.Close();
                Database.Closeconnection();
            }
            comboInwrads.Text = srno;

        }

        private void buttonInitialize_Click(object sender, EventArgs e)
        {
            status = "";
            textReasonforModification.Text = "";

            buttonUpdate.Enabled = false;
            buttonSave.Enabled = true;
            buttonDelete.Enabled = false;
        }

        private void dataGridView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                comboCompanyName.Text = Convert.ToString(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value);
                dateModificationDate.Text = Convert.ToString(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value);
                comboReportType.Text = Convert.ToString(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[2].Value);
                comboMRNNo.Text = Convert.ToString(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[3].Value);
                comboInwrads.Text = Convert.ToString(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[4].Value);
                textReasonforModification.Text = Convert.ToString(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[5].Value);



                SrNo = Convert.ToInt32(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[7].Value);
                status = Convert.ToString(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[8].Value);

                buttonDelete.Enabled = true;
                buttonUpdate.Enabled = true;
                buttonSave.Enabled = false;
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            
            try
            {
                #region Check with Already Accounting Entry done  
                bool IsBillPaymentEntryDone = false;
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    DateTime MRNDate = Utility.nullDate;
                    MRNDate = Convert.ToDateTime(Database.GetExecuteNonQueryCommand_retrun("select distinct sysdate from storeinwardsPayment where SrNo='" + comboInwrads.Text + "' "));

                    Database.myreader = Database.GetExecuteReaderCommand("SELECT * FROM BillPaymentEntry b WHERE B.MRNno='" + comboMRNNo.Text
                        + "' and MRNDate='" + MRNDate.ToString("yyyy-MM-dd") + "'");
                    if (Database.myreader.Read())
                        IsBillPaymentEntryDone = true;
                    Database.myreader.Close();

                    if (IsBillPaymentEntryDone)
                    {
                        MessageBox.Show("Billpayment Entry is already generated against this MRN.This MRN cannot be Modified");
                        return;
                    }

                    string strsql = "select COUNT(*) from ( select StoreInwardNo from PurchaseVoucher where StoreInwardNo='" + comboInwrads.Text + "' and companyname='" +
                        comboCompanyName.Text + "' " + " union select inwardno from Journal where  companyname='" + comboCompanyName.Text + "' AND InwardNo='" +
                        comboInwrads.Text + "') A ";
                    int reccount = (int)Database.GetExecuteNonQueryCommand_retrun(strsql);
                    if (reccount > 0)
                    {
                        MessageBox.Show("Accounting Entry is already Done.\nYou can't change MRN Entry");
                        return;
                    }
                }
                #endregion

                if (textReasonforModification.Text == "")
                    MessageBox.Show("Please enter value in Reason for Modified");
                else if (status == "Pending")
                {
                    if (Database.OpenConnection(Utility.MaterialConnectionString))
                    {
                        if (Database.GetExecuteNonQueryCommand("update MRNCancellationRequest set RequestDate = '"
                         + dateModificationDate.Value.ToString(Tools.ToolsCommonFunction.ERPDBDateSettings())
                         + "',ReportType = '" + comboReportType.Text
                         + "',MRNNo = '" + comboMRNNo.Text + "',ReasonforCancellation = '" +
                         textReasonforModification.Text + "',storeinwardno = '" + comboInwrads.Text
                         + "' where srno = " + SrNo))
                            MessageBox.Show("MRN Cancellation Request is updated successfully");
                        Database.Closeconnection();
                    }
                    BindGrid();
                    Utility.UserInformation("Update", FrmMain.UserName, "MRN Cancellation Request with srno "
                                   + SrNo.ToString() + " is updated successfully");
                    AllocateWorkOrder(comboInwrads.Text);

                }
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (status == "Pending")
                {
                    if (Database.OpenConnection(Utility.MaterialConnectionString))
                    {
                        if (Database.GetExecuteNonQueryCommand("delete from MRNCancellationRequest where srno = " + SrNo))
                        {
                            MessageBox.Show("MRN Cancellation Request is deleted successfully");
                            Database.GetExecuteNonQueryCommand("delete from mrnmodificationHOApproval where SINo = '" + comboInwrads.Text + "'");
                            Database.GetExecuteNonQueryCommand("delete from mrnmodificationHODApproval where SINo = '" + comboInwrads.Text + "'");
                        }
                        Database.Closeconnection();
                    }

                    BindGrid();
                    Utility.UserInformation("Delete", FrmMain.UserName, "MRN Cancellation Request with srno "
                                   + SrNo.ToString() + " is deleted successfully");

                }
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void buttonViewMRN_Click(object sender, EventArgs e)
        {
            TabClass.OpenForm(new frmPrintStoreInwards(comboInwrads.Text));
        }

        private void comboyr_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboInwrads.Items.Clear();
            comboInwrads.Text = "";
            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                Database.myreader = Database.GetExecuteReaderCommand("select distinct(Srno) from storeinwardspayment where companyname = '"
                 + comboCompanyName.Text + "' and yr = '" + comboyr.Text + "' order by srno desc");
                while (Database.myreader.Read())
                    comboInwrads.Items.Add(Database.myreader[0].ToString());
                Database.myreader.Close();
                Database.Closeconnection();
            }
            if (comboInwrads.Items.Count > 0)
                comboInwrads.SelectedIndex = 0;
        }

        // MRN-GODOWN helper: reverse the book stored on StoreInwardsPayment.GodownName.
        private const string MRNStoreBook = "Store Department";

        private bool IsStoreBook(string godown)
        {
            string g = (godown ?? "").Trim();
            return g.Length == 0
                || string.Equals(g, MRNStoreBook, StringComparison.OrdinalIgnoreCase)
                || string.Equals(g, "Store Godown", StringComparison.OrdinalIgnoreCase);
        }

        private string GodownOfInward(string srno)
        {
            string saved = "";
            Database.myreader = Database.GetExecuteReaderCommand("select isnull(GodownName,'') from storeinwardspayment where srno = '"
                + srno.Replace("'", "''") + "'");
            if (Database.myreader.Read())
                saved = Database.myreader[0].ToString().Trim();
            Database.myreader.Close();
            if (saved.Length == 0)
                saved = MRNStoreBook;
            return saved;
        }

        private double BookOnHand(string itemCode, string godown)
        {
            string code = itemCode.Replace("'", "''");
            string company = comboCompanyName.Text.Replace("'", "''");
            string sql;
            if (IsStoreBook(godown))
                sql = "select round(isnull(StkInHand,0)," + FrmMain.ERPQtyDigit + ") from Item where itemcode = '" + code + "' and companyname = '" + company + "'";
            else
                sql = "select round(isnull(StkInHand,0)," + FrmMain.ERPQtyDigit + ") from Warehouse where itemcode = '" + code + "' and companyname = '" + company + "' and warehousename = '" + godown.Replace("'", "''") + "'";
            object value = Database.GetExecuteScalarCommand_return(sql);
            return Utility.SafeConvertToDouble(Convert.ToString(value));
        }

        private void AdjustBook(string itemCode, double delta, string godown)
        {
            string code = itemCode.Replace("'", "''");
            string company = comboCompanyName.Text.Replace("'", "''");
            if (IsStoreBook(godown))
            {
                Database.GetExecuteNonQueryCommand("update Item set StkInHand = Round(isnull(StkInHand,0)," + FrmMain.ERPQtyDigit + ") + (" + delta
                    + ") where itemcode = '" + code + "' and companyname = '" + company + "'");
                return;
            }
            string wh = godown.Replace("'", "''");
            int rec = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("Select count(*) from Warehouse where itemcode='"
                + code + "' and companyname='" + company + "' and warehousename='" + wh + "'"));
            if (rec == 0)
            {
                Database.GetExecuteNonQueryCommand("Insert into warehouse (ItemCode,ItemName,GroupName,Deptt,Minlevel,Maxlevel,ReOrder,Unit,StkInHand,TypeVendor,NameVendor,EmailVendor,QtyOrder,MnthlyConsum,Rate,CompanyName,LoginName,Dummy1,OpeningStock,SubGroupName,WareHouseName) "
                    + "select ItemCode,ItemName,GroupName,Deptt,Minlevel,Maxlevel,ReOrder,Unit,0 StkInHand,TypeVendor,NameVendor,EmailVendor,QtyOrder,MnthlyConsum,Rate,CompanyName,LoginName,Dummy1,OpeningStock,SubGroupName,'"
                    + wh + "' from item where itemcode='" + code + "' and companyname='" + company + "'");
            }
            Database.GetExecuteNonQueryCommand("update warehouse set StkInHand = isnull(StkInHand,0) + (" + delta
                + ") where itemcode = '" + code + "' and CompanyName = '" + company + "' and WareHouseName = '" + wh + "'");
            string itemname = ProductionCommonFunction.GetItemName(itemCode);
            if (delta > 0)
                ProductionCommonFunction.WareHouseStoreinwards(itemCode, itemname, delta, DateTime.Today, comboCompanyName.Text, godown, "");
            else if (delta < 0)
                ProductionCommonFunction.WareHouseStoreoutwards(itemCode, itemname, 0 - delta, DateTime.Today, comboCompanyName.Text, godown, "");
        }


    }
}

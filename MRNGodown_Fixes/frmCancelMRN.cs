// =============================================================================
// MRN-GODOWN COPY — do not compile next to original.
// Replace frmCancelMRN.cs after review. Search tag: MRN-GODOWN
// Run StoreInwardsPayment_GodownName.sql on MaterialProcessing before this copy.
//
// RULE: cancel and uncancel must move the same book the MRN posted.
// GodownName blank or Store Department: Item.StkInHand, as today.
// Any other godown: WareHouse.StkInHand. The short-stock check uses that book.
// This form does not ask for a godown. It reads StoreInwardsPayment.GodownName.
// ROLL-MATERIAL: cancel moves those rolls off Roll Material and keeps the card. Uncancel moves them back.
// It stops if a roll has already left Roll Material.
//
// LINE MAP (this copy), every MRN-GODOWN mark:
//   317    string mrnGodown = GodownOfInward(comboInwards.Text); // MRN-GODOWN
//   327    AdjustBook(ArrItemcode[i].ToString(), 0 - cancelQty, mrnGodown); // MRN-GODOWN
//   612    string mrnGodownUncancel = GodownOfInward(comboInwards.Text); // MRN-GODOWN
//   615    AdjustBook(ArrItemcode[i].ToString(), Convert.ToDouble(ArrAccepedQty[i].ToString()), mrnGodownUncancel); // MRN-GODOWN
//   670    // MRN-GODOWN helper: reverse the book stored on StoreInwardsPayment.GodownName.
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
    public partial class frmCancelMRN : Form
    {
        filter.filterData filterData;
        public frmCancelMRN()
        {
            InitializeComponent();
            Tools.CallFunction.Form_Load(Form_Load, this.Name);
        }

        private void Form_Load()
        {
            filterData = new filter.filterData(dataGridView1);
            try
            {
                btnUnCancel.Enabled = false;
                //textYear.Text = frmDefaultVale.Year;
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    mmCommonFunction.Loadcombo(comboCompanyName, "select name from factoryinfo", Utility.MaterialConnectionString);
                    mmCommonFunction.Loadcombo(comboCategory, "select distinct(category) as category from categorymaster order by category", Utility.MaterialConnectionString);
                    if (comboMRNo.Items.Count > 0)
                        comboMRNo.SelectedIndex = 0;
                    mmCommonFunction.Loadcombo(comboBoxYear, "SELECT Yr FROM yearMaster ORDER BY Yr DESC", Utility.MaterialConnectionString);
                    if (comboBoxYear.Items.Count > 0) comboBoxYear.SelectedIndex = 0;
                    Database.Closeconnection();
                }
                comboCompanyName.Text = frmDefaultVale.CompanyName;
                comboReportType.SelectedIndex = 0;
                BindGridView();
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void frmPrintMRNwithPO_Load(object sender, EventArgs e)
        {
        }

        private void comboCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboInwards.Items.Clear();
            comboInwards.Text = "";
            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                //string strsql = ("select distinct(Srno) as Srno from storeinwardspayment where companyname = '"
                // + comboCompanyName.Text + "' and Cancel<>'Cancelled' order by srno desc");


                string strsql = "select distinct(S.Srno) as Srno from storeinwardspayment S INNER JOIN MRNCancellationRequest M ON s.SrNo=M.StoreinwardNo AND S.CompanyName=M.CompanyName " +
                    " where S.companyname = '" + comboCompanyName.Text + "' and S.Cancel<>'Cancelled' AND M.status='Approved' order by srno desc";

                mmCommonFunction.Loadcombo(comboInwards, strsql, Utility.MaterialConnectionString);
                Database.Closeconnection();
            }
            if (comboInwards.Items.Count > 0)
                comboInwards.SelectedIndex = 0;

            BindGrid();
            BindGridView();
        }

        private void comboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void BindGrid()
        {
            try
            {
                if (comboBoxYear.Text == "08-09" || comboBoxYear.Text == "09-10")
                {
                    if ((comboReportType.SelectedIndex == 0 || comboReportType.SelectedIndex == 1) &&
                     (comboCompanyName.Text.Trim() == "Plastene India Limited" || comboCompanyName.Text.Trim() == "Oswal Extrusion Limited"))
                    {
                        comboMRNo.Items.Clear();
                        comboMRNo.Text = "";
                        if (Database.OpenConnection(Utility.MaterialConnectionString))
                        {
                            string strsql = "Select S.MRNo from StoreInwardsPayment S INNER JOIN MRNCancellationRequest M ON s.SrNo=M.StoreinwardNo AND S.CompanyName=M.CompanyName where S.ReportType = '"
                                + comboReportType.Text + "' and S.yr = '" + comboBoxYear.Text
                                + "' and S.Companyname = '" + comboCompanyName.Text + "' AND Cancel<>'Cancelled' AND M.status='Approved' order by CAST(substring(S.mrno,3,6) as integer) desc";
                            mmCommonFunction.Loadcombo(comboMRNo, strsql, Utility.MaterialConnectionString);
                            Database.Closeconnection();
                        }
                        if (comboMRNo.Items.Count > 0)
                            comboMRNo.SelectedIndex = 0;

                    }
                    else
                    {

                        comboMRNo.Items.Clear();
                        comboMRNo.Text = "";
                        if (Database.OpenConnection(Utility.MaterialConnectionString))
                        {
                            string strsql = "Select S.MRNo from StoreInwardsPayment S INNER JOIN MRNCancellationRequest M ON s.SrNo=M.StoreinwardNo AND S.CompanyName=M.CompanyName "
                                + " where S.ReportType = '" + comboReportType.Text + "' and S.yr = '" + comboBoxYear.Text + "' and S.Companyname = '"
                                + comboCompanyName.Text + "' and S.Cancel<>'Cancelled' AND M.status='Approved' order by S.sysdate desc";
                            mmCommonFunction.Loadcombo(comboMRNo, strsql, Utility.MaterialConnectionString);
                            Database.Closeconnection();
                        }
                        if (comboMRNo.Items.Count > 0)
                            comboMRNo.SelectedIndex = 0;
                    }
                }
                else
                {
                    comboMRNo.Items.Clear();
                    comboMRNo.Text = "";
                    if (Database.OpenConnection(Utility.MaterialConnectionString))
                    {
                        string strsql = ("Select S.MRNo from StoreInwardsPayment S INNER JOIN MRNCancellationRequest M ON s.SrNo=M.StoreinwardNo AND S.CompanyName=M.CompanyName "
                        + " where S.Category = '"
                            + comboCategory.Text + "' and S.subcategory = '" + comboSubCategory.Text
                            + "' and S.Companyname = '" + comboCompanyName.Text + "' and S.yr = '" + comboBoxYear.Text
                            + "' and S.Cancel<>'Cancelled' AND M.status='Approved' order by S.categoryseriesno desc");
                        mmCommonFunction.Loadcombo(comboMRNo, strsql, Utility.MaterialConnectionString);
                        Database.Closeconnection();
                    }
                    if (comboMRNo.Items.Count > 0)
                        comboMRNo.SelectedIndex = 0;
                }

            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }

        }

        private void BindGridView()
        {

            if (Database.OpenConnection_Adapter(Utility.MaterialConnectionString))
            {

                //convert(decimal(10,2),rate) 'Rate',convert(decimal(10,2),amount) 'Amount'
                Database.myadapter = Database.GetAdapterCommand("select srno,partyname,mrno from storeinwardspayment where companyname = '"
                 + comboCompanyName.Text + "' and Cancel = 'Cancelled'");
                DataSet dataset1 = new DataSet();
                Database.myadapter.Fill(dataset1);

                BindingSource datasource = new BindingSource(dataset1.Tables[0], null);
                dataGridView1.DataSource = datasource;

                dataGridView1.Columns[0].Width = 200;
                dataGridView1.Columns[1].Width = 200;
                dataGridView1.Columns[2].Width = 200;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                bool flag = false;
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select * from MRNCancellationRequest where storeinwardNo='"
                        + comboInwards.Text + "' and  status='Approved'");
                    if (Database.myreader.Read())
                        flag = true;
                    Database.myreader.Close();
                    Database.Closeconnection();
                }
                Database.OpenConnection(Utility.MaterialConnectionString);
                if (flag == true)
                {
                    bool IsBillPaymentEntryDone = false;
                    DateTime MRNDate = Utility.nullDate;
                    MRNDate = Convert.ToDateTime(Database.GetExecuteNonQueryCommand_retrun("select distinct sysdate from storeinwardsPayment where SrNo='"
                        + comboInwards.Text + "' "));

                    Database.myreader = Database.GetExecuteReaderCommand("SELECT * FROM BillPaymentEntry b WHERE B.MRNno='" + comboMRNo.Text
                        + "' and MRNDate='" + MRNDate.ToString("yyyy-MM-dd") + "'");
                    if (Database.myreader.Read())
                        IsBillPaymentEntryDone = true;
                    Database.myreader.Close();

                    if (IsBillPaymentEntryDone)
                    {
                        MessageBox.Show("Billpayment Entry is already generated against this MRN.This MRN cannot be Modified");
                        return;
                    }
                    string strsql = "select COUNT(*) from ( select StoreInwardNo from PurchaseVoucher where StoreInwardNo='" + comboInwards.Text + "' and companyname='" +
                        comboCompanyName.Text + "' " + " union select inwardno from Journal where  companyname='" + comboCompanyName.Text + "' AND InwardNo='" +
                        comboInwards.Text + "') A ";
                    int reccount = (int)Database.GetExecuteNonQueryCommand_retrun(strsql);
                    if (reccount > 0)
                    {
                        MessageBox.Show("Accounting Entry is already Done.\nYou can't change MRN Entry");
                        return;
                    }

                    bool IsCancel = false;
                    Database.OpenConnection(Utility.MaterialConnectionString);
                    Database.myreader = Database.GetExecuteReaderCommand("select * from storeinwardspayment where srno = '"
                     + comboInwards.Text + "' and Cancel = 'Cancelled'");
                    if (Database.myreader.Read())
                        IsCancel = true;
                    Database.myreader.Close();

                    if (IsCancel)
                        MessageBox.Show("Following Inward No " + comboInwards.Text + " is already Cancelled");
                    else
                    {
                        DialogResult drs = MessageBox.Show("Do u really want to  Cancel Following Inward No "
                            + comboInwards.Text, "Cancel Inward No", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (drs.CompareTo(DialogResult.Yes) == 0)
                        {
                            Database.OpenConnection(Utility.MaterialConnectionString);
                            Database.BeginTransaction();

                            bool IsBillofLadingNo = false;

                            #region Check Jobwork Challan for this invoice
                            int Rec = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("select count(*) from Challan5AInward where companyname='" +
                            comboCompanyName.Text + "' and InwardNo='" + comboInwards.Text + "' "));
                            if (Rec > 0)
                            {
                                double DiffrenceAcceptedQty = 0;

                                DataTable DtDelete = Database.GetDataTable("select StoreInwards.srno,ChallanSubCode,Challan5AInward.Srno as JobInwrdSrno,Challan5AInward.AcceptedQty from StoreInwards inner join Challan5AInward on StoreInwards.SrNo=Challan5AInward.InwardNo where InwardNo = '"
                                    + comboInwards.Text + "'");
                                for (int i = 0; i <= DtDelete.Rows.Count - 1; i++)
                                {
                                    DiffrenceAcceptedQty = Convert.ToDouble(DtDelete.Rows[i]["AcceptedQty"].ToString());
                                    string challansubcode = DtDelete.Rows[i]["ChallanSubCode"].ToString();
                                    string JobInwrdSrno = DtDelete.Rows[i]["JobInwrdSrno"].ToString();

                                    Database.GetExecuteNonQueryCommand("UPDATE Despatch..ChallanItem SET PendingQty=PendingQty + " + DiffrenceAcceptedQty
                                        + " WHERE (Code+'/'+LTRIM(STR(SubCode))='" + challansubcode + "')");
                                    Database.GetExecuteNonQueryCommand("insert into Challan5AInwarddelete(companyname,sysdate,SrNO,yr,BuyerName,BuyerAddress,CombineChallanNo,totalQty,transportername,vehicalno,natureOfProcess,transId,Mrno,DescOfGoods,Unit,OrderQty,AcceptedQty,Remarks,ChallanSubCode,InwardNo) select companyname,sysdate,SrNO,yr,BuyerName,BuyerAddress,CombineChallanNo,totalQty,transportername,vehicalno,natureOfProcess,transId,Mrno,DescOfGoods,Unit,OrderQty,AcceptedQty,Remarks,ChallanSubCode,InwardNo from Challan5AInward WHERE SrNo='"
                                        + JobInwrdSrno + "' and ChallanSubCode='" + challansubcode + "'");
                                    string query = "Delete from  MaterialProcessing..Challan5AInward WHERE SrNo='" + JobInwrdSrno + "' and ChallanSubCode='" + challansubcode + "'";
                                    Database.GetExecuteNonQueryCommand(query);
                                    Database.OpenConnection(Utility.MaterialConnectionString);
                                }

                                //Database.myreader = Database.GetExecuteReaderCommand("select StoreInwards.srno,ChallanSubCode,Challan5AInward.Srno as JobInwrdSrno,StoreInwards.AcceptedQty from StoreInwards inner join Challan5AInward on StoreInwards.SrNo=Challan5AInward.InwardNo where InwardNo = '"
                                //    + comboInwards.Text + "'");
                                //while (Database.myreader.Read())
                                //{
                                //    DiffrenceAcceptedQty = Convert.ToDouble(Database.myreader["AcceptedQty"].ToString());
                                //    string challansubcode = Database.myreader["ChallanSubCode"].ToString();
                                //    string JobInwrdSrno = Database.myreader["JobInwrdSrno"].ToString();

                                //    Database.GetExecuteNonQueryCommand("UPDATE Despatch..ChallanItem SET PendingQty=PendingQty + " + DiffrenceAcceptedQty
                                //        + " WHERE (Code+'/'+LTRIM(STR(SubCode))='" + challansubcode + "')");
                                //    Database.GetExecuteNonQueryCommand("insert into Challan5AInwarddelete(companyname,sysdate,SrNO,yr,BuyerName,BuyerAddress,CombineChallanNo,totalQty,transportername,vehicalno,natureOfProcess,transId,Mrno,DescOfGoods,Unit,OrderQty,AcceptedQty,Remarks,ChallanSubCode,InwardNo) select companyname,sysdate,SrNO,yr,BuyerName,BuyerAddress,CombineChallanNo,totalQty,transportername,vehicalno,natureOfProcess,transId,Mrno,DescOfGoods,Unit,OrderQty,AcceptedQty,Remarks,ChallanSubCode,InwardNo from Challan5AInward WHERE SrNo='"
                                //        + JobInwrdSrno + "' and ChallanSubCode='" + challansubcode + "'");
                                //    string query = "Delete from  MaterialProcessing..Challan5AInward WHERE SrNo='" + JobInwrdSrno + "' and ChallanSubCode='" + challansubcode + "'";
                                //    Database.GetExecuteNonQueryCommand(query);
                                //    Database.OpenConnection(Utility.MaterialConnectionString);
                                //}
                                Database.myreader.Close();
                            }
                            #endregion
                            ArrayList ArrItemcode = new ArrayList();
                            ArrayList ArrAccepedQty = new ArrayList();
                            ArrayList ArrPONo = new ArrayList();
                            ArrayList ArrIndentSubcode = new ArrayList();
                            ArrayList Arrpurchasetransid = new ArrayList();

                            Database.myreader = Database.GetExecuteReaderCommand("select Itemcode,AcceptedQty,Pono,IndentSubcode,purchasetransid from StoreInwards where srno = '"
                                + comboInwards.Text + "'");
                            while (Database.myreader.Read())
                            {
                                ArrItemcode.Add(Database.myreader[0].ToString());
                                ArrAccepedQty.Add(Database.myreader[1].ToString());
                                ArrPONo.Add(Database.myreader[2].ToString());
                                ArrIndentSubcode.Add(Database.myreader[3].ToString());
                                Arrpurchasetransid.Add(Database.myreader[4].ToString());

                            }
                            Database.myreader.Close();

                            Database.myreader = Database.GetExecuteReaderCommand("select * from storeinwardspayment where BillofLadingNumber != '' and srno = '"
                             + comboInwards.Text + "'");
                            if (Database.myreader.Read())
                                IsBillofLadingNo = true;
                            Database.myreader.Close();


                            string mrnGodown = GodownOfInward(comboInwards.Text); // MRN-GODOWN
                            if (!MrnRollMaterial.ReleaseSaved(comboInwards.Text, false)) // ROLL-MATERIAL
                            {
                                Database.RollBackTransaction();
                                return;
                            }
                            for (int i = 0; i < ArrItemcode.Count; i++)
                            {
                                double cancelQty = Convert.ToDouble(ArrAccepedQty[i].ToString());
                                if (BookOnHand(ArrItemcode[i].ToString(), mrnGodown) - cancelQty < 0)
                                {
                                    Database.RollBackTransaction();
                                    MessageBox.Show("Cannot cancel MRN while Stock-in-hand less then Accepted Qty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                AdjustBook(ArrItemcode[i].ToString(), 0 - cancelQty, mrnGodown); // MRN-GODOWN

                                if (IsBillofLadingNo == true)
                                {
                                    Database.GetExecuteNonQueryCommand("update purchaseinvoiceitem set BalanceQty = BalanceQty + "
                                           + Convert.ToDouble(ArrAccepedQty[i].ToString())
                                      + " where orderno = '" + ArrPONo[i].ToString() + "' and itemcode  = '"
                                      + ArrItemcode[i].ToString().Replace("'", "''") + "'");
                                }
                            }

                            if (!IsBillofLadingNo)
                            {
                                bool IsNoNeedToUpdatePO = false;
                                if (ArrPONo[0].ToString() == "No PO")
                                    IsNoNeedToUpdatePO = true;

                                if (IsNoNeedToUpdatePO == false)
                                {

                                    for (int j = 0; j < ArrIndentSubcode.Count; j++)
                                    {
                                        if (ArrIndentSubcode[j].ToString() == "No Subcode" || ArrIndentSubcode[j].ToString() == "")
                                            Database.GetExecuteNonQueryCommand("update finalQuotation set pendingQty = pendingQty + "
                                                + Convert.ToDouble(ArrAccepedQty[j].ToString())
                                                + "where purchasecode = '" + ArrPONo[j].ToString()
                                                + "' and Itemcode  = '"
                                                + ArrItemcode[j].ToString().Replace("'", "''") + "' and transid=" + Arrpurchasetransid[j].ToString() + "");
                                        else
                                            Database.GetExecuteNonQueryCommand("update finalQuotation set pendingQty = pendingQty + "
                                                + Convert.ToDouble(ArrAccepedQty[j].ToString())
                                                + "where purchasecode = '" + ArrPONo[j].ToString()
                                                + "' and subcode  = '" + ArrIndentSubcode[j].ToString().Replace("'", "''") + "'");

                                    }
                                }
                            }
                            #region Release Jobwork Ann. once MRn Cancelled. 01.May.2021
                            DataTable dt = Database.GetDataTable("select * from StoreInwards where srno='" + comboInwards.Text + "'");
                            for (int i = 0; i <= dt.Rows.Count - 1; i++)
                            {
                                string Chllanno = Convert.ToString(dt.Rows[i]["storecode"]);
                                if (Chllanno.Length > 0)
                                {
                                    Database.GetExecuteNonQueryCommand("update StoreInwards set storecode='" + Chllanno + "'_Cancelled  where srno = '"
                                    + comboInwards.Text + "' and storecode='" + Chllanno + "'");
                                }
                            }
                            #endregion
                            #region delete Purchase Voucher Entry if P.V. Entry found. 08.01.2022
                            if (Database.OpenConnection(Utility.MaterialConnectionString))
                            {
                                #region check with PurchaseVoucher Done
                                int PurEntry = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("Select count(*) from purchasevoucher where storeinwardno = '"
                                + comboInwards.Text + "' and companyname='" + comboCompanyName.Text + "' and yr='" + comboBoxYear.Text + "'"));

                                if (PurEntry > 0)
                                {
                                    Database.GetExecuteNonQueryCommand("insert into PurchaseVoucher_delete select * from purchasevoucher where storeinwardno = '"
                                   + comboInwards.Text + "' and companyname='" + comboCompanyName.Text + "' and yr='" + comboBoxYear.Text + "'");
                                    Database.GetExecuteNonQueryCommand("insert into purchasevoucheritem_delete select * from purchasevoucheritem where storeinwardno = '"
                                        + comboInwards.Text + "' and companyname='" + comboCompanyName.Text + "' and yr='" + comboBoxYear.Text + "'");
                                    Database.GetExecuteNonQueryCommand("insert into purchasevouchertax_delete select * from purchasevouchertax where storeinwardno = '"
                                        + comboInwards.Text + "' and TypeTransaction = 'Store Inwards' and companyname='" + comboCompanyName.Text + "' and yr='"
                                        + comboBoxYear.Text + "'");
                                    Database.GetExecuteNonQueryCommand("insert into PurchaseVoucherREF_delete select * from  PurchaseVoucherREF where storeinwardno = '"
                                        + comboInwards.Text + "' and companyname='" + comboCompanyName.Text + "' and yr='" + comboBoxYear.Text + "'");


                                    // delete from cost center entries
                                    Database.GetExecuteNonQueryCommand(string.Format(@"delete from cce from CostCenterEntries cce inner join PurchaseVoucher pv on "
                                        + " pv.transId=cce.Srno where cce.VoucherType='Purchase' "
                                        + "and pv.StoreInwardNo='{0}' and pv.companyname='{1}' and pv.yr='{2}'", comboInwards.Text, comboCompanyName.Text, comboBoxYear.Text));

                                    Database.GetExecuteNonQueryCommand("Delete from purchasevoucher where storeinwardno = '"
                                    + comboInwards.Text + "' and companyname='" + comboCompanyName.Text + "' and yr='" + comboBoxYear.Text + "'");
                                    Database.GetExecuteNonQueryCommand("Delete from purchasevoucheritem where storeinwardno = '"
                                        + comboInwards.Text + "' and companyname='" + comboCompanyName.Text + "' and yr='" + comboBoxYear.Text + "'");
                                    Database.GetExecuteNonQueryCommand("Delete from purchasevouchertax where storeinwardno = '"
                                        + comboInwards.Text + "' and TypeTransaction = 'Store Inwards' and companyname='" + comboCompanyName.Text + "' and yr='"
                                        + comboBoxYear.Text + "'");
                                    Database.GetExecuteNonQueryCommand("Delete from PurchaseVoucherREF where storeinwardno = '"
                                      + comboInwards.Text + "'  and companyname='" + comboCompanyName.Text + "' and yr='" + comboBoxYear.Text + "'");
                                    AccountCommonFunction.SaveUserLog("Delete", string.Format("Purchase Voucher {0} is deleted for {1} in {2} while cancelling MRN Entry",
                                        comboInwards.Text, comboCompanyName.Text, comboBoxYear.Text));
                                }
                                #endregion
                                #region Check with JV Entry
                                DataTable DtJV = Database.GetDataTable("Select * from Journal where InwardNo = '"
                                + comboInwards.Text + "' and companyname='" + comboCompanyName.Text + "' and yr='" + comboBoxYear.Text + "'");
                                for (int i = 0; i <= DtJV.Rows.Count - 1; i++)
                                {
                                    string JournalNo = Convert.ToString(DtJV.Rows[i]["JournalNo"]);
                                    string CompanyName = comboCompanyName.Text;
                                    string Year = comboBoxYear.Text;
                                    Database.GetExecuteNonQueryCommand(string.Format("INSERT INTO journal_delete SELECT * FROM Journal WHERE journalno={0} AND companyname='{1}' and yr='{2}'", JournalNo, CompanyName, Year));
                                    Database.GetExecuteNonQueryCommand(string.Format("INSERT INTO Journalitem_delete SELECT * FROM Journalitem WHERE journalno={0} AND companyname='{1}' and yr='{2}'", JournalNo, CompanyName, Year));
                                    Database.GetExecuteNonQueryCommand(string.Format("DELETE cce FROM CostCenterEntries cce INNER JOIN Journal j on cce.srno=j.transid WHERE cce.VoucherType='Journal' AND " +
                                        " j.journalno={0} AND j.companyname='{1}' AND j.yr='{2}'", JournalNo, CompanyName, Year));
                                    Database.GetExecuteNonQueryCommand(string.Format("DELETE FROM Journal WHERE journalno={0} AND companyname='{1}' AND yr='{2}'", JournalNo, CompanyName, Year));
                                    Database.GetExecuteNonQueryCommand(string.Format("DELETE FROM Journalitem WHERE journalno={0} AND companyname='{1}' AND yr='{2}'", JournalNo, CompanyName, Year));
                                    Database.GetExecuteNonQueryCommand(string.Format("DELETE FROM JournalInventory WHERE journalno={0} AND companyname='{1}' AND yr='{2}'", JournalNo, CompanyName, Year));

                                }
                                #endregion
                            }
                            #endregion
                            Database.GetExecuteNonQueryCommand("update storeinwardspayment set  Cancel = 'Cancelled' where srno = '" + comboInwards.Text + "'");
                            Database.CommitTransaction();
                            Database.Closeconnection();
                            Utility.UserInformation("Cancel ", FrmMain.UserName, "MRN No " + comboMRNo.Text + " is Cancelled for the Inward No " + comboInwards.Text + " ");
                            MessageBox.Show("Inwards No " + comboInwards.Text + " is  Cancelled");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please make request for cancellation.! Or Either your cancellation is in process.!");
                }
            }
            catch (Exception ex)
            {
                Database.RollBackTransaction();
                ErrorMessageBox.Show(ex);
            }
            finally
            {
                button1.Enabled = true;
                Cursor = Cursors.Arrow;
            }

            BindGridView();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string InwardsNo = "";

            comboPONo.Items.Clear();
            comboPONo.Text = "";
            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                string strsql = ("select Distinct(PONo) from vw_storeinwards where PONo != 'No PO' and MrNo = '"
                 + comboMRNo.Text + "' and yr = '" + comboBoxYear.Text + "' and companyname = '"
                 + comboCompanyName.Text + "'");
                mmCommonFunction.Loadcombo(comboPONo, strsql, Utility.MaterialConnectionString);

                Database.myreader = Database.GetExecuteReaderCommand("select srno from vw_storeinwards where MrNo = '"
                + comboMRNo.Text + "' and yr = '" + comboBoxYear.Text + "' and companyname = '"
                + comboCompanyName.Text + "'");
                while (Database.myreader.Read())
                    InwardsNo = Database.myreader[0].ToString();
                Database.myreader.Close();

                Database.Closeconnection();
            }
            if (comboPONo.Items.Count > 0)
                comboPONo.SelectedIndex = 0;

            comboInwards.Text = InwardsNo;
        }

        private void comboPONo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboSubCategory.Items.Clear();
            comboSubCategory.Text = "";

            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                string strsql = ("select distinct(subcategory) from categorymaster where category = '" +
                    comboCategory.Text + "' order by subcategory");
                mmCommonFunction.Loadcombo(comboSubCategory, strsql, Utility.MaterialConnectionString);
                Database.Closeconnection();
            }
            if (comboSubCategory.Items.Count > 0)
                comboSubCategory.SelectedIndex = 0;

        }

        private void comboSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void comboInwards_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = "";
            string subcategory = "";
            string mrno = "";


            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                Database.myreader = Database.GetExecuteReaderCommand("select  category,subcategory,mrno,reporttype,yr from storeinwardspayment where srno = '"
                 + comboInwards.Text + "'");
                if (Database.myreader.Read())
                {
                    category = Database.myreader[0].ToString();
                    subcategory = Database.myreader[1].ToString();
                    mrno = Database.myreader[2].ToString();
                    //        ReportType = Database.myreader[3].ToString();
                    comboBoxYear.Text = Database.myreader[4].ToString();
                }
                Database.myreader.Close();
            }
            //comboReportType.Text = ReportType;
            comboCategory.Text = category;
            comboSubCategory.Text = subcategory;
            comboMRNo.Text = mrno;

        }

        private void btnUnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Database.OpenConnection(Utility.MaterialConnectionString);
                Database.BeginTransaction();
                bool IsBillofLadingNo = false;
                ArrayList ArrItemcode = new ArrayList();
                ArrayList ArrAccepedQty = new ArrayList();
                ArrayList ArrPONo = new ArrayList();
                ArrayList ArrIndentSubcode = new ArrayList();
                ArrayList Arrpurchasetransid = new ArrayList();
                bool IsCancel = false;
                Database.myreader = Database.GetExecuteReaderCommand("select * from storeinwardspayment where srno = '"
                 + comboInwards.Text + "' and Cancel = ''");
                if (Database.myreader.Read())
                    IsCancel = true;
                Database.myreader.Close();

                if (IsCancel)
                    MessageBox.Show("Following Inward No " + comboInwards.Text + " is already UnCancelled");
                else
                {
                    string BILLNO = "";
                    string partyname = "";
                    bool isalready = false;
                    Database.myreader = Database.GetExecuteReaderCommand("select * from storeinwardspayment where srno = '"
                 + comboInwards.Text + "'  ");
                    if (Database.myreader.Read())
                    {
                        BILLNO = Database.myreader["BillNo"].ToString();
                        partyname = Database.myreader["PartyName"].ToString();
                    }
                    Database.myreader.Close();

                    Database.myreader = Database.GetExecuteReaderCommand("select * from storeinwardspayment where partyname = '"
                    + partyname + "' and BillNO = '" + BILLNO + "' and cancel = '' and yr = '" + comboBoxYear.Text + "'");
                    if (Database.myreader.Read())
                    {
                        isalready = true;
                    }
                    Database.myreader.Close();

                    if (isalready)
                    {
                        MessageBox.Show("You cant Uncancel as already BILL no is inwarded in other MRN");
                    }
                    else
                    {
                        Database.myreader = Database.GetExecuteReaderCommand("select Itemcode,AcceptedQty,Pono,IndentSubcode,purchasetransid from StoreInwards where srno = '"
                            + comboInwards.Text + "'");
                        while (Database.myreader.Read())
                        {
                            ArrItemcode.Add(Database.myreader[0].ToString());
                            ArrAccepedQty.Add(Database.myreader[1].ToString());
                            ArrPONo.Add(Database.myreader[2].ToString());
                            ArrIndentSubcode.Add(Database.myreader[3].ToString());
                            Arrpurchasetransid.Add(Database.myreader[4].ToString());
                        }
                        Database.myreader.Close();

                        Database.myreader = Database.GetExecuteReaderCommand("select * from storeinwardspayment where BillofLadingNumber != '' and srno = '"
                         + comboInwards.Text + "'");
                        if (Database.myreader.Read())
                            IsBillofLadingNo = true;
                        Database.myreader.Close();


                        string mrnGodownUncancel = GodownOfInward(comboInwards.Text); // MRN-GODOWN
                        if (!MrnRollMaterial.RestoreSaved(comboInwards.Text)) // ROLL-MATERIAL
                        {
                            Database.RollBackTransaction();
                            return;
                        }
                        for (int i = 0; i < ArrItemcode.Count; i++)
                        {
                            AdjustBook(ArrItemcode[i].ToString(), Convert.ToDouble(ArrAccepedQty[i].ToString()), mrnGodownUncancel); // MRN-GODOWN

                            if (IsBillofLadingNo == true)
                            {
                                Database.GetExecuteNonQueryCommand("update purchaseinvoiceitem set BalanceQty = BalanceQty - "
                                       + Convert.ToDouble(ArrAccepedQty[i].ToString())
                                  + " where orderno = '" + ArrPONo[i].ToString() + "' and  itemcode  = '"
                                  + ArrItemcode[i].ToString().Replace("'", "''") + "'");
                            }
                        }

                        if (!IsBillofLadingNo)
                        {
                            bool IsNoNeedToUpdatePO = false;
                            if (ArrPONo[0].ToString() == "No PO")
                                IsNoNeedToUpdatePO = true;

                            if (IsNoNeedToUpdatePO == false)
                            {

                                for (int j = 0; j < ArrIndentSubcode.Count; j++)
                                {
                                    if (ArrIndentSubcode[j].ToString() == "No Subcode" || ArrIndentSubcode[j].ToString() == "")
                                        Database.GetExecuteNonQueryCommand("update finalQuotation set pendingQty = pendingQty - "
                                            + Convert.ToDouble(ArrAccepedQty[j].ToString())
                                            + "where purchasecode = '" + ArrPONo[j].ToString()
                                            + "' and transid=" + Arrpurchasetransid[j].ToString() + " and  Itemcode  = '" + ArrItemcode[j].ToString().Replace("'", "''") + "' ");
                                    else
                                        Database.GetExecuteNonQueryCommand("update finalQuotation set pendingQty = pendingQty - "
                                            + Convert.ToDouble(ArrAccepedQty[j].ToString())
                                            + "where purchasecode = '" + ArrPONo[j].ToString()
                                            + "' and subcode  = '" + ArrIndentSubcode[j].ToString().Replace("'", "''") + "'");

                                }
                            }
                        }
                        if (Database.GetExecuteNonQueryCommand("update storeinwardspayment set "
                           + " Cancel = '' where srno = '" + comboInwards.Text + "'"))
                            MessageBox.Show("Cancel Inwards No " + comboInwards.Text + " is uncancelled");
                        Database.CommitTransaction();
                        Database.Closeconnection();

                        Utility.UserInformation("UnCancel ", FrmMain.UserName, "MRN No " + comboMRNo.Text + " is UnCancelled for the Inward No " + comboInwards.Text + " ");
                        BindGridView();
                    }
                }
            }
            catch (Exception ex)
            {
                Database.RollBackTransaction();
                ErrorMessageBox.Show(ex);
            }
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

        private void dataGridView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            comboInwards.Text = Convert.ToString(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value);
            btnUnCancel.Enabled = true;
        }
    }
}

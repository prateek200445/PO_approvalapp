// =============================================================================
// INVOICE-RULE COPY — do not compile next to original.
// Replace FrmFIBCDespatchEntry.cs after review. Search tag: INVOICE-RULE
// THIS is the live FIBC Despatch Entry (not FrmFIBCBailingForDespatch).
// After packing-list save: minus the order's bag item from FIBC Bag Godown, plus that same bag on Despatch. FIBC WIP is not touched.
//
// LINE MAP (this copy):
//   bag item comes from MarketingInvItem for the bail's marketing order
//   after save: minus FIBC Bag Godown (bag item), plus Despatch (same bag item)
//   helper InvoiceRule_MoveBagToDespatch
// =============================================================================
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DataGridViewAutoFilter;

namespace ERP
{
    public partial class FrmFIBCDespatchEntry : Form
    {
        bool isdoubleclick = false;
        public int transid = 0;
        string partyName = string.Empty;
        private DataTable dtBailingDtl;
        private filter.filterData filterData;
        private DataTable dtOrderMaster;
        public FrmFIBCDespatchEntry()
        {
            InitializeComponent();
            Form_Load("");
        }
        public FrmFIBCDespatchEntry(string partyName)
        {
            InitializeComponent();
            Form_Load(partyName);
        }
        private void Form_Load(string param)
        {
            BtnUpdate.Enabled = false;
            BtnDelete.Enabled = false;
            BtnSave.Enabled = true;

            partyName = param;
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            //dateTimePicker1.CustomFormat = "MM/dd/yyyy";
            dateTimePicker1.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();
            dateTimePicker1.MaxDate = DateTime.Now;
            dateTimePicker1.MinDate = ProductionCommonFunction.ERPBackDateSettings();


            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();
            dateTimePicker2.MaxDate = DateTime.Now;

            filterData = new filter.filterData(dataGridView1);

            comboCompanyName.DataSource = ProductionCommonFunction.GetCompanyList();
            comboCompanyName.DisplayMember = ProductionCommonVariables.FieldName.CompanyName;
            comboCompanyName.ValueMember = ProductionCommonVariables.FieldName.CompanyId;


            comboCompanyName.Text = frmDefaultVale.CompanyName;
            comboInternalCompny.DataSource = ProductionCommonFunction.GetInternalVendor();
            comboInternalCompny.DisplayMember = "firmname";
            comboInternalCompny.ValueMember = "firmname";

            BindGrid();
            fillData();
        }

        private void FrmFIBCDespatchEntry_Load(object sender, EventArgs e)
        {
        }
        void fillData()
        {
            DataTable dt2 = new DataTable();

            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {

                Database.myreader = Database.GetExecuteReaderCommand(" Exec sp_Prod_DispatchBail N'" + comboCompanyName.Text + "','" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "'");

                dt2.Load(Database.myreader);
                dtBailingDtl = dt2.Copy();
                DataTable dt = new DataTable();
                dt = dt2.DefaultView.ToTable(true, "partyname").Copy();
                comboPartyName.DataSource = dt.Copy();
                comboPartyName.DisplayMember = "partyname";
                comboPartyName.ValueMember = "partyname";
                if (comboPartyName.Items.Count > 0 && partyName.Length > 0)
                    comboPartyName.Text = partyName;
                else
                    comboPartyName.SelectedIndex = -1;

                comboPartyName1.Items.Clear();
                comboPartyName1.Text = "";
                for (int i = 0; i <= dt.Rows.Count - 1; i++)
                {
                    comboPartyName1.Items.Add(dt.Rows[i]["partyname"].ToString());
                }
                dt.Dispose();

                dt2.Dispose();
            }
        }

        private void BtnInit_Click(object sender, EventArgs e)
        {
            Form_Load("");
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();
            dateTimePicker1.MinDate = ProductionCommonFunction.ERPBackDateSettings();
            dateTimePicker1.MaxDate = DateTime.Now;
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker1.Enabled = true;
            btnload.Visible = false;
            btnRefresh.Visible = false;
            txtInvNo.Text = "";
            txtRemarks.Text = "";
            txtVehicleNumber.Text = "";
            txtExciseNo.Text = "";
            TxtContainer.Text = "";
            TxtColor.Text = "";
            comboPartyName1.Text = "";
            comboPartyName1.Visible = true;
            TxtPackingList.Text = "";
            txtExciseNo.Text = "";
            txtExciseNo.Enabled = true;
            TxtTotalPcs.Text = "";
            TxtTotalNetwt.Text = "";
            TxtPackingList.Text = "";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bool isValid = true;

                string internalcompanyname = "";
                if (txtInvNo.Text.Trim().Length == 0)
                {
                    isValid = false;
                    MessageBox.Show("Please write Invoice Number.");
                    return;
                }

                {
                    double dblcnt = Utility.SafeConvertToDouble(Database.GetExecuteNonQueryCommand_retrun("select count(*) from FIBCDespatch where CompanyName='" +
                        comboCompanyName.Text + "' and InvNo='" + txtInvNo.Text + "' and sysdate between '" + AccountCommonFunction.FinancialYearStart().ToString("yyyy-MM-dd") + "' and getdate()"));
                    if (dblcnt > 0)
                    {
                        isValid = false;
                        txtInvNo.Text = "";
                        MessageBox.Show("Invoice Number already exists.");
                        return;
                    }
                }
                //Check for Consumption for bail Entry 
                if (isValid == true)
                {
                    bool isentry = false;
                    DialogResult drs;

                    for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                    {
                        if ((bool)dataGridView1.Rows[i].Cells["Column1"].FormattedValue == true)
                        {
                            isentry = true;
                            break;

                        }
                    }
                    if (!isentry)
                    {
                        MessageBox.Show("Please select any Row for Despatch");
                        return;
                    }
                    isentry = false;

                    if (checkBox1.Checked)
                    {
                        internalcompanyname = comboInternalCompny.Text;

                        drs = MessageBox.Show("Do you want to save Despatch entry to " + internalcompanyname + " ?"
                              , "Despatch Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    }
                    else
                    {
                        drs = MessageBox.Show("Do you want to save Despatch entry ?"
                                , "Despatch Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    }
                    bool blnStarttran = false;
                    Dictionary<string, double> bagKg = new Dictionary<string, double>();
                    if (drs.CompareTo(DialogResult.Yes) == 0)
                    {
                        for (int i = 0; i <= dataGridView1.Rows.Count - 1; i++)
                        {
                            if ((bool)dataGridView1.Rows[i].Cells[Column1.Index].FormattedValue == true)
                            {
                                string marketingOrdNo = Convert.ToString(dataGridView1[MarketingOrdNo.Index, i].FormattedValue);
                                string bagItem = InvoiceRule_BagItemCode(marketingOrdNo);
                                if (bagItem == "")
                                {
                                    MessageBox.Show("Bag item was not found for order " + marketingOrdNo + ".");
                                    return;
                                }
                                double bailWt = Utility.SafeConvertToDouble(dataGridView1[BailWt.Index, i].FormattedValue);
                                if (bagKg.ContainsKey(bagItem))
                                    bagKg[bagItem] += bailWt;
                                else
                                    bagKg[bagItem] = bailWt;
                            }
                        }
                    }
                    if (drs.CompareTo(DialogResult.Yes) == 0)
                    {
                        string PackingListNo = "";
                        TxtPackingList.Text = "";

                        if (Database.OpenConnection(Utility.MaterialConnectionString))
                        {
                            Database.BeginTransaction();

                            PackingListNo = ProductionCommonFunction.GeneratePackingListInvno(comboCompanyName.Text); //by Raj 08.12.2021 due to generated same Number if not in begin tran re-chek for PackingListno
                            TxtPackingList.Text = PackingListNo;
                            blnStarttran = true;
                            double inttxtExciseNo = Utility.SafeConvertToDouble(txtExciseNo.Text);
                            if (inttxtExciseNo == 0)
                                inttxtExciseNo = 1;
                            for (int i = 0; i <= dataGridView1.Rows.Count - 1; i++)
                            {
                                if ((bool)dataGridView1.Rows[i].Cells[Column1.Index].FormattedValue == true)
                                {
                                    if (Database.GetExecuteNonQueryCommand("insert into FIBCDespatch (CompanyName,sysdate,PartyName,PONO,Qty,Wt,BailNo,loginName,InvNo,Remarks,vVehicleNo,ReceivingCompany,ExciseNo,PrintLable,Color,ContainerNo,PACKINGLISTNO,BailCoverWt) values('"
                                        + comboCompanyName.Text + "' , '" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "','"
                                        + dataGridView1[colPartyName.Index, i].FormattedValue + "','" + dataGridView1[BuyerOrdNo.Index, i].FormattedValue + "','"
                                        + dataGridView1[BailPcs.Index, i].FormattedValue + "' ,'" + dataGridView1[BailWt.Index, i].FormattedValue + "' ,'"
                                        + dataGridView1[BailNo.Index, i].FormattedValue + "','" + FrmMain.UserName + "','" + txtInvNo.Text + "','" + txtRemarks.Text + "','" + txtVehicleNumber.Text
                                        + "','" + internalcompanyname + "'," + inttxtExciseNo + ",'"
                                        + Convert.ToString(dataGridView1.Rows[i].Cells[colPrintLabel.Index].Value) + "','"
                                        + Convert.ToString(dataGridView1.Rows[i].Cells[colColor.Index].Value) + "','" + TxtContainer.Text + "','" + PackingListNo + "',"
                                        + Utility.SafeConvertToDouble(Convert.ToString(dataGridView1.Rows[i].Cells[ColCoverWt.Index].Value)) + ")"))
                                    {
                                        isentry = true;
                                        Database.GetExecuteNonQueryCommand("UPDATE FIBCBailingEntry SET  PalatWt=" +
                                            Utility.SafeConvertToDouble(dataGridView1.Rows[i].Cells[PalatWt.Index].Value) + " WHERE TransId=" +
                                            Utility.SafeConvertToDouble(dataGridView1.Rows[i].Cells[ColTransId.Index].Value) + " AND CompanyName='" + comboCompanyName.Text + "'");
                                    }
                                    //inttxtExciseNo++;
                                }
                            }
                            #region Assign Exciceno after done entry
                            inttxtExciseNo = Utility.SafeConvertToDouble(txtExciseNo.Text);
                            string strsql = "SELECT * FROM FIBCDespatch WHERE     (PACKINGLISTNO = '" + PackingListNo + "') order by CompanyName,PONO,BailNo";
                            Database.myadapter = Database.GetAdapterCommand(strsql);
                            DataSet dataset1 = new DataSet();
                            Database.myadapter.Fill(dataset1, "FIBCDespatch");
                            for (int i = 0; i <= dataset1.Tables[0].Rows.Count - 1; i++)
                            {
                                Database.GetExecuteNonQueryCommand_retrun("update FIBCDespatch set ExciseNo= " + inttxtExciseNo + " where transid=" +
                                    Utility.SafeConvertToDouble(dataset1.Tables[0].Rows[i][ColTransId.Index].ToString()));
                                inttxtExciseNo++;

                            }
                            #endregion

                            // INVOICE-RULE: the order's bag leaves FIBC Bag Godown and sits on Despatch. FIBC WIP is not touched.
                            if (isentry)
                            {
                                foreach (KeyValuePair<string, double> bag in bagKg)
                                    InvoiceRule_MoveBagToDespatch(comboCompanyName.Text, "FIBC Bag Godown", bag.Key, bag.Value);
                            }
                        }
                        if (isentry)
                        {
                            Database.CommitTransaction();
                            dataGridView1.DataSource = null;
                            Utility.UserInformation("Save ", "FIBC Desptach Entry " + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "is Saved for companyname " + comboCompanyName.Text);
                            MessageBox.Show("FIBC Despatch Entry Saved Succesfully");
                        }
                        if (!isentry && blnStarttran)
                        {
                            Database.CommitTransaction();
                        }
                        string partyName = comboPartyName.Text;
                        Form_Load("");
                        comboPartyName.Text = partyName;


                        /// to allocate marteking order in freezing table
                        Database.OpenConnection(Utility.MaterialConnectionString);
                        for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                        {

                            bool isfreeze = false;
                            Database.myreader = Database.GetExecuteReaderCommand("select * from vw_marketingorderstatus where pono = '" +
                                 dataGridView1["BuyerOrdNo", i].FormattedValue + "' and companyname ='"
                                 + comboCompanyName.Text + "' and orderqty-dispatchqty <= 0");
                            if (Database.myreader.Read())
                                isfreeze = true;
                            Database.myreader.Close();
                            if (isfreeze)
                            {
                                string marketinginvno = "";
                                Database.myreader = Database.GetExecuteReaderCommand("select MarketingInvNo from Despatch..Vw_MarketingInvoice where BuyerOrderNo = '"
                                    + dataGridView1["BuyerOrdNo", i].FormattedValue + "' and companyname ='"
                                   + comboCompanyName.Text + "'");
                                if (Database.myreader.Read())
                                    marketinginvno = Database.myreader[0].ToString();
                                Database.myreader.Close();

                                bool isalreadyfreeze = false;
                                Database.myreader = Database.GetExecuteReaderCommand("select MarketingInvNo from Despatch..FreezeMarketingOrder where OrderNo = '"
                                    + dataGridView1["BuyerOrdNo", i].FormattedValue + "' and companyname ='"
                                   + comboCompanyName.Text + "'");
                                if (Database.myreader.Read())
                                    isalreadyfreeze = true;
                                Database.myreader.Close();

                                if (marketinginvno != "" && isalreadyfreeze == false)
                                    Database.GetExecuteNonQueryCommand("insert into Despatch..FreezeMarketingOrder(orderno,sysdate,companyname) values ('" +
                                       marketinginvno + "',getdate(),'" + comboCompanyName.Text + "')");

                            }

                        }

                        dataGridView1.Rows.Clear();

                        DataTable dtTmp = new DataTable();
                        dtBailingDtl.DefaultView.RowFilter = "PartyName='" + partyName + "' ";
                        dtTmp = dtBailingDtl.DefaultView.ToTable(true);

                        for (int i = 0; i < dtTmp.Rows.Count; i++)
                        {
                            dataGridView1.Rows.Add(
                                false,
                                ((DateTime)dtTmp.Rows[i]["SysDate"]).ToString("MM/dd/yyyy"),
                                Convert.ToString(dtTmp.Rows[i]["PartyName"]),
                                Convert.ToString(dtTmp.Rows[i]["MarketingOrdNo"]),
                                Convert.ToString(dtTmp.Rows[i]["BuyerOrdNo"]),
                                Convert.ToString(dtTmp.Rows[i]["BailNo"]),
                                Convert.ToString(dtTmp.Rows[i]["BailPcs"]),
                                Convert.ToString(dtTmp.Rows[i]["BailWt"]),
                                Convert.ToString(dtTmp.Rows[i]["PalatWt"]),
                                Convert.ToString(dtTmp.Rows[i]["transId"])
                                );
                        }
                        //dataGridView1.DataSource = dtTmp.Copy();
                        for (int i = 0; i <= dataGridView1.Columns.Count - 1; i++)
                        {
                            if (i != 0)
                            {
                                // dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                                //dataGridView1.Columns[i].Resizable = DataGridViewAutoSizeColumnMode.;
                                ERP.FormatStyle.RowReadOnly(dataGridView1.Columns[i], true);
                            }
                        }
                        txtInvNo.Text = "";
                        txtRemarks.Text = "";
                        txtVehicleNumber.Text = "";
                        txtExciseNo.Text = "";
                        TxtContainer.Text = "";
                        TxtColor.Text = "";
                        TxtTotalPcs.Text = "";
                        TxtTotalNetwt.Text = "";
                        TxtPackingList.Text = "";
                        //Form_Load("");
                        //BindGrid();

                        //fillData();
                    }
                }
            }

            catch (Exception ex)
            {
                Database.RollBackTransaction();
                ErrorMessageBox.Show(ex);
            }
        }
        private void BindGrid()
        {
            if (Database.OpenConnection_Adapter(Utility.MaterialConnectionString))
            {
                Database.myadapter = Database.GetAdapterCommand("select TOP 100 * from FIBCDespatch where companyname = '"
                    + comboCompanyName.Text + "'   order by transid desc");
                DataSet dataset1 = new DataSet();
                Database.myadapter.Fill(dataset1, "FIBCDespatch");

                BindingSource datasource = new BindingSource(dataset1.Tables[0], null);
                dataGridView2.DataSource = datasource;


            }

        }

        private void dataGridView2_DoubleClick(object sender, EventArgs e)
        {
            dateTimePicker1.MaxDate = DateTimePicker.MaximumDateTime;
            dateTimePicker1.MinDate = DateTimePicker.MinimumDateTime;

            isdoubleclick = true;
            BtnUpdate.Enabled = true;
            BtnDelete.Enabled = true;
            BtnSave.Enabled = false;
            dateTimePicker1.Enabled = false;
            comboPartyName1.Visible = false;
            btnload.Visible = true;
            btnRefresh.Visible = true;
            TxtColor.Enabled = true;
            if (dataGridView1.Rows.Count > 1)
                dataGridView1.Rows.Clear();
            try
            {
                dataGridView1.Rows[0].Cells[SysDate.Index].Value = Convert.ToString(dataGridView2["sysdate", dataGridView2.CurrentRow.Index].FormattedValue);
                dataGridView1.Rows[0].Cells[colPartyName.Index].Value = Convert.ToString(dataGridView2["PartyName", dataGridView2.CurrentRow.Index].FormattedValue);
                dataGridView1.Rows[0].Cells[MarketingOrdNo.Index].Value = "0";
                dataGridView1.Rows[0].Cells[BuyerOrdNo.Index].Value = Convert.ToString(dataGridView2["PONo", dataGridView2.CurrentRow.Index].FormattedValue);
                dataGridView1.Rows[0].Cells[BailNo.Index].Value = Convert.ToString(dataGridView2["BailNo", dataGridView2.CurrentRow.Index].FormattedValue);

                dataGridView1.Rows[0].Cells[BailPcs.Index].Value = Convert.ToString(dataGridView2["Qty", dataGridView2.CurrentRow.Index].FormattedValue);
                dataGridView1.Rows[0].Cells[BailWt.Index].Value = Convert.ToString(dataGridView2["Wt", dataGridView2.CurrentRow.Index].FormattedValue);
                dataGridView1.Rows[0].Cells[PalatWt.Index].Value = 0;
                //dataGridView1.Rows[0].Cells["Id"].Value = 0;

                dateTimePicker1.Value = Convert.ToDateTime(dataGridView2["sysdate", dataGridView2.CurrentRow.Index].FormattedValue);
                transid = Convert.ToInt32(dataGridView2["transid", dataGridView2.CurrentRow.Index].FormattedValue.ToString());
                comboPartyName.Text = Convert.ToString(dataGridView2["PartyName", dataGridView2.CurrentRow.Index].FormattedValue);
                txtInvNo.Text = Convert.ToString(dataGridView2["InvNo", dataGridView2.CurrentRow.Index].FormattedValue);
                txtRemarks.Text = Convert.ToString(dataGridView2["Remarks", dataGridView2.CurrentRow.Index].FormattedValue);

                TxtColor.Text = Convert.ToString(dataGridView2["Color", dataGridView2.CurrentRow.Index].FormattedValue);
                TxtContainer.Text = Convert.ToString(dataGridView2["ContainerNo", dataGridView2.CurrentRow.Index].FormattedValue);
                txtExciseNo.Text = Convert.ToString(dataGridView2["ExciseNo", dataGridView2.CurrentRow.Index].FormattedValue);
                TxtPrintLale.Text = Convert.ToString(dataGridView2["PrintLable", dataGridView2.CurrentRow.Index].FormattedValue);
                txtVehicleNumber.Text = Convert.ToString(dataGridView2["vVehicleNo", dataGridView2.CurrentRow.Index].FormattedValue);
                TxtBailCover.Text = Convert.ToString(dataGridView2["BailCoverWt", dataGridView2.CurrentRow.Index].FormattedValue);
                TxtPackingList.Text = Convert.ToString(dataGridView2["PackingListNo", dataGridView2.CurrentRow.Index].FormattedValue);

                string ReceivingCompany = Convert.ToString(dataGridView2["ReceivingCompany", dataGridView2.CurrentRow.Index].FormattedValue);
                if (ReceivingCompany.Length > 0)
                {
                    checkBox1.Checked = true;
                    comboInternalCompny.Text = ReceivingCompany;
                }
                else
                {
                    checkBox1.Checked = false;
                }
                txtExciseNo.Enabled = false;
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {

            try
            {
                if (Database.OpenConnection(Utility.DespacthConnectionString))
                {
                    int Rec = Convert.ToInt32(Database.GetExecuteScalarCommand_return("Select count(*) from MappPackingList where PackingListNo like '%" + TxtPackingList.Text + "%'"));
                    if (Rec > 0)
                    {
                        MessageBox.Show("Invoice Is already generated from this Packing List. You can't do any modification");
                        return;
                    }
                }

                bool blnStarttran = false;
                bool isentry = false;

                if (checkBox1.Checked && comboInternalCompny.Text.Length == 0)
                {
                    MessageBox.Show("Please Select Inter Company Name");
                    comboInternalCompny.Focus();
                    return;
                }

                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    Database.GetExecuteNonQueryCommand("update FIBCDespatch set " +
                        " InvNo = '" + txtInvNo.Text + "'" +
                        " ,Remarks = '" + txtRemarks.Text + "'" +
                        " ,vVehicleNo = '" + txtVehicleNumber.Text + "'" +
                        " ,PrintLable='" + TxtPrintLale.Text + "'" +
                        " ,ExciseNo='" + txtExciseNo.Text + "'" +
                        " ,ContainerNo='" + TxtContainer.Text + "'" +
                        //" ,Color='" + TxtColor.Text + "'" +
                        " ,BailCoverWt='" + TxtBailCover.Text + "'" +
                        " where transid = " + transid + "");

                    Database.GetExecuteNonQueryCommand("update FIBCDespatch set " +
                        " InvNo = '" + txtInvNo.Text + "'" +
                        " ,Remarks = '" + txtRemarks.Text + "'" +
                        " ,vVehicleNo = '" + txtVehicleNumber.Text + "'" +
                        " ,ContainerNo='" + TxtContainer.Text + "'" +
                        ",ReceivingCompany='" + (checkBox1.Checked == true ? comboInternalCompny.Text : "") + "'" +
                        " where PACKINGLISTNO = '" + TxtPackingList.Text + "'");


                    if (dataGridView1.Rows.Count > 1)
                    {
                        DialogResult drs;
                        drs = MessageBox.Show("Do you want to Add Bails in Despatch entry ?"
                                   , "Despatch Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (drs.CompareTo(DialogResult.Yes) == 0)
                        {
                            if (Database.OpenConnection(Utility.MaterialConnectionString))
                            {
                                string internalcompanyname = "";
                                Database.BeginTransaction();
                                blnStarttran = true;
                                for (int i = 0; i <= dataGridView1.Rows.Count - 1; i++)
                                {
                                    if ((bool)dataGridView1.Rows[i].Cells["Column1"].FormattedValue == true)
                                    {
                                        if (Utility.SafeConvertToDouble(dataGridView1.Rows[i].Cells[ColTransId.Index].Value) != 0)
                                        {
                                            if (Database.GetExecuteNonQueryCommand("insert into FIBCDespatch (CompanyName,sysdate,PartyName,PONO,Qty,Wt,BailNo,loginName,InvNo,Remarks,vVehicleNo,ReceivingCompany,PrintLable,Color,ContainerNo,PACKINGLISTNO,BailCoverWt) values('"
                                                + comboCompanyName.Text + "' , '" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "','"
                                                + dataGridView1.Rows[i].Cells[colPartyName.Index].FormattedValue.ToString() + "','"
                                                + dataGridView1.Rows[i].Cells[BuyerOrdNo.Index].FormattedValue.ToString() + "','"
                                                + dataGridView1.Rows[i].Cells[BailPcs.Index].Value + "' ,'"
                                                + dataGridView1.Rows[i].Cells[BailWt.Index].Value + "' ,'"
                                                + dataGridView1.Rows[i].Cells[BailNo.Index].Value + "','" + FrmMain.UserName + "','" + txtInvNo.Text + "','" + txtRemarks.Text + "','"
                                                + txtVehicleNumber.Text + "','" + internalcompanyname + "','"
                                                + Convert.ToString(dataGridView1.Rows[i].Cells[colPrintLabel.Index].Value) + "','"
                                                + TxtColor.Text + "','" + TxtContainer.Text + "','" + TxtPackingList.Text + "',"
                                                + Utility.SafeConvertToDouble(Convert.ToString(dataGridView1.Rows[i].Cells[ColCoverWt.Index].Value)) + ")"))
                                            {
                                                isentry = true;
                                                Database.GetExecuteNonQueryCommand("UPDATE FIBCBailingEntry SET  PalatWt=" +
                                                Utility.SafeConvertToDouble(dataGridView1.Rows[i].Cells[PalatWt.Index].Value) + " WHERE TransId=" +
                                                Utility.SafeConvertToDouble(dataGridView1.Rows[i].Cells[ColTransId.Index].Value) + " AND CompanyName='" + comboCompanyName.Text + "'");
                                            }
                                        }
                                    }
                                }
                                if (isentry)
                                {
                                    Database.CommitTransaction();
                                    blnStarttran = false;
                                    dataGridView1.DataSource = null;
                                    Utility.UserInformation("Save ", "FIBC Desptach Entry " + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "is Saved for companyname " + comboCompanyName.Text);

                                    #region Assign Exciceno after done entry
                                    Database.OpenConnection(Utility.MaterialConnectionString);
                                    string strsql = "SELECT max(isnull(ExciseNo,0)) as ExciseNo FROM FIBCDespatch WHERE     (PACKINGLISTNO = '" + TxtPackingList.Text + "') ";
                                    double inttxtExciseNo = Utility.SafeConvertToDouble(Database.GetExecuteNonQueryCommand_retrun(strsql));
                                    inttxtExciseNo++;
                                    strsql = "SELECT * FROM FIBCDespatch WHERE   isnull(ExciseNo,0)=0 and  (PACKINGLISTNO = '" + TxtPackingList.Text + "') order by CompanyName,PONO,BailNo";
                                    Database.myadapter = Database.GetAdapterCommand(strsql);
                                    DataSet dataset1 = new DataSet();
                                    Database.myadapter.Fill(dataset1, "FIBCDespatch");
                                    for (int i = 0; i <= dataset1.Tables[0].Rows.Count - 1; i++)
                                    {
                                        Database.GetExecuteNonQueryCommand_retrun("update FIBCDespatch set ExciseNo= " + inttxtExciseNo + " where transid=" +
                                            Utility.SafeConvertToDouble(dataset1.Tables[0].Rows[i][ColTransId.Index].ToString()));
                                        inttxtExciseNo++;

                                    }
                                    #endregion

                                }
                                if (!isentry && blnStarttran)
                                {
                                    Database.CommitTransaction();
                                }
                            }
                        }
                    }
                    MessageBox.Show("FIBC Despatch Entry Updated Succesfully");
                    dataGridView1.Rows.Clear();
                    Utility.UserInformation("Update ", "FIBC Despatch Entry " + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "is Saved for transid " + transid);
                }
                Form_Load("");
                txtInvNo.Text = "";
                txtRemarks.Text = "";
                txtVehicleNumber.Text = "";
                txtExciseNo.Text = "";
                TxtContainer.Text = "";
                TxtColor.Text = "";
                TxtBailCover.Text = "";
                TxtTotalPcs.Text = "";
                TxtTotalNetwt.Text = "";
                TxtPackingList.Text = "";
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {

                if (Database.OpenConnection(Utility.DespacthConnectionString))
                {
                    int intrec = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("select count(*) from MappPackingList where PACKINGLISTNO like '%" + TxtPackingList.Text + "%'"));
                    if (intrec > 0)
                    {
                        MessageBox.Show("Invoice is already Generated.\nYou can't delete this Record");
                        return;
                    }
                    if (!FrmMain.IsDelBailing)
                    {
                        MessageBox.Show("you have no right to delete Bailing Packing List Entry");
                        return;
                    }
                }
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    DateTime dt = DateTime.Now;
                    if ((dt - dateTimePicker1.Value).TotalDays < 2)
                    {
                        Database.GetExecuteNonQueryCommand("delete from FIBCDespatch where transid = " + transid + "");
                        MessageBox.Show("FIBC Despatch Entry Deleted Succesfully");
                        dataGridView1.Rows.Clear();
                        Utility.UserInformation("Delete ", "FIBC Despatch Entry " + dateTimePicker1.Value.ToString("yyyy-MM-dd")
                            + "is Delete for transid : " + transid + " and Inv No : " + txtInvNo.Text);
                    }
                    else
                    {
                        MessageBox.Show("Invoice is " + Math.Round((dt - dateTimePicker1.Value).TotalDays, 0).ToString() + " Days old.\nOnly 1 days old Invoice you can change");
                    }
                }
                Form_Load("");
                txtInvNo.Text = "";
                txtRemarks.Text = "";
                TxtTotalPcs.Text = "";
                TxtTotalNetwt.Text = "";
                TxtPackingList.Text = "";
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void comboPartyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (BtnSave.Enabled == true)
            {
                dataGridView1.Rows.Clear();

                DataTable dtTmp = new DataTable();
                dtBailingDtl.DefaultView.RowFilter = "PartyName='" + comboPartyName.Text + "' ";
                dtTmp = dtBailingDtl.DefaultView.ToTable(true);

                for (int i = 0; i < dtTmp.Rows.Count; i++)
                {
                    dataGridView1.Rows.Add(
                        false,
                        ((DateTime)dtTmp.Rows[i]["SysDate"]).ToString("MM/dd/yyyy"),
                        Convert.ToString(dtTmp.Rows[i]["PartyName"]),
                        Convert.ToString(dtTmp.Rows[i]["MarketingOrdNo"]),
                        Convert.ToString(dtTmp.Rows[i]["BuyerOrdNo"]),
                        Convert.ToString(dtTmp.Rows[i]["BailNo"]),
                        Convert.ToString(dtTmp.Rows[i]["BailPcs"]),
                        Convert.ToString(dtTmp.Rows[i]["BailWt"]),
                        Convert.ToString(dtTmp.Rows[i]["PalatWt"]),
                        Convert.ToString(dtTmp.Rows[i]["transId"])
                        );
                }
                //dataGridView1.DataSource = dtTmp.Copy();
                for (int i = 0; i <= dataGridView1.Columns.Count - 1; i++)
                {
                    if (i != 0)
                    {
                        // dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                        //dataGridView1.Columns[i].Resizable = DataGridViewAutoSizeColumnMode.;
                        ERP.FormatStyle.RowReadOnly(dataGridView1.Columns[i], true);
                    }
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                comboInternalCompny.Visible = true;
            else
                comboInternalCompny.Visible = false;

        }


        private void selectCheckBailToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentCell == null
                         || dataGridView1.CurrentCell.RowIndex == -1)
                return;

            Tools.ToolsCommonFunction.CheckSelectedRows_Datagridview(ref dataGridView1, dataGridView1.CurrentCell.ColumnIndex);
            //for (int i = 0; i < dataGridView1.Rows.Count; i++)
            //{
            //    if (dataGridView1[0, i].Selected)
            //        dataGridView1[0, i].Value = true;
            //    else
            //        dataGridView1[0, i].Value = false;
            //}
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Database.OpenConnection_Adapter(Utility.MaterialConnectionString))
            {
                Database.myadapter = Database.GetAdapterCommand("select * from FIBCDespatch where companyname = '"
                    + comboCompanyName.Text + "' and sysdate >='" + dateTimePicker2.Value.ToString("yyyy-MM-dd") + "'  order by transid desc");
                DataSet dataset1 = new DataSet();
                Database.myadapter.Fill(dataset1, "FIBCDespatch");

                BindingSource datasource = new BindingSource(dataset1.Tables[0], null);
                dataGridView2.DataSource = datasource;
            }
        }

        private void comboPartyName1_Leave(object sender, EventArgs e)
        {
            if (BtnSave.Enabled == true)
            {
                if (dataGridView1.Rows.Count - 1 > 0)
                {
                    DialogResult drs = MessageBox.Show("List is already avaialble below. Do you want to Clear the list? Once You click on Yes then all Selected Filers will be Remove and you have to again select Bail list"
                                , "Despatch Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (drs.CompareTo(DialogResult.No) == 0)
                    {
                        return;
                    }
                }

                dataGridView1.Rows.Clear();

                for (int j = 0; j <= comboPartyName1.CheckedItems.Count - 1; j++)
                {
                    DataTable dtTmp = new DataTable();
                    dtBailingDtl.DefaultView.RowFilter = "PartyName='" + comboPartyName1.CheckedItems[j].ToString() + "' ";
                    dtTmp = dtBailingDtl.DefaultView.ToTable(true);

                    for (int i = 0; i < dtTmp.Rows.Count; i++)
                    {
                        dataGridView1.Rows.Add(
                            false,
                            ((DateTime)dtTmp.Rows[i]["SysDate"]).ToString("MM/dd/yyyy"),
                            Convert.ToString(dtTmp.Rows[i]["PartyName"]),
                            Convert.ToString(dtTmp.Rows[i]["MarketingOrdNo"]),
                            Convert.ToString(dtTmp.Rows[i]["BuyerOrdNo"]),
                            Convert.ToString(dtTmp.Rows[i]["BailNo"]),
                            Convert.ToString(dtTmp.Rows[i]["BailPcs"]),
                            Convert.ToString(dtTmp.Rows[i]["BailWt"]),
                            Convert.ToString(dtTmp.Rows[i]["PalatWt"]),
                            Convert.ToString(dtTmp.Rows[i]["transId"])
                            );
                    }
                    //dataGridView1.DataSource = dtTmp.Copy();
                    for (int i = 0; i <= dataGridView1.Columns.Count - 1; i++)
                    {
                        if (i != 0)
                        {
                            // dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                            //dataGridView1.Columns[i].Resizable = DataGridViewAutoSizeColumnMode.;
                            if (dataGridView1.Columns[i].Index == colPrintLabel.Index || dataGridView1.Columns[i].Index == ColCoverWt.Index
                                || dataGridView1.Columns[i].Index == PalatWt.Index || dataGridView1.Columns[i].Index == colColor.Index)
                                ERP.FormatStyle.RowReadOnly(dataGridView1.Columns[i], false);
                            else
                                ERP.FormatStyle.RowReadOnly(dataGridView1.Columns[i], true);
                        }
                    }
                }
            }
        }

        private void btnload_Click(object sender, EventArgs e)
        {
            try
            {

                if ((DateTime.Now - dateTimePicker1.Value).TotalDays > 7)
                {
                    MessageBox.Show("Despatch date is more than 7 days.Updation in packing list is not allowed");
                    return;
                }
                if (dataGridView1.Rows.Count > 0)
                {
                    DialogResult drs = MessageBox.Show("Load More Bails in Already Despatch Entry"
                                , "Despatch Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (drs.CompareTo(DialogResult.No) == 0)
                    {
                        return;
                    }
                }




                {
                    DataTable dtTmp = new DataTable();
                    dtBailingDtl.DefaultView.RowFilter = "PartyName='" + comboPartyName.Text + "' ";
                    dtTmp = dtBailingDtl.DefaultView.ToTable(true);

                    for (int i = 0; i < dtTmp.Rows.Count; i++)
                    {
                        dataGridView1.Rows.Add(
                            false,
                            ((DateTime)dtTmp.Rows[i]["SysDate"]).ToString("MM/dd/yyyy"),
                            Convert.ToString(dtTmp.Rows[i]["PartyName"]),
                            Convert.ToString(dtTmp.Rows[i]["MarketingOrdNo"]),
                            Convert.ToString(dtTmp.Rows[i]["BuyerOrdNo"]),
                            Convert.ToString(dtTmp.Rows[i]["BailNo"]),
                            Convert.ToString(dtTmp.Rows[i]["BailPcs"]),
                            Convert.ToString(dtTmp.Rows[i]["BailWt"]),
                            Convert.ToString(dtTmp.Rows[i]["PalatWt"]),
                            Convert.ToString(dtTmp.Rows[i]["transId"])
                            );
                        dataGridView1.Rows[dataGridView1.Rows.Count - 2].DefaultCellStyle.BackColor = Color.GreenYellow;
                    }
                    //dataGridView1.DataSource = dtTmp.Copy();
                    for (int i = 0; i <= dataGridView1.Columns.Count - 1; i++)
                    {
                        if (i != 0)
                        {
                            // dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                            //dataGridView1.Columns[i].Resizable = DataGridViewAutoSizeColumnMode.;
                            if (dataGridView1.Columns[i].Index == colPrintLabel.Index || dataGridView1.Columns[i].Index == ColCoverWt.Index)
                                ERP.FormatStyle.RowReadOnly(dataGridView1.Columns[i], false);
                            else
                                ERP.FormatStyle.RowReadOnly(dataGridView1.Columns[i], true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("problem with loading more bails :" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                if (Database.OpenConnection(Utility.DespacthConnectionString))
                {
                    int Rec = Convert.ToInt32(Database.GetExecuteScalarCommand_return("Select count(*) from MappPackingList where PackingListNo like '%" + TxtPackingList.Text + "%'"));
                    if (Rec > 0)
                    {
                        MessageBox.Show("Invoice Is already generated from this Packing List. You can't do any modification");
                        return;
                    }
                }

                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {

                    DialogResult drs = MessageBox.Show("Do you really needs to Re-Number Exise No?"
                               , "Despatch Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (drs.CompareTo(DialogResult.No) == 0)
                    {
                        return;
                    }

                    int intexciseno = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("select isnull(min(ExciseNo),0) from FIBCDespatch where PACKINGLISTNO='" + TxtPackingList.Text + "'"));
                    if (intexciseno == 0)
                        intexciseno = 1;
                    string strsql = "select * from FIBCDespatch where PACKINGLISTNO='" + TxtPackingList.Text + "' ORDER BY CompanyName,PONO,BailNo";
                    DataTable dt = Database.GetDataTable(strsql);
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        int transid = Convert.ToInt32(dt.Rows[i]["transid"]);
                        Database.GetExecuteNonQueryCommand_retrun("UPDATE FIBCDespatch SET ExciseNo=" + intexciseno + " WHERE transid=" + transid);
                        intexciseno++;
                    }
                    MessageBox.Show("Re-Numbering done for Packing List :" + TxtPackingList.Text);

                    Form_Load("");
                    dateTimePicker1.Format = DateTimePickerFormat.Custom;
                    dateTimePicker1.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();
                    dateTimePicker1.MinDate = ProductionCommonFunction.ERPBackDateSettings();
                    dateTimePicker1.MaxDate = DateTime.Now;
                    dateTimePicker1.Value = DateTime.Now;
                    dateTimePicker1.Enabled = true;
                    btnload.Visible = false;
                    btnRefresh.Visible = false;
                    txtInvNo.Text = "";
                    txtRemarks.Text = "";
                    txtVehicleNumber.Text = "";
                    txtExciseNo.Text = "";
                    TxtContainer.Text = "";
                    TxtColor.Text = "";
                    comboPartyName1.Text = "";
                    comboPartyName1.Visible = true;
                    TxtPackingList.Text = "";
                    txtExciseNo.Text = "";
                    txtExciseNo.Enabled = true;

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Refresh Button :" + ex.Message);
            }
        }

        private void TxtColor_Leave(object sender, EventArgs e)
        {
            try
            {
                DialogResult drs;
                drs = MessageBox.Show("Do you want to Apply Color on All below rows?", "Despatch Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (drs.CompareTo(DialogResult.Yes) == 0)
                {
                    for (int i = 0; i <= dataGridView1.Rows.Count - 1; i++)
                    {
                        dataGridView1.Rows[i].Cells[colColor.Index].Value = TxtColor.Text;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Problem with Color :" + ex.Message);
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                double Totalpcs = 0;
                double TotalNet = 0;
                if (e.ColumnIndex == Column1.Index)
                {
                    for (int i = 0; i <= dataGridView1.Rows.Count - 1; i++)
                    {
                        if ((bool)dataGridView1.Rows[i].Cells[Column1.Index].FormattedValue == true)
                        {
                            Totalpcs += Utility.SafeConvertToDouble(dataGridView1.Rows[i].Cells[BailPcs.Index].Value);
                            TotalNet += Utility.SafeConvertToDouble(dataGridView1.Rows[i].Cells[BailWt.Index].Value);
                        }
                    }
                    TxtTotalNetwt.Text = Math.Round(TotalNet, FrmMain.ERPQtyDigit).ToString();
                    TxtTotalPcs.Text = Math.Round(Totalpcs, FrmMain.ERPQtyDigit).ToString();
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void comboCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    if(Database.GetExecuteNonQueryCommand("update FIBCDespatch set InvNo = '" + txtInvNo.Text 
                         +"' where PackingListNo = '" +TxtPackingList.Text + "'"))
                    MessageBox.Show("Invoice No updated successfully");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    if(Database.GetExecuteNonQueryCommand("update FIBCDespatch set ReceivingCompany = '" + comboInternalCompny.Text 
                         +"' where PackingListNo = '" +TxtPackingList.Text + "'"))
                    MessageBox.Show("Internal Despatch company updated successfully");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void chkbailtransfer_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbailtransfer.Checked)
            {
                dtlbailtransfer.Visible = true;

                try
                {
                    if (comboCompanyName.Text == "System.Data.DataRowView" || comboCompanyName.Text.Length == 0) return;
                    if (Database.OpenConnection(Utility.DespacthConnectionString))
                    {
                        Database.myadapter = Database.GetAdapterCommand("select   ItemNo as MarketingOrdNo,BuyerOrderNo as PONO,(ISNULL(Qty,0) - ISNULL(PQty,0)) as 'BAGPCS' ,0 as BagWt ,BuyerName as PartyName from vw_ProductionCompAndMarkInvNo with(nolock) " +
                            " LEFT JOIN (SELECT  FD.PONO,ISNULL(SUM(FD.Qty),0) AS PQty,ISNULL(SUM(FD.Wt),0) Wt FROM MaterialProcessing.DBO.FIBCDespatch FD WITH(NOLOCK) WHERE CompanyName='" + comboCompanyName.Text + "' GROUP BY   FD.PONO) FD ON FD.PONO=BuyerOrderNo  " +
                            " where ItemNO is not null  AND Deptt in ('Big Bags','FIBC') and (CompanyName='" + comboCompanyName.Text + "' OR  ProductionCompanyName='" + comboCompanyName.Text + "')  AND (ISNULL(Qty,0) - ISNULL(PQty,0)) >0 order by PartyName asc");


                        DataTable dt2 = new DataTable();
                        Database.myadapter.Fill(dt2);
                        dtOrderMaster = dt2.Copy();
                        combotrfpartyname.DataSource = dt2.DefaultView.ToTable(true, "PartyName").Copy();
                        combotrfpartyname.ValueMember = "PartyName";
                        combotrfpartyname.DisplayMember = "PartyName";
                    }
                }
                catch (Exception EX)
                {
                    EX.Message.ToString();

                }
            }
            else
            {
                dtlbailtransfer.Visible = false;
            }
        }

        private void combotrfpartyname_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt2 = new DataTable();
                dt2 = dtOrderMaster.Copy();
                dt2.DefaultView.RowFilter = "PArtyName='" + combotrfpartyname.Text + "'";
                if (dt2.DefaultView.ToTable().Rows.Count <= 0)
                {
                    return;
                }

                combobuyerordno.DataSource = dt2.DefaultView.ToTable(true, "PONO").Copy();
                combobuyerordno.ValueMember = dt2.Columns["PONO"].ColumnName.ToString();
                combobuyerordno.DisplayMember = dt2.Columns["PONO"].ColumnName.ToString();
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void combobuyerordno_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                DataTable dt2 = new DataTable();
                dt2 = dtOrderMaster.Copy();
                dt2.DefaultView.RowFilter = "PArtyName='" + combotrfpartyname.Text + "' and PONO='" + combobuyerordno.Text + "'";
                if (dt2.DefaultView.ToTable().Rows.Count <= 0)
                {
                    comboMktInvNo.DataSource = null;
                    return;
                }

                comboMktInvNo.DataSource = dt2.DefaultView.ToTable(true, "MarketingOrdNo").Copy();
                comboMktInvNo.ValueMember = dt2.Columns["MarketingOrdNo"].ColumnName.ToString();
                comboMktInvNo.DisplayMember = dt2.Columns["MarketingOrdNo"].ColumnName.ToString();

                dataGridView1.Rows.Clear();


            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void btnbailtransfer_Click(object sender, EventArgs e)
        {
            try
            {
                string oldorder_item = "";
                string neworder_item = "";
                int last_bail_index = 0;
                string companycode = "";
                string New_BailNo = "";

                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select top 1 isnull(IndexNo,0) from FIBCBailingEntry with(nolock) where BuyerOrdNo = '" + combobuyerordno.Text + "' and companyname = '" + comboCompanyName.Text + "' order by IndexNo desc");

                    if (Database.myreader.Read())
                    {
                        last_bail_index = Convert.ToInt32(Database.myreader[0]);
                    }

                    Database.myreader.Close();

                    Database.myreader = Database.GetExecuteReaderCommand("select IndentCode from FactoryInfo where name = '" + comboCompanyName.Text + "'");

                    if (Database.myreader.Read())
                    {
                        companycode = Database.myreader[0].ToString();
                    }

                    Database.myreader.Close();
                }
                Database.Closeconnection();

                if (Database.OpenConnection(Utility.DespacthConnectionString))
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select itemcode from MarketingInvItem where ItemNO = '" + comboMktInvNo.Text + "'");
                    if (Database.myreader.Read())
                    {
                        neworder_item = Database.myreader[0].ToString();
                    }
                    Database.myreader.Close();
                }
                Database.Closeconnection();

                for (int i = 0; i <= dataGridView1.Rows.Count - 1; i++)
                    {
                        if ((bool)dataGridView1.Rows[i].Cells[Column1.Index].FormattedValue == true)
                        {
                            if (Database.OpenConnection(Utility.DespacthConnectionString))
                            {
                                Database.myreader = Database.GetExecuteReaderCommand("select itemcode from MarketingInvItem where ItemNO = '" + dataGridView1[MarketingOrdNo.Index, i].FormattedValue + "'");
                                if (Database.myreader.Read())
                                {
                                    oldorder_item = Database.myreader[0].ToString();
                                }
                                Database.myreader.Close();
                                
                                if (oldorder_item != neworder_item)
                                {
                                    MessageBox.Show("Item mismatch issue for BailNo: " + dataGridView1[BailNo.Index, i].FormattedValue + " of OrderNo: " + dataGridView1[BuyerOrdNo.Index, i].FormattedValue);
                                    return;
                                }
                            }
                            Database.Closeconnection();

                            last_bail_index += 1;
                            New_BailNo = companycode + "-BAIL-" + last_bail_index;

                            if (Database.GetExecuteNonQueryCommand("UPDATE FIBCBailingEntry SET PartyName = '" + combotrfpartyname.Text + "', BailNo = '" + New_BailNo + "', BuyerOrdNo = '" + combobuyerordno.Text + "', MarketingOrdNo = '" + comboMktInvNo.Text + "', IndexNo = " + last_bail_index
                                                               + " WHERE TransId=" + Utility.SafeConvertToDouble(dataGridView1.Rows[i].Cells[ColTransId.Index].Value) + " AND CompanyName='" + comboCompanyName.Text + "'"))
                            {
                                Database.GetExecuteNonQueryCommand("insert into FIBCBailtransfer (CompanyName,Transferdt,Old_PartyName,Old_BuyerOrdNo,Old_MarketingOrdNo,Old_BailNo,New_PartyName,New_BuyerOrdNo,New_MarketingOrdNo,New_BailNo,username) values('"
                                            + comboCompanyName.Text + "' , '" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "','"
                                            + dataGridView1[colPartyName.Index, i].FormattedValue + "','" + dataGridView1[BuyerOrdNo.Index, i].FormattedValue + "','"
                                            + dataGridView1[MarketingOrdNo.Index, i].FormattedValue + "','" + dataGridView1[BailNo.Index, i].FormattedValue + "','"
                                            + combotrfpartyname.Text + "','" + combobuyerordno.Text + "','" + comboMktInvNo.Text + "','" + New_BailNo + "'"
                                            + ",'" + FrmMain.UserName + "')");
                            }
                        }
                    }
                    MessageBox.Show("Bails Transffered Sucessfully");
                    BtnInit_Click(null, EventArgs.Empty);
                
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private string InvoiceRule_BagItemCode(string marketingOrdNo)
        {
            string itemCode = "";
            if (marketingOrdNo == null || marketingOrdNo.Trim() == "" || marketingOrdNo == "0")
                return "";
            if (Database.OpenConnection(Utility.DespacthConnectionString))
            {
                Database.myreader = Database.GetExecuteReaderCommand("select top 1 isnull(itemcode,'') from MarketingInvItem with(nolock) where ItemNO = '"
                    + marketingOrdNo.Replace("'", "''") + "'");
                if (Database.myreader.Read())
                    itemCode = Convert.ToString(Database.myreader[0]);
                Database.myreader.Close();
                Database.Closeconnection();
            }
            return itemCode == null ? "" : itemCode.Trim();
        }

        // INVOICE-RULE: minus the order's bag from the bag godown, plus that same bag on Despatch. WIP is not touched.
        private void InvoiceRule_MoveBagToDespatch(string company, string fromGodown, string bagItemCode, double kg)
        {
            if (kg == 0 || company == null || company.Trim() == "" || bagItemCode == null || bagItemCode.Trim() == "")
                return;
            Database.GetExecuteNonQueryCommand("Update Warehouse set stkinHand=case when Round(stkinHand - " + kg + ",2)<0 then 0 else Round(stkinHand - " + kg + ",2) end where CompanyName='"
                + company + "' and WarehouseName='" + fromGodown + "' and ItemCode='" + bagItemCode + "'");
            int exists = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("Select count(*) from Warehouse where itemcode='"
                + bagItemCode + "' and companyname='" + company + "' and warehousename='Despatch Godown'"));
            if (exists == 0)
            {
                Database.GetExecuteNonQueryCommand("Insert into warehouse (ItemCode,ItemName,GroupName,Deptt,Minlevel,Maxlevel,ReOrder,Unit,StkInHand,TypeVendor,NameVendor,EmailVendor,QtyOrder,MnthlyConsum,Rate,CompanyName,LoginName,Dummy1,OpeningStock,SubGroupName,WareHouseName) "
                    + "select ItemCode,ItemName,GroupName,Deptt,Minlevel,Maxlevel,ReOrder,Unit,0 StkInHand,TypeVendor,NameVendor,EmailVendor,QtyOrder,MnthlyConsum,Rate,CompanyName,LoginName,Dummy1,OpeningStock,SubGroupName,'Despatch Godown' from item where itemcode='"
                    + bagItemCode + "' and companyname='" + company + "'");
            }
            Database.GetExecuteNonQueryCommand("Update Warehouse set stkinHand=Round(stkinHand + " + kg + ",2) where CompanyName='"
                + company + "' and WarehouseName='Despatch Godown' and ItemCode='" + bagItemCode + "'");
        }
    }
}


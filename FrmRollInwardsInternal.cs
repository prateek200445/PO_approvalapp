using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ERP
{
    public partial class FrmRollInwardsInternal : Form
    {
        string ProdCode = "";
        DataTable dtRollDtl;
        DataTable dtMRN;
        string strinvList = "";
        public FrmRollInwardsInternal()
        {
            InitializeComponent();
            Form_Load();
        }
        private void Form_Load()
        {
            try
            {
                dateLoomEntry.Format = DateTimePickerFormat.Custom;
                //dateLoomEntry.CustomFormat = "MM/dd/yyyy";
                dateLoomEntry.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();
                dateLoomEntry.MaxDate = DateTime.Now;
                dateLoomEntry.MinDate = ProductionCommonFunction.ERPBackDateSettings();


                dateTimePicker1.Format = DateTimePickerFormat.Custom;
                dateTimePicker1.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();
                dateTimePicker1.MaxDate = DateTime.Now;
                dateTimePicker1.MinDate = ProductionCommonFunction.ERPBackDateSettings();
                dateTimePicker1.Value = AccountCommonFunction.FinancialYearStart();


                dateTimePicker2.Format = DateTimePickerFormat.Custom;
                dateTimePicker2.CustomFormat = Tools.ToolsCommonFunction.ERPDateSettings();
                //dateTimePicker2.MaxDate = DateTime.Now;
                dateTimePicker2.MinDate = ProductionCommonFunction.ERPBackDateSettings();



                //  sysdate = dateLoomEntry.Value.ToString("yyyy-MM-dd");
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    comboCompanyName.DataSource = ProductionCommonFunction.GetCompanyList();
                    comboCompanyName.DisplayMember = ProductionCommonVariables.FieldName.CompanyName;
                    comboCompanyName.ValueMember = ProductionCommonVariables.FieldName.IndentCode;
                }
                comboCompanyName.SelectedIndex = -1;
                comboCompanyName.Text = frmDefaultVale.CompanyName;
                ProdCode = comboCompanyName.SelectedValue.ToString();
                fillData();

                //buttonUpdate.Enabled = true;
                //buttonDelete.Enabled = false;
                // BindGrid();

            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }
        void fillData()
        {

            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                if (comboCompanyName.Text.Length == 0) return;
                if (comboCompanyName.Text == "System.Data.DataRowView" ||
                    comboCompanyName.Text.Length == 0) return;

                dtRollDtl = new DataTable();
                if (comboCompanyName.Text == "Oswal Extrusion Limited (Unit-III)")
                    dtRollDtl = Database.GetDataTable("select *  from vw_Prod_OutsideRollInternal where ReceivingCompany='" + comboCompanyName.Text + "' and sysdate between '" +
                        dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59") + "'");// and sysdate >'2017-12-17' and vw_Prod_OutsideRollInternal.Invno not in ( select invno from MISOutsideRollEntry)");
                else
                {
                    dtRollDtl = Database.GetDataTable("select *   from vw_Prod_OutsideRollInternal where ReceivingCompany='" + comboCompanyName.Text + "' and sysdate between '" +
                        dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59") + "'");// and vw_Prod_OutsideRollInternal.Invno not in ( select invno from MISOutsideRollEntry)");

                    //dtRollDtl = Database.GetDataTable("select v.*,W.Srno,W.MrNo,w.PartyName as MpartyName   from  vw_Prod_OutsideRollInternal v inner join  Vw_StoreInwards w on w.CompanyName=v.ReceivingCompany and w.ItemCode=FGItemCode and Invno=w.BillNo where ReceivingCompany='"
                    //    + comboCompanyName.Text + "' and v.sysdate between '" + dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '"
                    //    + dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59") + "' and NOT EXISTS ( select StoreInwardNo from MISOutsideRollEntry M WHERE w.SrNo=M.StoreInwardNo AND M.FGItemCode=w.ItemCode and w.CompanyName=m.Companyname  and M.sysdate between '" + dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00")
                    //    + "' and '" + dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59") + "'  union all select StoreInwardNo from MISNeedleOutsideRollEntry M WHERE w.SrNo=M.StoreInwardNo AND M.FGItemCode=w.ItemCode and w.CompanyName=m.Companyname  and M.sysdate between '" + dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '"
                    //    + dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59") + "')");



                    //dtRollDtl = Database.GetDataTable("select v.*,W.Srno,W.MrNo,w.PartyName as MpartyName   from  vw_Prod_OutsideRollInternal v inner join  "
                    //            + "Vw_StoreInwards w on w.CompanyName=v.ReceivingCompany and w.ItemCode=FGItemCode and Invno=w.BillNo left join  ("
                    //            + " select distinct StoreInwardNo,FGItemCode,Companyname from MISOutsideRollEntry with(nolock) where Companyname='" + comboCompanyName.Text + "' and  isnull(StoreInwardNo,'')<>'' "
                    //            + " and sysdate Between '" + dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59") + "' union all "
                    //            + " select distinct StoreInwardNo,FGItemCode,Companyname from MISNeedleOutsideRollEntry with(nolock) where Companyname='" + comboCompanyName.Text + "' and  isnull(StoreInwardNo,'')<>'' "
                    //            + " and sysdate Between '" + dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59") + "' ) M "
                    //            + "  on w.SrNo=M.StoreInwardNo AND M.FGItemCode=w.ItemCode and w.CompanyName=m.Companyname "
                    //            + " where ReceivingCompany='" + comboCompanyName.Text + "' and v.sysdate between '"
                    //            + dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59") 
                    //            + "' and M.StoreInwardNo is null AND W.Miscategory='SF' and (w.misgrupitem like '%Fabric%' or w.misgrupitem like '%Webbing%') order by w.MrNo ");

                }

                DataTable dtFirmName = dtRollDtl.Copy();

                DataTable temp = dtFirmName.DefaultView.ToTable(true, "Invno");

                strinvList = "";
                for (int i = 0; i <= temp.Rows.Count - 1; i++)
                {
                    strinvList += "'" + temp.Rows[i]["Invno"].ToString() + "',";
                }
                if (strinvList.Length > 0)
                    strinvList = strinvList.Substring(0, strinvList.Length - 1);

                if (comboCompanyName.Text == "Plastene India Limited (Unit-VI)-2")
                {
                    if (dtRollDtl == null) return;

                    if (dtRollDtl.Rows.Count == 0) return;
                    comboPartyName.DataSource = dtRollDtl.DefaultView.ToTable(true, "PartyName").Copy();
                    comboPartyName.DisplayMember = "PartyName";
                    comboPartyName.ValueMember = "PartyName";
                    comboPartyName.SelectedIndex = -1;
                    comboInvNo.DataSource = dtRollDtl.DefaultView.ToTable(true, "Invno").Copy();
                    comboInvNo.DisplayMember = "InvNo";
                    comboInvNo.ValueMember = "InvNo";
                }
                //comboPartyName.DataSource = dtFirmName.DefaultView.ToTable(true, "PartyName").Copy();
                //comboPartyName.DisplayMember = "PartyName";
                //comboPartyName.ValueMember = "PartyName";
                //comboPartyName.SelectedIndex = -1;
                //comboInvNo.DataSource = dtFirmName.DefaultView.ToTable(true, "Invno").Copy();
                //comboInvNo.DisplayMember = "InvNo";
                //comboInvNo.ValueMember = "InvNo";



            }

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbStatus.Text.Length == 0)
                {
                    MessageBox.Show("Please Select Loom Type");
                    return;
                }
                DataTable dtDind = dtRollDtl.Copy();
                //dtDind.DefaultView.RowFilter = "MpartyName='" + comboPartyName.Text + "' and Invno='" + comboInvNo.Text
                //    + "' and loomtype='" + cmbStatus.Text + "' and FGitemcode='" + comboItem.SelectedValue + "'";

                if (comboPartyName.Text == "Plastene India Ltd - Unit 6 (II)-Purchase" && comboCompanyName.Text == "Plastene India Limited (Unit-VI)")
                {
                    dtDind.DefaultView.RowFilter = "PartyName='Plastene India Limited (Unit-VI)-2' and Invno='" + comboInvNo.Text + "' and loomtype='" + cmbStatus.Text
                        + "' ";
                }
                else
                {
                    dtDind.DefaultView.RowFilter = "Invno='" + comboInvNo.Text + "' and loomtype='" + cmbStatus.Text
                        + "' and FGitemcode='" + comboItem.SelectedValue + "'";
                }
                if (dtDind.DefaultView.ToTable(true).Rows.Count > 0)
                {
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dtDind.DefaultView.ToTable(true, "#", "Material", "Despatch RollNo", "LamRollNo", "PartyROllNo", "RollNo", "Size", "Type", "reqGsm", "Color", "Sector", "Mesh", "Quality", "IsCoated", "Meter", "GrossWT", "TareWt", "NetWt", "ActualGpM", "ActualGSM", "sysdate", "Remarks", "TransId", "ForPartyName", "PONO", "LoomType", "FGItemCode", "InvNo").Copy();
                }
                else
                {
                    cmbStatus.Text = "";
                    dataGridView1.DataSource = null;
                    throw new ERPErrorException("No data found");
                }
                getrollno();
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        void getrollno()
        {
            try
            {
                string value;
                string size;
                string type;
                string color;

                string preRollNo = "";// added byy Rikin on 21-11-2014 to increment rollno form previous roll no
                string NewRollNo = "";// added byy Rikin on 21-11-2014 to increment rollno form previous roll no
                double RollIndx = 0;// added byy Rikin on 21-11-2014 to increment rollno form previous roll no
                //  int minus = 1;
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    if (i == 0 && dataGridView1.Rows[i].Cells["RollNo"].FormattedValue == "")
                    {
                        if (cmbStatus.Text == "Loom")
                        {
                            dataGridView1.Rows[i].Cells["RollNo"].Value = ProductionCommonFunction.RollNo(comboCompanyName.Text, "OutLoom", ProdCode, Convert.ToDateTime(dateLoomEntry.Value));
                            //if (dataGridView1.Rows[i].Cells["IsCoated"].Value.ToString().ToLower() == "yes") //added as if out side roll is coatd then add 'L' 24.05.2021
                            //{
                            //    dataGridView1.Rows[i].Cells["RollNo"].Value = dataGridView1.Rows[i].Cells["RollNo"].Value + "L";
                            //}
                        }
                        else if (cmbStatus.Text == "NeedleLoom")
                        {
                            dataGridView1.Rows[i].Cells["RollNo"].Value = ProductionCommonFunction.RollNo(comboCompanyName.Text, "OutNeedleLoom", ProdCode, Convert.ToDateTime(dateLoomEntry.Value));
                        }
                    }
                    else if (i != 0 && dataGridView1.Rows[i].Cells["RollNo"].FormattedValue == "")
                    {
                        preRollNo = dataGridView1.Rows[i - 1].Cells["RollNo"].FormattedValue.ToString();
                        RollIndx = Utility.SafeConvertToDouble(preRollNo.Substring(preRollNo.Length - 5));
                        NewRollNo = preRollNo.Substring(0, preRollNo.Length - 5) + "" + string.Format("{0:00000.#}", RollIndx + 1);

                        ////if (preRollNo == "")
                        ////    minus++; continue;
                        //if (dataGridView1.Rows[i].Cells["IsCoated"].Value.ToString().ToLower() == "yes")
                        //{
                        //    preRollNo = preRollNo.Remove(preRollNo.Length - 1);
                        //    RollIndx = Utility.SafeConvertToDouble(preRollNo.Substring(preRollNo.Length - 5));
                        //    //RollIndx = Utility.SafeConvertToDouble(preRollNo.Remove(preRollNo.Length - 1).Substring(preRollNo.Length - 6));
                        //    //NewRollNo = preRollNo.Remove(preRollNo.Length - 1).Substring(0, preRollNo.Length - 6) + "" + string.Format("{0:00000.#}", RollIndx + 1);
                        //    NewRollNo = preRollNo.Substring(0, preRollNo.Length - 5) + "" + string.Format("{0:00000.#}", RollIndx + 1);
                        //}
                        //else
                        //{
                        //    RollIndx = Utility.SafeConvertToDouble(preRollNo.Substring(preRollNo.Length - 5));
                        //    NewRollNo = preRollNo.Substring(0, preRollNo.Length - 5) + "" + string.Format("{0:00000.#}", RollIndx + 1);
                        //}

                        //if (dataGridView1.Rows[i].Cells["IsCoated"].Value.ToString().ToLower() == "yes") //added as if out side roll is coatd then add 'L' 24.05.2021
                        //{
                        //    NewRollNo = NewRollNo + "L";
                        //}
                        dataGridView1.Rows[i].Cells["RollNo"].Value = NewRollNo;// dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex - 1].Cells[1].Value;
                    }
                    string[] substring;
                    size = Convert.ToString(dataGridView1.Rows[i].Cells["size"].Value);
                    type = Convert.ToString(dataGridView1.Rows[i].Cells["Type"].Value);
                    color = Convert.ToString(dataGridView1.Rows[i].Cells["Color"].Value);
                    if (cmbStatus.Text == "Loom")
                    {
                        if (size.Length == 0 || type.Length == 0 || color.Length == 0)
                        {
                            value = Convert.ToString(dataGridView1.Rows[i].Cells["Quality"].Value); ;
                            //value = value.Replace("/", "");
                            substring = value.Split(' ');
                            color = "";
                            type = "";
                            size = Convert.ToString(substring[1]);
                            if (substring.Length > 1)
                                type = substring[2];

                            if (substring.Length >= 6)
                                color = substring[3] + " " + substring[4] + " " + substring[5];
                            else if (substring.Length >= 5)
                                color = substring[3] + " " + substring[4];
                            else if (substring.Length >= 4)
                                color = substring[3];//+ " " + substring[4];                            
                            else if (substring.Length == 3)
                                color = substring[2];
                        }
                    }
                    else
                    {
                        if (size.Length == 0 || type.Length == 0 || color.Length == 0)
                        {
                            value = Convert.ToString(dataGridView1.Rows[i].Cells["Quality"].Value);
                            if (value.IndexOf('/', 1) > 0)
                            {
                                if (cmbStatus.Text == "Loom")
                                {
                                    value = value.Replace("/", "");
                                    substring = value.Split(' ');
                                    color = "";
                                    type = "";
                                    size = Convert.ToString(substring[1]);
                                    if (substring.Length > 1)
                                        type = substring[3];

                                    if (substring.Length > 3)
                                        color = substring[2];
                                }
                                else
                                {
                                    value = value.Replace("/", " ");
                                    substring = value.Split(' ');
                                    color = "";
                                    type = "";
                                    size = Convert.ToString(substring[0]);
                                    if (substring.Length > 1)
                                        type = substring[3];

                                    if (substring.Length > 3)
                                        color = substring[2];
                                }
                            }
                            else
                            {

                                substring = value.Split(' ');
                                color = "";
                                type = "";
                                size = Convert.ToString(substring[1]);
                                if (substring.Length > 1)
                                    type = substring[2];

                                if (substring.Length > 3)
                                    color = substring[3];
                            }

                        }
                    }


                    dataGridView1.Rows[i].Cells[6].Value = size;
                    dataGridView1.Rows[i].Cells[7].Value = type;
                    dataGridView1.Rows[i].Cells[9].Value = color;


                }
                #region now we have Itemcode asssign so no needs to add L in Outside roll entry 16.10.2021
                //for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                //{
                //    string LamRollNo = Convert.ToString(dataGridView1.Rows[i].Cells["LamRollNo"].Value);
                //    string Iscoared = Convert.ToString(dataGridView1.Rows[i].Cells["IsCoated"].Value);
                //    if (LamRollNo.Length != 0 || Iscoared.ToLower()=="yes")
                //    {
                //        dataGridView1.Rows[i].Cells["RollNo"].Value = dataGridView1.Rows[i].Cells["RollNo"].Value + "L";
                //    }
                //}
                #endregion
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }

        }
        private void comboPartyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboCompanyName.Text == "System.Data.DataRowView")
                    return;

                dataGridView1.DataSource = null;
                comboMRNNo.DataSource = null;
                comboMRNNo.Text = "";
                //comboMRNNo.Enabled = false;
                txtMRNQty.Text = "";


                comboMRNNo.Enabled = true;
                if (comboPartyName.SelectedIndex >= 0 && dtRollDtl != null)
                {
                    DataTable dtinvNo = dtRollDtl.Copy();

                    //dtinvNo.DefaultView.RowFilter = "MpartyName='" + comboPartyName.Text + "'"; //MpartyName
                    //comboMRNNo.DataSource = dtinvNo.DefaultView.ToTable(true, "MRNo", "SrNo");// dtinvNo.DefaultView.ToTable(true, "MRNo").Copy();
                    //comboMRNNo.DisplayMember = "MRNo";
                    //comboMRNNo.ValueMember = "SrNo";


                    string strsql = "select distinct MRNo,SrNo,partyname,billno,ItemCode,Unit ,sum(AcceptedQty) as Qty from Vw_StoreInwards V where CompanyName='"
                         + comboCompanyName.Text + "' and PartyName='" + comboPartyName.Text + "' "  //and Billno in (" + strinvList + ")"
                         + " AND V.MISCATEGORY='SF' and (itemname not like '%cutpc%' ) and (v.misgrupitem like '%Fabric%' or v.misgrupitem like '%Webbing%') "
                         + " AND NOT EXISTS ( select DISTINCT StoreInwardNo from MISOutsideRollEntry WHERE V.SrNo=MISOutsideRollEntry.StoreInwardNo AND FGItemCode=V.ITEMCODE  "
                         + "  UNION ALL select DISTINCT  StoreInwardNo from MISNeedleOutsideRollEntry WHERE V.SrNo=MISNeedleOutsideRollEntry.StoreInwardNo AND FGItemCode=V.ITEMCODE ) "
                         + " and sysdate between '" + dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59") + "'"
                         + " AND ISNULL(Cancel,'')='' group by MRNo,SrNo,partyname,billno,Unit,ItemCode order by Srno";


                    using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(Utility.MaterialConnectionString))
                    {
                        //textInvno.Items.Clear();
                        conn.Open();
                        System.Data.SqlClient.SqlDataAdapter Adapter = new System.Data.SqlClient.SqlDataAdapter();
                        Adapter.SelectCommand = new System.Data.SqlClient.SqlCommand(strsql, conn);
                        //DataTable dtMRN = new DataTable();
                        dtMRN = new DataTable();
                        Adapter.Fill(dtMRN);
                        comboMRNNo.DataSource = null;
                        comboMRNNo.DataSource = dtMRN.DefaultView.ToTable(true, "MRNo", "SrNo");
                        comboMRNNo.DisplayMember = "MRNo";
                        comboMRNNo.ValueMember = "SrNo";
                        comboInvNo.DataSource = null;
                        comboInvNo.DataSource = dtMRN.DefaultView.ToTable(true, "billno");
                        comboInvNo.DisplayMember = "billno";
                        comboInvNo.ValueMember = "billno";
                    }
                }




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            bool blnTran = false;
            try
            {
                bool valild = false;
                bool ismarketing = true;
                bool isblank = false;
                double Groupsrno = 0;
                bool isentry = false;
                double TotalNetwt = 0;
                double RollIndex;
                if (comboPartyName.Text == "")
                {
                    MessageBox.Show("Please select Prorer Party Name.");
                    return;
                }
                if (comboPartyName.Text == "Plastene India Ltd - Unit 6 (II)-Purchase" && comboCompanyName.Text == "Plastene India Limited (Unit-VI)")
                {

                }
                else if (comboCompanyName.Text == "Plastene India Ltd - Unit 6 (II)-Purchase" && comboPartyName.Text == "Plastene India Limited (Unit-VI)")
                {

                }
                else if (comboCompanyName.Text == "Plastene India Limited (Unit-VI)-2" && comboPartyName.Text == "Plastene India Limited (Unit-VI)")
                {

                }
                else if (comboPartyName.Text == "Plastene India Limited (Unit-VI)-2" && comboCompanyName.Text == "Plastene India Limited (Unit-VI)")
                {

                }
                else
                {
                    if (comboMRNNo.Text.Length == 0)
                    {
                        MessageBox.Show("Please select Prorer MRN No.");
                        return;
                    }
                    for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                    {
                        if (Convert.ToString(dataGridView1.Rows[i].Cells["Netwt"].Value).Length == 0)
                        {
                            MessageBox.Show("Please Select FG Code");
                            return;
                        }
                        if ((bool)dataGridView1.Rows[i].Cells[0].Value == true)
                            TotalNetwt += Utility.SafeConvertToDouble(dataGridView1.Rows[i].Cells["Netwt"].Value);
                    }
                    if (comboMRNNo.Text.Length > 0)
                    {
                        if (Math.Round(TotalNetwt, FrmMain.ERPQtyDigit) != Math.Round(Utility.SafeConvertToDouble(txtMRNQty.Text), FrmMain.ERPQtyDigit))
                        {
                            MessageBox.Show("Netwt is not match with MRN Qty");
                            return;
                        }
                        //check with Items in 
                    }
                    else
                    {
                        MessageBox.Show("Please select Prorer MRN No.");
                        return;
                    }
                    #region check with MRN and Itecode
                    int check = 0;
                    if (Database.OpenConnection(Utility.MaterialConnectionString))
                    {
                        if (cmbStatus.Text == "NeedleLoom")
                        {
                            check = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("select count(*) from MISNeedleOutsideRollEntry where StoreInwardNo='" + comboMRNNo.SelectedValue + "' and FGITEMCODE='" + comboItem.SelectedValue + "'"));
                        }
                        else
                        {
                            check = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("select count(*) from MISOutsideRollEntry where StoreInwardNo='" + comboMRNNo.SelectedValue + "' and FGITEMCODE='" + comboItem.SelectedValue + "'"));
                        }
                        if (check > 0)
                        {
                            MessageBox.Show("Inward is already taken against this MRN for selected Item.");
                            return;
                        }
                    }
                    #endregion
                }

                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {

                    DialogResult drs = MessageBox.Show("Do you want to save Roll Receipt entry on: " + dateLoomEntry.Text + "?"
                         , "Outside Roll Receipt Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (drs.CompareTo(DialogResult.Yes) == 0)
                    {
                        string preRollNo = "";
                        if (cmbStatus.Text == "NeedleLoom")
                        {
                            preRollNo = ProductionCommonFunction.RollNo(comboCompanyName.Text, "OutNeedleLoom", ProdCode, Convert.ToDateTime(dateLoomEntry.Value));
                        }
                        else
                        {
                            preRollNo = ProductionCommonFunction.RollNo(comboCompanyName.Text, "OutLoom", ProdCode, Convert.ToDateTime(dateLoomEntry.Value));
                        }

                        string NewRollNo = "";
                        blnTran = false;
                        Database.BeginTransaction();
                        blnTran = true;
                        #region Start enter data in Loom

                        if (cmbStatus.Text == "Loom")
                        {
                            Database.myreader = Database.GetExecuteReaderCommand("select groupsrno+1 from MISOutsideRollEntry order by Groupsrno desc");
                            Groupsrno = Utility.SafeConvertToDouble(Database.ExecuteScalar("select max(groupsrno)+1 from MISOutsideRollEntry  "));

                            #region Check For FG Code
                            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                            {
                                if (Convert.ToString(dataGridView1.Rows[i].Cells["FGItemCode"].Value).Length == 0)
                                {
                                    MessageBox.Show("Please Select FG Code");
                                    return;
                                }
                                #region Check Item availble in Warehouse or not
                                int Rec = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("Select count(*) from Warehouse where itemcode='" +
                                    dataGridView1.Rows[i].Cells["FGItemCode"].Value + "' and companyname='" + comboCompanyName.Text + "' and  " +
                                    " warehousename='Roll Material Godown'"));
                                if (Rec == 0)
                                {
                                    Database.GetExecuteNonQueryCommand("Insert into warehouse (ItemCode,ItemName,GroupName,Deptt,Minlevel,Maxlevel,ReOrder,Unit,StkInHand,TypeVendor,NameVendor,EmailVendor,QtyOrder,MnthlyConsum,Rate,CompanyName,LoginName,Dummy1,OpeningStock,SubGroupName,WareHouseName) " +
                                        "select ItemCode,ItemName,GroupName,Deptt,Minlevel,Maxlevel,ReOrder,Unit,0 StkInHand,TypeVendor,NameVendor,EmailVendor,QtyOrder,MnthlyConsum,Rate,CompanyName,LoginName,Dummy1,OpeningStock,SubGroupName,'Roll Material Godown' from item where itemcode='" +
                                        dataGridView1.Rows[i].Cells["FGItemCode"].Value + "' and companyname='" + comboCompanyName.Text + "'");
                                }
                                #endregion
                            }
                            #endregion

                            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                            {
                                //RollIndexNo++;
                                if ((bool)dataGridView1.Rows[i].Cells[0].Value == true)
                                {

                                    string NewRollNo1 = "";
                                    RollIndex = Utility.SafeConvertToDouble(preRollNo.Substring(preRollNo.Length - 5));
                                    string LamRollNo = Convert.ToString(dataGridView1.Rows[i].Cells["LamRollNo"].Value);
                                    string iscoated = Convert.ToString(dataGridView1.Rows[i].Cells["IsCoated"].Value);
                                    if (LamRollNo.Length != 0 || iscoated.ToString().ToUpper() == "YES")
                                    {
                                        NewRollNo1 = preRollNo + "L";
                                    }
                                    else
                                    {
                                        NewRollNo1 = preRollNo;
                                    }
                                    string invNo = Convert.ToString(dataGridView1["InvNo", i].Value);
                                    invNo = (invNo.Length == 0 ? comboInvNo.Text : invNo);
                                    Database.GetExecuteNonQueryCommand("insert into MISOutsideRollEntry (Material, PartyRollNo, RollNo, Size, Type, ReqGSM, Colour, " +
                                        " Sector, Mesh, PartyName, MarketingInvNo,  Quality, IsCoated, Metre, GrossWt, TareWt, NetWt, ActualGPM, ActualGSM, Remarks, " +
                                        " Companyname, FromPartyName, InvNo, Sysdate, UserName, GroupSrno, RollIndex,FGItemCode,StoreInwardNo) values('"
                                        + dataGridView1["Material", i].Value + "','"
                                        + dataGridView1["PartyRollNo", i].Value + "','" 
                                        + NewRollNo1 + "',"
                                        + dataGridView1["Size", i].Value + ",'"
                                        + dataGridView1["Type", i].Value + "','"
                                        + dataGridView1["reqGsm", i].Value + "','"
                                        + dataGridView1["Color", i].Value + "','"
                                        + dataGridView1["Sector", i].Value + "','"
                                        + dataGridView1["Mesh", i].Value + "','"
                                        + dataGridView1["ForPartyName", i].Value + "' ,'"
                                        + dataGridView1["PONO", i].Value + "' ,'"
                                        + dataGridView1["Quality", i].Value + "','"
                                        + dataGridView1["IsCoated", i].Value + "',"
                                        + dataGridView1["Meter", i].Value + ","
                                        + dataGridView1["GrossWt", i].Value + ","
                                        + dataGridView1["TareWt", i].Value + ","
                                        + dataGridView1["NetWt", i].Value + ","
                                        + dataGridView1["ActualGPM", i].Value + ",'"
                                        + dataGridView1["ActualGSM", i].Value + "','"
                                        + dataGridView1["Remarks", i].Value + "','"
                                        + comboCompanyName.Text + "','"
                                        + comboPartyName.Text + "','"
                                        + dataGridView1["InvNo", i].Value + "','"
                                        + dateLoomEntry.Value.ToString("yyyy-MM-dd") + "','"
                                        + FrmMain.UserName + "',"
                                        + Groupsrno + "," + RollIndex + ",'"
                                        + dataGridView1["FGItemCode", i].Value + "','" + comboMRNNo.SelectedValue + "')");

                                    Database.GetExecuteNonQueryCommand("Update MISRollforDespatch set isFreeze='true' where transid='" + dataGridView1.Rows[i].Cells["transid"].FormattedValue + "'");

                                    Database.GetExecuteNonQueryCommand("Update Warehouse set stkinHand=Round(stkinHand + "
                                                + ProductionCommonFunction.SafeConvertToDouble(dataGridView1["NetWt", i].FormattedValue)
                                                + ",2) where CompanyName='" + comboCompanyName.Text + "' and WarehouseName='Roll Material Godown' and ItemCode='"
                                                + Convert.ToString(dataGridView1.Rows[i].Cells["FGItemCode"].Value) + "'");

                                    RollIndex++;
                                    NewRollNo = preRollNo.Substring(0, preRollNo.Length - 5) + "" + (string.Format("{0:00000.#}", RollIndex));
                                    preRollNo = NewRollNo;
                                    isentry = true;
                                }
                            }
                        }
                        #endregion
                        #region Start enter Data in NeedleLoom
                        if (cmbStatus.Text == "NeedleLoom")
                        {
                            preRollNo = ProductionCommonFunction.RollNo(comboCompanyName.Text, "OutNeedleLoom", ProdCode, Convert.ToDateTime(dateLoomEntry.Value));
                            NewRollNo = "";

                            #region Check For FG Code
                            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                            {
                                if (Convert.ToString(dataGridView1.Rows[i].Cells["FGItemCode"].Value).Length == 0)
                                {
                                    MessageBox.Show("Please Select FG Code");
                                    return;
                                }
                                #region Check Item availble in Warehouse or not
                                int Rec = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("Select count(*) from Warehouse where itemcode='" +
                                    dataGridView1.Rows[i].Cells["FGItemCode"].Value + "' and companyname='" + comboCompanyName.Text + "' and  " +
                                    " warehousename='Roll Material Godown'"));
                                if (Rec == 0)
                                {
                                    Database.GetExecuteNonQueryCommand("Insert into warehouse (ItemCode,ItemName,GroupName,Deptt,Minlevel,Maxlevel,ReOrder,Unit,StkInHand,TypeVendor,NameVendor,EmailVendor,QtyOrder,MnthlyConsum,Rate,CompanyName,LoginName,Dummy1,OpeningStock,SubGroupName,WareHouseName) " +
                                        "select ItemCode,ItemName,GroupName,Deptt,Minlevel,Maxlevel,ReOrder,Unit,0 StkInHand,TypeVendor,NameVendor,EmailVendor,QtyOrder,MnthlyConsum,Rate,CompanyName,LoginName,Dummy1,OpeningStock,SubGroupName,'Roll Material Godown' from item where itemcode='" +
                                        dataGridView1.Rows[i].Cells["FGItemCode"].Value + "' and companyname='" + comboCompanyName.Text + "'");
                                }
                                #endregion
                            }
                            #endregion

                            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                            {
                                if (dataGridView1.Rows[i].Cells[8].FormattedValue.ToString() == "")
                                    dataGridView1[8, i].Value = ".";
                                if ((bool)dataGridView1.Rows[i].Cells[0].Value == true)
                                {
                                    RollIndex = Utility.SafeConvertToDouble(preRollNo.Substring(preRollNo.Length - 5));


                                    Database.GetExecuteNonQueryCommand("insert into MISNeedleOutsideRollEntry(PartyRollNo, RollNo, Size, ReqGPM, color, Marking, Quality, " +
                                        " NetWt, Remarks, Companyname, sysdate, Partyname, Invno, RollIndex, Party_Name, MarkatingInvNo,vUserName,FGITEMCODE,StoreInwardNo) " +
                                        " values('" + dataGridView1["PartyRollNo", i].Value + "','"
                                        + preRollNo + "'," + dataGridView1["Size", i].Value + ",'"
                                        + dataGridView1["reqGsm", i].Value + "','" + dataGridView1["Color", i].Value + "','"
                                        + dataGridView1["Type", i].Value + "','"
                                        + dataGridView1["Quality", i].Value + "',"
                                        + dataGridView1["NetWt", i].Value + ",'" + dataGridView1["Remarks", i].Value + "','"
                                        + comboCompanyName.Text + "','" + dateLoomEntry.Value.ToString("yyyy-MM-dd") + "','" + comboPartyName.Text + "','"
                                        + dataGridView1["InvNo", i].Value + "',"
                                        + RollIndex + ",'" + dataGridView1["ForPartyName", i].Value + "','" + dataGridView1["PONO", i].Value
                                        + "','" + FrmMain.UserName + "','" + dataGridView1["FGItemCode", i].Value + "','" + comboMRNNo.SelectedValue + "')");



                                    Database.GetExecuteNonQueryCommand("Update Warehouse set stkinHand=Round(stkinHand + "
                                                + ProductionCommonFunction.SafeConvertToDouble(dataGridView1["NetWt", i].FormattedValue)
                                                + ",2) where CompanyName='" + comboCompanyName.Text + "' and WarehouseName='Roll Material Godown' and ItemCode='"
                                                + Convert.ToString(dataGridView1.Rows[i].Cells["FGItemCode"].Value) + "'");

                                    RollIndex++;
                                    NewRollNo = preRollNo.Substring(0, preRollNo.Length - 5) + "" + (string.Format("{0:00000.#}", RollIndex));
                                    preRollNo = NewRollNo;
                                }
                                isentry = true;
                            }
                        }
                        #endregion

                        if (isentry)
                        {
                            Database.CommitTransaction();
                            blnTran = false;
                            Database.Closeconnection();
                            Utility.UserInformation("Save ", "Internal Outside ROLL receipt " + dateLoomEntry.Value.ToString("yyyy-MM-dd") + "is Saved for GROUPSRNO " + Groupsrno);
                            MessageBox.Show("Data Saved Succesfully");
                            //isclear = true;

                            dataGridView1.DataSource = null;
                            dtRollDtl.Dispose();
                            comboMRNNo.DataSource = null;
                            comboInvNo.DataSource = null;
                            comboMRNNo.Text = "";
                            comboInvNo.Text = "";
                            chkInvoiceList.Items.Clear();
                            chkInvoiceList.Text = "";
                            fillData();
                            //isclear = false;
                            //dataGridView1.Rows.Clear();
                        }
                        else
                        {
                            Database.RollBackTransaction();
                            MessageBox.Show("Please select roll to take receipt.");
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                if (blnTran)
                    Database.RollBackTransaction();
                ErrorMessageBox.Show(ex);

            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {

                    DialogResult drs = MessageBox.Show("Do you want to Freeze this Roll on: " + dateLoomEntry.Text + "?"
                             , "Outside Roll Freeze Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (drs.CompareTo(DialogResult.Yes) == 0)
                    {
                        Database.BeginTransaction();

                        for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                        {
                            if ((bool)dataGridView1.Rows[i].Cells[0].Value == true)
                            {
                                Database.GetExecuteNonQueryCommand("Update MISRollforDespatch set isFreeze='true' where transid='" + dataGridView1.Rows[i].Cells["transid"].FormattedValue + "'");

                                Utility.UserInformation("Save ", "Internal Outside ROLL Freeze for TransId '" + dataGridView1.Rows[i].Cells["transid"].FormattedValue + "' from MISRollforDespatch transid.");
                            }
                        }

                        Database.CommitTransaction();
                        MessageBox.Show("Roll Freeze Suuccessfully.");

                        dataGridView1.DataSource = null;
                        dtRollDtl.Dispose();
                        fillData();

                    }
                }
            }
            catch (Exception ex)
            {
                Database.RollBackTransaction();
                ErrorMessageBox.Show(ex);

            }
        }


        private void selectCheckRollsToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentCell == null
            || dataGridView1.CurrentCell.RowIndex == -1)
                return;

            Tools.ToolsCommonFunction.CheckSelectedRows_Datagridview(ref dataGridView1, dataGridView1.CurrentCell.ColumnIndex);
        }

        private void buttonInitialize_Click(object sender, EventArgs e)
        {


            comboPartyName.DataSource = null;
            comboInvNo.DataSource = null;
            chkInvoiceList.Items.Clear();
            chkInvoiceList.Text = "";
            fillData();


        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboPartyName.Text == "Plastene India Ltd - Unit 6 (II)-Purchase" && comboCompanyName.Text == "Plastene India Limited (Unit-VI)")
            {
                DataTable dtinvNo = dtRollDtl.Copy();
                dtinvNo.DefaultView.RowFilter = "partyName='Plastene India Limited (Unit-VI)-2' AND LoomTYPE='" + cmbStatus.Text + "'";
                comboInvNo.DataSource = dtinvNo.DefaultView.ToTable(true, "Invno").Copy();
                comboInvNo.DisplayMember = "InvNo";
                comboInvNo.ValueMember = "InvNo";

                comboItem.DataSource = null;
                txtMRNQty.Text = "";
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            fillData();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            fillData();
        }

        private void comboMRNNo_SelectedIndexChanged(object sender, EventArgs e)
        {

            //comboInvNo.DataSource = dtFirmName.DefaultView.ToTable(true, "Invno").Copy();
            //comboInvNo.DisplayMember = "InvNo";
            //comboInvNo.ValueMember = "InvNo";

            if (comboMRNNo.Text == "System.Data.DataRowView")
                return;

            DataTable dtinvno = dtMRN;
            dtinvno.DefaultView.RowFilter = "mrno='" + comboMRNNo.Text + "'";
            comboInvNo.DataSource = dtinvno.DefaultView.ToTable(true, "billno");// dtinvno.defaultview.totable(true, "mrno").copy();
            comboInvNo.DisplayMember = "billno";
            comboInvNo.ValueMember = "billno";


        }

        private void comboInvNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboInvNo.SelectedValue == "System.Data.DataRowView")
                    return;

                comboInvNo.Enabled = true;
                //string strsql = "select distinct MRNo,SrNo,partyname,ItemCode,Unit ,sum(AcceptedQty) as Qty from Vw_StoreInwards V where CompanyName='"
                //    + comboCompanyName.Text + "' and PartyName='" + comboPartyName.Text + "' and srno='" + comboMRNNo.SelectedValue + "' " +
                //    "   group by MRNo,SrNo,partyname,Unit,ItemCode order by Srno";
                //using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(Utility.MaterialConnectionString))
                //{
                //    //textInvno.Items.Clear();
                //    conn.Open();
                //    System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(strsql, conn);
                //    System.Data.SqlClient.SqlDataReader reader = cmd.ExecuteReader();
                //    if (reader.Read())
                //    {
                //        txtMRNQty.Text = Math.Round(Utility.SafeConvertToDouble(reader["Qty"]), FrmMain.ERPQtyDigit).ToString();
                //    }
                //    reader.Close();
                //}



                comboItem.Text = "";
                comboItem.DataSource = null;
                comboItem.Enabled = true;
                string strsql = "select distinct ItemCode,ItemName from Vw_StoreInwards V where CompanyName='"
                    + comboCompanyName.Text + "' and PartyName='" + comboPartyName.Text + "' and srno='" + comboMRNNo.SelectedValue + "' and " +
                    " V.MISCATEGORY='SF' and (itemname not like '%cutpc%' ) and (v.misgrupitem like '%Fabric%' or v.misgrupitem like '%Webbing%')  group by ItemCode,ItemName";
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(Utility.MaterialConnectionString))
                {
                    //textInvno.Items.Clear();
                    conn.Open();
                    System.Data.SqlClient.SqlDataAdapter Adapter = new System.Data.SqlClient.SqlDataAdapter();
                    Adapter.SelectCommand = new System.Data.SqlClient.SqlCommand(strsql, conn);
                    DataTable dtItem = new DataTable();
                    Adapter.Fill(dtItem);
                    comboItem.DataSource = null;
                    comboItem.DataSource = dtItem;
                    comboItem.DisplayMember = "itemName";
                    comboItem.ValueMember = "ItemCode";
                }

            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
        }

        private void comboCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboCompanyName.Text == "System.Data.DataRowView" ||
                    comboCompanyName.Text.Length == 0)
                    return;
                if (comboCompanyName.Text == "Plastene India Limited (Unit-VI)-2")
                {
                    if (dtRollDtl == null) return;

                    if (dtRollDtl.Rows.Count == 0) return;
                    comboPartyName.DataSource = dtRollDtl.DefaultView.ToTable(true, "PartyName").Copy();
                    comboPartyName.DisplayMember = "PartyName";
                    comboPartyName.ValueMember = "PartyName";
                    comboPartyName.SelectedIndex = -1;
                    comboInvNo.DataSource = dtRollDtl.DefaultView.ToTable(true, "Invno").Copy();
                    comboInvNo.DisplayMember = "InvNo";
                    comboInvNo.ValueMember = "InvNo";
                }
                else
                {
                    ProductionCommonFunction.LoadInternalVendorUnlockDT(comboPartyName, comboCompanyName.Text, dateLoomEntry.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            string strsql = "select distinct MRNo,SrNo,partyname,ItemCode,Unit ,sum(AcceptedQty) as Qty from Vw_StoreInwards V where CompanyName='"
                 + comboCompanyName.Text + "' and PartyName='" + comboPartyName.Text + "' and srno='" + comboMRNNo.SelectedValue + "' and " +
                 " itemcode='" + comboItem.SelectedValue + "' and billno='" + comboInvNo.Text + "' group by MRNo,SrNo,partyname,Unit,ItemCode order by Srno";
            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(Utility.MaterialConnectionString))
            {
                //textInvno.Items.Clear();
                conn.Open();
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(strsql, conn);
                System.Data.SqlClient.SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtMRNQty.Text = Math.Round(Utility.SafeConvertToDouble(reader["Qty"]), FrmMain.ERPQtyDigit).ToString();
                }
                reader.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {

                dtRollDtl = new DataTable();
                dtRollDtl = Database.GetDataTable("select *   from vw_Prod_OutsideRollInternal where ReceivingCompany='" + comboCompanyName.Text + "' and sysdate between '" +
                    AccountCommonFunction.FinancialYearStart().ToString("yyyy-MM-dd 00:00:00") + "' and '"
                    + dateLoomEntry.Value.ToString("yyyy-MM-dd 23:59:59") + "' and LoomType='" + cmbStatus.Text + "' and PartyName in (" +
                    "select name from factoryinfo where SrNo in (select InternalVendor.actualCompanyId from InternalVendor where FirmName ='" +
                    comboPartyName.Text + "')) Order by Invno asc");// and vw_Prod_OutsideRollInternal.Invno not in ( select invno from MISOutsideRollEntry)");



                DataTable dtFirmName = dtRollDtl.Copy();

                DataTable temp = dtFirmName.DefaultView.ToTable(true, "Invno");

                chkInvoiceList.Items.Clear();
                chkInvoiceList.Text = "";
                for (int i = 0; i <= temp.Rows.Count - 1; i++)
                {
                    chkInvoiceList.Items.Add(temp.Rows[i]["InvNo"].ToString());
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkInvoiceList.CheckedItems.Count == 0)
                    return;
                DataTable dtTemp = dtRollDtl.Copy();
                DataTable dtload = new DataTable();

                for (int P = 0; P <= chkInvoiceList.CheckedItems.Count - 1; P++)
                {
                    #region load Selected Inv
                    string Invno = chkInvoiceList.CheckedItems[P].ToString();
                    if (comboCompanyName.Text == "Plastene India Limited (Unit-VI)-2" && comboPartyName.Text == "Plastene India Limited (Unit-VI)")
                    {
                        txtMRNQty.Text = "";
                        dtTemp.DefaultView.RowFilter = "ReceivingCompany='" + comboCompanyName.Text + "' and invNo='" + Invno
                            + "' and   LoomType='" + cmbStatus.Text + "'";
                        dtTemp.DefaultView.Sort = "invNo asc";
                        if (dtTemp.DefaultView.ToTable().Rows.Count == 0)
                        {
                            continue;
                        }
                    }
                    else if (comboPartyName.Text == "Plastene India Limited (Unit-VI)-2" && comboCompanyName.Text == "Plastene India Limited (Unit-VI)")
                    {
                        txtMRNQty.Text = "";
                        dtTemp.DefaultView.RowFilter = "ReceivingCompany='" + comboCompanyName.Text + "' and invNo='" + Invno
                            + "' and   LoomType='" + cmbStatus.Text + "'";
                        dtTemp.DefaultView.Sort = "invNo asc";
                        if (dtTemp.DefaultView.ToTable().Rows.Count == 0)
                        {
                            continue;
                        }
                    }
                    else
                    {

                        dtTemp.DefaultView.RowFilter = "ReceivingCompany='" + comboCompanyName.Text + "' and invNo='" + Invno
                            + "' and FGItemCode='" + comboItem.SelectedValue + "' and LoomType='" + cmbStatus.Text + "'";
                        dtTemp.DefaultView.Sort = "invNo asc";
                        if (dtTemp.DefaultView.ToTable().Rows.Count == 0)
                        {
                            continue;
                        }
                    }
                    dtload.Merge(dtTemp.DefaultView.ToTable().Copy());
                    #endregion
                }
                if (dtload.Rows.Count == 0)
                {
                    cmbStatus.Text = "";
                    dataGridView1.DataSource = null;
                    throw new ERPErrorException("No data found");
                }
                dtload.DefaultView.Sort = "invNo asc";

                if (dtload.DefaultView.ToTable(true).Rows.Count > 0)
                {
                    dataGridView1.DataSource = null;
                    if (txtMRNQty.Text.Length == 0 && (comboCompanyName.Text == "Plastene India Limited (Unit-VI)-2" && comboPartyName.Text == "Plastene India Limited (Unit-VI)"))
                    {
                        DataTable dt1 = dtload.DefaultView.ToTable().Copy();
                        txtMRNQty.Text = dt1.Compute("sum(NetWt)", "").ToString();
                    }
                    if (txtMRNQty.Text.Length == 0 && (comboPartyName.Text == "Plastene India Limited (Unit-VI)-2" && comboCompanyName.Text == "Plastene India Limited (Unit-VI)"))
                    {
                        DataTable dt1 = dtload.DefaultView.ToTable().Copy();
                        txtMRNQty.Text = dt1.Compute("sum(NetWt)", "").ToString();
                    }
                    dataGridView1.DataSource = dtload.DefaultView.ToTable(true, "#", "Material", "Despatch RollNo", "LamRollNo", "PartyROllNo", "RollNo", "Size", "Type", "reqGsm", "Color", "Sector", "Mesh", "Quality", "IsCoated", "Meter", "GrossWT", "TareWt", "NetWt", "ActualGpM", "ActualGSM", "sysdate", "Remarks", "TransId", "ForPartyName", "PONO", "LoomType", "FGItemCode", "InvNo").Copy();
                }
                else
                {
                    cmbStatus.Text = "";
                    dataGridView1.DataSource = null;
                    throw new ERPErrorException("No data found");
                }
                getrollno();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



    }
}

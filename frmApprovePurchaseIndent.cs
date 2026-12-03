using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Data.SqlClient;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.Shared.Interop;
using CrystalDecisions.Shared;
using CrystalDecisions.ReportSource;
using CrystalDecisions.CrystalReports.Engine;

namespace ERP
{
    public partial class frmApprovePurchaseIndent : Form
    {
        Timer timer1 = new Timer();
        double Authority = 0;
        public frmApprovePurchaseIndent()
        {
            InitializeComponent();
            Tools.CallFunction.Form_Load(Form_Load, this.Name);
        }

        private void Form_Load()
        {
            timer1.Interval = 30000;
            timer1.Tick += new EventHandler(refreshNotification);
            //timer1.Start();
            this.Disposed += (s, e) => { timer1.Stop(); timer1.Dispose(); };

            try
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    if (!FrmMain.IsCreateStoreHOD && FrmMain.UserName != "naresh.burad")
                    {
                        Database.myreader = Database.GetExecuteReaderCommand("select top 1 Authority from IndentAllocation where Username='" + FrmMain.UserName + "'");
                        if (Database.myreader.Read())
                            Authority = (int)(Database.myreader[0]);
                        Database.myreader.Close();
                    }

                    mmCommonFunction.BindComboCompany(comboBox1);
                    comboBox1.Text = frmDefaultVale.CompanyName;
                    refresh();
                }
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }
        }

        private void frmApprovePurchaseIndent_Load(object sender, EventArgs e)
        {
        }

        private void filldata()
        {
            label5.Text = "";

            TreeNode nodes = treeView1.SelectedNode;
              try
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    textDeptt.Text = "";
                    dataGridView1.Rows.Clear();
                    string companyname = Convert.ToString(Database.GetExecuteNonQueryCommand_retrun("select distinct CompanyName from StoreDeptt v where v.StoreCode='" + nodes.Text + "'"));
                    if (companyname != comboBox1.Text)
                        comboBox1.Text = companyname;

                    if (FrmMain.IsCreateStoreHOD && FrmMain.UserName !="naresh.burad")
                    {

                        //object obj = Database.GetExecuteScalarCommand_return("select count(*) from ApproveHODindent where Indentno = '"
                        //   + nodes.Text + "' and Status = 'Pending' and approvalname = '" + FrmMain.UserName + "' ");
                        //int count = Convert.ToInt32(obj);
                        //if (count > 0)
                        //    dataGridView1.Rows.Add(count);

                        int i = 0;
                        Database.myreader = Database.GetExecuteReaderCommand("select iteminfo.itemcode,iteminfo.itemdesc,iteminfo.qty,MnthConsum,required,Machinename," +
                            " iteminfo.Remarks,unit,stock,code,storedeptt.purpose,dbo.fn_LastPur_rate(storedeptt.CompanyName, iteminfo.itemcode )  AS LastPurRate,AvgMnthConum from iteminfo with(nolock) inner join storedeptt with(nolock) " +
                            " on storedeptt.storecode = iteminfo.storecode  inner join approvehodindent with(nolock) on approvehodindent.indentSubCode = iteminfo.Code  where iteminfo.storecode = '" +
                                      nodes.Text + "' and status = 'Pending' and ApprovalName = '" + FrmMain.UserName.Trim() + "'  ");
                        while (Database.myreader.Read())
                        {
                            dataGridView1.Rows.Add(
                                "True",
                                Database.myreader[0],
                                Database.myreader[1],
                                Database.myreader[2],
                                Database.myreader[3],
                                Database.myreader[4],
                                Database.myreader[5],
                                Database.myreader[6],
                                Database.myreader[7],
                                Database.myreader[8],
                                Database.myreader[9],
                                Database.myreader[10],
                                Database.myreader[11],
                                Database.myreader[12]
                                
                                );
                            //dataGridView1.Rows[i].Cells[0].Value = "True";
                            //dataGridView1.Rows[i].Cells[1].Value = Database.myreader[0].ToString();
                            //dataGridView1.Rows[i].Cells[2].Value = Database.myreader[1].ToString();
                            //dataGridView1.Rows[i].Cells[3].Value = Database.myreader[2].ToString();
                            //dataGridView1.Rows[i].Cells[4].Value = Database.myreader[3].ToString();
                            //dataGridView1.Rows[i].Cells[5].Value = Database.myreader[4].ToString();
                            //dataGridView1.Rows[i].Cells[6].Value = Database.myreader[5].ToString();
                            //dataGridView1.Rows[i].Cells[7].Value = Database.myreader[6].ToString();
                            //dataGridView1.Rows[i].Cells[8].Value = Database.myreader[7].ToString();
                            //dataGridView1.Rows[i].Cells[9].Value = Database.myreader[8].ToString();
                            //dataGridView1.Rows[i].Cells[10].Value = Database.myreader[9].ToString();
                            //dataGridView1.Rows[i].Cells[11].Value = Database.myreader[10].ToString();
                            i++;
                        }
                        Database.myreader.Close();

                        Database.myreader = Database.GetExecuteReaderCommand("select Deptt from storedeptt where storecode = '" +
                                      nodes.Text + "'");
                        if (Database.myreader.Read())
                            textDeptt.Text = Database.myreader[0].ToString();
                        Database.myreader.Close();

                    }


                    //object obj = Database.GetExecuteScalarCommand_return("select count(*) from iteminfo where storecode = '"
                    //    + nodes.Text + "' and Approved = ''");
                    else
                    {
                        //object obj = Database.GetExecuteScalarCommand_return("select count(*) from Approveindent where Indentno = '"
                        //   + nodes.Text + "' and Status = 'Pending' and approvalname = '" + FrmMain.UserName + "' ");

                        //int count = Convert.ToInt32(obj);
                        //if (count > 0)
                        //    dataGridView1.Rows.Add(count);
                        Authority = Utility.SafeConvertToDouble((Database.GetExecuteNonQueryCommand_retrun("select top 1 Authority from IndentAllocation where Username='" + FrmMain.UserName.Trim() + "' and companyname in (select  distinct CompanyName FROM storedeptt with(nolock)  WHERE  storecode = '" + nodes.Text + "' )")));
                        int i = 0;
                        string STRSQL = "";
                        if (Authority == 1)
                        {
                            STRSQL = "select iteminfo.itemcode,iteminfo.itemdesc,iteminfo.qty,MnthConsum,required,Machinename," +
                                  " iteminfo.Remarks,unit,stock,code,storedeptt.purpose,dbo.fn_LastPur_rate(storedeptt.CompanyName, iteminfo.itemcode )  AS LastPurRate,AvgMnthConum from iteminfo with(nolock) inner join storedeptt with(nolock) " +
                                  " on storedeptt.storecode = iteminfo.storecode inner join approveindent with(nolock) on approveindent.indentSubCode = iteminfo.Code  where iteminfo.storecode = '" +
                                  nodes.Text + "'  and ApprovalName = '" + FrmMain.UserName.Trim() + "' and (Approved='' or Approved='Pending'  ) ";
                            // or  Approved='Approved' comment by manish on 28th Dec 2024


                         //   MessageBox.Show(STRSQL);
                            // nodes.Text + "'  and ApprovalName <> '" + FrmMain.UserName + "'  "; Approved='' and 

                            //STRSQL = "select iteminfo.itemcode,iteminfo.itemdesc,iteminfo.qty,MnthConsum,required,Machinename," +
                            //      " iteminfo.Remarks,unit,stock,code,storedeptt.purpose from iteminfo with(nolock) inner join storedeptt with(nolock) " +
                            //      " on storedeptt.storecode = iteminfo.storecode inner join approveindent with(nolock) on approveindent.indentSubCode = iteminfo.Code  where iteminfo.storecode = '" +
                            //      nodes.Text + "' and status = 'Pending' and ApprovalName = '" + FrmMain.UserName + "'  EXCEPT  " +
                            //      "select iteminfo.itemcode,iteminfo.itemdesc,iteminfo.qty,MnthConsum,required,Machinename," +
                            //      " iteminfo.Remarks,unit,stock,code,storedeptt.purpose from iteminfo with(nolock) inner join storedeptt with(nolock) " +
                            //      " on storedeptt.storecode = iteminfo.storecode inner join approveindent with(nolock) on approveindent.indentSubCode = iteminfo.Code  where iteminfo.storecode = '" +
                            //      nodes.Text + "' and (status = 'Pending' or status = 'Rejected') and ApprovalName <> '" + FrmMain.UserName + "'  ";
                        }
                        else
                        {
                            //STRSQL = "select iteminfo.itemcode,iteminfo.itemdesc,iteminfo.qty,MnthConsum,required,Machinename," +
                            //    " iteminfo.Remarks,unit,stock,code,storedeptt.purpose from iteminfo with(nolock) inner join storedeptt with(nolock) " +
                            //    " on storedeptt.storecode = iteminfo.storecode inner join approveindent with(nolock) on approveindent.indentSubCode = iteminfo.Code  where iteminfo.storecode = '" +
                            //    nodes.Text + "' and status = 'Pending' and ApprovalName = '" + FrmMain.UserName + "' ";


                            STRSQL = "select iteminfo.itemcode,iteminfo.itemdesc,iteminfo.qty,MnthConsum,required,Machinename," +
                              " iteminfo.Remarks,unit,stock,code,storedeptt.purpose,dbo.fn_LastPur_rate(storedeptt.CompanyName, iteminfo.itemcode )  AS LastPurRate,AvgMnthConum from iteminfo with(nolock) inner join storedeptt with(nolock) " +
                              " on storedeptt.storecode = iteminfo.storecode inner join approveindent with(nolock) on approveindent.indentSubCode = iteminfo.Code  where iteminfo.storecode = '" +
                               nodes.Text + "'  and status = 'Pending' and ApprovalName = '" + FrmMain.UserName.Trim() + "'  ";
                        }
                        Database.myreader = Database.GetExecuteReaderCommand(STRSQL);
                        while (Database.myreader.Read())
                        {
                            dataGridView1.Rows.Add(
                                "True",
                                Database.myreader[0],
                                Database.myreader[1],
                                Database.myreader[2],
                                Database.myreader[3],
                                Database.myreader[4],
                                Database.myreader[5],
                                Database.myreader[6],
                                Database.myreader[7],
                                Database.myreader[8],
                                Database.myreader[9],
                                Database.myreader[10],
                                Database.myreader[11], Database.myreader[12]
                                );
                            //dataGridView1.Rows[i].Cells[0].Value = "True";
                            //dataGridView1.Rows[i].Cells[1].Value = Database.myreader[0].ToString();
                            //dataGridView1.Rows[i].Cells[2].Value = Database.myreader[1].ToString();
                            //dataGridView1.Rows[i].Cells[3].Value = Database.myreader[2].ToString();
                            //dataGridView1.Rows[i].Cells[4].Value = Database.myreader[3].ToString();
                            //dataGridView1.Rows[i].Cells[5].Value = Database.myreader[4].ToString();
                            //dataGridView1.Rows[i].Cells[6].Value = Database.myreader[5].ToString();
                            //dataGridView1.Rows[i].Cells[7].Value = Database.myreader[6].ToString();
                            //dataGridView1.Rows[i].Cells[8].Value = Database.myreader[7].ToString();
                            //dataGridView1.Rows[i].Cells[9].Value = Database.myreader[8].ToString();
                            //dataGridView1.Rows[i].Cells[10].Value = Database.myreader[9].ToString();
                            //dataGridView1.Rows[i].Cells[11].Value = Database.myreader[10].ToString();
                            i++;
                        }
                        Database.myreader.Close();

                        Database.myreader = Database.GetExecuteReaderCommand("select Deptt from storedeptt where storecode = '" +
                                      nodes.Text + "'");
                        if (Database.myreader.Read())
                            textDeptt.Text = Database.myreader[0].ToString();
                        Database.myreader.Close();

                        Database.myreader = Database.GetExecuteReaderCommand("select ApprovalName from ApproveIndent where IndentNo = '" +
                                     nodes.Text + "' and status = 'Approved'");
                        if (Database.myreader.Read())
                            label5.Text = "Indent No " + nodes.Text + " is approved by Mr. " + Database.myreader[0].ToString().ToUpper();
                        Database.myreader.Close();
                    }
                    textComments.Text = "";
                    textcc.Text = "";
                    Database.myreader = Database.GetExecuteReaderCommand("select comments,Cc from CommentIndent where IndentNo = '"
                        + nodes.Text + "' and username = '" + FrmMain.UserName.Trim() + "'");
                    if (Database.myreader.Read())
                    {
                        textComments.Text = Database.myreader[0].ToString();
                        textcc.Text = Database.myreader[1].ToString();
                    }
                    Database.myreader.Close();
                    //Enter To List after selected Indent 
                    string loginname = "";
                    string email = "";
                    TxtEmailTo.Text = "";
                    Database.myreader = Database.GetExecuteReaderCommand("select loginname from storedeptt where Storecode = '"
                                  + nodes.Text + "'");
                    while (Database.myreader.Read())
                    {
                        loginname = Database.myreader[0].ToString();
                    }
                    Database.myreader.Close();
                    Database.Closeconnection();

                    if (loginname.Length > 0)
                    {
                        Database.OpenConnection(UtilityPayroll.ConnectionString);
                        Database.myreader = Database.GetExecuteReaderCommand("select email from loginrights where name = '"
                                          + loginname + "'");
                        while (Database.myreader.Read())
                            email = Database.myreader[0].ToString();
                        Database.myreader.Close();
                        TxtEmailTo.Text = email;
                        Database.Closeconnection();
                    }


                }
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);

            }
        }
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            filldata();
        }

        private void AllocateIndent(string IndentNo, string IndentSubcode)
        {
            if (FrmMain.IsCreateStoreHOD)
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    Database.GetExecuteNonQueryCommand("delete from approveIndent where IndentNo = '" + IndentNo
                        + "' and IndentSubcode = '"
                        + IndentSubcode + "'");
                }

                ArrayList ArrApproveName = new ArrayList();

                string Deptt = "";
                string Date = "";

                //ArrayList ArrDeptt = new ArrayList();
                Database.OpenConnection(Utility.MaterialConnectionString);
                Database.myreader = Database.GetExecuteReaderCommand("select distinct DepttReq,sysdate from storedeptt inner join iteminfo on storedeptt.storecode = iteminfo.storecode where storedeptt.storecode = '"
                 + IndentNo + "' and code = '" + IndentSubcode + "'");
                while (Database.myreader.Read())
                {
                    //   ArrDeptt.Add(Database.myreader[0]);
                    Deptt = Convert.ToString(Database.myreader[0]);
                    Date = AccountCommonFunction.SafeConvertToDate(Database.myreader[1]).ToString("yyyy-MM-dd");
                }
                Database.myreader.Close();

                // for (int j = 0; j < ArrDeptt.Count; j++)
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select username from IndentAllocation where companyname = '"
                                + comboBox1.Text + "' and  Deptt like '%" + Deptt + "%'");
                    while (Database.myreader.Read())
                        ArrApproveName.Add(Database.myreader[0].ToString());
                    Database.myreader.Close();

                    for (int i = 0; i < ArrApproveName.Count; i++)
                    {
                        if (Database.OpenConnection(Utility.MaterialConnectionString))
                        {
                            ArrayList ArrIndentSubCode = new ArrayList();
                            Database.GetExecuteNonQueryCommand("insert into approveIndent values('" + IndentNo
                                   + "','" + IndentSubcode
                                + "','" + ArrApproveName[i].ToString() + "','Pending','" + Date + "',null)");
                        }
                    }
                }
            }
        }

        private string SetIndentApprovalAllocation(string storecode)
        {
            string signal = "";
            Database.myreader = Database.GetExecuteReaderCommand("Select * from approveIndent where IndentNo = '"
             + storecode + "' and status = 'Approved'");
            while (Database.myreader.Read())
                signal += "*";
            Database.myreader.Close();

            if (signal == "")
                signal = "#";

            Database.GetExecuteNonQueryCommand("update storedeptt set IndentSignal = '"
             + signal + "' where Storecode = '" + storecode + "'");

            return signal;
        }



        private bool ConfirmGroupCompanyStock()
        {
            // These are the group companies whose Item.StkInHand values are to be shown.
            string[] companyNames = new string[]
            {
                "HCP Plastene Bulkpack Ltd",
                "HCP Plastene Bulkpack Ltd (UNIT - IV)",
                "HCP Plastene Bulkpack ltd (Vadodara)",
                "K.P. WOVEN PRIVATE LIMITED",
                "Plastene India Limited",
                "Plastene India Limited (Unit -II)",
                "Plastene Polyfilms Limited",
                "Oswal Extrusion Limited"
            };

            try
            {
                // Collect only checked indent items. ItemCode = column 1, Unit = column 8.
                DataTable selectedItems = new DataTable();
                selectedItems.Columns.Add("ItemCode", typeof(string));
                selectedItems.Columns.Add("ItemName", typeof(string));
                selectedItems.Columns.Add("Unit", typeof(string));

                Dictionary<string, string> itemUnits = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, string> itemNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    DataGridViewRow gridRow = dataGridView1.Rows[i];
                    if (gridRow.Cells[0].Value == null || gridRow.Cells[1].Value == null)
                        continue;

                    if (!Convert.ToBoolean(gridRow.Cells[0].Value))
                        continue;

                    string itemCode = Convert.ToString(gridRow.Cells[1].Value).Trim();
                    string itemName = Convert.ToString(gridRow.Cells[2].Value).Trim();
                    string unit = Convert.ToString(gridRow.Cells[8].Value).Trim();

                    if (itemCode.Length == 0 || itemUnits.ContainsKey(itemCode))
                        continue;

                    itemNames.Add(itemCode, itemName);
                    itemUnits.Add(itemCode, unit);
                    selectedItems.Rows.Add(itemCode, itemName, unit);
                }

                // No checked item means there is nothing to display; retain existing approval flow.
                if (selectedItems.Rows.Count == 0)
                    return true;

                DataTable stockTable = new DataTable();
                stockTable.Columns.Add("ItemCode", typeof(string));
                stockTable.Columns.Add("ItemName", typeof(string));

                StringBuilder sql = new StringBuilder();
                sql.Append("SELECT ItemCode");

                for (int c = 0; c < companyNames.Length; c++)
                {
                    string aliasName = companyNames[c].Replace("]", "]]" );
                    sql.Append(", ISNULL(MAX(CASE WHEN CompanyName = @Company");
                    sql.Append(c.ToString());
                    sql.Append(" THEN StkInHand END), 0) AS [");
                    sql.Append(aliasName);
                    sql.Append("]");
                    stockTable.Columns.Add(companyNames[c], typeof(decimal));
                }

                // Total stock across all group companies.
                stockTable.Columns.Add("Total", typeof(decimal));

                sql.Append(" FROM Item WHERE ItemCode IN (");
                for (int i = 0; i < selectedItems.Rows.Count; i++)
                {
                    if (i > 0)
                        sql.Append(",");
                    sql.Append("@Item");
                    sql.Append(i.ToString());
                }
                sql.Append(") AND CompanyName IN (");
                for (int c = 0; c < companyNames.Length; c++)
                {
                    if (c > 0)
                        sql.Append(",");
                    sql.Append("@Company");
                    sql.Append(c.ToString());
                }
                sql.Append(") GROUP BY ItemCode");

                DataTable dbStock = new DataTable();
                using (SqlConnection connection = new SqlConnection(Utility.MaterialConnectionString))
                using (SqlCommand command = new SqlCommand(sql.ToString(), connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    for (int i = 0; i < selectedItems.Rows.Count; i++)
                    {
                        command.Parameters.AddWithValue("@Item" + i.ToString(), Convert.ToString(selectedItems.Rows[i]["ItemCode"]));
                    }

                    for (int c = 0; c < companyNames.Length; c++)
                    {
                        command.Parameters.AddWithValue("@Company" + c.ToString(), companyNames[c]);
                    }

                    adapter.Fill(dbStock);
                }

                // Index database stock rows by ItemCode, avoiding DataTable expression parsing.
                Dictionary<string, DataRow> stockRows = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow stockRow in dbStock.Rows)
                {
                    string code = Convert.ToString(stockRow["ItemCode"]).Trim();
                    if (code.Length > 0 && !stockRows.ContainsKey(code))
                        stockRows.Add(code, stockRow);
                }

                foreach (DataRow selectedRow in selectedItems.Rows)
                {
                    string itemCode = Convert.ToString(selectedRow["ItemCode"]);
                    DataRow displayRow = stockTable.NewRow();
                    displayRow["ItemCode"] = itemCode;
                    displayRow["ItemName"] = itemNames[itemCode];

                    DataRow dbRow = null;
                    stockRows.TryGetValue(itemCode, out dbRow);

                    decimal totalStock = 0;

                    for (int c = 0; c < companyNames.Length; c++)
                    {
                        decimal stock = 0;
                        if (dbRow != null && dbStock.Columns.Contains(companyNames[c]))
                        {
                            if (dbRow[companyNames[c]] != DBNull.Value)
                                stock = Convert.ToDecimal(dbRow[companyNames[c]]);
                        }

                        displayRow[companyNames[c]] = stock;
                        totalStock += stock;
                    }

                    displayRow["Total"] = totalStock;
                    stockTable.Rows.Add(displayRow);
                }

                // Keep ItemCode, ItemName and Unit together at the beginning.
                DataColumn unitColumn = new DataColumn("Unit", typeof(string));
                stockTable.Columns.Add(unitColumn);
                unitColumn.SetOrdinal(2);
                foreach (DataRow displayRow in stockTable.Rows)
                    displayRow["Unit"] = itemUnits[Convert.ToString(displayRow["ItemCode"])];

                using (Form popup = new Form())
                {
                    popup.Text = "Group Company Stock - Confirm Indent Approval";
                    popup.StartPosition = FormStartPosition.CenterParent;
                    popup.Size = new Size(1380, 620);
                    popup.MinimumSize = new Size(900, 450);
                    popup.FormBorderStyle = FormBorderStyle.Sizable;
                    popup.MaximizeBox = true;
                    popup.MinimizeBox = false;

                    DataGridView grid = new DataGridView();
                    grid.Name = "dgvGroupCompanyStock";
                    grid.Dock = DockStyle.Fill;
                    grid.ReadOnly = true;
                    grid.AllowUserToAddRows = false;
                    grid.AllowUserToDeleteRows = false;
                    grid.AllowUserToResizeRows = false;
                    grid.RowHeadersVisible = false;
                    grid.AutoGenerateColumns = true;
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                    grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    grid.MultiSelect = false;
                    grid.DataSource = stockTable;
                    grid.ColumnHeadersHeight = 38;
                    grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                    grid.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
                    grid.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;

                    if (grid.Columns.Contains("ItemCode"))
                        grid.Columns["ItemCode"].Width = 125;
                    if (grid.Columns.Contains("ItemName"))
                        grid.Columns["ItemName"].Width = 240;
                    if (grid.Columns.Contains("Unit"))
                        grid.Columns["Unit"].Width = 75;

                    for (int c = 0; c < companyNames.Length; c++)
                    {
                        if (grid.Columns.Contains(companyNames[c]))
                        {
                            grid.Columns[companyNames[c]].Width = 155;
                            grid.Columns[companyNames[c]].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            grid.Columns[companyNames[c]].DefaultCellStyle.Format = "N2";
                        }
                    }

                    if (grid.Columns.Contains("Total"))
                    {
                        grid.Columns["Total"].Width = 115;
                        grid.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        grid.Columns["Total"].DefaultCellStyle.Format = "N2";
                        grid.Columns["Total"].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }

                    Panel bottomPanel = new Panel();
                    bottomPanel.Dock = DockStyle.Bottom;
                    bottomPanel.Height = 58;

                    Label message = new Label();
                    message.Text = "Review the available stock in all group companies. Do you want to continue with approval?";
                    message.AutoSize = false;
                    message.TextAlign = ContentAlignment.MiddleLeft;
                    message.Location = new Point(10, 10);
                    message.Height = 38;
                    message.Padding = new Padding(0);

                    Button yesButton = new Button();
                    yesButton.Text = "Yes - Continue Approval";
                    yesButton.Width = 175;
                    yesButton.Height = 30;
                    yesButton.Anchor = AnchorStyles.Right | AnchorStyles.Top;
                    yesButton.DialogResult = DialogResult.Yes;

                    Button noButton = new Button();
                    noButton.Text = "No - Cancel";
                    noButton.Width = 105;
                    noButton.Height = 30;
                    noButton.Anchor = AnchorStyles.Right | AnchorStyles.Top;
                    noButton.DialogResult = DialogResult.No;

                    bottomPanel.Controls.Add(message);
                    bottomPanel.Controls.Add(yesButton);
                    bottomPanel.Controls.Add(noButton);

                    Action positionButtons = delegate()
                    {
                        noButton.Location = new Point(bottomPanel.ClientSize.Width - noButton.Width - 12, 14);
                        yesButton.Location = new Point(noButton.Left - yesButton.Width - 8, 14);
                        message.Width = Math.Max(100, yesButton.Left - message.Left - 12);
                    };
                    bottomPanel.Resize += delegate(object sender, EventArgs e) { positionButtons(); };
                    positionButtons();

                    popup.Controls.Add(grid);
                    popup.Controls.Add(bottomPanel);
                    popup.AcceptButton = yesButton;
                    popup.CancelButton = noButton;

                    DialogResult result = popup.ShowDialog(this);
                    return result == DialogResult.Yes;
                }
            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
                return false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Database.OpenConnection(Utility.MaterialConnectionString);

            try
            {
                TreeNode nodes = treeView1.SelectedNode;
                bool IsAvail = false;
                bool IsCompleteApprove = false;
                string filename = "";
                #region ApproveIndent
                try
                {
                    // Show group-company stock before starting the approval transaction.
                    // If the user clicks No (or the stock check fails), do not approve.
                    if (!ConfirmGroupCompanyStock())
                    {
                        Database.Closeconnection();
                        return;
                    }

                    Database.BeginTransaction();

                    for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                    {
                        if (dataGridView1[0, i].Value != null && dataGridView1[1, i].Value != null)
                        {
                            if (dataGridView1.Rows[i].Cells[0].Value.ToString() == "True")
                            {

                                if (FrmMain.IsCreateStoreHOD && FrmMain.UserName != "naresh.burad")
                                {
                                    if (Database.GetExecuteNonQueryCommand("update ApproveHODIndent set status = 'Approved', HODApprovalDate=CAST(FLOOR(CAST(getdate() AS float)) AS datetime) where IndentNo = '"
                                        + nodes.Text + "' and IndentSubcode = '" + dataGridView1.Rows[i].Cells[10].Value.ToString()
                                        + "' and ApprovalName = '" + FrmMain.UserName + "'"))
                                    {
                                        AllocateIndent(nodes.Text, dataGridView1.Rows[i].Cells[10].Value.ToString());
                                        IsAvail = true;
                                    }
                                }
                                else
                                {
                                    IsAvail = Database.GetExecuteNonQueryCommand("update ApproveIndent set status = 'Approved',ApprovalDate = CAST(FLOOR(CAST(getdate() AS float)) AS datetime) " +
                                        " where IndentNo = '"
                                        + nodes.Text + "' and IndentSubcode = '" + dataGridView1.Rows[i].Cells[10].Value.ToString() + "' and ApprovalName = '"
                                        + FrmMain.UserName + "'");

                                    Database.GetExecuteNonQueryCommand("update iteminfo set Qty = " + dataGridView1.Rows[i].Cells[3].Value.ToString() + " where storecode = '"
                                          + nodes.Text + "' and code = '" + dataGridView1.Rows[i].Cells[10].Value.ToString() + "'");

                                    Database.myreader = Database.GetExecuteReaderCommand("select * from ApproveIndent where IndentNo = '"
                                        + nodes.Text + "' and IndentSubcode = '" + dataGridView1.Rows[i].Cells[10].Value.ToString() + "'"
                                        + " and status = 'Pending'");
                                    if (!Database.myreader.Read())
                                    {
                                        Database.myreader.Close();
                                        IsCompleteApprove = true;
                                    }
                                    Database.myreader.Close();

                                    Database.GetExecuteNonQueryCommand("update iteminfo set iteminfo.Approved = 'Approved' from iteminfo  inner join (select authority,UserName from indentallocation where UserName = '" + FrmMain.UserName + "' ) as  indentallocation on indentallocation.Username = '" + FrmMain.UserName + "'  where storecode = '"
                                           + nodes.Text + "' and code = '" + dataGridView1.Rows[i].Cells[10].Value.ToString() + "' and authority = 1");
                                    #region Added logic for Authority=1 01.oct.2021
                                    if (Authority == 1)
                                    {
                                        IsAvail = Database.GetExecuteNonQueryCommand("update ApproveIndent set status = 'Approved by " + FrmMain.UserName + "' ,ApprovalDate = CAST(FLOOR(CAST(getdate() AS float)) AS datetime) " +
                                        " where IndentNo = '"
                                        + nodes.Text + "' and IndentSubcode = '" + dataGridView1.Rows[i].Cells[10].Value.ToString() + "' and  status != 'Approved' ");
                                    }
                                    #endregion
                                }
                            }
                        }
                    }

                    if (IsCompleteApprove)
                    {
                        SetIndentApprovalAllocation(nodes.Text);
                    }

                    Database.CommitTransaction();
                }
                catch (Exception ex)
                {
                    Database.RollBackTransaction();
                    throw ex;
                }
                #endregion
                if (IsCompleteApprove || IsAvail)
                {
                    // MessageBox.Show("Store Code " + nodes.Text + "is successfully approved"); comment by manish on 6th July 2023
                    dataGridView1.Rows.Clear();
                    treeView1.Nodes.Remove(treeView1.SelectedNode);
                    treeView1.Focus();

                }
                if (!checkBox1.Checked)
                {
                    refresh();
                    dataGridView1.Rows.Clear();
                   // MessageBox.Show("Store Code " + nodes.Text + "is successfully approved");comment by manish on 6th July 2023
                }

            }
            catch (Exception ex)
            {
                ErrorMessageBox.Show(ex);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            TreeNode nodes = treeView1.SelectedNode;

            bool IsAvail = false;
            string loginname = "";
            string Email = "";
            if (Database.OpenConnection(Utility.MaterialConnectionString))
            {
                if (TxtEmailTo.Text.Length == 0 || Convert.ToString(TxtEmailTo.Text) == string.Empty || TxtEmailTo.Text.Contains("@") == false)
                {
                    Database.myreader = Database.GetExecuteReaderCommand("select loginname from storedeptt where Storecode = '"
                                      + nodes.Text + "'");
                    while (Database.myreader.Read())
                    {
                        IsAvail = true;
                        loginname = Database.myreader[0].ToString();
                    }
                    Database.myreader.Close();
                    Database.Closeconnection();


                    Database.OpenConnection(UtilityPayroll.ConnectionString);
                    Database.myreader = Database.GetExecuteReaderCommand("select email from loginrights where name = '"
                                      + loginname + "'");
                    while (Database.myreader.Read())
                        Email = Database.myreader[0].ToString();
                    Database.myreader.Close();
                    Database.Closeconnection();
                    TxtEmailTo.Text = Email;
                }
                else
                {
                    IsAvail = true;
                }
                if (IsAvail)
                {
                    if (Database.OpenConnection(Utility.MaterialConnectionString))
                    {
                        int srno = 0;
                        Database.myreader = Database.GetExecuteReaderCommand("select srno from commentIndent order by srno desc");
                        if (Database.myreader.Read())
                            srno = Convert.ToInt32(Database.myreader[0].ToString());
                        Database.myreader.Close();
                        srno = srno + 1;

                        Database.GetExecuteNonQueryCommand("insert into commentIndent values(" + srno
                            + ",'" + textComments.Text + "','" + nodes.Text + "','" + textcc.Text
                            + "','" + FrmMain.UserName + "')");
                    }
                    string subject = "comments on Purchase Indent No " + nodes.Text;
                    //string FromName = Email + "@champalalgroup.com";
                    string FromName = Email;
                    if (TxtEmailTo.Text != "")
                        FrmSendMail.SendAnEmail(TxtEmailTo.Text, textcc.Text, "", subject, textComments.Text, FromName, false, "");
                    else
                        MessageBox.Show("Your Email id is blank.");
                }
            }
        }

        private void checkAll_CheckedChanged(object sender, EventArgs e)
        {


            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                dataGridView1.Rows[i].Cells[0].Value = (checkAll.Checked ? "True" : "False");
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            TreeNode nodes = treeView1.SelectedNode;

            bool IsAvail = false;
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                if (dataGridView1[0, i].Value != null && dataGridView1[1, i].Value != null)
                {
                    if (dataGridView1.Rows[i].Cells[0].Value.ToString() == "True")
                    {
                        Database.OpenConnection(Utility.MaterialConnectionString);
                        IsAvail = Database.GetExecuteNonQueryCommand("update iteminfo set Approved = 'Rejected' where storecode = '"
                         + nodes.Text + "' and itemcode = '" + dataGridView1.Rows[i].Cells[1].Value.ToString() + "'");

                        if (FrmMain.IsCreateStoreHOD)
                            Database.GetExecuteNonQueryCommand("update ApproveHODIndent set status = 'Rejected', HODApprovalDate=CAST(FLOOR(CAST(getdate() AS float)) AS datetime) where IndentNo = '"
                                 + nodes.Text + "' and IndentSubcode = '" + dataGridView1.Rows[i].Cells[10].Value.ToString() + "' and ApprovalName = '"
                             + FrmMain.UserName + "'");
                        else
                            Database.GetExecuteNonQueryCommand("update ApproveIndent set status = 'Rejected' where IndentNo = '"
                                + nodes.Text + "' and IndentSubcode = '" + dataGridView1.Rows[i].Cells[10].Value.ToString() + "' and ApprovalName = '"
                            + FrmMain.UserName + "'");
                        Database.Closeconnection();
                    }
                }
            }
            if (IsAvail)
                MessageBox.Show("Store Code " + nodes.Text + "is successfully Rejected");

        }

        //Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(sysdate) FROM vw_store " +
        //    "WHERE not EXISTS (SELECT * FROM FreezIndent WHERE Expr1 = IndentCode and FreezIndent.Itemcode = vw_store.Itemcode) "
        //    + " and companyname = '" + comboBox1.Text + "' order by sysdate desc");
        //while (Database.myreader.Read())
        //    arr.Add(Database.myreader[0].ToString());
        //Database.myreader.Close();

        //for (int i = 0; i < arr.Count; i++)
        //{
        //    string s = arr[i].ToString();
        //    string[] s1 = s.Split(' ');
        //    node = treeView1.Nodes.Add(s1[0].ToString());

        //    Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(vw_store.Expr1) FROM vw_store " +
        //                  " WHERE not EXISTS (SELECT * FROM FreezIndent WHERE Expr1 = IndentCode and FreezIndent.Itemcode = vw_store.Itemcode) and sysdate = '"
        //              + arr[i].ToString() + "' and companyname = '" + comboBox1.Text + "'");
        //    while (Database.myreader.Read())
        //        node.Nodes.Add(Database.myreader[0].ToString());
        //    Database.myreader.Close();
        //}

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //refresh();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            refresh();
        }

        private void refresh()
        {
            if (FrmMain.IsCreateStoreHOD && FrmMain.UserName != "naresh.burad")
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    treeView1.Nodes.Clear();
                    TreeNode node = new TreeNode();
                    List<DateTime> arr = new List<DateTime>();
                    node.Nodes.Clear();

                    Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentDate) FROM ApproveHODIndent " +
                        " WHERE ApprovalName = '" + FrmMain.UserName + "' and Status = 'Pending' order by IndentDate desc");
                    while (Database.myreader.Read())
                        arr.Add((DateTime)Database.myreader[0]);
                    Database.myreader.Close();

                    for (int i = 0; i < arr.Count; i++)
                    {
                        node = treeView1.Nodes.Add(arr[i].ToString("MM/dd/yyyy"));

                        Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentNo) FROM ApproveHODIndent " +
                                      " WHERE ApprovalName = '" + FrmMain.UserName + "' and IndentDate ='" + arr[i].ToString("yyyy-MM-dd") + "' and Status = 'Pending'");
                        while (Database.myreader.Read())
                            node.Nodes.Add(Database.myreader[0].ToString());
                        Database.myreader.Close();
                    }
                    Database.Closeconnection();
                }
            }
            else
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    TreeNode node = new TreeNode();
                    List<DateTime> arr = new List<DateTime>();
                    treeView1.Nodes.Clear();
                    node.Nodes.Clear();

                    Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentDate) FROM ApproveIndent " +
                        " WHERE ApprovalName = '" + FrmMain.UserName + "' and Status = 'Pending' order by IndentDate desc");
                    while (Database.myreader.Read())
                        arr.Add((DateTime)Database.myreader[0]);
                    Database.myreader.Close();

                    for (int i = 0; i < arr.Count; i++)
                    {
                        node = treeView1.Nodes.Add(arr[i].ToString("MM/dd/yyyy"));

                        Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentNo) FROM ApproveIndent " +
                                      " WHERE ApprovalName = '" + FrmMain.UserName + "' and IndentDate ='" + arr[i].ToString("yyyy-MM-dd") + "' and Status = 'Pending'");
                        while (Database.myreader.Read())
                            node.Nodes.Add(Database.myreader[0].ToString());
                        Database.myreader.Close();
                    }
                    Database.Closeconnection();
                }
            }
        }

        private void dataGridView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (dataGridView1[1, dataGridView1.CurrentRow.Index].FormattedValue != "")
                {
                    if (dataGridView1.CurrentCell.ColumnIndex != 0)
                    {
                        string itemcode = dataGridView1[1, dataGridView1.CurrentRow.Index].FormattedValue.ToString();
                        Database.OpenConnection(Utility.MaterialConnectionString);
                        DataTable dt = new DataTable();
                        Database.myadapter = Database.GetAdapterCommand("select  top 5 expr1'indentNo',Sysdate,Deptt,Qty,Purpose,Required   from Vw_StoreDeptt  where itemcode='"
                            + itemcode + "' and companyname='"
                            + comboBox1.Text + "' and iscancel='no' and indentapproved='Approved' order by sysdate desc");
                        Database.myadapter.Fill(dt);
                        dataGridView2.DataSource = dt;
                        groupBox1.Visible = true;
                        dataGridView2.Focus();
                    }
                }
            }
            catch (Exception ex)
            {

                ErrorMessageBox.Show(ex);
            }
        }

        private void dataGridView2_Leave(object sender, EventArgs e)
        {
            groupBox1.Visible = false;
        }


        private List<string> indentNoList = new List<string>();
        private void refreshNotification(object sender, EventArgs e)
        {
            if (FrmMain.IsCreateStoreHOD)
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    List<DateTime> arr = new List<DateTime>();

                    Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentDate) FROM ApproveHODIndent " +
                        " WHERE ApprovalName = '" + FrmMain.UserName + "' and Status = 'Pending' order by IndentDate desc");
                    while (Database.myreader.Read())
                        arr.Add((DateTime)Database.myreader[0]);
                    Database.myreader.Close();

                    for (int i = 0; i < arr.Count; i++)
                    {
                        Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentNo) FROM ApproveHODIndent " +
                                      " WHERE ApprovalName = '" + FrmMain.UserName + "' and IndentDate ='" + arr[i].ToString("yyyy-MM-dd") + "' and Status = 'Pending'");
                        while (Database.myreader.Read())
                            if (!indentNoList.Exists(delegate(string str) { return Database.myreader[0].ToString().Trim() == str; }))
                            {
                                indentNoList.Add(Database.myreader[0].ToString().Trim());
                                Notification.Show("Indent No " + Database.myreader[0].ToString());
                            }
                        Database.myreader.Close();
                    }
                    Database.Closeconnection();
                }
            }
            else
            {
                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    List<DateTime> arr = new List<DateTime>();

                    Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentDate) FROM ApproveIndent " +
                        " WHERE ApprovalName = '" + FrmMain.UserName + "' and Status = 'Pending' order by IndentDate desc");
                    while (Database.myreader.Read())
                        arr.Add((DateTime)Database.myreader[0]);
                    Database.myreader.Close();

                    for (int i = 0; i < arr.Count; i++)
                    {
                        Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentNo) FROM ApproveIndent " +
                                      " WHERE ApprovalName = '" + FrmMain.UserName + "' and IndentDate ='" + arr[i].ToString("yyyy-MM-dd") + "' and Status = 'Pending'");
                        while (Database.myreader.Read())
                            if (!indentNoList.Exists(delegate(string str) { return Database.myreader[0].ToString().Trim() == str; }))
                            {
                                indentNoList.Add(Database.myreader[0].ToString().Trim());
                                Notification.Show("Indent No " + Database.myreader[0].ToString());
                            }
                        Database.myreader.Close();
                    }
                    Database.Closeconnection();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

            if (FrmMain.UserName == "naresh.burad")
            {

                if (Database.OpenConnection(Utility.MaterialConnectionString))
                {
                    TreeNode node = new TreeNode();
                    List<DateTime> arr = new List<DateTime>();
                    treeView1.Nodes.Clear();
                    node.Nodes.Clear();

                    Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentDate) FROM ApproveIndent " +
                        " WHERE ApprovalName = 'naresh.burad' and Status = 'Pending' order by IndentDate desc");
                    while (Database.myreader.Read())
                        arr.Add((DateTime)Database.myreader[0]);
                    Database.myreader.Close();

                    for (int i = 0; i < arr.Count; i++)
                    {
                        node = treeView1.Nodes.Add(arr[i].ToString("MM/dd/yyyy"));

                        Database.myreader = Database.GetExecuteReaderCommand("SELECT Distinct(IndentNo) FROM ApproveIndent " +
                                      " WHERE ApprovalName = 'naresh.burad' and IndentDate ='" + arr[i].ToString("yyyy-MM-dd") + "' and Status = 'Pending'");
                        while (Database.myreader.Read())
                            node.Nodes.Add(Database.myreader[0].ToString());
                        Database.myreader.Close();
                    }
                    Database.Closeconnection();
                }
            }
        }
    }
}
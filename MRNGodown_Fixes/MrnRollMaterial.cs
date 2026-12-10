using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ERP
{
    // ROLL-MATERIAL — boxes on the MRN, only when the godown is Roll Material Godown.
    // Loom items WIP00023, WIP00024, WIP00025, WIP00026 go to MISOutsideRollEntry.
    // Needle loom items WIP00032, WIP00033, WIP00034, SMFOO161 go to MISNeedleOutsideRollEntry.
    // Save also inserts Prod_RMD_InOut onto Roll Material. The MRN line is the only warehouse add.
    // Update and delete insert a new movement row. They stop if the roll has already left Roll Material.
    // Delete removes the card. Cancel keeps the card and moves it to MRN Cancelled. Uncancel moves it back.
    public class MrnRollMaterial
    {
        public const string Godown = "Roll Material Godown";
        public const string Cancelled = "MRN Cancelled";

        public class Line
        {
            public string ItemCode;
            public double Qty;
            public Line(string itemCode, double qty)
            {
                ItemCode = itemCode ?? "";
                Qty = qty;
            }
        }

        class Box
        {
            public Panel Panel;
            public Button Arrow;
            public Button Remove;
            public ComboBox Item;
            public Label TypeText;
            public Label GridKg;
            public DataGridView Grid;
            public bool Open = true;
            public string LoomType = "";
        }

        readonly Form form;
        readonly ComboBox godown;
        readonly Func<string> company;
        readonly Func<string> prodCode;
        readonly Func<string> party;
        readonly Func<string> bill;
        readonly Func<DateTime> entryDate;
        readonly Func<List<Line>> lines;
        readonly List<Box> boxes = new List<Box>();
        readonly Panel host = new Panel();
        readonly Panel scroller = new Panel();
        readonly Dictionary<Control, Point> originalPoints = new Dictionary<Control, Point>();
        const int HostHeight = 268;
        const int BoxOpen = 186;
        const int BoxShut = 34;
        bool binding;
        bool remembered;
        bool placed;
        bool formAutoScroll;
        Size originalClient;

        public MrnRollMaterial(Form form, ComboBox godown, Func<string> company, Func<string> prodCode, Func<string> party, Func<string> bill, Func<DateTime> entryDate, Func<List<Line>> lines)
        {
            this.form = form;
            this.godown = godown;
            this.company = company;
            this.prodCode = prodCode;
            this.party = party;
            this.bill = bill;
            this.entryDate = entryDate;
            this.lines = lines;

            Label title = new Label();
            title.AutoSize = false;
            title.Dock = DockStyle.Top;
            title.Height = 52;
            title.Padding = new Padding(8, 4, 8, 0);
            title.Text = "ROLL MATERIAL. Shown only for this godown. Add item opens another box. v collapses a box.\r\n"
                + "Loom: WIP00023, WIP00024, WIP00025, WIP00026. Needle loom: WIP00032, WIP00033, WIP00034, SMFOO161. Ticked kg must equal the MRN kg.\r\n"
                + "Save writes the roll card and its movement. Update and delete run only while that roll is still here.";
            Panel bar = new Panel();
            bar.Dock = DockStyle.Top;
            bar.Height = 30;
            Button plus = new Button();
            plus.Text = "Add item";
            plus.Location = new Point(8, 3);
            plus.Size = new Size(88, 24);
            plus.Click += delegate { AddBox(); };
            bar.Controls.Add(plus);

            scroller.Dock = DockStyle.Fill;
            scroller.AutoScroll = true;
            host.Height = HostHeight;
            host.Visible = false;
            host.BorderStyle = BorderStyle.FixedSingle;
            host.Controls.Add(scroller);
            host.Controls.Add(bar);
            host.Controls.Add(title);
            form.Controls.Add(host);
            godown.SelectedIndexChanged += delegate { Sync(); };
            form.Load += delegate { Sync(); };
            AddBox();
            Sync();
        }

        public void Sync()
        {
            bool show = godown != null && string.Equals((godown.Text ?? "").Trim(), Godown, StringComparison.OrdinalIgnoreCase);
            if (show)
                Place();
            else
                Restore();
        }

        void Remember()
        {
            if (remembered)
                return;
            originalClient = form.ClientSize;
            formAutoScroll = form.AutoScroll;
            foreach (Control control in form.Controls)
            {
                if (control != host)
                    originalPoints[control] = control.Location;
            }
            remembered = true;
        }

        int ButtonRow()
        {
            int top = originalClient.Height;
            foreach (KeyValuePair<Control, Point> pair in originalPoints)
            {
                if (pair.Key.Height <= 45 && pair.Value.Y > originalClient.Height * 0.72 && pair.Value.Y < top)
                    top = pair.Value.Y;
            }
            return top;
        }

        void Place()
        {
            Remember();
            if (!placed)
            {
                int top = ButtonRow();
                host.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                host.SetBounds(6, top, Math.Max(200, originalClient.Width - 12), HostHeight);
                foreach (KeyValuePair<Control, Point> pair in originalPoints)
                {
                    if (pair.Value.Y >= top - 1)
                        pair.Key.Location = new Point(pair.Value.X, pair.Value.Y + HostHeight + 6);
                }
                form.AutoScroll = true;
                form.AutoScrollMinSize = new Size(0, originalClient.Height + HostHeight + 6);
                form.ClientSize = new Size(originalClient.Width, originalClient.Height + HostHeight + 6);
                placed = true;
            }
            host.Visible = true;
            host.BringToFront();
        }

        void Restore()
        {
            if (!placed)
            {
                host.Visible = false;
                return;
            }
            host.Visible = false;
            host.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            form.AutoScrollMinSize = Size.Empty;
            form.ClientSize = originalClient;
            form.AutoScroll = formAutoScroll;
            foreach (KeyValuePair<Control, Point> pair in originalPoints)
                pair.Key.Location = pair.Value;
            placed = false;
        }

        public static string LoomTypeFor(string itemCode)
        {
            string code = (itemCode ?? "").Trim().ToUpper();
            if (code == "WIP00023" || code == "WIP00024" || code == "WIP00025" || code == "WIP00026")
                return "Loom";
            if (code == "WIP00032" || code == "WIP00033" || code == "WIP00034" || code == "SMFOO161")
                return "NeedleLoom";
            return "";
        }

        public bool Write(string srno)
        {
            if (!IsRollGodown())
                return true;
            string error;
            if (!CheckLines(out error))
            {
                MessageBox.Show(error);
                return false;
            }
            return SaveCards(srno, false);
        }

        public bool Replace(string srno)
        {
            if (!IsRollGodown())
                return true;
            if (!Release(srno, true))
                return false;
            string error;
            if (!CheckLines(out error))
            {
                MessageBox.Show(error);
                return false;
            }
            return SaveCards(srno, false);
        }

        public bool Release(string srno, bool removeCard)
        {
            return MoveAll(srno, Godown, Cancelled, removeCard);
        }

        public static bool ReleaseSaved(string srno, bool removeCard)
        {
            if (!SavedGodownIsRoll(srno))
                return true;
            return new MrnRollMaterial().MoveAll(srno, Godown, Cancelled, removeCard);
        }

        public static bool RestoreSaved(string srno)
        {
            if (!SavedGodownIsRoll(srno))
                return true;
            return new MrnRollMaterial().MoveAll(srno, Cancelled, Godown, false);
        }

        MrnRollMaterial()
        {
        }

        bool IsRollGodown()
        {
            return godown != null && string.Equals((godown.Text ?? "").Trim(), Godown, StringComparison.OrdinalIgnoreCase);
        }

        static bool SavedGodownIsRoll(string srno)
        {
            if (srno == null || srno.Trim().Length == 0)
                return false;
            if (!Database.OpenConnection(Utility.MaterialConnectionString))
                return false;
            string saved = Convert.ToString(Database.GetExecuteScalarCommand_return("select isnull(GodownName,'') from storeinwardspayment where srno='" + srno.Replace("'", "''") + "'"));
            return string.Equals((saved ?? "").Trim(), Godown, StringComparison.OrdinalIgnoreCase);
        }

        bool CheckLines(out string error)
        {
            error = "";
            List<Line> grid = lines == null ? new List<Line>() : lines();
            foreach (Line line in grid)
            {
                if (LoomTypeFor(line.ItemCode).Length == 0 || Math.Abs(line.Qty) < 0.0001)
                    continue;
                Box box = FindBox(line.ItemCode);
                if (box == null || box.Grid.DataSource == null)
                {
                    error = "Roll Material needs the rolls for " + line.ItemCode + ".";
                    return false;
                }
                double net = CheckedNet(box.Grid);
                if (net < 0)
                {
                    error = "A roll on " + line.ItemCode + " has no weight.";
                    return false;
                }
                if (Math.Abs(Math.Round(net, 3) - Math.Round(line.Qty, 3)) > 0.05)
                {
                    error = "Ticked roll kg for " + line.ItemCode + " must equal the MRN accepted kg.";
                    return false;
                }
            }
            return true;
        }

        bool SaveCards(string srno, bool unused)
        {
            if (srno == null || srno.Trim().Length == 0)
            {
                MessageBox.Show("The MRN number is missing, so the rolls were not written.");
                return false;
            }
            string loomNo = "";
            string needleNo = "";
            bool loomReady = false;
            bool needleReady = false;
            double groupNo = 0;
            bool groupReady = false;
            foreach (Box box in boxes)
            {
                if (box.LoomType.Length == 0 || box.Grid.DataSource == null)
                    continue;
                if (CheckedNet(box.Grid) <= 0)
                    continue;
                string table = box.LoomType == "NeedleLoom" ? "MISNeedleOutsideRollEntry" : "MISOutsideRollEntry";
                int already = Convert.ToInt32(Database.GetExecuteNonQueryCommand_retrun("select count(*) from " + table + " where StoreInwardNo='" + srno.Replace("'", "''") + "' and FGITEMCODE='" + Convert.ToString(box.Item.SelectedValue).Replace("'", "''") + "'"));
                if (already > 0)
                {
                    MessageBox.Show("Rolls are already saved for this MRN and " + box.Item.Text + ".");
                    return false;
                }
                DataGridView grid = box.Grid;
                for (int i = 0; i < grid.Rows.Count - 1; i++)
                {
                    if (grid.Rows[i].Cells[0].Value == null || (bool)grid.Rows[i].Cells[0].Value != true)
                        continue;
                    string item = Convert.ToString(grid.Rows[i].Cells["FGItemCode"].Value);
                    if (item.Length == 0)
                    {
                        MessageBox.Show("Please Select FG Code");
                        return false;
                    }
                    string pre = box.LoomType == "NeedleLoom" ? needleNo : loomNo;
                    bool ready = box.LoomType == "NeedleLoom" ? needleReady : loomReady;
                    if (!ready)
                    {
                        pre = ProductionCommonFunction.RollNo(company(), box.LoomType == "NeedleLoom" ? "OutNeedleLoom" : "OutLoom", prodCode(), entryDate());
                        ready = true;
                    }
                    double rollIndex = Utility.SafeConvertToDouble(pre.Substring(pre.Length - 5));
                    string rollNo = pre;
                    if (box.LoomType == "Loom")
                    {
                        string lam = Convert.ToString(grid.Rows[i].Cells["LamRollNo"].Value);
                        string coated = Convert.ToString(grid.Rows[i].Cells["IsCoated"].Value);
                        if (lam.Length != 0 || coated.ToUpper() == "YES")
                            rollNo = pre + "L";
                        if (!groupReady)
                        {
                            groupNo = Utility.SafeConvertToDouble(Database.ExecuteScalar("select max(groupsrno)+1 from MISOutsideRollEntry"));
                            groupReady = true;
                        }
                        string inv = Convert.ToString(grid["InvNo", i].Value);
                        if (inv.Length == 0)
                            inv = bill();
                        Database.GetExecuteNonQueryCommand("insert into MISOutsideRollEntry (Material, PartyRollNo, RollNo, Size, Type, ReqGSM, Colour, Sector, Mesh, PartyName, MarketingInvNo, Quality, IsCoated, Metre, GrossWt, TareWt, NetWt, ActualGPM, ActualGSM, Remarks, Companyname, FromPartyName, InvNo, Sysdate, UserName, GroupSrno, RollIndex,FGItemCode,StoreInwardNo) values('"
                            + Sql(grid["Material", i].Value) + "','" + Sql(grid["PartyRollNo", i].Value) + "','" + Sql(rollNo) + "',"
                            + Num(grid["Size", i].Value) + ",'" + Sql(grid["Type", i].Value) + "','" + Sql(grid["reqGsm", i].Value) + "','"
                            + Sql(grid["Color", i].Value) + "','" + Sql(grid["Sector", i].Value) + "','" + Sql(grid["Mesh", i].Value) + "','"
                            + Sql(grid["ForPartyName", i].Value) + "','" + Sql(grid["PONO", i].Value) + "','" + Sql(grid["Quality", i].Value) + "','"
                            + Sql(grid["IsCoated", i].Value) + "'," + Num(grid["Meter", i].Value) + "," + Num(grid["GrossWt", i].Value) + ","
                            + Num(grid["TareWt", i].Value) + "," + Num(grid["NetWt", i].Value) + "," + Num(grid["ActualGPM", i].Value) + ",'"
                            + Sql(grid["ActualGSM", i].Value) + "','" + Sql(grid["Remarks", i].Value) + "','" + Sql(company()) + "','"
                            + Sql(party()) + "','" + Sql(inv) + "','" + entryDate().ToString("yyyy-MM-dd") + "','" + Sql(FrmMain.UserName) + "',"
                            + groupNo + "," + rollIndex + ",'" + Sql(item) + "','" + Sql(srno) + "')");
                    }
                    else
                    {
                        Database.GetExecuteNonQueryCommand("insert into MISNeedleOutsideRollEntry(PartyRollNo, RollNo, Size, ReqGPM, color, Marking, Quality, NetWt, Remarks, Companyname, sysdate, Partyname, Invno, RollIndex, Party_Name, MarkatingInvNo,vUserName,FGITEMCODE,StoreInwardNo) values('"
                            + Sql(grid["PartyRollNo", i].Value) + "','" + Sql(pre) + "'," + Num(grid["Size", i].Value) + ",'"
                            + Sql(grid["reqGsm", i].Value) + "','" + Sql(grid["Color", i].Value) + "','" + Sql(grid["Type", i].Value) + "','"
                            + Sql(grid["Quality", i].Value) + "'," + Num(grid["NetWt", i].Value) + ",'" + Sql(grid["Remarks", i].Value) + "','"
                            + Sql(company()) + "','" + entryDate().ToString("yyyy-MM-dd") + "','" + Sql(party()) + "','"
                            + Sql(grid["InvNo", i].Value) + "'," + rollIndex + ",'" + Sql(grid["ForPartyName", i].Value) + "','"
                            + Sql(grid["PONO", i].Value) + "','" + Sql(FrmMain.UserName) + "','" + Sql(item) + "','" + Sql(srno) + "')");
                        rollNo = pre;
                    }
                    Database.GetExecuteNonQueryCommand("Update MISRollforDespatch set isFreeze='true' where transid='" + Sql(grid.Rows[i].Cells["transid"].Value) + "'");
                    InsertMove(company(), rollNo, item, box.LoomType, "", Godown, Utility.SafeConvertToDouble(grid["NetWt", i].Value), Utility.SafeConvertToDouble(grid["ActualGSM", i].Value), Utility.SafeConvertToDouble(grid["Meter", i].Value));
                    pre = Next(pre);
                    if (box.LoomType == "NeedleLoom")
                    {
                        needleNo = pre;
                        needleReady = ready;
                    }
                    else
                    {
                        loomNo = pre;
                        loomReady = ready;
                    }
                }
            }
            return true;
        }

        bool MoveAll(string srno, string fromGodown, string toGodown, bool removeCard)
        {
            if (srno == null || srno.Trim().Length == 0)
                return true;
            string co = CompanyOf(srno);
            if (co.Length == 0)
                co = company == null ? "" : company();
            foreach (string table in new string[] { "MISOutsideRollEntry", "MISNeedleOutsideRollEntry" })
            {
                string type = table == "MISNeedleOutsideRollEntry" ? "NeedleLoom" : "Loom";
                DataTable cards = Database.GetDataTable("select RollNo, FGItemCode, NetWt from " + table + " where StoreInwardNo='" + srno.Replace("'", "''") + "'" + (co.Length == 0 ? "" : " and Companyname='" + co.Replace("'", "''") + "'"));
                if (cards == null)
                    continue;
                foreach (DataRow row in cards.Rows)
                {
                    string roll = Convert.ToString(row["RollNo"]);
                    string item = Convert.ToString(row["FGItemCode"]);
                    if (!MoveOne(co, roll, type, fromGodown, toGodown, item, Utility.SafeConvertToDouble(row["NetWt"])))
                    {
                        MessageBox.Show("Roll " + roll + " is no longer on " + fromGodown + ". This MRN was not changed.");
                        return false;
                    }
                }
                if (removeCard)
                    Database.GetExecuteNonQueryCommand("delete from " + table + " where StoreInwardNo='" + srno.Replace("'", "''") + "'" + (co.Length == 0 ? "" : " and Companyname='" + co.Replace("'", "''") + "'"));
            }
            return true;
        }

        bool MoveOne(string co, string roll, string type, string fromGodown, string toGodown, string item, double net)
        {
            DataTable latest = Database.GetDataTable("select top 1 vToGodown, vFromGodown, fPendingQty, iQty, iActualGSM, iMeter, vItemName, vCategory, vRollType, oldstandno, newstandno, oldrackno, newrackno, IsNM from Prod_RMD_InOut where vCompanyName='"
                + co.Replace("'", "''") + "' and vItemCode='" + roll.Replace("'", "''") + "' and vType='" + type + "' order by iSrNo desc");
            if (latest == null || latest.Rows.Count == 0)
            {
                if (toGodown == Godown)
                    InsertMove(co, roll, item, type, fromGodown, toGodown, net, 0, 0);
                return true;
            }
            string now = Convert.ToString(latest.Rows[0]["vToGodown"]).Trim();
            if (!string.Equals(now, fromGodown, StringComparison.OrdinalIgnoreCase))
                return string.Equals(now, toGodown, StringComparison.OrdinalIgnoreCase);
            DataRow a = latest.Rows[0];
            Database.GetExecuteNonQueryCommand("insert into Prod_RMD_InOut (vCompanyName,iQty,vFromGodown,vToGodown,vItemCode,vItemName,dSysdate,iActualGSM,iMeter,vUserName,vType,vCategory,vRollType,vStatus,fPendingQty,dModifyDate,oldstandno,newstandno,oldrackno,newrackno,IsNM,FGITEMCODE) values('"
                + co.Replace("'", "''") + "'," + Num(a["iQty"]) + ",'" + fromGodown.Replace("'", "''") + "','" + toGodown.Replace("'", "''") + "','"
                + roll.Replace("'", "''") + "','" + Sql(a["vItemName"]) + "',GETDATE()," + Num(a["iActualGSM"]) + "," + Num(a["iMeter"]) + ",'"
                + Sql(FrmMain.UserName) + "','" + type + "','" + Sql(a["vCategory"]) + "','" + Sql(a["vRollType"]) + "','Approved',"
                + Num(a["fPendingQty"]) + ",GETDATE(),'" + Sql(a["oldstandno"]) + "','" + Sql(a["newstandno"]) + "','" + Sql(a["oldrackno"]) + "','"
                + Sql(a["newrackno"]) + "','" + Sql(a["IsNM"]) + "','" + item.Replace("'", "''") + "')");
            return true;
        }

        static void InsertMove(string co, string roll, string item, string type, string fromGodown, string toGodown, double net, double gsm, double meter)
        {
            Database.GetExecuteNonQueryCommand("insert into Prod_RMD_InOut (vCompanyName,iQty,vFromGodown,vToGodown,vItemCode,vItemName,dSysdate,iActualGSM,iMeter,vUserName,vType,vStatus,fPendingQty,dModifyDate,FGITEMCODE) values('"
                + co.Replace("'", "''") + "'," + net + ",'" + fromGodown.Replace("'", "''") + "','" + toGodown.Replace("'", "''") + "','"
                + roll.Replace("'", "''") + "','" + roll.Replace("'", "''") + "',GETDATE()," + gsm + "," + meter + ",'"
                + (FrmMain.UserName ?? "").Replace("'", "''") + "','" + type + "','Approved'," + net + ",GETDATE(),'" + item.Replace("'", "''") + "')");
        }

        static string CompanyOf(string srno)
        {
            object value = Database.GetExecuteScalarCommand_return("select top 1 CompanyName from storeinwardspayment where srno='" + srno.Replace("'", "''") + "'");
            return Convert.ToString(value);
        }

        void AddBox()
        {
            Box box = new Box();
            box.Panel = new Panel();
            box.Panel.Height = BoxOpen;
            box.Panel.Dock = DockStyle.Top;
            box.Panel.BorderStyle = BorderStyle.FixedSingle;
            TableLayoutPanel header = new TableLayoutPanel();
            header.Dock = DockStyle.Top;
            header.Height = 32;
            header.ColumnCount = 7;
            header.RowCount = 1;
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32F));
            box.Arrow = new Button();
            box.Arrow.Text = "v";
            box.Arrow.Dock = DockStyle.Fill;
            box.Arrow.Margin = new Padding(2);
            box.Arrow.Click += delegate { Toggle(box); };
            Label itemLabel = new Label();
            itemLabel.Text = "Item";
            itemLabel.Dock = DockStyle.Fill;
            itemLabel.TextAlign = ContentAlignment.MiddleLeft;
            box.Item = new ComboBox();
            box.Item.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Item.Dock = DockStyle.Fill;
            box.Item.Margin = new Padding(2, 4, 2, 2);
            box.Item.DropDown += delegate { Rebind(box); };
            box.Item.SelectedIndexChanged += delegate { ItemChanged(box); };
            box.TypeText = new Label();
            box.TypeText.Text = "Type";
            box.TypeText.Dock = DockStyle.Fill;
            box.TypeText.TextAlign = ContentAlignment.MiddleLeft;
            box.GridKg = new Label();
            box.GridKg.Text = "MRN kg";
            box.GridKg.Dock = DockStyle.Fill;
            box.GridKg.TextAlign = ContentAlignment.MiddleLeft;
            Button show = new Button();
            show.Text = "Show rolls";
            show.Dock = DockStyle.Fill;
            show.Margin = new Padding(2);
            show.Click += delegate { LoadRolls(box); };
            box.Remove = new Button();
            box.Remove.Text = "x";
            box.Remove.Dock = DockStyle.Fill;
            box.Remove.Margin = new Padding(2);
            box.Remove.Click += delegate { RemoveBox(box); };
            header.Controls.Add(box.Arrow, 0, 0);
            header.Controls.Add(itemLabel, 1, 0);
            header.Controls.Add(box.Item, 2, 0);
            header.Controls.Add(box.TypeText, 3, 0);
            header.Controls.Add(box.GridKg, 4, 0);
            header.Controls.Add(show, 5, 0);
            header.Controls.Add(box.Remove, 6, 0);
            box.Grid = new DataGridView();
            box.Grid.Dock = DockStyle.Fill;
            box.Grid.ScrollBars = ScrollBars.Both;
            box.Panel.Controls.Add(box.Grid);
            box.Panel.Controls.Add(header);
            boxes.Add(box);
            scroller.Controls.Add(box.Panel);
            scroller.Controls.SetChildIndex(box.Panel, 0);
            BindItems(box);
        }

        void RemoveBox(Box box)
        {
            if (boxes.Count <= 1)
                return;
            boxes.Remove(box);
            scroller.Controls.Remove(box.Panel);
            box.Panel.Dispose();
        }

        void Toggle(Box box)
        {
            box.Open = !box.Open;
            box.Grid.Visible = box.Open;
            box.Arrow.Text = box.Open ? "v" : ">";
            box.Panel.Height = box.Open ? BoxOpen : BoxShut;
        }

        void BindItems(Box box)
        {
            binding = true;
            DataTable table = new DataTable();
            table.Columns.Add("ItemCode");
            table.Columns.Add("ItemName");
            if (lines != null)
            {
                foreach (Line line in lines())
                {
                    if (LoomTypeFor(line.ItemCode).Length == 0)
                        continue;
                    table.Rows.Add(line.ItemCode, line.ItemCode);
                }
            }
            box.Item.DataSource = table;
            box.Item.DisplayMember = "ItemName";
            box.Item.ValueMember = "ItemCode";
            box.Item.SelectedIndex = -1;
            box.LoomType = "";
            box.TypeText.Text = "Type";
            binding = false;
        }

        void Rebind(Box box)
        {
            string keep = Convert.ToString(box.Item.SelectedValue);
            BindItems(box);
            if (keep.Length > 0)
                box.Item.SelectedValue = keep;
        }

        void ItemChanged(Box box)
        {
            if (binding)
                return;
            string code = Convert.ToString(box.Item.SelectedValue);
            if (code.Length == 0 || code == "System.Data.DataRowView")
                return;
            foreach (Box other in boxes)
            {
                if (other != box && string.Equals(Convert.ToString(other.Item.SelectedValue), code, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This item is already on another row.");
                    binding = true;
                    box.Item.SelectedIndex = -1;
                    binding = false;
                    return;
                }
            }
            box.LoomType = LoomTypeFor(code);
            box.TypeText.Text = box.LoomType == "NeedleLoom" ? "Needle loom" : "Loom";
            double qty = 0;
            if (lines != null)
            {
                foreach (Line line in lines())
                {
                    if (string.Equals(line.ItemCode, code, StringComparison.OrdinalIgnoreCase))
                        qty += line.Qty;
                }
            }
            box.GridKg.Text = "MRN kg " + Math.Round(qty, 3);
        }

        Box FindBox(string itemCode)
        {
            foreach (Box box in boxes)
            {
                if (string.Equals(Convert.ToString(box.Item.SelectedValue), itemCode, StringComparison.OrdinalIgnoreCase))
                    return box;
            }
            return null;
        }

        void LoadRolls(Box box)
        {
            try
            {
                if (box.LoomType.Length == 0)
                {
                    MessageBox.Show("Select an item first.");
                    return;
                }
                if (!Database.OpenConnection(Utility.MaterialConnectionString))
                    return;
                string code = Convert.ToString(box.Item.SelectedValue).Replace("'", "''");
                DataTable data = Database.GetDataTable("select * from vw_Prod_OutsideRollInternal where ReceivingCompany='" + company().Replace("'", "''")
                    + "' and Invno='" + bill().Replace("'", "''") + "' and FGItemCode='" + code + "' and LoomType='" + box.LoomType + "'");
                if (data == null || data.Rows.Count == 0)
                {
                    box.Grid.DataSource = null;
                    MessageBox.Show("No rolls found for " + box.Item.Text + " on bill " + bill() + ".");
                    return;
                }
                box.Grid.DataSource = data.DefaultView.ToTable(true, "#", "Material", "Despatch RollNo", "LamRollNo", "PartyROllNo", "RollNo", "Size", "Type", "reqGsm", "Color", "Sector", "Mesh", "Quality", "IsCoated", "Meter", "GrossWT", "TareWt", "NetWt", "ActualGpM", "ActualGSM", "sysdate", "Remarks", "TransId", "ForPartyName", "PONO", "LoomType", "FGItemCode", "InvNo").Copy();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        static double CheckedNet(DataGridView grid)
        {
            double total = 0;
            for (int i = 0; i < grid.Rows.Count - 1; i++)
            {
                if (Convert.ToString(grid.Rows[i].Cells["Netwt"].Value).Length == 0)
                    return -1;
                if (grid.Rows[i].Cells[0].Value != null && (bool)grid.Rows[i].Cells[0].Value)
                    total += Utility.SafeConvertToDouble(grid.Rows[i].Cells["Netwt"].Value);
            }
            return total;
        }

        static string Next(string roll)
        {
            double index = Utility.SafeConvertToDouble(roll.Substring(roll.Length - 5));
            return roll.Substring(0, roll.Length - 5) + string.Format("{0:00000.#}", index + 1);
        }

        static string Sql(object value)
        {
            return Convert.ToString(value).Replace("'", "''");
        }

        static string Num(object value)
        {
            double number = Utility.SafeConvertToDouble(value);
            return number.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}

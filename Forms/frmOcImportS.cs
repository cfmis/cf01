using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using OfficeOpenXml;
using cf01.CLS;
using System.Text.RegularExpressions;
using System.Threading;
using cf01.MM;

namespace cf01.Forms
{
    public partial class frmOcImportS : Form
    {
        private DataTable dtOcImport;
        public static DataTable dtOcDetails;
        public static DataTable dtOcBom;
        private frmOcImportS1 frmOcImportS1;
        frmProcessBarWindows processBarWindows;
        int progressBar_Cnt2 = 0;
        int Coun = 100;
        int pausCnt = 20;

        public frmOcImportS()
        {
            InitializeComponent();
        }

        private void btnImputExcel_Click(object sender, EventArgs e)
        {
            //if (!ValidImport())
            //    return;
            dtOcImport.Clear();
            dtOcDetails.Clear();
            dtOcBom.Clear();
            txtDocId.Text = "";
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel 文件|*.xlsx;*.xls";
            ofd.Title = "选择 Excel 文件";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string filePath = ofd.FileName;
                txtDocId.Text = Path.GetFileName(filePath);
                if (filePath.Contains("Metal Item"))
                {
                    txtCust.Text = "DC-A0184";
                    cmbOcType.SelectedValue = "L";
                    cmbMoGroup.SelectedValue = "F";
                }
                ImportExcelToDataTable(filePath);
                if (dtOcImport != null)
                {
                    gcOcDetails.DataSource = dtOcImport; // 显示到 DataGridView
                }
                else
                {
                    MessageBox.Show("Excel 文件中没有工作表！");
                }
                //string fileName = Path.GetFileName(ofd.FileName);
                
            }
        }

        private bool ValidImport()
        {
            if (cmbOcType.SelectedValue == null || cmbOcType.SelectedValue.ToString() == "")
            {
                cmbOcType.Focus();
                if (MessageBox.Show("OC編號類型為空,確定匯入資料嗎?", "系統信息", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
            }
            if (txtOrderDate.Text.Trim() == "/  /")
            {
                txtOrderDate.Focus();
                if (MessageBox.Show("接單日期為空,確定匯入資料嗎?", "系統信息", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
            }
            if (txtMoType.Text.Trim() == "")
            {
                txtMoType.Focus();
                if (MessageBox.Show("制單類型為空,確定匯入資料嗎?", "系統信息", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
            }
            if (cmbMoDep.Text.ToString().Trim() == "")
            {
                cmbMoDep.Focus();
                if (MessageBox.Show("制單部門為空,確定匯入資料嗎?", "系統信息", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
            }
            if (cmbMoGroup.SelectedValue == null || cmbMoGroup.SelectedValue.ToString() == "")
            {
                cmbMoGroup.Focus();
                if (MessageBox.Show("制單組別為空,確定匯入資料嗎?", "系統信息", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
            }
            if (txtCust.Text.Trim() == "")
            {
                txtCust.Focus();
                if (MessageBox.Show("客戶編號為空,確定匯入資料嗎?", "系統信息", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
            }
            if (txtBrand.Text.Trim() == "")
            {
                txtBrand.Focus();
                if (MessageBox.Show("洋行代號為空,確定匯入資料嗎?", "系統信息", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
            }
            if (txtPoNo.Text.Trim() == "")
            {
                txtPoNo.Focus();
                MessageBox.Show("客戶PO不能為空,不能匯入資料!", "系統信息");
                return false;
            }
            if (cmbSeason.SelectedValue == null || cmbSeason.SelectedValue.ToString() == "")
            {
                cmbSeason.Focus();
                if (MessageBox.Show("季度編號為空,確定匯入資料嗎?", "系統信息", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
            }
            return true;
        }

        private void ImportExcelToDataTable(string filePath)
        {
            //DataTable dt = new DataTable();

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                string sheetName = "";
                foreach (var sheet in package.Workbook.Worksheets)
                {
                    Console.WriteLine(sheet.Index + " - " + sheet.Name);
                    sheetName = sheet.Name;
                    break;
                }

                // 检查是否有工作表
                if (package.Workbook.Worksheets.Count == 0)
                {
                    return ; // 没有工作表，返回 null
                }

                // 获取第一个工作表
                ExcelWorksheet ws = package.Workbook.Worksheets[sheetName];
                int colCount = ws.Dimension.End.Column;
                int rowCount = ws.Dimension.End.Row;
                int rowTittle = 1000, startRow = 0, qtyCol = 0;
                string colName = "";
                string qtyVal = "";
                // 添加列（第一行作为表头）
                //for (int col = 1; col <= colCount; col++)
                //{
                //     colText=ws.Cells[1, col].Text.Trim();


                //    //dt.Columns.Add(ws.Cells[1, col].Text);
                //}

                // 添加数据行
                for (int row = 1; row <= rowCount; row++)
                {
                    DataRow newRow = dtOcImport.NewRow();
                    for (int col = 1; col <= colCount; col++)
                    {
                        colName = ws.Cells[row, col].Text.Trim();
                        //newRow[col - 1] = ws.Cells[row, col].Text;
                        if (colName == "Qty Grs")
                        {
                            qtyCol = col;
                            rowTittle = row;
                            startRow = rowTittle + 1;
                        }
                        if (row > rowTittle)
                        {
                            colName = ws.Cells[rowTittle, col].Text.Trim();
                            qtyVal = ws.Cells[row, qtyCol].Text.Trim();
                            string colVal = ws.Cells[row, col].Text.Trim();
                            string fName = "";
                            if (qtyVal != "")
                            {
                                fName= SetFieldName(colName);
                                
                                if (fName != "")
                                {
                                    if (fName == "qty")
                                        newRow[fName] = Convert.ToDecimal(colVal);
                                    else
                                        newRow[fName] = colVal;
                                    if(fName== "item_name")//從產品描述中獲取客人產品尺寸
                                    {
                                        //string input = "MK(CF) S/SNAP 10mm-HIDDE";
                                        string goods_name = colVal.ToLower();
                                        Match m = Regex.Match(goods_name, @"\d+mm");
                                        if (m.Success)
                                        {
                                            newRow["size_name"] = m.Value; // 输出 10mm
                                        }
                                    }
                                    newRow["cust_code"] = txtCust.Text;
                                    newRow["po"] = txtPoNo.Text;
                                    newRow["mo_type"] = txtMoType.Text;
                                    newRow["mo_dep"] = cmbMoDep.Text.ToString().Trim();
                                    newRow["mo_group"] = cmbMoGroup.SelectedValue.ToString().Trim();
                                    newRow["season_id"] = cmbSeason.SelectedValue != null ? cmbSeason.SelectedValue.ToString() : "";
                                    newRow["brand_id"] = txtBrand.Text;
                                    newRow["oc_type"]= cmbOcType.SelectedValue != null ? cmbOcType.SelectedValue.ToString() : "E";
                                    newRow["order_date"] = txtOrderDate.Text;
                                }
                                    
                            }
                            
                        }
                    }
                    if (qtyVal != "")
                        dtOcImport.Rows.Add(newRow);
                }
            }

            //return dt;
        }

        private string SetFieldName(string colName)
        {
            string fName = "";
            if (colName == "Master Style #")
                fName = "m_s";
            else if (colName == "Item")
                fName = "table_head";
            else if (colName == "RD")
                fName = "item_code";
            else if (colName == "Item description")
                fName = "item_name";
            else if (colName == "Size")
                fName = "size_name";
            else if (colName == "Color")
                fName = "color";
            else if (colName == "Qty Grs")
                fName = "qty";
            else if (colName == "Mould")
                fName = "rm_no";
            return fName;
        }

        private void frmOcImput_Load(object sender, EventArgs e)
        {
            InitData();
            GetOcData("1");

        }
        private void InitData()
        {

            DataTable dtSeason = clsBaseData.LoadSeason();
            cmbSeason.DataSource = dtSeason;
            cmbSeason.DisplayMember = "id";
            cmbSeason.ValueMember = "id";

            DataTable dtMoGroup = clsBaseData.LoadMoGroup("");
            cmbMoGroup.DataSource = dtMoGroup;
            cmbMoGroup.DisplayMember = "group_id";
            cmbMoGroup.ValueMember = "group_id";
            

            DataTable dtOcType = clsBaseData.GetOcType();
            cmbOcType.DataSource = dtOcType;
            cmbOcType.DisplayMember = "id";
            cmbOcType.ValueMember = "id";

            txtMoType.Text = "G";
            cmbMoDep.Text = "B";
            cmbMoGroup.SelectedValue = clsBaseData.GetUserGroup();
            if (cmbMoGroup.SelectedValue.ToString().Trim() == "")
                cmbMoGroup.SelectedValue = "S";
            if (cmbMoGroup.SelectedValue.ToString() == "S")
            {
                
            }
            txtOrderDate.Text = System.DateTime.Now.ToString("yyyy/MM/dd");
            cmbOcType.SelectedValue = "E";


        }
        private void GetOcData(string select_flag)
        {
            dtOcImport = clsOcImport.GetOcData(select_flag,txtDocId.Text.Trim(),"2026/12/02");
            gcOcDetails.DataSource = dtOcImport;
            dtOcDetails = clsOcImport.GetOcData(select_flag, txtDocId.Text.Trim(), "2026/12/02");
            dtOcBom = clsOcImport.GetOcBom("");
            //for (int i=0;i<frmOcImportS.dtOcImport.Rows.Count;i++)
            //{

            //}
            gcOcDetails.DataSource = dtOcDetails;
        }

        private void ShowProcessBar()
        {
            processBarWindows.Show(this);//设置父窗体
            for (int i = 0; i <= pausCnt; i++)
            {
                progressBar_Cnt2++;
                processBarWindows.setPos(progressBar_Cnt2);//设置进度条位置
                Thread.Sleep(10);
            }
        }
        private void HideProcessBar()
        {
            for (int i = pausCnt; i < Coun; i++)
            {

                progressBar_Cnt2++;
                processBarWindows.setPos(progressBar_Cnt2);//设置进度条位置
                if (progressBar_Cnt2 >= Coun)
                {
                    //Thread.Sleep(1000);
                    processBarWindows.Close();

                }
            }
        }

        /// <summary>
        /// 设置 DataGridView 指定列单击即进入编辑状态（按列名）
        /// </summary>
        /// <param name="dgv">目标 DataGridView</param>
        /// <param name="editableColumnNames">允许单击编辑的列名数组</param>
        public void EnableSingleClickEditByColumnName(DataGridView dgv, string[] editableColumnNames)
        {
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    string colName = dgv.Columns[e.ColumnIndex].Name;
                    if (editableColumnNames.Contains(colName))
                    {
                        dgv.CurrentCell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];
                        dgv.BeginEdit(true); // 单击即进入编辑
                    }
                }
            };

            // 设置其他列为只读
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!editableColumnNames.Contains(col.Name))
                {
                    col.ReadOnly = true;
                }
            }
        }


        /// <summary>
        /// 强制指定列输入为大写（按列名）
        /// </summary>
        /// <param name="dgv">目标 DataGridView</param>
        /// <param name="columnNames">需要强制大写的列名数组</param>
        public void ForceUpperCaseByColumnName(DataGridView dgv, string[] columnNames)
        {
            dgv.EditingControlShowing += (s, e) =>
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    string colName = dgv.CurrentCell.OwningColumn.Name;
                    if (columnNames.Contains(colName))
                    {
                        tb.CharacterCasing = CharacterCasing.Upper; // 输入时自动转大写
                    }
                    else
                    {
                        tb.CharacterCasing = CharacterCasing.Normal; // 其他列保持正常
                    }
                }
            };
        }


        /// <summary>
        /// 强制指定列输入为 yyyy/MM/dd 格式（按列名）
        /// </summary>
        /// <param name="dgv">目标 DataGridView</param>
        /// <param name="columnNames">需要强制日期格式的列名数组</param>
        public void ForceDateFormatByColumnName(DataGridView dgv, string[] columnNames)
        {
            dgv.CellEndEdit += (s, e) =>
            {
                var cell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];
                string colName = dgv.Columns[e.ColumnIndex].Name;

                if (columnNames.Contains(colName) && cell.Value != null)
                {
                    DateTime dt;
                    if (DateTime.TryParse(cell.Value.ToString(), out dt))
                    {
                        cell.Value = dt.ToString("yyyy/MM/dd"); // 转换为指定格式
                    }
                    else
                    {
                        // 如果输入不是有效日期，可以清空或提示
                        cell.Value = null;
                    }
                }
            };
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (dtOcDetails.Rows.Count == 0)
            {
                frmProgress wForm = new frmProgress();
                new Thread((ThreadStart)delegate
                {
                    wForm.TopMost = true;
                    wForm.ShowDialog();
                }).Start();
                GenOc();//生成OC
                wForm.Invoke((EventHandler)delegate { wForm.Close(); });
            }
            if (frmOcImportS1 == null)
            {
                frmOcImportS1 = new frmOcImportS1();
            }
            frmOcImportS1.ShowDialog();
        }
        private void GenOc()
        {
            int rows = dtOcImport.Rows.Count;
            string create_time = System.DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string doc_id = "FD-" + create_time.Substring(0, 4) + create_time.Substring(5, 2) + create_time.Substring(8, 2)
                   + create_time.Substring(11, 2) + create_time.Substring(14, 2) + create_time.Substring(17, 2);
            rows = 3;
            int rec_id = 1;
            for (int i=0;i< rows; i++)
            {
                DataRow drOc = dtOcImport.Rows[i];
                string cust_item = drOc["item_code"].ToString().Trim();
                string cust_style = drOc["m_s"].ToString().Trim();
                string size = drOc["size_name"].ToString().Trim();
                string color = drOc["color"].ToString().Trim();
                string cust_code = txtCust.Text.Trim();
                if (cust_code== "DC-A0184")
                {
                    size = "";
                    color = "";
                }
                string md_flag = "0";
                DataTable dtOcOrg = clsOrderHistory.LoadOcDataTop(md_flag, cust_item, cust_code, cust_style, size, color);
                dtOcDetails.ImportRow(drOc);
                DataRow newRow = dtOcDetails.Rows[dtOcDetails.Rows.Count - 1];
                newRow["doc_id"] = doc_id;
                string sequence_id = rec_id.ToString().Trim();
                newRow["sequence_id"] = sequence_id;
                newRow["unit"] = "GRS";

                if (dtOcOrg.Rows.Count > 0)
                {
                    DataRow drOrg = dtOcOrg.Rows[0];
                    FillRowData(newRow, drOrg);
                    InsertOcBom(doc_id,sequence_id,drOrg);
                }
                //如果有Mould的，再插入一筆Mould的記錄
                if (drOc["rm_no"].ToString().Trim() != "")
                {
                    dtOcDetails.ImportRow(drOc);
                    DataRow mdRow = dtOcDetails.Rows[dtOcDetails.Rows.Count - 1];
                    md_flag = "1";
                    dtOcOrg = clsOrderHistory.LoadOcDataTop(md_flag, cust_item, cust_code, cust_style, size, color);
                    mdRow["doc_id"] = doc_id;
                    rec_id++;
                    sequence_id = rec_id.ToString().Trim();
                    mdRow["p_sequence_id"] = newRow["sequence_id"];//這筆Mould是屬於那個產品的
                    mdRow["sequence_id"] = sequence_id;
                    mdRow["qty"] = 1;
                    mdRow["unit_price"] = 30;
                    mdRow["unit"] = "SET";
                    mdRow["p_unit"] = "SET";
                    mdRow["rm_no"] = "Y";
                    if (dtOcOrg.Rows.Count > 0)
                    {
                        DataRow drOrg = dtOcOrg.Rows[0];
                        FillRowData(mdRow, drOrg);
                        InsertOcBom(doc_id, sequence_id, drOrg);
                    }
                    
                }
                rec_id++;
            }
            //MessageBox.Show("記錄已儲存成功!");
        }
        private void FillRowData(DataRow newRow, DataRow drOrg)
        {
            newRow["ref_oc_id"] = drOrg["id"].ToString().Trim();
            newRow["ref_oc_ver"] = drOrg["ver"];
            newRow["ref_oc_seq"] = drOrg["sequence_id"].ToString().Trim();
            newRow["ref_mo_id"] = drOrg["mo_id"].ToString().Trim();
            newRow["goods_id"] = drOrg["goods_id"].ToString().Trim();
            newRow["goods_name"] = drOrg["goods_name"].ToString().Trim();
            newRow["unit_price"] = drOrg["unit_price"].ToString().Trim();
            newRow["p_unit"] = drOrg["p_unit"].ToString().Trim();
            newRow["curr"] = drOrg["m_id"].ToString().Trim();
            //newRow["cust_code"] = txtCust.Text;
            newRow["mo_type"] = drOrg["mo_id"].ToString().Trim().Substring(0,1);
            newRow["mo_dep"] = drOrg["mo_id"].ToString().Trim().Substring(1, 1);
            newRow["mo_group"] = cmbMoGroup.SelectedValue.ToString().Trim();
            //newRow["season_id"] = cmbSeason.SelectedValue != null ? cmbSeason.SelectedValue.ToString() : "";
            //newRow["brand_id"] = txtBrand.Text;
            //newRow["oc_type"] = cmbOcType.SelectedValue != null ? cmbOcType.SelectedValue.ToString() : "E";
            //newRow["order_date"] = txtOrderDate.Text;
        }
        private void InsertOcBom(string doc_id,string upper_sequence,DataRow drOrg)
        {
            string id = drOrg["id"].ToString();
            string sequence_id=drOrg["sequence_id"].ToString();
            int ver = Convert.ToInt32(drOrg["ver"]);
            DataTable dtBom = clsOrderHistory.LoadOcDataBom(id, sequence_id, ver);
            for (int i = 0; i < dtBom.Rows.Count; i++)
            {
                DataRow newRow = dtOcBom.NewRow();
                DataRow drOc = dtBom.Rows[i];
                newRow["doc_id"] = doc_id;
                newRow["upper_sequence"] = upper_sequence;
                newRow["sequence_id"] = drOc["sequence_id"];
                newRow["goods_id"] = drOc["goods_id"];
                newRow["goods_name"] = drOc["goods_name"];
                newRow["do_color"] = drOc["do_color"];
                newRow["qty"] = drOc["dosage"];
                newRow["primary_key"] = drOc["primary_key"];
                if (newRow["primary_key"].ToString().Trim() == "1")
                    newRow["p_key"] = true;
                else
                    newRow["p_key"] = false;
                dtOcBom.Rows.Add(newRow);
            }
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            GetOcData("3");
        }

        private void btnShow_Click(object sender, EventArgs e)
        {

        }

        private void gvOcDetails_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            e.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            if (e.Info.IsRowIndicator)
            {
                if (e.RowHandle >= 0)
                {
                    e.Info.DisplayText = (e.RowHandle + 1).ToString();
                }
                else if (e.RowHandle < 0 && e.RowHandle > -1000)
                {
                    e.Info.Appearance.BackColor = System.Drawing.Color.AntiqueWhite;
                    e.Info.DisplayText = (e.RowHandle + 1).ToString();// "G" + 
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = GetNextCode(textBox1.Text.Trim());
        }

        public static string GetNextCode(string code)
        {
            const string chars = "0123456789ABCDEFGHIJKLMNPQRSTUVWXYZ";

            char[] arr = code.ToUpper().ToCharArray();

            for (int i = arr.Length - 1; i >= 0; i--)
            {
                int pos = chars.IndexOf(arr[i]);

                if (pos < 0)
                    throw new Exception("存在非法字符：" + arr[i]);

                // 当前位还能加1
                if (pos < chars.Length - 1)
                {
                    arr[i] = chars[pos + 1];
                    return new string(arr);
                }

                // 当前位进位
                arr[i] = chars[0];
            }

            throw new Exception("已超过最大值");
        }

        private void gvOcDetails_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            gvOcDetails.ShowEditor();
        }

    }
}

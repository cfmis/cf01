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
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;

namespace cf01.Forms
{
    public partial class frmOcImportS : Form
    {
        private DataTable dtOcImport;
        public static DataTable dtOcDetails;
        public static DataTable dtOcBom;
        private frmOcImportS1 frmOcImportS1;
        frmProcessBarWindows processBarWindows;
        private DataTable dtDefaultData1;
        private DataTable dtDefaultData2;
        private DataTable dtColName;
        private string qty_col_name = "";//用來判斷Excel文件中，數量的欄位名稱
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
            string filePath = "";
            //OpenFileDialog ofd = new OpenFileDialog();
            // 第一步：选择文件
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "选择 Excel 文件";
                ofd.Filter = "Excel 文件|*.xlsx;*.xls";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                filePath = ofd.FileName;
            }

            txtDocId.Text = Path.GetFileName(filePath);
            for (int i = 0; i < dtDefaultData1.Rows.Count; i++)
            {
                DataRow dr = dtDefaultData1.Rows[i];
                if (filePath.ToUpper().Contains(dr["file_name"].ToString().Trim().ToUpper()))//"Metal Item"
                {
                    txtCust.Text = dr["cust_code"].ToString().Trim();
                    cmbOcType.SelectedValue = dr["oc_type"].ToString().Trim();
                    cmbMoGroup.SelectedValue = dr["mo_group"].ToString().Trim();
                    cmbGoods_unit.SelectedValue = dr["goods_unit"].ToString().Trim();
                    cmbP_unit.SelectedValue = dr["p_unit"].ToString().Trim();
                    cmbM_id.SelectedValue = dr["m_id"].ToString().Trim();
                    txtRef_oc.Text = dr["ref_oc"].ToString().Trim();
                    qty_col_name = dr["qty_col_name"].ToString().Trim();
                    break;
                }
            }
            //匯入Excel訂單
            //ImportExcelToDataTable(filePath);

            ReadExcel1(filePath);

            if (dtOcImport != null)
            {
                gcOcDetails.DataSource = dtOcImport; // 显示到 DataGridView
            }
            else
            {
                MessageBox.Show("Excel 文件中没有工作表！");
            }
        }

        private void ReadExcel1(string filePath, int sheetIndex = 0, bool hasHeader = true)
        {
            IWorkbook workbook = null;

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                // 根据扩展名自动选择处理方式
                string extension = Path.GetExtension(filePath).ToLower();

                if (extension == ".xlsx")
                {
                    workbook = new XSSFWorkbook(fs);      // 新格式
                }
                else if (extension == ".xls")
                {
                    workbook = new HSSFWorkbook(fs);      // 旧格式
                }
                else
                {
                    throw new Exception("不支持的文件格式，仅支持 .xlsx 和 .xls");
                }
            }

            ISheet sheet = workbook.GetSheetAt(sheetIndex);
            if (sheet == null)
                throw new Exception($"找不到第 {sheetIndex + 1} 个工作表");
            // 获取最大列数
            int maxColumn = 0;
            for (int i = 0; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row != null && row.LastCellNum > maxColumn)
                    maxColumn = row.LastCellNum;
            }
            int colCount = maxColumn;
            int rowCount = sheet.LastRowNum;
            int rowTittle = 1000, startRow = 0, qtyCol = 0;
            string colName = "";
            string qtyVal = "";
            string comp_name = "";
            IRow tittleName = sheet.GetRow(0);
            IRow excelRow = sheet.GetRow(0);
            bool tittle_flag = false;
            if (filePath.ToUpper().Contains("HENNE"))//"Metal Item"
            {
                comp_name = "HENNE";
            }
            //循環Excel的行，找出有數量的欄，表示是屬於表頭
            for (int i = 0; i < rowCount; i++)
            {
                excelRow = sheet.GetRow(i);
                for (int col = 0; col < colCount; col++)//循環Excel的列
                {
                    colName = GetCellValue(excelRow.GetCell(col));//欄的名稱
                    if (colName == (qty_col_name != "" ? qty_col_name : "Qty Grs"))//
                    {
                        tittle_flag = true;
                        tittleName = sheet.GetRow(i);//獲取表頭行
                        qtyCol = col;//數量所在欄位號,用來專門取數量的值，以判斷Exce行是否為有效內容
                        rowTittle = i;
                        startRow = rowTittle + 1;
                        break;
                    }
                }
                if (tittle_flag)
                    break;
            }

            //循環Excel的行，獲取HENNE公司的表頭內容
            if (comp_name == "HENNE")
            {
                for (int i = 0; i < rowCount; i++)
                {
                    excelRow = sheet.GetRow(i);
                    for (int col = 0; col < colCount; col++)//循環Excel的列
                    {
                        colName = GetCellValue(excelRow.GetCell(col));//欄的名稱
                        if (colName.ToUpper().Contains("TJPO"))//"Metal Item"
                        {
                            txtPoNo.Text = colName;
                        }
                        if (colName.Contains("Date"))//"Metal Item"
                        {
                            txtOrderDate.Text = Convert.ToDateTime(GetCellValue(excelRow.GetCell(col+1))).ToString("yyyy/MM/dd");
                        }
                    }

                }
            }

            //循環Excel的內容行
            for (int i = startRow; i < rowCount; i++)
            {
                DataRow newRow = dtOcImport.NewRow();
                excelRow = sheet.GetRow(i);
                for (int col = 0; col < colCount; col++)//循環Excel的列
                {
                    colName = GetCellValue(tittleName.GetCell(col)).Replace("\r", "").Replace("\n", "");
                    qtyVal = GetCellValue(excelRow.GetCell(qtyCol));
                    string colVal = GetCellValue(excelRow.GetCell(col)).Replace("\r", "").Replace("\n", "");
                    string fName = "";
                    if (qtyVal != "")
                    {
                        fName = GetFieldName(colName);

                        if (fName != "")
                        {
                            if (fName == "qty")
                                newRow[fName] = Convert.ToDecimal(colVal);
                            else
                                newRow[fName] = colVal;
                            newRow["cust_code"] = txtCust.Text;
                            newRow["po"] = txtPoNo.Text;
                            newRow["mo_type"] = txtMoType.Text;//
                            newRow["mo_dep"] = cmbMoDep.SelectedValue != null ? cmbMoDep.SelectedValue.ToString().Trim() : "B";
                            newRow["mo_group"] = cmbMoGroup.SelectedValue.ToString().Trim();
                            newRow["season_id"] = cmbSeason.SelectedValue != null ? cmbSeason.SelectedValue.ToString().Trim() : "";
                            newRow["oc_type"] = cmbOcType.SelectedValue != null ? cmbOcType.SelectedValue.ToString().Trim() : "E";
                            newRow["order_date"] = System.DateTime.Now.ToString("yyyy/MM/dd");//東莞接單日期
                            newRow["po_date"] = txtOrderDate.Text;//客人訂單日期
                            //客人要求交貨期 避開星期六、日
                            newRow["delivery"] = newRow["order_date"].ToString() != "" ? Convert.ToDateTime(newRow["order_date"].ToString()).AddDays(30).ToString("yyyy/MM/dd") : "";
                            if (newRow["delivery"].ToString()!="")
                            {
                                DateTime d_date = Convert.ToDateTime(newRow["delivery"].ToString());
                                int week = (int)d_date.DayOfWeek;
                                if (week == 6)
                                    newRow["delivery"] = d_date.AddDays(-1).ToString("yyyy/MM/dd");
                                else
                                {
                                    if (week == 0)
                                        newRow["delivery"] = d_date.AddDays(1).ToString("yyyy/MM/dd");
                                }
                                //計劃回港期
                                d_date = Convert.ToDateTime(newRow["delivery"].ToString()).AddDays(-3);
                                week = (int)d_date.DayOfWeek;
                                if (week == 6)
                                    newRow["hk_req_date"] = d_date.AddDays(-1).ToString("yyyy/MM/dd");
                                else
                                {
                                    if (week == 0)
                                        newRow["hk_req_date"] = d_date.AddDays(1).ToString("yyyy/MM/dd");
                                }
                            }
                            
                            newRow["unit"] = cmbGoods_unit.SelectedValue != null ? cmbGoods_unit.SelectedValue.ToString().Trim() : "PCS";
                            newRow["p_unit"] = cmbP_unit.SelectedValue != null ? cmbP_unit.SelectedValue.ToString().Trim() : "PCS";
                            newRow["curr"] = cmbM_id.SelectedValue != null ? cmbM_id.SelectedValue.ToString().Trim() : "HKD";
                            newRow["ref_oc_id_base"] = txtRef_oc.Text.Trim();
                            

                            if (fName == "item_name" && newRow["size_name"].ToString().Trim() == "")//從產品描述中獲取客人產品尺寸
                            {
                                //string input = "MK(CF) S/SNAP 10mm-HIDDE";
                                Match m = Regex.Match(colVal.ToLower(), @"\d+(\.\d+)?mm");//@"\d+mm"
                                if (m.Success)
                                {
                                    newRow["size_name"] = m.Value.ToString(); // 输出 10mm
                                }
                                else
                                {
                                    m = Regex.Match(colVal.ToUpper(), @"\d+L");
                                    if (m.Success)
                                    {
                                        newRow["size_name"] = m.Value.ToString(); // 输出 10mm
                                    }
                                }
                                
                            }
                            
                            
                        }

                    }
                }
                if (qtyVal != "")
                {
                    if (newRow["brand_id"].ToString() == "")
                        newRow["cf_brand_id"] = txtBrand.Text.Trim();
                    else
                    {
                        DataRow[] selRows = dtColName.Select("col_flag = 'B'" + " AND col_name1 = '" + newRow["brand_id"].ToString() + "'");
                        if (selRows.Length > 0)
                            newRow["cf_brand_id"] = selRows[0]["col_name2"].ToString().Trim();
                        else
                            newRow["cf_brand_id"] = txtBrand.Text.Trim();
                    }
                    if (newRow["size_name"].ToString().Trim() != "")
                    {
                        //newRow["size_id"] = clsOcImport.GetColName("S", newRow["size_name"].ToString().Trim());
                        if (newRow["size_name"].ToString().Trim().ToUpper().Contains("MM"))//"Metal Item"
                        {
                            newRow["size_id"] = clsOcImport.GetSizeId(Regex.Replace(newRow["size_name"].ToString().Trim(), @"\s+", ""));
                        }
                        else
                        {
                            DataRow[] selRows1 = dtColName.Select("col_flag = 'S'" + " AND col_name1 = '" + Regex.Replace(newRow["size_name"].ToString().Trim(), @"\s+", "") + "'");
                            if (selRows1.Length > 0)
                                newRow["size_id"] = selRows1[0]["col_name2"].ToString().Trim();
                        }
                    }
                    if (newRow["color"].ToString().Trim() != "")//獲取對應顏色編號
                    {
                        //newRow["color_id"] = clsOcImport.GetColName("C", newRow["color"].ToString().Trim());
                        DataRow[] selRows2 = dtColName.Select("col_flag = 'C'" + " AND col_name1 = '" + newRow["color"].ToString().Trim() + "'");
                        if (selRows2.Length > 0)
                            newRow["color_id"] = selRows2[0]["col_name2"].ToString().Trim();
                    }
                    dtOcImport.Rows.Add(newRow);
                }
            }
            workbook.Close();
            if (comp_name == "HENNE")
            {
                for (int i = 1; i < dtOcImport.Rows.Count; i++)
                {
                    DataRow dr = dtOcImport.Rows[i];
                    if (dr["table_head"].ToString().Trim() == "")
                    {
                        dr["table_head"] = dtOcImport.Rows[i-1]["table_head"];
                    }
                }
            }
            //return dt;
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
                for (int row = 1; row <= rowCount; row++)//循環Excel的行
                {
                    DataRow newRow = dtOcImport.NewRow();
                    for (int col = 1; col <= colCount; col++)//循環Excel的列
                    {
                        colName = ws.Cells[row, col].Text.Trim();//欄的名稱
                        //newRow[col - 1] = ws.Cells[row, col].Text;
                        if (colName == (qty_col_name != "" ? qty_col_name : "Qty Grs"))//
                        {
                            qtyCol = col;//數量所在欄位號,用來專門取數量的值，以判斷Exce行是否為有效內容
                            rowTittle = row;
                            startRow = rowTittle + 1;//訂單內容行
                        }
                        if (row > rowTittle)
                        {
                            colName = ws.Cells[rowTittle, col].Text.Trim();
                            qtyVal = ws.Cells[row, qtyCol].Text.Trim();
                            string colVal = ws.Cells[row, col].Text.Trim();
                            string fName = "";
                            if (qtyVal != "")
                            {
                                fName= GetFieldName(colName);
                                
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
                                    newRow["mo_dep"] = cmbMoDep.SelectedValue != null ? cmbMoDep.SelectedValue.ToString().Trim() : "B";
                                    newRow["mo_group"] = cmbMoGroup.SelectedValue.ToString().Trim();
                                    newRow["season_id"] = cmbSeason.SelectedValue != null ? cmbSeason.SelectedValue.ToString().Trim() : "";
                                    newRow["brand_id"] = txtBrand.Text;
                                    newRow["oc_type"]= cmbOcType.SelectedValue != null ? cmbOcType.SelectedValue.ToString().Trim() : "E";
                                    newRow["order_date"] = txtOrderDate.Text;
                                    newRow["unit"]= cmbGoods_unit.SelectedValue != null ? cmbGoods_unit.SelectedValue.ToString().Trim() : "PCS";
                                    newRow["p_unit"] = cmbP_unit.SelectedValue != null ? cmbP_unit.SelectedValue.ToString().Trim() : "PCS";
                                    newRow["curr"] = cmbM_id.SelectedValue != null ? cmbM_id.SelectedValue.ToString().Trim() : "HKD";
                                    newRow["ref_oc_id_base"] = txtRef_oc.Text.Trim();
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

        private string GetFieldName(string colName)
        {
            string fName = "";
            DataRow[] rows = dtDefaultData2.Select("col_name1='" + colName.Trim() + "'");
            if (rows.Length > 0)
                fName = rows[0]["col_name2"].ToString().Trim();
            return fName;
            //if (colName == "Master Style #")
            //    fName = "m_s";
            //else if (colName == "Item")
            //    fName = "table_head";
            //else if (colName == "RD")
            //    fName = "item_code";
            //else if (colName == "Item description")
            //    fName = "item_name";
            //else if (colName == "Size")
            //    fName = "size_name";
            //else if (colName == "Color")
            //    fName = "color";
            //else if (colName == "Qty Grs")
            //    fName = "qty";
            //else if (colName == "Mould")
            //    fName = "rm_no";
            //return fName;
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

            DataTable dtCurr = clsBaseData.LoadCurr("");
            cmbM_id.DataSource = dtCurr;
            cmbM_id.DisplayMember = "curr_id";
            cmbM_id.ValueMember = "curr_id";

            DataTable dtGoodsUnit = clsBaseData.LoadUnit("");
            cmbGoods_unit.DataSource = dtGoodsUnit;
            cmbGoods_unit.DisplayMember = "unit_id";
            cmbGoods_unit.ValueMember = "unit_id";

            DataTable dtPUnit = clsBaseData.LoadUnit("");
            cmbP_unit.DataSource = dtPUnit;
            cmbP_unit.DisplayMember = "unit_id";
            cmbP_unit.ValueMember = "unit_id";

            LoadDefaultData();
            LoadCustData("E");
            dtColName = clsOcImport.GetColName1();
        }

        private void LoadDefaultData()
        {
            string strSql = "";
            strSql = " Select id,file_name,cust_code,brand_id,ref_oc,goods_unit,p_unit,m_id,season_id,oc_type,mo_group,qty_col_name" +
            " From so_oc_import_df1" +
            " Where file_type='0' ";
            dtDefaultData1 = clsPublicOfCF01.GetDataTable(strSql);
        }

        private void LoadCustData(string col_flag)
        {
            string strSql = "";
            strSql = " Select col_name1,col_name2,col_flag" +
                " From so_oc_import_df2" +
                " Where col_flag>='' ";
            if (col_flag == "E")
            {
                strSql += " And col_flag='E' ";
                strSql += " Order By col_name2 ";
                dtDefaultData2 = clsPublicOfCF01.GetDataTable(strSql);
            }
            else if (col_flag == "C")
            {
                strSql += " And col_flag='C' ";
                strSql += " Order By col_name2 ";
                DataTable dtColor = clsPublicOfCF01.GetDataTable(strSql);
            }
            else if (col_flag == "S")
            {
                strSql += " And col_flag='S' ";
                strSql += " Order By col_name2 ";
                DataTable dtSize = clsPublicOfCF01.GetDataTable(strSql);
            }
            else if (col_flag == "B")
            {
                strSql += " And col_flag='B' ";
                strSql += " Order By col_name2 ";
                DataTable dtBrand = clsPublicOfCF01.GetDataTable(strSql);
            }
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
            string doc_id = "";
            if (dtOcDetails.Rows.Count == 0)
            {
                frmProgress wForm = new frmProgress();
                new Thread((ThreadStart)delegate
                {
                    wForm.TopMost = true;
                    wForm.ShowDialog();
                }).Start();
                doc_id = GenOc();//生成OC
                wForm.Invoke((EventHandler)delegate { wForm.Close(); });
            }
            else
                doc_id = dtOcDetails.Rows[0]["doc_id"].ToString();
            if (frmOcImportS1 == null)
            {
                frmOcImportS1 = new frmOcImportS1();
                
            }
            frmOcImportS1.GetID = doc_id;
            frmOcImportS1.ShowDialog();
        }
        private string GenOc()
        {
            int rows = dtOcImport.Rows.Count;
            string create_time = System.DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string doc_id = "FD-" + create_time.Substring(0, 4) + create_time.Substring(5, 2) + create_time.Substring(8, 2)
                   + create_time.Substring(11, 2) + create_time.Substring(14, 2) + create_time.Substring(17, 2);
            //rows = 3;
            int rec_id = 1;
            for (int i=0;i< rows; i++)
            {
                DataRow drOc = dtOcImport.Rows[i];
                string cust_item = drOc["item_code"].ToString().Trim();
                string cust_style = drOc["m_s"].ToString().Trim();
                string size_id = drOc["size_id"].ToString().Trim();
                string color_id = drOc["color_id"].ToString().Trim();
                string cust_code = txtCust.Text.Trim();
                //if (cust_code == "DC-A0184")
                //{
                //    size_id = "";
                //    color_id = "";
                //}
                string md_flag = "0";
                string right_flag = "";//是否命中
                DataTable dtOcOrg = clsOrderHistory.LoadOcDataTop(md_flag, cust_item, cust_code, cust_style, size_id, color_id);
                if (dtOcOrg.Rows.Count > 0)
                    right_flag = "Y";
                else
                    dtOcOrg = clsOrderHistory.LoadOcDataTop(md_flag, cust_item, cust_code, cust_style, "", "");
                dtOcDetails.ImportRow(drOc);
                DataRow newRow = dtOcDetails.Rows[dtOcDetails.Rows.Count - 1];
                newRow["doc_id"] = doc_id;
                newRow["right_flag"] = right_flag;
                string sequence_id = rec_id.ToString().Trim();
                newRow["sequence_id"] = sequence_id;
                newRow["unit"] = cmbGoods_unit.SelectedValue != null ? cmbGoods_unit.SelectedValue.ToString() : "PCS";

                if (dtOcOrg.Rows.Count > 0)
                {
                    DataRow drOrg = dtOcOrg.Rows[0];
                    FillRowData(newRow, drOrg);
                    InsertOcBom(doc_id,sequence_id,drOrg);
                }
                //如果有Mould的，再插入一筆Mould的記錄
                if (drOc["rm_no"].ToString().Trim() != "")
                {
                    right_flag = "";
                    dtOcDetails.ImportRow(drOc);
                    DataRow mdRow = dtOcDetails.Rows[dtOcDetails.Rows.Count - 1];
                    md_flag = "1";
                    dtOcOrg = clsOrderHistory.LoadOcDataTop(md_flag, cust_item, cust_code, cust_style, size_id, "NEP0");
                    if (dtOcOrg.Rows.Count > 0)
                        right_flag = "Y";
                    mdRow["doc_id"] = doc_id;
                    mdRow["right_flag"] = right_flag;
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
            return doc_id;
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
                newRow["new_flag"] = "";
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

        private void btnSetBaseData_Click(object sender, EventArgs e)
        {
            frmOcImportBase frmOcIimportBase = new frmOcImportBase();
            //frmOcIimportBase.ShowDialog();
            if (frmOcIimportBase.ShowDialog() == DialogResult.OK)
            {
                LoadDefaultData();
                LoadCustData("E");
                dtColName = clsOcImport.GetColName1();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel 文件|*.xlsx;*.xls";
                ofd.Title = "选择 Excel 文件";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    DataTable dt = ReadExcel(ofd.FileName);
                    //dataGridView1.DataSource = dt;
                    MessageBox.Show($"成功导入 {dt.Rows.Count} 行数据", "导入成功");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("导入失败：\n" + ex.Message, "错误");
                }
            }
        }


        /// <summary>
        /// 读取 Excel 文件（自动识别 xlsx / xls）
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="sheetIndex">工作表索引（默认第一个，从0开始）</param>
        /// <param name="hasHeader">第一行是否为表头</param>
        public static DataTable ReadExcel(string filePath, int sheetIndex = 0, bool hasHeader = true)
        {
            IWorkbook workbook = null;

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                // 根据扩展名自动选择处理方式
                string extension = Path.GetExtension(filePath).ToLower();

                if (extension == ".xlsx")
                {
                    workbook = new XSSFWorkbook(fs);      // 新格式
                }
                else if (extension == ".xls")
                {
                    workbook = new HSSFWorkbook(fs);      // 旧格式
                }
                else
                {
                    throw new Exception("不支持的文件格式，仅支持 .xlsx 和 .xls");
                }
            }

            ISheet sheet = workbook.GetSheetAt(sheetIndex);
            if (sheet == null)
                throw new Exception($"找不到第 {sheetIndex + 1} 个工作表");

            DataTable dt = new DataTable();

            // 获取最大列数
            int maxColumn = 0;
            for (int i = 0; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row != null && row.LastCellNum > maxColumn)
                    maxColumn = row.LastCellNum;
            }

            // 创建列
            IRow headerRow = sheet.GetRow(0);
            for (int i = 0; i < maxColumn; i++)
            {
                string columnName = hasHeader && headerRow != null
                    ? GetCellValue(headerRow.GetCell(i))
                    : $"列{i + 1}";

                // 防止列名重复
                string uniqueName = columnName;
                int suffix = 1;
                while (dt.Columns.Contains(uniqueName))
                {
                    uniqueName = $"{columnName}_{suffix++}";
                }

                dt.Columns.Add(uniqueName);
            }

            // 读取数据行
            int startRow = hasHeader ? 1 : 0;
            startRow = 0;
            for (int i = startRow; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null) continue;

                DataRow dataRow = dt.NewRow();
                bool hasValue = false;

                for (int j = 0; j < maxColumn; j++)
                {
                    string value = GetCellValue(row.GetCell(j));
                    dataRow[j] = value;

                    if (!string.IsNullOrWhiteSpace(value))
                        hasValue = true;
                }

                // 跳过完全空的行
                if (hasValue)
                    dt.Rows.Add(dataRow);
            }

            workbook.Close();
            return dt;
        }

        ///// <summary>
        ///// 根据工作表名称读取
        ///// </summary>
        //public static DataTable ReadExcel(string filePath, string sheetName, bool hasHeader = true)
        //{
        //    IWorkbook workbook = null;

        //    using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        //    {
        //        string extension = Path.GetExtension(filePath).ToLower();

        //        if (extension == ".xlsx")
        //            workbook = new XSSFWorkbook(fs);
        //        else if (extension == ".xls")
        //            workbook = new HSSFWorkbook(fs);
        //        else
        //            throw new Exception("不支持的文件格式，仅支持 .xlsx 和 .xls");
        //    }

        //    ISheet sheet = workbook.GetSheet(sheetName);
        //    if (sheet == null)
        //        throw new Exception($"找不到工作表：{sheetName}");

        //    // 复用上面的逻辑（这里简化，实际可提取公共方法）
        //    workbook.Close();
        //    return ReadExcel(filePath, workbook.GetSheetIndex(sheet), hasHeader);
        //}

        /// <summary>
        /// 获取单元格的值（统一转成字符串）
        /// </summary>
        private static string GetCellValue(ICell cell)
        {
            if (cell == null) return string.Empty;

            switch (cell.CellType)
            {
                case CellType.String:
                    return cell.StringCellValue?.Trim() ?? string.Empty;

                case CellType.Numeric:
                    if (DateUtil.IsCellDateFormatted(cell))
                        return cell.DateCellValue.ToString("yyyy-MM-dd HH:mm:ss");
                    else
                        return cell.NumericCellValue.ToString();

                case CellType.Boolean:
                    return cell.BooleanCellValue.ToString();

                case CellType.Formula:
                    try
                    {
                        // 尝试获取公式计算结果
                        return cell.NumericCellValue.ToString();
                    }
                    catch
                    {
                        return cell.StringCellValue ?? string.Empty;
                    }

                case CellType.Blank:
                    return string.Empty;

                default:
                    return cell.ToString()?.Trim() ?? string.Empty;
            }


        }

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using cf01.CLS;
using System.Data.SqlClient;

namespace cf01.Forms
{
    public partial class frmOcImportBase : Form
    {
        public frmOcImportBase()
        {
            InitializeComponent();
        }
        private void frmOcIimportBase_Load(object sender, EventArgs e)
        {
            InitData();
        }
        private void InitData()
        {

            DataTable dtSeason = clsBaseData.LoadSeason();
            cmbSeason_id.DataSource = dtSeason;
            cmbSeason_id.DisplayMember = "id";
            cmbSeason_id.ValueMember = "id";

            DataTable dtOcType = clsBaseData.GetOcType();
            cmbOc_type.DataSource = dtOcType;
            cmbOc_type.DisplayMember = "id";
            cmbOc_type.ValueMember = "id";

            DataTable dtMoGroup = clsBaseData.LoadMoGroup("");
            cmbMoGroup.DataSource = dtMoGroup;
            cmbMoGroup.DisplayMember = "group_id";
            cmbMoGroup.ValueMember = "group_id";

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

            LoadDefaultData("0");

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int tb1 = tabControl1.SelectedIndex;
            if (tb1 == 0)
            {
                string file_type = "0";
                SaveDefaultData(file_type);
            }
            else if (tb1 == 1 || tb1 == 2 || tb1 == 3 || tb1 == 4)
            {
                string col_flag = "C";
                if (tb1 == 1)
                {
                    col_flag = "E";
                }
                else if (tb1 == 2)
                {
                    col_flag = "C";
                }
                else if (tb1 == 3)
                {
                    col_flag = "S";
                }
                else
                {
                    col_flag = "B";
                }
                SaveCustData(col_flag);
            }
        }
        private void SaveDefaultData(string file_type)
        {
            string strSql = "";
            string id = txtID.Text.Trim();
            if (id == "")
                strSql = @"insert into so_oc_import_df1 (file_name,cust_code,brand_id,ref_oc,goods_unit,p_unit,m_id,season_id,oc_type
                    ,mo_group,qty_col_name
                    ,file_type)
                    Values ( @file_name,@cust_code,@brand_id,@ref_oc,@goods_unit,@p_unit,@m_id,@season_id,@oc_type
                    ,@mo_group,@qty_col_name
                    ,@file_type)";
            else
                strSql = @"update so_oc_import_df1 set file_name=@file_name,cust_code=@cust_code,brand_id=@brand_id,ref_oc=@ref_oc
                    ,goods_unit=@goods_unit,p_unit=@p_unit,m_id=@m_id,season_id=@season_id,oc_type=@oc_type
                    ,mo_group=@mo_group,qty_col_name=@qty_col_name
                    ,file_type=@file_type
                    Where id=@id ";
            SqlParameter[] paras = new SqlParameter[]{
                        new SqlParameter("@id",id),
                        new SqlParameter("@file_name",txtFile_name.Text.Trim()),
                        new SqlParameter("@cust_code",txtCust_code.Text.Trim()),
                        new SqlParameter("@brand_id",txtBrand_id.Text.Trim()),
                        new SqlParameter("@ref_oc",txtRef_oc.Text.Trim()),
                        new SqlParameter("@goods_unit",cmbGoods_unit.SelectedValue!=null?cmbGoods_unit.SelectedValue.ToString().Trim():""),
                        new SqlParameter("@p_unit",cmbP_unit.SelectedValue!=null?cmbP_unit.SelectedValue.ToString().Trim():""),
                        new SqlParameter("@m_id",cmbM_id.SelectedValue!=null?cmbM_id.SelectedValue.ToString().Trim():""),
                        new SqlParameter("@season_id",cmbSeason_id.SelectedValue!=null?cmbSeason_id.SelectedValue.ToString().Trim():""),
                        new SqlParameter("@oc_type",cmbOc_type.SelectedValue!=null?cmbOc_type.SelectedValue.ToString().Trim():""),
                        new SqlParameter("@mo_group",cmbMoGroup.SelectedValue!=null?cmbMoGroup.SelectedValue.ToString().Trim():""),
                        new SqlParameter("@qty_col_name",txtQty_col_name.Text.Trim()),
                        new SqlParameter("@file_type",file_type)
                    };
            int Result = clsPublicOfCF01.ExecuteNonQuery(strSql, paras, false);
            LoadDefaultData(file_type);
            CleanDetaultData();
        }
        private void SaveCustData(string col_flag)
        {
            string strSql = "";
            string col_name1 = "";
            string col_name2 = "";
            if (col_flag == "E")
            {
                col_name1 = txtEx_col_name.Text.Trim();
                col_name2 = txtTb_col_name.Text.Trim();
            }
            else if (col_flag == "C")
            {
                col_name1 = txtCust_color.Text.Trim();
                col_name2 = txtCf_color.Text.Trim();
            }
            else if (col_flag == "S")
            {
                col_name1 = txtCust_size.Text.Trim();
                col_name2 = txtCf_size.Text.Trim();
            }
            else
            {
                col_name1 = txtCust_brand.Text.Trim();
                col_name2 = txtCf_brand.Text.Trim();
            }

            if (!FindCustData(col_flag, col_name1))
                strSql = @"insert into so_oc_import_df2 (col_name1,col_name2,col_flag)
                    Values ( @col_name1,@col_name2,@col_flag)";
            else
                strSql = @"update so_oc_import_df2 set col_name1=@col_name1,col_name2=@col_name2,col_flag=@col_flag
                    Where col_flag=@col_flag And col_name1=@col_name1 ";
            SqlParameter[] paras = new SqlParameter[]{
                        new SqlParameter("@col_name1",col_name1),
                        new SqlParameter("@col_name2",col_name2),
                        new SqlParameter("@col_flag",col_flag)
                    };
            int Result = clsPublicOfCF01.ExecuteNonQuery(strSql, paras, false);
            LoadCustData(col_flag);
            CleanCustData();
            
        }
        private bool FindCustData(string col_flag,string col_name1)
        {
            bool result = false;
            string strSql = "";
            strSql = " Select col_name1 From so_oc_import_df2 " +
                " Where col_flag = '" + col_flag + "' And col_name1='" + col_name1 + "'";
            DataTable dtData1 = clsPublicOfCF01.GetDataTable(strSql);
            if (dtData1.Rows.Count > 0)
                result = true;
            return result;
        }
        private void LoadDefaultData(string file_type)
        {
            string strSql = "";
            strSql = " Select id,file_name,cust_code,brand_id,ref_oc,goods_unit,p_unit,m_id,season_id,oc_type,mo_group,qty_col_name" +
                ",file_type" +
                " From so_oc_import_df1" +
                " Where id>=0 ";
            if (file_type == "0")
            {
                strSql += " And file_type='0' ";
                strSql += " Order By file_name ";
                DataTable dtData1 = clsPublicOfCF01.GetDataTable(strSql);
                gcDefaultData1.DataSource = dtData1;
                if (gvDefaultData1.RowCount > 0)
                {
                    //gvDefaultData1.FocusedRowHandle = 0;
                    FillData0(0);
                }
            }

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
                DataTable dtExcel = clsPublicOfCF01.GetDataTable(strSql);
                gcExcel.DataSource = dtExcel;
                if (gvExcel.RowCount > 0)
                {
                    FillData2(col_flag, 0);
                }
            }
            else if (col_flag == "C")
            {
                strSql += " And col_flag='C' ";
                strSql += " Order By col_name2 ";
                DataTable dtColor = clsPublicOfCF01.GetDataTable(strSql);
                gcColor.DataSource = dtColor;
                if (gvColor.RowCount > 0)
                {
                    FillData2(col_flag, 0);
                }
            }
            else if (col_flag == "S")
            {
                strSql += " And col_flag='S' ";
                strSql += " Order By col_name2 ";
                DataTable dtSize = clsPublicOfCF01.GetDataTable(strSql);
                gcSize.DataSource = dtSize;
                if (gvSize.RowCount > 0)
                {
                    //gvDefaultData2.FocusedRowHandle = 0;
                    FillData2(col_flag, 0);
                }
            }
            else if (col_flag == "B")
            {
                strSql += " And col_flag='B' ";
                strSql += " Order By col_name2 ";
                DataTable dtBrand = clsPublicOfCF01.GetDataTable(strSql);
                gcBrand.DataSource = dtBrand;
                if (gvBrand.RowCount > 0)
                {
                    //gvDefaultData2.FocusedRowHandle = 0;
                    FillData2(col_flag, 0);
                }
            }
        }
        private void gvDefaultData1_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            int rowIndex = gvDefaultData1.FocusedRowHandle;
            FillData0(rowIndex);
        }
        private void FillData0(int row)
        {
            txtID.Text = gvDefaultData1.GetFocusedRowCellValue("id").ToString().Trim();
            txtFile_name.Text = gvDefaultData1.GetFocusedRowCellValue("file_name").ToString().Trim();
            txtCust_code.Text = gvDefaultData1.GetFocusedRowCellValue("cust_code").ToString().Trim();
            txtBrand_id.Text = gvDefaultData1.GetFocusedRowCellValue("brand_id").ToString().Trim();
            txtRef_oc.Text = gvDefaultData1.GetFocusedRowCellValue("ref_oc").ToString().Trim();
            txtQty_col_name.Text = gvDefaultData1.GetFocusedRowCellValue("qty_col_name").ToString().Trim();
            cmbOc_type.SelectedValue = gvDefaultData1.GetFocusedRowCellValue("oc_type").ToString().Trim();
            cmbMoGroup.SelectedValue = gvDefaultData1.GetFocusedRowCellValue("mo_group").ToString().Trim();
            cmbGoods_unit.SelectedValue = gvDefaultData1.GetFocusedRowCellValue("goods_unit").ToString().Trim();
            cmbP_unit.SelectedValue = gvDefaultData1.GetFocusedRowCellValue("p_unit").ToString().Trim();
            cmbM_id.SelectedValue = gvDefaultData1.GetFocusedRowCellValue("m_id").ToString().Trim();
            cmbSeason_id.SelectedValue = gvDefaultData1.GetFocusedRowCellValue("season_id").ToString().Trim();
        }

        private void FillData2(string col_flag, int row)
        {
            if (col_flag == "E")
            {
                txtEx_col_name.Text = gvExcel.GetFocusedRowCellValue("col_name1").ToString().Trim();
                txtTb_col_name.Text = gvExcel.GetFocusedRowCellValue("col_name2").ToString().Trim();
            }
            else if (col_flag == "C")
            {
                txtCust_color.Text = gvColor.GetFocusedRowCellValue("col_name1").ToString().Trim();
                txtCf_color.Text = gvColor.GetFocusedRowCellValue("col_name2").ToString().Trim();
            }
            else if (col_flag == "S")
            {
                txtCust_size.Text = gvSize.GetFocusedRowCellValue("col_name1").ToString().Trim();
                txtCf_size.Text = gvSize.GetFocusedRowCellValue("col_name2").ToString().Trim();
            }
            else
            {
                txtCust_brand.Text = gvBrand.GetFocusedRowCellValue("col_name1").ToString().Trim();
                txtCf_brand.Text = gvBrand.GetFocusedRowCellValue("col_name2").ToString().Trim();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int tab1 = tabControl1.SelectedIndex;
            if (tab1 == 0)
            {
                DeleteDetaultData();
            }
            else if (tab1 == 1 || tab1 == 2 || tab1 == 3 || tab1 == 4)
            {
                DeleteCustData();
            }
        }
        private void DeleteDetaultData()
        {
            int id = txtID.Text != "" ? Convert.ToInt32(txtID.Text) : 0;
            string strSql = "";
            strSql = @"Delete From so_oc_import_df1 Where id=@id";
            SqlParameter[] paras = new SqlParameter[]{
                        new SqlParameter("@id",id)
                    };
            int Result = clsPublicOfCF01.ExecuteNonQuery(strSql, paras, false);
            int tab1 = tabControl1.SelectedIndex;
            string file_type = "0";
            if (tab1 == 1)
                file_type = "1";
            LoadDefaultData(file_type);

        }

        private void DeleteCustData()
        {
            string strSql = "";
            string col_flag = "C";
            string col_name1 = "";
            int tab1 = tabControl1.SelectedIndex;
            if (tab1 == 1)
            {
                col_flag = "E";
                col_name1 = txtEx_col_name.Text.Trim();
            }
            else if (tab1 == 2)
            {
                col_flag = "C";
                col_name1 = txtCust_color.Text.Trim();
            }
            else if (tab1 == 3)
            {
                col_flag = "S";
                col_name1 = txtCust_size.Text.Trim();
            }
            else
            {
                col_flag = "B";
                col_name1 = txtCust_brand.Text.Trim();
            }
            strSql = @"Delete From so_oc_import_df2 Where col_flag=@col_flag And col_name1=@col_name1";
            SqlParameter[] paras = new SqlParameter[]{
                        new SqlParameter("@col_flag",col_flag),
                        new SqlParameter("@col_name1",col_name1)
                    };
            int Result = clsPublicOfCF01.ExecuteNonQuery(strSql, paras, false);
            
            
            LoadCustData(col_flag);

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void gvDefaultData1_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            ShowRecSeq(e);
        }
        private void gridView1_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            ShowRecSeq(e);
        }
        private void ShowRecSeq(DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            int tb1 = tabControl1.SelectedIndex;
            if (tb1 == 0)
            {
                CleanDetaultData();
                
            }

            else if (tb1 == 1 || tb1 == 2 || tb1 == 3 || tb1 == 4)
            {
                CleanCustData();
            }
        }
        private void CleanDetaultData()
        {
            txtID.Text = "";
            int tb1 = tabControl1.SelectedIndex;
            if (tb1 == 0)
            {
                txtFile_name.Text = "";
                txtCust_code.Text = "";
                txtBrand_id.Text = "";
                txtRef_oc.Text = "";
                cmbOc_type.SelectedValue = "";
                cmbMoGroup.SelectedValue = "";
                cmbGoods_unit.SelectedValue = "";
                cmbP_unit.SelectedValue = "";
                cmbM_id.SelectedValue = "";
                cmbSeason_id.SelectedValue = "";
                txtQty_col_name.Text = "";
                txtFile_name.Focus();
            }
        }
        private void CleanCustData()
        {
            int tb1 = tabControl1.SelectedIndex;
            if (tb1 == 1)
            {
                txtEx_col_name.Text = "";
                txtTb_col_name.Text = "";
                txtEx_col_name.Focus();
            }
            else if (tb1 == 2)
            {
                txtCust_color.Text = "";
                txtCf_color.Text = "";
                txtCust_color.Focus();
            }
            else if (tb1 == 3)
            {
                txtCust_size.Text = "";
                txtCf_size.Text = "";
                txtCust_size.Focus();
            }
            else
            {
                txtCust_brand.Text = "";
                txtCust_brand.Text = "";
                txtCust_brand.Focus();
            }
        }

        private void FileData2(int row)
        {
            txtID.Text = gvExcel.GetFocusedRowCellValue("id").ToString().Trim();
            txtEx_col_name.Text = gvExcel.GetFocusedRowCellValue("ex_col_name").ToString().Trim();
            txtTb_col_name.Text = gvExcel.GetFocusedRowCellValue("tb_col_name").ToString().Trim();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int tab1 = tabControl1.SelectedIndex;
            if (tab1 == 0)
            {
                CleanDetaultData();
                string file_type = "0";
                LoadDefaultData(file_type);
            }
            else if (tab1 == 1 || tab1 == 2 || tab1 == 3 || tab1 == 4)
            {
                string col_flag = "C";
                if (tab1 == 1)
                    col_flag = "E";
                else if (tab1 == 2)
                    col_flag = "C";
                else if (tab1 == 3)
                    col_flag = "S";
                else if (tab1 == 4)
                    col_flag = "B";
                LoadCustData(col_flag);
            }
        }

        private void gvColor_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            ShowRecSeq(e);
        }

        

        private void gvSize_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            ShowRecSeq(e);
        }
        private void gvBrand_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            ShowRecSeq(e);
        }
        private void gvExcel_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            ShowRecSeq(e);
        }
        
        private void gvSize_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            FillData2("S", gvColor.FocusedRowHandle);
        }

        private void gvColor_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            FillData2("C", gvColor.FocusedRowHandle);
        }
        private void gvBrand_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            FillData2("B", gvBrand.FocusedRowHandle);
        }

        private void gvExcel_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            FillData2("E", gvExcel.FocusedRowHandle);
        }


    }
}

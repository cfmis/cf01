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
using DevExpress.XtraEditors.Repository;

namespace cf01.Forms
{
    public partial class frmOcImportS1 : Form
    {
        private DataTable dtOcImport=new DataTable();
        private DataTable dtOcDetails=new DataTable();
        private DataTable dtOcBom=new DataTable();
        frmProcessBarWindows processBarWindows;
        int progressBar_Cnt2 = 0;
        int Coun = 100;
        int pausCnt = 20;
        private frmOrderHistory frmOrderHistory;
        

        public frmOcImportS1()
        {
            InitializeComponent();
        }

        private void btnImputExcel_Click(object sender, EventArgs e)
        {

        }




        private void frmOcImput_Load(object sender, EventArgs e)
        {
            InitData();
            GetOcData("1");

        }
        private void InitData()
        {
            //gcOcBom.DataSource = dtOcBomView;
            RepositoryItemTextEdit txtEditGoods = new RepositoryItemTextEdit();
            RepositoryItemTextEdit txtEditQty = new RepositoryItemTextEdit();
            txtEditGoods.CharacterCasing = CharacterCasing.Upper;
            // 最大长度18位
            txtEditGoods.MaxLength = 18;
            gvOcBom.Columns["goods_id"].ColumnEdit = txtEditGoods;
            txtEditQty.Mask.EditMask = "[0-9]";
            gvOcBom.Columns["qty"].ColumnEdit = txtEditGoods;
            //gvOcDetails.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDownFocused;
            //gvOcDetails.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.Click;
            //gvOcBom.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDownFocused;
        }
        private void GetOcData(string select_flag)
        {

            dtOcDetails = frmOcImportS.dtOcDetails;
            gcOcDetails.DataSource = dtOcDetails;
            dtOcBom = frmOcImportS.dtOcBom;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void Save()
        {
            if (!ValidSave())
                return;
            progressBar_Cnt2 = 0;
            processBarWindows = new frmProcessBarWindows(0, Coun, "正在儲存配件數據，請稍候。。。");

            ShowProcessBar();
            string Result=clsOcImport.Save(dtOcImport);
            HideProcessBar();

            if (Result != "")
            {
                //txtDocId.Text = Result;
                GetOcData("1");
                MessageBox.Show("記錄已儲存成功!");
            }
        }
        private bool ValidSave()
        {
            if (dtOcImport.Rows.Count == 0)
            {
                MessageBox.Show("沒有要儲存的記錄!");
                return false;
            }
            for (int i = 0; i < dtOcImport.Rows.Count; i++)
            {
                if (dtOcImport.Rows[i]["oc_id"].ToString().Trim() != "")
                {
                    MessageBox.Show("存在已提交的記錄,不能儲存!");
                    return false;
                }
            }
            return true;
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



        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("確認生成OC資料嗎?", "系統信息", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            if (!ValidConfirm())
                return;
            progressBar_Cnt2 = 0;
            processBarWindows = new frmProcessBarWindows(0, Coun, "正在生成OC記錄，請稍候。。。");

            ShowProcessBar();
            int Result=clsOcImport.GenOC();

            HideProcessBar();

            if (Result > 0)
            {
                GetOcData("2");
                MessageBox.Show("已成功生成OC記錄!");
            }
            else
                MessageBox.Show("生成OC記錄失敗!");
        }

        private bool ValidConfirm()
        {
            for (int i = 0; i < dtOcImport.Rows.Count; i++)
            {
                if (dtOcImport.Rows[i]["doc_id"].ToString().Trim() == "")
                {
                    MessageBox.Show("存在未儲存的記錄,不能執行此操作!");
                    return false;
                }
            }
            return true;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            GetOcData("3");
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if(btnShow.Text==">>")
            {
                panel2.Visible = true;
                btnShow.Text = "<<";
            }else
            {
                panel2.Visible = false;
                btnShow.Text = ">>";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int rowIndex = gvOcDetails.FocusedRowHandle;
            string cust_item = dtOcDetails.Rows[rowIndex]["item_code"].ToString().Trim();
            string cust_style = dtOcDetails.Rows[rowIndex]["m_s"].ToString().Trim();
            string size = dtOcDetails.Rows[rowIndex]["size_name"].ToString().Trim();
            string color = dtOcDetails.Rows[rowIndex]["color"].ToString().Trim();
            string cust_code = dtOcDetails.Rows[rowIndex]["cust_code"].ToString().Trim();
            if (cust_code == "DC-A0184")
            {
                size = "";
                color = "";
            }
            //if (frmOrderHistory == null)
            //{
            //    frmOrderHistory = new frmOrderHistory(cust_code, cust_item, cust_style, size, color);
            //}
            //else
            //{
            //frmOrderHistory.SetQueryValue(cust_item);//調用另一個Form的方法來賦值
            //}
            frmOrderHistory = new frmOrderHistory(cust_code, cust_item, cust_style, size, color);
            //frmOrderHistory.ShowDialog();
            if (frmOrderHistory.ShowDialog() == DialogResult.OK)
            {
                FillOcRec(frmOrderHistory.oc_id, frmOrderHistory.oc_seq, frmOrderHistory.oc_ver);

                string doc_id = dtOcDetails.Rows[rowIndex]["doc_id"].ToString().Trim();
                string sequence_id = dtOcDetails.Rows[rowIndex]["sequence_id"].ToString().Trim();
                //刪除舊的BOMrm_no
                DataRow[] rows = dtOcBom.Select("doc_id = '" + doc_id + "' AND upper_sequence = '" + sequence_id + "'");
                foreach (DataRow row in rows)
                {
                    dtOcBom.Rows.Remove(row);
                }
                //重新加入新的BOM
                FillOcBomRec(doc_id,sequence_id,frmOrderHistory.oc_id, frmOrderHistory.oc_seq, frmOrderHistory.oc_ver);
                //如果本記錄有Mould的，重新配置打模的Bom
                if (dtOcDetails.Rows[rowIndex]["rm_no"].ToString().Trim() != "")
                {
                    DataRow[] newRows = dtOcBom.Select("doc_id = '" + doc_id + "' AND upper_sequence = '" + sequence_id + "'");

                    int nextRowIndex = rowIndex + 1;
                    string next_sequence_id = dtOcDetails.Rows[nextRowIndex]["sequence_id"].ToString().Trim();
                    
                    //刪除舊的打模BOM
                    rows = dtOcBom.Select("doc_id = '" + doc_id + "' AND upper_sequence = '" + next_sequence_id + "'");
                    foreach (DataRow row in rows)
                    {
                        dtOcBom.Rows.Remove(row);
                    }
                    dtOcDetails.Rows[nextRowIndex]["goods_id"] = "F0-?????????";
                    int seq = 1;
                    foreach (DataRow row in newRows)
                    {
                        DataRow newRow = dtOcBom.NewRow();
                        newRow["doc_id"] = doc_id;
                        newRow["upper_sequence"] = next_sequence_id;
                        newRow["sequence_id"] = seq.ToString().Trim();
                        newRow["goods_id"] = "DM" + row["goods_id"].ToString().Substring(2, 12) + "NEP0";
                        newRow["goods_name"] = "";
                        newRow["do_color"] = "";
                        newRow["qty"] = 1;
                        if (row["primary_key"].ToString().Trim() == "1")
                        {
                            newRow["primary_key"] = "1";
                            newRow["p_key"] = true;
                        }
                            
                        dtOcBom.Rows.Add(newRow);
                        seq++;
                    }
                }
                ShowOcBom(doc_id, sequence_id);
            }
        }

        public void FillOcRec(string id, string sequence_id, int ver)
        {
            DataTable dtOc1 = clsOrderHistory.LoadOcDataById(id, sequence_id, ver);
            if (dtOc1.Rows.Count > 0)
            {
                int rowIndex = gvOcDetails.FocusedRowHandle;
                DataRow newRow = dtOcDetails.Rows[rowIndex];
                DataRow drOrg = dtOc1.Rows[0];
                newRow["ref_mo_id"] = drOrg["mo_id"].ToString().Trim();
                newRow["goods_id"] = drOrg["goods_id"].ToString().Trim();
                newRow["goods_name"] = drOrg["goods_name"].ToString().Trim();
                newRow["unit_price"] = drOrg["unit_price"].ToString().Trim();
                newRow["p_unit"] = drOrg["p_unit"].ToString().Trim();
                newRow["curr"] = drOrg["m_id"].ToString().Trim();
            }
            
        }

        public void FillOcBomRec(string doc_id,string upper_sequence,string id, string sequence_id, int ver)
        {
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
                dtOcBom.Rows.Add(newRow);
            }

        }


        private void gvOcDetails_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            int rowIndex = gvOcDetails.FocusedRowHandle;
            string doc_id = dtOcDetails.Rows[rowIndex]["doc_id"].ToString().Trim();
            string upper_sequence = dtOcDetails.Rows[rowIndex]["sequence_id"].ToString().Trim();
            //txtedit_state.Text = "0";
            ShowOcBom(doc_id, upper_sequence);
        }
        private void ShowOcBom(string doc_id, string upper_sequence)
        {
            if (dtOcBom.Rows.Count > 0)
            {
                DataView dv = new DataView(dtOcBom);
                dv.RowFilter = "doc_id='" + doc_id + "' And upper_sequence='" + upper_sequence + "'";   // 过滤条件
                gcOcBom.DataSource = dv;
            }
            else
                gcOcBom.DataSource = dtOcBom;
        }

        private void gvOcDetails_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            ShowRecSeq(e);
        }

        private void gvOcBom_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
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

        private void gvOcDetails_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {

        }

        private void gvOcBom_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            string fname = e.Column.FieldName.ToString();
            int rowIndex = gvOcDetails.FocusedRowHandle;
            
            if (fname == "goods_id")
            {
                dtOcDetails.Rows[rowIndex]["goods_id"] = "F0-??????????";

            }
        }
    }
}

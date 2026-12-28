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
using System.Net;
using System.Net.Mail;

namespace cf01.Forms
{
    public partial class frmOcImportS1 : Form
    {
        public static string GetID = "";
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


        private void frmOcImput_Load(object sender, EventArgs e)
        {
            InitData();

        }
        private void InitData()
        {
            //gcOcBom.DataSource = dtOcBomView;
            RepositoryItemTextEdit txtEditGoods = new RepositoryItemTextEdit();
            txtEditGoods.CharacterCasing = CharacterCasing.Upper;
            // 最大长度18位
            txtEditGoods.MaxLength = 18;
            gvOcBom.Columns["goods_id"].ColumnEdit = txtEditGoods;
            RepositoryItemTextEdit txtEditQty = new RepositoryItemTextEdit();
            txtEditQty.Mask.EditMask = "[0-9]";
            gvOcBom.Columns["qty"].ColumnEdit = txtEditGoods;
            gvOcDetails.Columns["qty"].ColumnEdit = txtEditGoods;
            RepositoryItemTextEdit txtEditCust = new RepositoryItemTextEdit();
            txtEditCust.CharacterCasing = CharacterCasing.Upper;
            // 最大长度8位
            txtEditCust.MaxLength = 8;
            gvOcDetails.Columns["cust_code"].ColumnEdit = txtEditCust;
            RepositoryItemTextEdit txtEditBrand = new RepositoryItemTextEdit();
            txtEditBrand.CharacterCasing = CharacterCasing.Upper;
            // 最大长度8位
            txtEditBrand.MaxLength = 8;
            gvOcDetails.Columns["brand_id"].ColumnEdit = txtEditBrand;
            //gvOcDetails.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDownFocused;
            //gvOcDetails.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.Click;
            //gvOcBom.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDownFocused;

            //////表格中綁定數量單位
            rlkUnit.DataSource = clsBaseData.LoadUnit("");
            rlkUnit.ValueMember = "unit_id";
            rlkUnit.DisplayMember = "unit_id";
            //////表格中綁定單價單位
            rlkUnit1.DataSource = clsBaseData.LoadUnit("");
            rlkUnit1.ValueMember = "unit_id";
            rlkUnit1.DisplayMember = "unit_id";
            //////表格中綁定貨幣單位
            rlkCurr.DataSource = clsBaseData.LoadCurr("");
            rlkCurr.ValueMember = "curr_id";
            rlkCurr.DisplayMember = "curr_id";
            //////表格中綁定制單類型
            rlkMo_type.DataSource = clsBaseData.GetMoType();
            rlkMo_type.ValueMember = "mo_type";
            rlkMo_type.DisplayMember = "mo_type";
            //////表格中綁定制單部門
            rlkMo_dep.DataSource = clsBaseData.GetMoDep();
            rlkMo_dep.ValueMember = "mo_dep";
            rlkMo_dep.DisplayMember = "mo_dep";
            //////表格中綁定制單組別
            rlkMo_group.DataSource = clsBaseData.LoadMoGroup("");
            rlkMo_group.ValueMember = "group_id";
            rlkMo_group.DisplayMember = "group_id";

            //////表格中綁定OC類型
            rlkOc_type.DataSource = clsBaseData.GetOcType();
            rlkOc_type.ValueMember = "id";
            rlkOc_type.DisplayMember = "id";

            dtOcDetails = frmOcImportS.dtOcDetails.Copy();
            gcOcDetails.DataSource = dtOcDetails;
            dtOcBom = frmOcImportS.dtOcBom.Copy();

            txtID.Text = GetID;

        }
        private void GetOcData(string select_flag)
        {
            string id = txtID.Text;
            string import_date = "";
            if(select_flag=="2")
            {
                id = "";
                import_date = System.DateTime.Now.ToString("yyyy/MM/dd");
            }
            //這裡不直接賦值給：dtOcDetails，是為了防止dtOcDetails有臨時的記錄，會被覆蓋
            DataTable dtOcDetailsFind = clsOcImport.GetOcData(select_flag, id, import_date);
            if(dtOcDetailsFind.Rows.Count==0)
            {
                MessageBox.Show("記錄不存在或未儲存，不能使用查找!");
                return;
            }
            dtOcDetails = dtOcDetailsFind;
            gcOcDetails.DataSource = dtOcDetails;
            dtOcBom = clsOcImport.GetOcBom(id);
            if (gvOcDetails.RowCount > 0)
                FindOcBom(0);
            //dtOcDetails.Clear();
            //foreach (DataRow row in dtOc.Rows)
            //{
            //    dtOcDetails.ImportRow(row);
            //}
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!ValidSave())
                return;

            frmProgress wForm = new frmProgress();
            new Thread((ThreadStart)delegate
            {
                wForm.TopMost = true;
                wForm.ShowDialog();
            }).Start();
            string sl_group = "S";
            string Result = clsOcImport.Save(dtOcDetails, dtOcBom, sl_group);

            if (Result!="")
            {
                string new_goods_id = "F0-???????";
                new_goods_id = System.Text.RegularExpressions.Regex.Replace(new_goods_id.ToString(), @"\s+", "");

                DataRow[] selRows = dtOcDetails.AsEnumerable()
                    .Where(r => r.RowState != DataRowState.Deleted &&
                                System.Text.RegularExpressions.Regex.Replace(
                                    r["goods_id"].ToString(), @"\s+", "") == new_goods_id)
                    .ToArray();

                if (selRows.Length > 0)
                {
                    string doc_id = txtID.Text.Trim();//

                    int Result1 = clsOcImport.SaveOcGoods(doc_id);
                    if (Result1 > 0)
                    {
                        SendMail();
                    }
                    else
                        Result = "";
                }
            }

            wForm.Invoke((EventHandler)delegate { wForm.Close(); });

            if (Result != "")
            {
                //txtDocId.Text = Result;
                MessageBox.Show("記錄已儲存成功!");
                GetOcData("1");
            }
            else
                MessageBox.Show("記錄已儲存失敗!");

        }

        private void SendMail()
        {

            string new_flag = "Y";
            ////DataRow[] selRows = dtOcBom.Select("TRIM(new_flag) = 'Y'");//"TRIM(new_flag) = '" + new_flag1 + "'"
            //DataRow[] selRows = dtOcBom.Select("new_flag ='Y'");
            //DataRow[] selRows = dtOcBom.Select("new_flag IS NOT NULL");

            string flag = System.Text.RegularExpressions.Regex.Replace(new_flag.ToString(), @"\s+", "");

            DataRow[] selRows = dtOcBom.AsEnumerable()
                .Where(r => r.RowState != DataRowState.Deleted &&
                            System.Text.RegularExpressions.Regex.Replace(
                                r["new_flag"].ToString(), @"\s+", "") == flag)
                .ToArray();

            if (selRows.Length == 0)
                return;
            string emailAddr = clsOcImport.GetEmailAddr();
            string[] recipients = emailAddr.Split(';'); ; // 直接赋新值
            // 转换 DataTable 为 HTML 表格
            string htmlTable = ConvertDataTableToHtml(selRows);
            // 创建邮件对象
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("erp_info@chingfung.com");
            //email_addr = "leavy_lai@chingfung.com";
            // 群发收件人
            //string[] recipients = { "leavy_lai@chingfung.com" };
            try
            {
                foreach (string recipient in recipients)
                {
                    mail.To.Add(recipient);
                }
                //mail.To.Add(email_addr);
                //// 抄送
                //mail.CC.Add("manager@example.com");

                //// 密送
                //mail.Bcc.Add("archive@example.com");
                mail.Subject = "自動新增的物料編號";
                //mail.Body = "这是一封由 C# 发送的测试邮件。";
                mail.Body = htmlTable;
                mail.IsBodyHtml = true; // 必须启用 HTML

                // 配置 SMTP 客户端
                SmtpClient smtp = new SmtpClient("192.168.3.19", 587); // SMTP服务器和端口
                                                                       //smtp.Credentials = new NetworkCredential("leavy_lai@chingfung.com", "Active5@1384!");
                smtp.Credentials = new NetworkCredential("erp_info@chingfung.com", "9999");
                //smtp.EnableSsl = true; // 是否启用 SSL，根据服务器要求

                // 发送邮件
                smtp.Send(mail);

                //Console.WriteLine("邮件发送成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show("发送失败: " + ex.Message);
            }
            //MessageBox.Show("郵件已發送！");
        }

        // 将 DataTable 转换为 HTML 表格
        private string ConvertDataTableToHtml(DataRow[] selRows)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("以下為自動新增的物料編號，請繼續完善相關資料");
            sb.Append("<br>");
            sb.Append("<p>~~~系統自動發送，請勿回覆~~~</p>");
            sb.Append("<br>");
            sb.Append("<table border='1' style='border-collapse:collapse;'>");

            // 表头
            sb.Append("<tr>");
            //foreach (DataColumn col in dt.Columns)
            //{
            //    sb.AppendFormat("<th>{0}</th>", col.ColumnName);
            //}
            sb.AppendFormat("<th>{0}</th>", "物料編號");
            sb.AppendFormat("<th>{0}</th>", "物料描述");
            sb.AppendFormat("<th>{0}</th>", "顏色");
            sb.Append("</tr>");

            // 数据行
            foreach (DataRow row in selRows)
            {
                sb.Append("<tr>");
                //foreach (var item in row.ItemArray)
                //{
                //    sb.AppendFormat("<td>{0}</td>", item);
                //}
                sb.AppendFormat("<th>{0}</th>", row["goods_id"]);
                sb.AppendFormat("<th>{0}</th>", row["goods_name"]);
                sb.AppendFormat("<th>{0}</th>", row["do_color"]);
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            sb.Append("<p></p>");
            sb.Append("<p></p>");

            return sb.ToString();
        }
        private bool ValidSave()
        {
            if (dtOcDetails.Rows.Count == 0)
            {
                MessageBox.Show("沒有要儲存的記錄!");
                return false;
            }
            for (int i = 0; i < dtOcDetails.Rows.Count; i++)
            {
                if (dtOcDetails.Rows[i]["oc_id"].ToString().Trim() != "")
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


            frmProgress wForm = new frmProgress();
            new Thread((ThreadStart)delegate
            {
                wForm.TopMost = true;
                wForm.ShowDialog();
            }).Start();

            string sl_group = "S";
            string doc_id = txtID.Text.Trim();
            int Result = clsOcImport.GenOC(sl_group,doc_id);

            wForm.Invoke((EventHandler)delegate { wForm.Close(); });

            if (Result > 0)
            {
                GetOcData("1");
                MessageBox.Show("已成功生成OC記錄!");
            }
            else
                MessageBox.Show("生成OC記錄失敗!");
        }

        private bool ValidConfirm()
        {
            for (int i = 0; i < dtOcDetails.Rows.Count; i++)
            {
                if (dtOcDetails.Rows[i]["doc_id"].ToString().Trim() == "")
                {
                    MessageBox.Show("存在未儲存的記錄,不能執行此操作!");
                    return false;
                }
            }
            return true;
        }



        private void btnShow_Click(object sender, EventArgs e)
        {
            if(btnShow.Text==">>")
            {
                panel2.Visible = true;
                btnShow.Text = "<<";
            }
            else
            {
                panel2.Visible = false;
                btnShow.Text = ">>";
            }
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            int rowIndex = gvOcDetails.FocusedRowHandle;
            string cust_item = dtOcDetails.Rows[rowIndex]["item_code"].ToString().Trim();
            string cust_style = dtOcDetails.Rows[rowIndex]["m_s"].ToString().Trim();
            string size = dtOcDetails.Rows[rowIndex]["size_id"].ToString().Trim();
            string color = dtOcDetails.Rows[rowIndex]["color_id"].ToString().Trim();
            string cust_code = dtOcDetails.Rows[rowIndex]["cust_code"].ToString().Trim();
            //if (cust_code == "DC-A0184")
            //{
            //    size = "";
            //    color = "";
            //}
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
                DataRow[] delRows = dtOcBom.Select("doc_id = '" + doc_id + "' AND upper_sequence = '" + sequence_id + "'");
                foreach (DataRow row in delRows)
                {
                    dtOcBom.Rows.Remove(row);
                }
                //重新加入新的BOM
                FillOcBomRec(doc_id, sequence_id, frmOrderHistory.oc_id, frmOrderHistory.oc_seq, frmOrderHistory.oc_ver);

                //如果本記錄有Mould的，重新配置打模的記錄
                if (dtOcDetails.Rows[rowIndex]["rm_no"].ToString().Trim() != "" && dtOcDetails.Rows[rowIndex]["rm_no"].ToString().Trim() != "Y")
                {
                    FillNextRecMould(rowIndex, doc_id, sequence_id);
                    dtOcDetails.Rows[rowIndex + 1]["mo_dep"] = dtOcDetails.Rows[rowIndex]["ref_mo_id"].ToString().Substring(1, 1);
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
                newRow["ref_oc_id"] = drOrg["id"].ToString().Trim();
                newRow["ref_oc_ver"] = drOrg["ver"];
                newRow["ref_oc_seq"] = drOrg["sequence_id"].ToString().Trim();
                newRow["ref_mo_id"] = drOrg["mo_id"].ToString().Trim();
                newRow["goods_id"] = drOrg["goods_id"].ToString().Trim();
                newRow["goods_name"] = drOrg["goods_name"].ToString().Trim();
                newRow["unit_price"] = drOrg["unit_price"].ToString().Trim();
                newRow["p_unit"] = drOrg["p_unit"].ToString().Trim();
                newRow["curr"] = drOrg["m_id"].ToString().Trim();
                newRow["mo_dep"] = drOrg["mo_id"].ToString().Trim().Substring(1, 1);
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
                //else
                //    newRow["p_key"] = false;
                dtOcBom.Rows.Add(newRow);
            }

        }
        private void FillNextRecMould(int rowIndex,string doc_id,string sequence_id)
        {
            //先獲取產品的BOM，用來轉換成Mould的BOM
            DataRow[] selRows = dtOcBom.Select("doc_id = '" + doc_id + "' AND upper_sequence = '" + sequence_id + "'");

            DataRow[] rows = dtOcDetails.Select("p_sequence_id='" + sequence_id + "'");
            //int mdRowIndex = rowIndex + 1;
            int mdRowIndex = 0;
            if (rows.Length > 0)
            {
                DataRow dr = rows[0];
                mdRowIndex = dtOcDetails.Rows.IndexOf(dr);
            }

            //int mdRowIndex = rowIndex + 1;
            string md_sequence_id = dtOcDetails.Rows[mdRowIndex]["sequence_id"].ToString().Trim();

            //刪除舊的打模BOM
            DataRow[] delRows = dtOcBom.Select("doc_id = '" + doc_id + "' AND upper_sequence = '" + md_sequence_id + "'");
            foreach (DataRow row in delRows)
            {
                dtOcBom.Rows.Remove(row);
            }

            int seq = 1;
            foreach (DataRow row in selRows)
            {
                string goods_id = "DM" + row["goods_id"].ToString().Substring(2, 12) + "NEP0";
                DataRow newRow = dtOcBom.NewRow();
                newRow["doc_id"] = doc_id;
                newRow["upper_sequence"] = md_sequence_id;
                newRow["sequence_id"] = seq.ToString().Trim();
                newRow["goods_id"] = goods_id;

                newRow["qty"] = 1;

                DataTable dtGoods = clsBaseData.GetGoodsData(goods_id);
                if (dtGoods.Rows.Count > 0)
                {
                    newRow["goods_name"] = dtGoods.Rows[0]["name"].ToString().Trim();
                    newRow["do_color"] = dtGoods.Rows[0]["do_color"].ToString().Trim();
                    newRow["new_flag"] = "";
                }
                else
                {
                    createNewGoods(newRow, goods_id);
                }
                if (row["primary_key"].ToString().Trim() == "1")
                {
                    newRow["primary_key"] = "1";
                    newRow["p_key"] = true;
                    dtOcDetails.Rows[mdRowIndex]["goods_name"] = "成品;" + newRow["goods_name"].ToString().Trim();
                    //dtOcDetails.Rows[mdRowIndex]["do_color"] = newRow["do_color"].ToString().Trim();
                }
                dtOcBom.Rows.Add(newRow);
                seq++;
            }
            dtOcDetails.Rows[mdRowIndex]["goods_id"] = "F0-???????";
        }

        private void gvOcDetails_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            FindOcBom(gvOcDetails.FocusedRowHandle);
        }
        private void FindOcBom(int row)
        {
            //DataRow drOcDetails = gvOcDetails.GetDataRow(rowIndex);
            string doc_id = gvOcDetails.GetFocusedRowCellValue("doc_id").ToString().Trim();
            string upper_sequence = gvOcDetails.GetFocusedRowCellValue("sequence_id").ToString().Trim();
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
            int rowIndex = 0;
            rowIndex = gvOcDetails.FocusedRowHandle;
            rowIndex = GetDataTableRowIndex(gvOcDetails, dtOcDetails);
            //DataRow drOcDetails = gvOcDetails.GetDataRow(rowIndex);
            DataRow drOcDetails = dtOcDetails.Rows[rowIndex];
            int rowIndexBom = gvOcBom.FocusedRowHandle;
            rowIndexBom = GetDataTableRowIndex(gvOcBom, dtOcBom);
            //DataRow drOcBom = gvOcBom.GetDataRow(rowIndexBom);
            DataRow drOcBom = dtOcBom.Rows[rowIndexBom];
            string fname = e.Column.FieldName.ToString();
            if (fname == "goods_id")
            {
                //DataRow drOcBom = dtOcBom.Rows[rowIndexBom];
                string goods_id = drOcBom["goods_id"].ToString().Trim();
                if (goods_id.Length!=18)
                {
                    MessageBox.Show("產品編號不符合要求!");
                    return;
                }
                DataTable dtGoods = clsBaseData.GetGoodsData(goods_id);
                if (dtGoods.Rows.Count > 0)
                {
                    drOcBom["goods_name"] = dtGoods.Rows[0]["name"].ToString().Trim();
                    drOcBom["do_color"] = dtGoods.Rows[0]["do_color"].ToString().Trim();
                    drOcBom["new_flag"] = "";
                }
                else
                {
                    createNewGoods(drOcBom, goods_id);
                }
                string goods_name=drOcBom["goods_name"].ToString().Trim();
                //因為Bom改變了,F0也要改變
                
                drOcDetails["goods_id"] = "F0-???????";
                if ((bool)drOcBom["p_key"] == true)
                {
                    drOcDetails["goods_name"] = "成品;" + goods_name;
                }
                //如果有Mould的，就更新下一筆Mould的記錄
                if (drOcDetails["rm_no"].ToString().Trim() != "" && drOcDetails["rm_no"].ToString().Trim() != "Y")
                {
                    string doc_id = drOcDetails["doc_id"].ToString().Trim();
                    string sequence_id = drOcDetails["sequence_id"].ToString().Trim();
                    FillNextRecMould(rowIndex, doc_id, sequence_id);
                }
            }
            if (fname == "p_key")
            {
                string doc_id = drOcDetails["doc_id"].ToString().Trim();
                string sequence_id = drOcDetails["sequence_id"].ToString().Trim();
                bool p_key = (bool)drOcBom["p_key"];
                DataRow[] selRows = dtOcBom.Select("doc_id = '" + doc_id + "' AND upper_sequence = '" + sequence_id + "'");
                foreach (DataRow row in selRows)
                {
                    row["primary_key"] = "0";
                    row["p_key"] = false;
                }
                if (p_key == true)
                {
                    drOcBom["primary_key"] = "1";
                    drOcBom["p_key"] = p_key;
                    drOcDetails["goods_name"] = "成品;" + drOcBom["goods_name"].ToString().Trim();
                }
                //如果有Mould的，就更新下一筆Mould的記錄
                if (drOcDetails["rm_no"].ToString().Trim() != "" && drOcDetails["rm_no"].ToString().Trim() != "Y")
                {
                    FillNextRecMould(rowIndex, doc_id, sequence_id);
                }
            }
        }
        private void createNewGoods(DataRow drOcBom,string goods_id)
        {
            string goods_name = "";
            string do_color = "";
            DataTable dtGoods = clsBaseData.GetMat(goods_id.Substring(0, 2));
            if (dtGoods.Rows.Count > 0)
                goods_name = dtGoods.Rows[0]["name"].ToString().Trim();
            dtGoods = clsBaseData.GetProductType(goods_id.Substring(2, 2));
            if (dtGoods.Rows.Count > 0)
                goods_name += ";"+ dtGoods.Rows[0]["name"].ToString().Trim();
            dtGoods = clsBaseData.GetArtwork(goods_id.Substring(4, 7));
            if (dtGoods.Rows.Count > 0)
                goods_name += ";" + dtGoods.Rows[0]["name"].ToString().Trim();
            dtGoods = clsBaseData.GetSize(goods_id.Substring(11, 3));
            if (dtGoods.Rows.Count > 0)
                goods_name += ";" + dtGoods.Rows[0]["name"].ToString().Trim();
            dtGoods = clsBaseData.GetColor(goods_id.Substring(14, 4));
            if (dtGoods.Rows.Count > 0)
            {
                goods_name += ";" + dtGoods.Rows[0]["name"].ToString().Trim();
                do_color = dtGoods.Rows[0]["do_color"].ToString().Trim();
            }
            drOcBom["goods_name"] = goods_name;
            drOcBom["do_color"] = do_color;
            drOcBom["new_flag"] = "Y";
        }

        private void btnAddBom_Click(object sender, EventArgs e)
        {
            int rowIndex = gvOcDetails.FocusedRowHandle;
            string doc_id = dtOcDetails.Rows[rowIndex]["doc_id"].ToString().Trim();
            string sequence_id = dtOcDetails.Rows[rowIndex]["sequence_id"].ToString().Trim();
            DataRow[] Rows = dtOcBom.Select("doc_id = '" + doc_id + "' AND upper_sequence = '" + sequence_id + "'");
            DataRow newRow = dtOcBom.NewRow();
            int seq = Rows.Length + 1;
            newRow["doc_id"] = doc_id;
            newRow["upper_sequence"] = sequence_id;
            newRow["sequence_id"] = seq.ToString().Trim();
            newRow["goods_id"] = "";
            newRow["primary_key"] = "";
            newRow["p_key"] = false;
            newRow["qty"] = 1;
            dtOcBom.Rows.Add(newRow);
            dtOcDetails.Rows[rowIndex]["goods_id"] = "F0-???????";
            ShowOcBom(doc_id, sequence_id);
        }

        private void btnDeleteBom_Click(object sender, EventArgs e)
        {
            
            int rowIndex = gvOcDetails.FocusedRowHandle;
            string doc_id = dtOcDetails.Rows[rowIndex]["doc_id"].ToString().Trim();
            string sequence_id = dtOcDetails.Rows[rowIndex]["sequence_id"].ToString().Trim();
            DataRow[] Rows = dtOcBom.Select("doc_id = '" + doc_id + "' AND upper_sequence = '" + sequence_id + "'");
            if(Rows.Length==0)
            {
                MessageBox.Show("沒有BOM記錄!");
                return;
            }
            rowIndex = gvOcBom.FocusedRowHandle;
            DataRow row = dtOcBom.Rows[rowIndex];
            dtOcBom.Rows.Remove(row);

            rowIndex = gvOcDetails.FocusedRowHandle;
            dtOcDetails.Rows[rowIndex]["goods_id"] = "F0-???????";
            ShowOcBom(doc_id, sequence_id);
            //如果有Mould的，就更新下一筆Mould的記錄
            if (dtOcDetails.Rows[rowIndex]["rm_no"].ToString().Trim() != ""&& dtOcDetails.Rows[rowIndex]["rm_no"].ToString().Trim() != "Y")
            {
                FillNextRecMould(rowIndex, doc_id, sequence_id);
            }
        }

        private void gvOcDetails_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            gvOcDetails.ShowEditor();
        }

        private void gvOcBom_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            gvOcBom.ShowEditor();
        }

        private int GetDataTableRowIndex(DevExpress.XtraGrid.Views.Grid.GridView gv,DataTable dt)
        {
            DataRow dr = gv.GetDataRow(gv.FocusedRowHandle);

            if (dr == null)
                return -1;

            return dt.Rows.IndexOf(dr);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            GetOcData("1");
        }
    }
}

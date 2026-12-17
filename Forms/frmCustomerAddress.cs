using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using cf01.CLS;
using cf01.ModuleClass;
using System.Data.SqlClient;


namespace cf01.Forms
{
    public partial class frmCustomerAddress : Form
    {
        string mID = "";    //臨時的主鍵值
        string mState = ""; //新增或編號的狀態
        string str_language = "0";
        string msgCustom;
        clsPublicOfGEO erpApp = new clsPublicOfGEO();
        MsgInfo myMsg = new MsgInfo();       
        

        public frmCustomerAddress()
        {
            InitializeComponent();
            str_language = DBUtility._language;
            try
            {
                clsControlInfoHelper control = new clsControlInfoHelper(this.Name, this.Controls);
                control.GenerateContorl();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            dgvDetails.RowHeadersVisible = true;  //因類clsControlInfoHelper DataGridView中已屏蔽行標頭,此處重新恢覆回來
            dgvDetails.SelectionMode = DataGridViewSelectionMode.RowHeaderSelect; //因類clsControlInfoHelper的問題，此處重新恢覆整行選中的屬性
        }

        private void frmCustomerAddress_Load(object sender, EventArgs e)
        {
            FindAllData();    
        }

        private void frmCustomerAddress_FormClosed(object sender, FormClosedEventArgs e)
        {
        
        }

        private void BTNEXIT_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BTNNEW_Click(object sender, EventArgs e)
        {
            AddNew();
        }

        private void BTNEDIT_Click(object sender, EventArgs e)
        {
            Edit();
        }

        private void BTNSAVE_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void BTNCANCEL_Click(object sender, EventArgs e)
        {
            Cancel();
        }

        private void BTNDELETE_Click(object sender, EventArgs e)
        {
            Delete();
        }

        private void BTNFIND_Click(object sender, EventArgs e)
        {
            FindAllData();
        }

        private void BTNPRINT_Click(object sender, EventArgs e)
        {
            Print();
        }

        private void BTNEXCEL_Click(object sender, EventArgs e)
        {
            Excel();
        }

        // ===============以下爲自定義義方法=======================

        private void SetButtonSatus(bool _flag)
        {
            BTNNEW.Enabled = _flag;
            BTNEDIT.Enabled = _flag;
            BTNPRINT.Enabled = _flag;
            BTNDELETE.Enabled = _flag;
            BTNFIND.Enabled = _flag;
            BTNSAVE.Enabled = !_flag;
            BTNCANCEL.Enabled = !_flag;
        }      

        private bool ValidDoc() //主建是否已存在
        {
            bool flag;
            string doc = txtID.Text.Trim();
            string strSql = string.Format("Select '1' FROM cd_customer_info WHERE within_code='0000' And id='{0}'", doc);
            DataTable dt = erpApp.GetDataTable(strSql);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show(myMsg.msgIsExists + string.Format("【{0}】", doc), myMsg.msgTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                flag = true;
            }
            else
            {
                flag = false;
            }
            dt.Dispose();
            return flag;
        }

        private void FindDoc(string temp_id) //非新增或編號狀態下帶出的資料
        {
            if (!string.IsNullOrEmpty(temp_id))
            {
                string strsql =string.Format(@"SELECT id,address_info,create_by,create_date FROM dbo.cd_customer_info A with(nolock) WHERE A.within_code='0000' And id='{0}' And state='0'", temp_id);
           
                DataTable dt = erpApp.GetDataTable(strsql);
                dgvDetails.DataSource = dt;
                if (dt.Rows.Count == 0)
                {
                    if (str_language == "2")
                    {
                        msgCustom = "The Code of the data does not exist.";
                    }
                    else
                    {
                        msgCustom = "客戶編號資料不存在！";
                    }
                    MessageBox.Show(msgCustom, myMsg.msgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);                    
                    SetObjValue.ClearObjValue(this.Controls, "2");
                    return;
                }
                else
                {
                    mID = txtID.Text;//保存臨時的ID號
                }
                SetMasterData(dt);
            }
        }     

        private void FindAllData() //查詢出所有數據
        {
            dgvDetails.Focus();
            string strSql =@"SELECT id,address_info,create_by,create_date FROM dbo.cd_customer_info with(nolock) WHERE state<>'2' ";
            DataTable dt = erpApp.GetDataTable(strSql);
            dgvDetails.DataSource = dt;
           // dgvDetails.Focus();
            mID = "";
        }

        private bool SaveBeforeValid() //保存前檢查
        {
            if (txtID.Text == "" || txtAddress_info.Text == "")
            {
                if (str_language == "2")
                {
                    msgCustom = "Customer Address info Data cannot be empty.";
                }
                else
                {
                    msgCustom = "編號或描述資料不可爲空！";
                }
                MessageBox.Show(msgCustom, myMsg.msgTitle, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            else
            {
                return true;
            }
        }

        private void SetMasterData(DataTable dtName)
        {
            txtID.Text = dtName.Rows[0]["id"].ToString();
            txtAddress_info.Text = dtName.Rows[0]["address_info"].ToString();           
            txtCrusr.Text = dtName.Rows[0]["create_by"].ToString();
            txtCrtim.Text = dtName.Rows[0]["create_date"].ToString();
            txtAddress_info.Focus();
        }

        private void SetRowPosition(string doc) //定位到當前行 
        {
            FindAllData();
            for (int i = 0; i < dgvDetails.RowCount; i++)
            {
                if (doc == dgvDetails.Rows[i].Cells["id"].Value.ToString())
                {                    
                    dgvDetails.CurrentCell = dgvDetails.Rows[i].Cells["id"]; //設置光標定位到當前選中的行
                    dgvDetails.Rows[i].Selected = true;
                    break;
                }
            }
        }     

        private void AddNew()  //新增
        {
            mState = "NEW";
            txtID.Focus();   
            SetButtonSatus(false);
            SetObjValue.SetEditBackColor(this.Controls,true);                                
            SetObjValue.ClearObjValue(this.Controls, "1");
        }

        private void Edit()  //編號
        {
            if (dgvDetails.RowCount == 0)
            {
                return;
            }

            SetButtonSatus(false);
            SetObjValue.SetEditBackColor(this.Controls, true);
            mState = "EDIT";

            txtID.Properties.ReadOnly = true;
            txtID.BackColor = System.Drawing.Color.White;
        }

        private void Cancel() //取消
        {
            mState = "";
            SetButtonSatus(true);
            SetObjValue.SetEditBackColor(this.Controls, false);            
            if (!string.IsNullOrEmpty(mID))
            {
                FindDoc(mID);
            }
        }     

        private void Save()
        {
            //保存新增或修改的資料
            if (!SaveBeforeValid())
            {
                return;
            }
            bool save_flag = false;
            if (mState == "NEW" || mState == "EDIT")
            {
                if(mState == "NEW")
                {
                    if (ValidDoc())// 新增時檢查主鍵是否已存在
                    {
                        return;
                    }
                }                
                string sql_i = @"INSERT INTO cd_customer_info(within_code,id,address_info,create_by,create_date) Values('0000',@id,@address_info,@user_id,GETDATE())";
                string sql_u = @"UPDATE cd_customer_info SET address_info=@address_info,create_by=@user_id,create_date=GETDATE() WHERE within_code='0000' And id=@id";
                SqlConnection myCon = new SqlConnection(DBUtility.conn_str_dgerp2);
                myCon.Open();
                SqlTransaction myTrans = myCon.BeginTransaction();
                using (SqlCommand myCommand = new SqlCommand() { Connection = myCon, Transaction = myTrans })
                {
                    try
                    {
                        myCommand.CommandText = (mState == "NEW") ? sql_i : sql_u;
                        myCommand.Parameters.Clear();
                        myCommand.Parameters.AddWithValue("@id", txtID.Text.Trim());
                        myCommand.Parameters.AddWithValue("@address_info", txtAddress_info.Text.Trim());                        
                        myCommand.Parameters.AddWithValue("@user_id", DBUtility._user_id);                        
                        myCommand.ExecuteNonQuery();
                        myTrans.Commit(); //數據提交
                        save_flag = true;
                    }
                    catch (Exception E)
                    {
                        myTrans.Rollback(); //數據回滾
                        save_flag = false;
                        throw new Exception(E.Message);
                    }
                    finally
                    {
                        myCon.Close();
                        myCon.Dispose();
                        myTrans.Dispose();
                    }
                }
            }
            SetButtonSatus(true);
            SetObjValue.SetEditBackColor(this.Controls, false);
            mState = "";

            SetRowPosition(txtID.Text.Trim());
            if (save_flag)
            {
                MessageBox.Show(myMsg.msgSave_ok, myMsg.msgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(myMsg.msgSave_error, myMsg.msgTitle, MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
     
        private void Delete() //刪除當前行
        {
            if (dgvDetails.RowCount == 0)
            {
                return;
            }
            DialogResult result = MessageBox.Show(myMsg.msgIsDelete, myMsg.msgTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                const string sql_del = "UPDATE cd_customer_info SET state='2',create_by=@user_id,create_date=getdate() WHERE within_code='0000' And id=@id";
                SqlConnection myCon = new SqlConnection(DBUtility.conn_str_dgerp2);
                myCon.Open();
                SqlTransaction myTrans = myCon.BeginTransaction();
                using (SqlCommand myCommand = new SqlCommand() { Connection = myCon, Transaction = myTrans })
                {
                    try
                    {
                        myCommand.CommandText = sql_del;
                        myCommand.Parameters.Clear();
                        myCommand.Parameters.AddWithValue("@id", txtID.Text.Trim());
                        myCommand.Parameters.AddWithValue("@user_id", DBUtility._user_id);
                        myCommand.ExecuteNonQuery();
                        myTrans.Commit(); //數據提交
                        dgvDetails.Rows.Remove(dgvDetails.CurrentRow);//移走當前行
                        MessageBox.Show(myMsg.msgSave_ok, myMsg.msgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception E)
                    {
                        myTrans.Rollback(); //數據回滾
                        throw new Exception(E.Message);
                    }
                    finally
                    {
                        myCon.Close();
                        myCon.Dispose();
                        myTrans.Dispose();
                    }
                }
                FindAllData();
            }
        }
     
        private void Print() //通用的列印方法
        {
            if (dgvDetails.RowCount > 0)
            {
                PrintDGV.Print_DataGridView(this.dgvDetails);
            }
        }

        private void Excel() //匯出EXCEL
        {
            if (dgvDetails.RowCount > 0)
            {
                ExpToExcel.DataGridViewToExcel(dgvDetails);
            }
        }


        //===========以下爲控件中的方法================
        private void txtID_Leave(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(txtID.Text))
            //{
            //    if (mState == "")
            //    {
            //        FindDoc(txtID.Text);
            //    }
            //}
        }

        private void dgvDetails_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDetails.RowCount > 0)
            {
                txtID.Text = dgvDetails.CurrentRow.Cells["id"].Value.ToString();
                txtAddress_info.Text = dgvDetails.CurrentRow.Cells["address_info"].Value.ToString();               
                txtCrusr.Text = dgvDetails.CurrentRow.Cells["create_by"].Value.ToString();
                txtCrtim.Text = dgvDetails.CurrentRow.Cells["create_date"].Value.ToString();
            }
        }

        private void dgvDetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //產生行號
            System.Drawing.Rectangle rectangle = new System.Drawing.Rectangle(e.RowBounds.Location.X,
                e.RowBounds.Location.Y,
                dgvDetails.RowHeadersWidth - 4,
                e.RowBounds.Height);

            TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(),
                dgvDetails.RowHeadersDefaultCellStyle.Font,
                rectangle,
                dgvDetails.RowHeadersDefaultCellStyle.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }

             
     

    }
}

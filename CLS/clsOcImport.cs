using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using cf01.MDL;


namespace cf01.CLS
{
    public static class clsOcImport
    {
        private static string within_code = DBUtility.within_code;
        private static string userid = DBUtility._user_id;
        private static string remote_db = DBUtility.remote_db;
        //private static string remote_db = "dgerp5.cferp.dbo.";
        public static DataTable GetOcData(string select_flag, string doc_id,string find_date)
        {
            string strSql = "";
            string within_code = DBUtility.within_code;
            strSql += " Select *" +
                " From so_oc_import a " +
                " Where a.id>=0";
            if (select_flag == "1")
            {
                strSql += " And a.doc_id='" + doc_id + "'";
                strSql += " Order By a.id";
            }
            else if (select_flag == "2")
            {
                string import_time = System.DateTime.Now.ToString("yyyy/MM/dd");
                strSql += " And a.import_time >='" + import_time + "' And a.import_flag='1' ";
                if (doc_id != "")
                    strSql += " And a.doc_id='" + doc_id + "'";
                strSql += " Order By a.import_time Desc,a.id";
            }
            else
            {
                strSql += " And a.order_date >='" + find_date + "'";
                strSql += " Order By a.import_time Desc,a.id";
            }
            DataTable dtMo = clsPublicOfCF01.GetDataTable(strSql);
            dtMo.Columns.Add("right_flag", typeof(string));
            dtMo.Columns["right_flag"].DefaultValue = "";
            return dtMo;
        }
        public static string Save(DataTable dtOc,DataTable dtOcBom,string sl_group)
        {
            int Result = 0;
            string strSql = "";
            string user_id = DBUtility._user_id;//
            string create_time = System.DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            string doc_id = dtOc.Rows[0]["doc_id"].ToString();
            if (doc_id == "")
                doc_id = "FD-" + create_time.Substring(0, 4) + create_time.Substring(5, 2) + create_time.Substring(8, 2)
                    + create_time.Substring(11, 2) + create_time.Substring(14, 2) + create_time.Substring(17, 2);
            for (int i = 0; i < dtOc.Rows.Count; i++)
            {
                DataRow drOc = dtOc.Rows[i];
                string ref_oc_id = "";
                int ref_oc_ver = 0;
                string ref_oc_seq = "";
                if (sl_group == "L")//L組的直接從OC歷史記錄中查找，得到參考OC
                {
                    DataTable dtRefOc = GetRefOc(drOc["item_code"].ToString().Trim(), drOc["mo_group"].ToString().Trim());
                    if (dtRefOc.Rows.Count > 0)
                    {
                        DataRow drRefOc = dtRefOc.Rows[0];
                        ref_oc_id = drRefOc["id"].ToString().Trim();
                        ref_oc_ver = Convert.ToInt32(drRefOc["ver"]);
                        ref_oc_seq = drRefOc["sequence_id"].ToString().Trim();
                    }
                }
                else
                {
                    ref_oc_id = drOc["ref_oc_id"].ToString().Trim();
                    ref_oc_ver = drOc["ref_oc_ver"].ToString() != "" ? Convert.ToInt32(drOc["ref_oc_ver"]) : 0;
                    ref_oc_seq = drOc["ref_oc_seq"].ToString().Trim();
                }
                int id = drOc["id"].ToString().Trim() != "" ? Convert.ToInt32(drOc["id"]) : 0;
                if (id == 0)
                {
                    strSql = @"insert into so_oc_import (cust_code,cs_order,item_code, item_name,color,color_id,season
                ,m_s,buyer,cancel,unit_price,curr,qty,unit,amt,product_date,po,po_batch,po_date
                ,ship_to,delivery,color_confirm,rm_no,revise_date,remarks,season1,division,order_purpose
                ,size_name,size_id,table_head,brand_id,cf_brand_id,season_id,mo_type,mo_dep,mo_group
                ,oc_type,order_date,hk_req_date,state,import_flag,doc_id
                ,ref_oc_id,ref_oc_ver,ref_oc_seq,ref_oc_id_base
                ,sequence_id,ref_mo_id,goods_id,goods_name,p_unit,p_sequence_id
                ,create_user,create_time)
                Values ( @cust_code,@cs_order,@item_code, @item_name,@color,@color_id,@season
                ,@m_s,@buyer,@cancel,@unit_price,@curr,@qty,@unit,@amt,@product_date,@po,@po_batch,@po_date
                ,@ship_to,@delivery,@color_confirm,@rm_no,@revise_date,@remarks,@season1,@division,@order_purpose
                ,@size_name,@size_id,@table_head,@brand_id,@cf_brand_id,@season_id,@mo_type,@mo_dep,@mo_group
                ,@oc_type,@order_date,@hk_req_date,@state,@import_flag,@doc_id
                ,@ref_oc_id,@ref_oc_ver,@ref_oc_seq,@ref_oc_id_base
                ,@sequence_id,@ref_mo_id,@goods_id,@goods_name,@p_unit,@p_sequence_id
                ,@create_user,@create_time )";
                }
                else
                {
                    strSql = @"Update so_oc_import Set cust_code=@cust_code,cs_order=@cs_order,item_code=@item_code, item_name=@item_name,color=@color,color_id=@color_id
                        ,season=@season,m_s=@m_s,buyer=@buyer,cancel=@cancel,unit_price=@unit_price,curr=@curr,qty=@qty,unit=@unit,amt=@amt
                        ,product_date=@product_date,po=@po,po_batch=@po_batch,po_date=@po_date
                        ,ship_to=@ship_to,delivery=@delivery,color_confirm=@color_confirm,rm_no=@rm_no,revise_date=@revise_date,remarks=@remarks
                        ,season1=@season1,division=@division,order_purpose=@order_purpose,size_name=@size_name,size_id=@size_id,table_head=@table_head
                        ,brand_id=@brand_id,cf_brand_id=@cf_brand_id,season_id=@season_id,mo_type=@mo_type,mo_dep=@mo_dep,mo_group=@mo_group
                        ,oc_type=@oc_type,order_date=@order_date,hk_req_date=@hk_req_date,state=@state,import_flag=@import_flag
                        ,doc_id=@doc_id,ref_oc_id=@ref_oc_id,ref_oc_ver=@ref_oc_ver,ref_oc_seq=@ref_oc_seq,ref_oc_id_base=@ref_oc_id_base
                        ,sequence_id=@sequence_id,ref_mo_id=@ref_mo_id,goods_id=@goods_id,goods_name=@goods_name,p_unit=@p_unit
                        ,p_sequence_id=@p_sequence_id,create_user=@create_user,create_time=@create_time
                        Where id=@id ";
                }
                string goods_id1 = drOc["goods_id"].ToString().Trim();
                SqlParameter[] paras = new SqlParameter[]{
                        new SqlParameter("@cust_code",drOc["cust_code"].ToString().Trim()),
                        new SqlParameter("@cs_order",drOc["cs_order"].ToString().Trim()),
                        new SqlParameter("@item_code",drOc["item_code"].ToString().Trim()),
                        new SqlParameter("@item_name",drOc["item_name"].ToString().Trim()),
                        new SqlParameter("@color",drOc["color"].ToString().Trim()),
                        new SqlParameter("@color_id",drOc["color_id"].ToString().Trim()),
                        new SqlParameter("@season",drOc["season"].ToString().Trim()),

                        new SqlParameter("@m_s",drOc["m_s"].ToString().Trim()),
                        new SqlParameter("@buyer",drOc["buyer"].ToString().Trim()),
                        new SqlParameter("@cancel",drOc["cancel"].ToString().Trim()),
                        new SqlParameter("@unit_price",drOc["unit_price"]),
                        new SqlParameter("@curr",drOc["curr"].ToString().Trim()),
                        new SqlParameter("@qty",drOc["qty"]),
                        new SqlParameter("@unit",drOc["unit"].ToString().Trim()),
                        new SqlParameter("@amt",drOc["amt"]),
                        new SqlParameter("@product_date",drOc["product_date"].ToString().Trim()),
                        new SqlParameter("@po",drOc["po"].ToString().Trim()),
                        new SqlParameter("@po_batch",drOc["po_batch"].ToString().Trim()),
                        new SqlParameter("@po_date",drOc["po_date"].ToString().Trim()),

                        new SqlParameter("@ship_to",drOc["ship_to"].ToString().Trim()),
                        new SqlParameter("@delivery",drOc["delivery"].ToString().Trim()),
                        new SqlParameter("@color_confirm",drOc["color_confirm"].ToString().Trim()),
                        new SqlParameter("@rm_no",drOc["rm_no"].ToString().Trim()),
                        new SqlParameter("@revise_date",drOc["revise_date"].ToString().Trim()),
                        new SqlParameter("@remarks",drOc["remarks"].ToString().Trim()),
                        new SqlParameter("@season1",drOc["season1"].ToString().Trim()),
                        new SqlParameter("@division",drOc["division"].ToString().Trim()),
                        new SqlParameter("@order_purpose",drOc["order_purpose"].ToString().Trim()),

                        new SqlParameter("@size_name",drOc["size_name"].ToString().Trim()),
                        new SqlParameter("@size_id",drOc["size_id"].ToString().Trim()),
                        new SqlParameter("@table_head",drOc["table_head"].ToString().Trim()),
                        new SqlParameter("@brand_id",drOc["brand_id"].ToString().Trim()),
                        new SqlParameter("@cf_brand_id",drOc["cf_brand_id"].ToString().Trim()),
                        new SqlParameter("@season_id",drOc["season_id"].ToString().Trim()),
                        new SqlParameter("@mo_type",drOc["mo_type"].ToString().Trim()),
                        new SqlParameter("@mo_dep",drOc["mo_dep"].ToString().Trim()),
                        new SqlParameter("@mo_group",drOc["mo_group"].ToString().Trim()),

                        new SqlParameter("@oc_type",drOc["oc_type"].ToString().Trim()),
                        new SqlParameter("@order_date",drOc["order_date"].ToString().Trim()),
                        new SqlParameter("@hk_req_date",drOc["hk_req_date"].ToString().Trim()),
                        new SqlParameter("@state","0"),
                        new SqlParameter("@import_flag","0"),
                        new SqlParameter("@doc_id",doc_id),

                        new SqlParameter("@ref_oc_id",ref_oc_id),
                        new SqlParameter("@ref_oc_ver",ref_oc_ver),
                        new SqlParameter("@ref_oc_seq",ref_oc_seq),
                        new SqlParameter("@ref_oc_id_base",drOc["ref_oc_id_base"].ToString().Trim()),
                        
                        new SqlParameter("@sequence_id",drOc["sequence_id"].ToString().Trim()),
                        new SqlParameter("@ref_mo_id",drOc["ref_mo_id"].ToString().Trim()),
                        new SqlParameter("@goods_id",drOc["goods_id"].ToString().Trim()),
                        new SqlParameter("@goods_name",drOc["goods_name"].ToString().Trim()),
                        new SqlParameter("@p_unit",drOc["p_unit"].ToString().Trim()),
                        new SqlParameter("@p_sequence_id",drOc["p_sequence_id"].ToString().Trim()),

                        new SqlParameter("@create_user",user_id),
                        new SqlParameter("@create_time",create_time),
                        new SqlParameter("@id",id)
                    };
                Result = clsPublicOfCF01.ExecuteNonQuery(strSql, paras, false);
                if (Result == 0)
                    break;
            }
            if (sl_group == "S" && Result > 0)
            {
                strSql = " Delete From so_oc_import_bom Where doc_id='" + doc_id + "'";
                string Resultd = clsPublicOfCF01.ExecuteSqlUpdate(strSql);
                for (int i = 0; i < dtOcBom.Rows.Count; i++)
                {
                    DataRow drOcBom = dtOcBom.Rows[i];
                    strSql = @"insert into so_oc_import_bom (doc_id,upper_sequence,sequence_id,goods_id,qty,primary_key,new_flag)
                    Values ( @doc_id,@upper_sequence,@sequence_id,@goods_id,@qty,@primary_key,@new_flag )";
                    SqlParameter[] paras = new SqlParameter[]{
                        new SqlParameter("@doc_id",doc_id),
                        new SqlParameter("@upper_sequence",drOcBom["upper_sequence"].ToString().Trim()),
                        new SqlParameter("@sequence_id",drOcBom["sequence_id"].ToString().Trim()),
                        new SqlParameter("@goods_id",drOcBom["goods_id"].ToString().Trim()),
                        new SqlParameter("@qty",drOcBom["qty"]),
                        new SqlParameter("@primary_key",drOcBom["primary_key"].ToString().Trim()),
                        new SqlParameter("@new_flag",drOcBom["new_flag"].ToString().Trim())
                    };
                    Result = clsPublicOfCF01.ExecuteNonQuery(strSql, paras, false);
                    if (Result == 0)
                        break;
                }
            }
            if (Result == 0)
                doc_id = "";
            return doc_id;
        }

        private static DataTable GetRefOc(string item_code,string mo_group)
        {
            DataTable dtRefOc = new DataTable();
            string strSql = "", strSql1 = "";
            string cust_code = item_code;
            for (int i = 0; i < 2; i++)
            {
                strSql1 = " SELECT TOP 1 b.id,b.ver,b.sequence_id,b.goods_id,b.customer_goods " +
                    " FROM " + remote_db + "so_order_manage a WITH(NOLOCK) " +
                    " INNER JOIN " + remote_db + "so_order_details b WITH(NOLOCK) ON a.within_code = b.within_code AND a.id = b.id AND a.ver = b.ver" +
                    " WHERE b.within_code = '0000' " +
                    " AND a.state <> '2' AND a.state <> 'V' AND a.state <> 'G' AND a.state <> '0' ";
                    //"  AND a.order_date >= '" + "2025/01/01" + "'";
                strSql = strSql1 + "  AND b.customer_goods = '" + cust_code + "'";
                if (mo_group != "")
                    strSql += "  AND b.mo_group = '" + mo_group + "'";
                strSql += " Order By b.mo_type,a.order_date Desc ";
                dtRefOc = clsPublicOfCF01.GetDataTable(strSql);
                if (dtRefOc.Rows.Count > 0)
                    break;
                else
                    cust_code = "7S000214-10653";
            }
            return dtRefOc;
        }

        public static int GenOC(string sl_group, string doc_id)
        {
            string strSql = "";

            if (sl_group == "L")
            {
                strSql += remote_db + "z_import_oc";

            }
            else
            {
                strSql += "dgerp5.cferp.dbo.z_import_oc";
            }
            SqlParameter[] paras = new SqlParameter[] {
                new SqlParameter("@user_id",userid),
                new SqlParameter("@sl_group",sl_group),
                new SqlParameter("@doc_id_org",doc_id)
                };
            int Result = clsPublicOfCF01.ExecuteNonQuery(strSql, paras, true);
            //DataTable dtOcUpdate = clsPublicOfCF01.ExecuteProcedureReturnTable(strSql, paras);

            return Result;
        }

        public static int SaveOcGoods(string doc_id)
        {
            string strSql = "";

            strSql += "dgerp5.cferp.dbo.z_import_oc_goods";//remote_db + 
            SqlParameter[] paras = new SqlParameter[] {
                new SqlParameter("@user_id",userid),
                new SqlParameter("@doc_id_org",doc_id)
            };

            int Result = clsPublicOfCF01.ExecuteNonQuery(strSql, paras, true);
            //DataTable dtOcUpdate = clsPublicOfCF01.ExecuteProcedureReturnTable(strSql, paras);

            return Result;
        }

        public static DataTable GetOcBom(string id)
        {
            string strSql = "";
            strSql += " Select a.doc_id,a.upper_sequence,a.sequence_id,a.goods_id,b.name As goods_name,b.do_color,a.qty,a.primary_key,a.new_flag" +
                " From so_oc_import_bom a " +
                " Left Join geo_it_goods b On a.goods_id=b.id " +
                " Where a.doc_id='" + id + "'";
            DataTable dtBom = clsPublicOfCF01.GetDataTable(strSql);
            dtBom.Columns.Add("p_key", typeof(bool));
            dtBom.Columns["p_key"].DefaultValue = false;
            foreach (DataRow row in dtBom.Rows)
            {
                if (row["primary_key"].ToString().Trim() != "1")
                    row["p_key"] = false;
                else
                    row["p_key"] = true;
            }
            return dtBom;
        }
        public static string GetColName(string col_flag,string col_name1)
        {
            string strSql = "";
            string col_name2 = "";
            strSql += " Select col_flag,col_name2 From so_oc_import_df2 " +
                " Where col_flag>=''";
            if (col_flag != "")
                strSql += " And col_flag='" + col_flag + "'";
            if (col_name1 != "")
                strSql += " And col_name1='" + col_name1 + "'";
            DataTable dtData = clsPublicOfCF01.GetDataTable(strSql);
            if (dtData.Rows.Count > 0)
                col_name2 = dtData.Rows[0]["col_name2"].ToString().Trim();
            return col_name2;
        }
        public static string GetEmailAddr()
        {
            string strSql = "";
            string emailAddr = "";
            strSql += " Select remark From so_oc_import_df2 Where col_flag='M' ";
            DataTable dtEmail = clsPublicOfCF01.GetDataTable(strSql);
            if (dtEmail.Rows.Count > 0)
                emailAddr = dtEmail.Rows[0]["remark"].ToString().Trim();
            else
                emailAddr = "leavy_lai@chingfung.com";
            return emailAddr;
        }
        public static DataTable GetColName1()
        {
            string strSql = "";
            strSql += " Select col_flag,col_name1,col_name2 From so_oc_import_df2 ";
            DataTable dtCol = clsPublicOfCF01.GetDataTable(strSql);
            return dtCol;
        }
        public static string GetSizeId(string size_name)
        {
            string strSql = "";
            string size_id = "";
            strSql += " Select Top 1 size_id From bs_size "+
                " Where size_cdesc Like '%"+size_name+"%'";
            DataTable dtSize = clsPublicOfCF01.GetDataTable(strSql);
            if (dtSize.Rows.Count > 0)
                size_id = dtSize.Rows[0]["size_id"].ToString().Trim();
            return size_id;
        }
    }
}

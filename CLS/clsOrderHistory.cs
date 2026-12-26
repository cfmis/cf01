using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace cf01.CLS
{
    public class clsOrderHistory
    {
        private static string userid = DBUtility._user_id.ToUpper();
        private static string remote_db = DBUtility.remote_db;
        private static string within_code = DBUtility.within_code;
        private static clsPublicOfGEO clsPublicOfGEO = new clsPublicOfGEO();
        public static DataTable LoadOcData(string mo_id,string date_from,string date_to,string mo_group,string sel_id
            ,string goods_id,string po_no,string cust_item,string cust_color,string cust_code,string cust_style,string brand_id,string season
            ,string mat,string prd_type,string artwork,string size,string color
            ,int part_flag,string recNumber)
        {
            string strSql = "";
            strSql += " Select ";
            if (recNumber != "")
                strSql += " Top " + recNumber;
            strSql += " 'M' As MFlag" + ",b.mo_id,Convert(Varchar(50),a.order_date,111) AS order_date" +
                ",b.id As oc_id,b.ver As oc_ver,b.sequence_id As oc_seq,b.goods_id,b.goods_name,Convert(int,b.order_qty) As order_qty,b.goods_unit" +
                ",Convert(decimal(18,2),b.unit_price) As unit_price" +
                ",b.p_unit,a.m_id,b.total_sum,c.primary_key " +
                ",a.it_customer,e.name As cust_cname,a.contract_id,b.brand_id" +
                ",b.add_remark,b.plate_remark,b.customer_goods,b.customer_color_id,a.seller_id" +
                ",Convert(Varchar(10),b.arrive_date,111) AS arrive_date,a.season" +
                ",c.goods_id As goods_part,d.name As goods_part_name,d.do_color As goods_part_color";
            strSql += " From so_order_manage a " +
                " Inner Join so_order_details b On a.within_code=b.within_code And a.id=b.id And a.ver=b.ver " +
                " Inner Join so_order_bom c On b.within_code=c.within_code And b.id=c.id And b.ver=c.ver And b.sequence_id=c.upper_sequence " +
                " Inner Join it_goods d On c.within_code=d.within_code And c.goods_id=d.id " +
                " Inner Join it_customer e On a.within_code=e.within_code And a.it_customer=e.id";
            if(mat!="")
                strSql += " Inner Join cd_datum tb_mat On d.within_code=tb_mat.within_code And d.datum=tb_mat.id";
            if (prd_type != "")
                strSql += " Inner Join cd_goods_class tb_prd On d.within_code=tb_prd.within_code And d.base_class=tb_prd.id";
            if (artwork != "")
                strSql += " Inner Join cd_pattern tb_art On d.within_code=tb_art.within_code And d.blueprint_id=tb_art.id";
            if (size != "")
                strSql += " Inner Join cd_size tb_size On d.within_code=tb_size.within_code And d.size_id=tb_size.id";
            if (color != "")
                strSql += " Inner Join cd_color tb_clr On d.within_code=tb_clr.within_code And d.color=tb_clr.id";
            strSql += " Where a.within_code='" + within_code + "' And a.state<>'2' And a.state<>'V' And b.state<>'2' And b.state<>'V' ";
            if (part_flag == 0)
                strSql += " And c.primary_key='1'";
            if (date_from != "" && date_to != "")
            {
                string date_to1 = Convert.ToDateTime(date_to).AddDays(1).ToString("yyyy/MM/dd");
                strSql += " And a.order_date >= '" + date_from + "' And a.order_date < '" + date_to1 + "'";
            }
            else
            {
                string date_to1 = System.DateTime.Now.AddDays(-180).ToString("yyyy/MM/dd");
                strSql += " And a.order_date >= '" + date_to1 + "'";
            }
            if (cust_code != "")
                strSql += " And a.it_customer = '" + cust_code + "'";
            if (po_no != "")
                strSql += " And a.contract_id Like '%" + po_no + "%'";
            if (sel_id != "")
                strSql += " And a.selller_id = '" + sel_id + "'";
            if (mo_id != "")
                strSql += " And b.mo_id = '" + mo_id + "'";
            if (goods_id != "")
            {
                strSql += " And ( ";
                strSql += " b.goods_id Like '%" + goods_id + "%'" + " Or b.goods_name Like '%" + goods_id + "%'" +
                    " Or c.goods_id Like '%" + goods_id + "%'" + " Or d.name Like '%" + goods_id + "%'" +
                    " Or d.english_name Like '%" + goods_id + "%'";
                //if (part_flag == 1)
                //    strSql += " Or c.goods_id Like '%" + goods_id + "%'" + " Or d.name Like '%" + goods_id + "%'";
                strSql +=  " )";
            }
            
            if (mo_group != "")
                strSql += " And b.mo_group = '" + mo_group + "'";

            if (brand_id != "")
                strSql += " And b.brand_id Like '%" + brand_id + "%'";
            if (cust_item != "")
                strSql += " And b.customer_goods Like '%" + cust_item + "%'";
            if (cust_style != "")
                strSql += " And b.table_head Like '%" + cust_style + "%'";
            if (cust_color != "")
                strSql += " And b.customer_color_id Like '%" + cust_color + "%'";
            if (season != "")
                strSql += " And a.season ='" + season + "'";
            if (mat != "")
                strSql += " And ( d.datum='" + mat + "'" + " Or tb_mat.name Like '%" + mat + "%'" + " Or tb_mat.english_name Like '%" + mat + "%'" + ")";
            if (prd_type != "")
                strSql += " And ( d.base_class='" + prd_type + "'" + " Or tb_prd.name Like '%" + prd_type + "%'" + " Or tb_prd.english_name Like '%" + prd_type + "%'" + ")";
            if (artwork != "")
                strSql += " And ( d.blueprint_id='" + artwork + "'" + " Or tb_art.name Like '%" + artwork + "%'" + " Or tb_art.englishname Like '%" + artwork + "%'" + ")";
            if (size != "")
                strSql += " And ( d.size_id='" + size + "'" + " Or tb_size.name Like '%" + size + "%'" + " Or tb_size.englishname Like '%" + size + "%'" + ")";
            if (color != "")
                strSql += " And ( d.color='" + color + "'" + " Or tb_clr.name Like '%" + color + "%'" + " Or tb_clr.english_name Like '%" + color + "%'" +
                    " Or tb_clr.do_color Like '%" + color + "%'" + ")";

            strSql += " Order By b.goods_id,a.order_date Desc,b.mo_id ";
            DataTable dtOcDetails = clsPublicOfGEO.GetDataTable(strSql);
            dtOcDetails.Columns.Add("SelectFlag", typeof(bool));
            return dtOcDetails;
        }

        public static DataTable LoadOcDataTop(string md_flag, string cust_item, string cust_code, string cust_style, string size, string color)
        {
            string strSql = "";
            strSql += " Select Top 1 ";
            strSql += " b.mo_id,Convert(Varchar(50),a.order_date,111) AS order_date" +
                ",b.goods_id,b.goods_name,Convert(int,b.order_qty) As order_qty,b.goods_unit" +
                ",Convert(decimal(18,4),b.unit_price) As unit_price" +
                ",b.p_unit,a.m_id,a.id,a.ver,b.sequence_id " ;
            strSql += " From so_order_manage a " +
                " Inner Join so_order_details b On a.within_code=b.within_code And a.id=b.id And a.ver=b.ver " +
                " Inner Join so_order_bom c On b.within_code=c.within_code And b.id=c.id And b.ver=c.ver And b.sequence_id=c.upper_sequence " +
                " Inner Join it_goods d On c.within_code=d.within_code And c.goods_id=d.id " +
                " Inner Join it_customer e On a.within_code=e.within_code And a.it_customer=e.id";
            if (size != "")
                strSql += " Inner Join cd_size tb_size On d.within_code=tb_size.within_code And d.size_id=tb_size.id";
            if (color != "")
                strSql += " Inner Join cd_color tb_clr On d.within_code=tb_clr.within_code And d.color=tb_clr.id";
            strSql += " Where a.within_code='" + within_code + "' And a.state<>'2' And a.state<>'V' And b.state<>'2' And b.state<>'V' ";
            strSql += " And c.primary_key='1'";
            if (md_flag == "0")
            {
                strSql += " And d.datum<>'DM' ";
            }
            else
            {
                strSql += " And d.datum='DM' ";
            }
            string date_to1 = System.DateTime.Now.AddDays(-180).ToString("yyyy/MM/dd");
            strSql += " And a.order_date >= '" + date_to1 + "'";
            if (cust_code != "")
                strSql += " And a.it_customer = '" + cust_code + "'";
            if (cust_item != "")
            {
                strSql += " And ( ";
                strSql += " b.goods_id Like '%" + cust_item + "%'" + " Or b.goods_name Like '%" + cust_item + "%'" +
                    " Or c.goods_id Like '%" + cust_item + "%'" + " Or d.name Like '%" + cust_item + "%'" +
                    " Or d.english_name Like '%" + cust_item + "%'" +
                    " Or b.customer_goods Like '%" + cust_item + "%'";
                strSql += " )";
            }

            if (cust_style != "")
                strSql += " And b.table_head Like '%" + cust_style + "%'";

            if (size != "")
            {
                strSql += " And d.size_id='" + size + "'";

                //strSql += " And ( d.size_id='" + size + "'" + " Or tb_size.name Like '%" + size + "%'" + " Or tb_size.englishname Like '%" + size + "%'" + ")";
                //strSql += " And b.goods_name Like '%" + size + "%'";
            }
            if (color != "")
            {
                strSql += " And d.color='" + color + "'";
                //strSql += " And b.customer_color_id Like '%" + color + "%'";
                //strSql += " And ( d.color='" + color + "'" + " Or tb_clr.name Like '%" + color + "%'" + " Or tb_clr.english_name Like '%" + color + "%'" +
                //    " Or tb_clr.do_color Like '%" + color + "%'" + ")";
            }


            strSql += " Order By b.goods_id,a.order_date Desc,b.mo_id ";
            DataTable dtOcDetails = clsPublicOfGEO.GetDataTable(strSql);
            dtOcDetails.Columns.Add("SelectFlag", typeof(bool));
            return dtOcDetails;
        }

        public static DataTable LoadOcDataBom(string id, string sequence_id, int ver)
        {
            string strSql = "";
            strSql += " Select a.goods_id,b.name As goods_name,b.do_color,a.primary_key,a.sequence_id,a.dosage " +
                " From so_order_bom a " +
                " Inner Join it_goods b On a.within_code=b.within_code And a.goods_id=b.id ";
            strSql += " Where a.within_code='" + within_code + "' And a.id='" + id + "' And a.ver='" + ver + "' And a.upper_sequence='" + sequence_id + "' ";

            strSql += " Order By a.sequence_id ";
            DataTable dtOcDetails = clsPublicOfGEO.GetDataTable(strSql);
            return dtOcDetails;
        }
        public static DataTable LoadOcDataById(string id, string sequence_id, int ver)
        {
            string strSql = "";
            strSql += " Select a.goods_id,a.goods_name,c.do_color,a.mo_id,Convert(decimal(18,4),a.unit_price) As unit_price,a.p_unit,b.m_id " +
                ",b.id,b.ver,a.sequence_id"+
                " From so_order_details a " +
                " Inner Join so_order_manage b On a.within_code=b.within_code And a.id=b.id And a.ver=b.ver " +
                " Inner Join it_goods c On a.within_code=c.within_code And a.goods_id=c.id ";
            strSql += " Where a.within_code='" + within_code + "' And a.id='" + id + "' And a.ver='" + ver + "' And a.sequence_id='" + sequence_id + "' ";
            DataTable dtOcDetails = clsPublicOfGEO.GetDataTable(strSql);
            return dtOcDetails;
        }

        public static DataTable LoadOcDataDetails(string mo_id)
        {
            string strSql = "";
            strSql = " Select Top 100 " + "b.mo_id,Convert(Varchar(50),a.order_date,111) AS order_date" +
                ",c.goods_id,d.name As goods_name,c.primary_key,Convert(int,b.order_qty) As order_qty,b.goods_unit" +
                ",Convert(decimal(18,2),b.unit_price) As unit_price" +
                ",b.p_unit,a.m_id,b.total_sum,'0' As primary_key " +
                ",a.it_customer,e.name As cust_cname,a.contract_id,b.brand_id" +
                ",b.add_remark,b.plate_remark,b.customer_goods,b.customer_color_id,a.seller_id" +
                ",Convert(Varchar(10),b.arrive_date,111) AS arrive_date,a.season" +
                ",b.goods_id As goods_id_m,b.goods_name As goods_name_m" +
            " From so_order_manage a " +
                " Inner Join so_order_details b On a.within_code=b.within_code And a.id=b.id And a.ver=b.ver " +
                " Inner Join so_order_bom c On b.within_code=c.within_code And b.id=c.id And b.ver=c.ver And b.sequence_id=c.upper_sequence " +
                " Inner Join it_goods d On c.within_code=d.within_code And c.goods_id=d.id " +
                " Left Join it_customer e On a.within_code=e.within_code And a.it_customer=e.id" +
            " Where a.within_code='" + within_code + "' And a.state<>'2' And a.state<>'V' And b.state<>'2' And b.state<>'V' ";
            strSql += " And b.mo_id = '" + mo_id + "'";

            strSql += " Order By b.mo_id,c.primary_key Desc,c.sequence_id ";
            DataTable dtOcDetails = clsPublicOfGEO.GetDataTable(strSql);
            return dtOcDetails;
        }


        public static DataTable LoadWipData(string mo_id, string date_from, string date_to, string mo_group, string sel_id
            , string goods_id, string goods_name, string po_no, string mat_code, string prd_type, string art_code, string size_id, string clr_id
            , string cust_item, string cust_color, string cust_code, string brand_id, string season
            , string recNumber)
        {
            string strSql = "";
            strSql += " Select ";
            if (recNumber != "")
                strSql += " Top " + recNumber;
            strSql += "a.mo_id,a.ver,Convert(Varchar(50),a.bill_date,111) AS bill_date" +
                ",b.sequence_id,b.goods_id,c.name As goods_name,Convert(int,b.prod_qty) As prod_qty" +
                ",b.wp_id,b.next_wp_id,Convert(int,b.c_qty_ok) As c_qty_ok,Convert(decimal(18,2),b.c_sec_qty_ok) As c_sec_qty_ok" +
                ",CASE WHEN b.c_qty_ok >0 THEN Convert(decimal(18,4),(b.c_sec_qty_ok / b.c_qty_ok)*1000) ELSE 0 END As WegK" +
                ",c.do_color,Convert(Varchar(50),b.f_complete_date,111) AS f_complete_date";
            strSql += " From jo_bill_mostly a " +
                " Inner Join jo_bill_goods_details b On a.within_code=b.within_code And a.id=b.id And a.ver=b.ver " +
                " Inner Join it_goods c On b.within_code=c.within_code And b.goods_id=c.id ";
            strSql += " Where a.within_code='" + within_code + "' And a.state<>'2' And a.state<>'V' ";
            if (mo_id != "")
                strSql += " And a.mo_id = '" + mo_id + "'";
            if (goods_name != "")
                strSql += " And c.name Like '%" + goods_name + "%'";
            if (goods_id != "")
                strSql += " And b.goods_id Like '%" + goods_id + "%'";
            if (date_from != "" && date_to != "")
            {
                string date_to1 = Convert.ToDateTime(date_to).AddDays(1).ToString("yyyy/MM/dd");
                strSql += " And a.bill_date >= '" + date_from + "' And a.bill_date < '" + date_to1 + "'";
            }
            strSql += " Order By a.mo_id,b.sequence_id";
            DataTable dtWip = clsPublicOfGEO.GetDataTable(strSql);
            dtWip.Columns.Add("SelectFlag", typeof(bool));
            return dtWip;
        }
        public static DataTable LoadWipMatData(string mo_id, string seq)
        {
            string strSql = "";
            strSql += " Select ";
            strSql += "a.mo_id,c.sequence_id,c.materiel_id,d.name As goods_name,Convert(int,c.fl_qty) As fl_qty" +
                ",c.unit,c.sec_qty,c.sec_unit,c.location,Convert(int,c.i_qty) As i_qty" +
                ",Convert(decimal(18,2),c.i_sec_qty) As i_sec_qty" +
                ",CASE WHEN c.i_qty >0 THEN Convert(decimal(18,4),(c.i_sec_qty / c.i_qty)*1000) ELSE 0 END As WegK";
            strSql += " From jo_bill_mostly a " +
                " Inner Join jo_bill_goods_details b On a.within_code=b.within_code And a.id=b.id And a.ver=b.ver " +
                " Inner Join jo_bill_materiel_details c On b.within_code=c.within_code And b.id=c.id And b.ver=c.ver And b.sequence_id=c.upper_sequence"+
                " Inner Join it_goods d On c.within_code=d.within_code And c.materiel_id=d.id ";
            strSql += " Where a.within_code='" + within_code + "' And a.state<>'2' And a.state<>'V' ";
            if (mo_id != "")
                strSql += " And a.mo_id = '" + mo_id + "'";
            if (seq != "")
                strSql += " And b.sequence_id = '" + seq + "'";
            strSql += " Order By a.mo_id,c.sequence_id";
            DataTable dtWip = clsPublicOfGEO.GetDataTable(strSql);
            return dtWip;
        }

        
    }
}

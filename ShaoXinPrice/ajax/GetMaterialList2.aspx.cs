using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetMaterialList2 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string productName = Request["productName"] == null ? "" : Request["productName"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string isall = Request["isall"] == null ? "0" : Request["isall"];
            string where = "";
            where += (" and productName = '" + productName + "' ");
            string sql = "select id,inventoryID as productName,0.00 as price from (select *,ROW_NUMBER() OVER (PARTITION BY InventoryID ORDER BY id desc) AS rn from (select a.* from T_Product_b a left join T_Product b on a.pID = b.id where b.status = 0 and a.status = 0 and a.sort in (10,11,12,13)) as tt ) as a where a.rn =1";
            //string sql = "select distinct a.inventoryID as productName from T_Product_b a left join T_Product b on a.pID = b.id where b.status = 0 and a.status = 0 and a.sort in (10,11,12,13)";
            //string sql = "select * from (select *,ROW_NUMBER() OVER (PARTITION BY productName ORDER BY addDate desc) AS rn from T_Material where status = 0 ) as a where a.rn =1";//" SELECT * FROM T_Material where status = 0 ";
            if (!string.IsNullOrEmpty(productName))
            {
                sql = sql + where;
                sql += "order by a.inventoryID asc";
            }
            if (isall == "1")
            {
                sql = "select id,inventoryID as productName,0.00 as price from (select *,ROW_NUMBER() OVER (PARTITION BY InventoryID ORDER BY id desc) AS rn from (select a.* from T_Product_b a left join T_Product b on a.pID = b.id where b.status = 0 and a.status = 0 and a.sort in (10,11,12,13)) as tt ) as a where a.rn =1";
            }
            
            DataTable Dt = Gettablebysql2(sql);
            Dt.Columns["price"].ReadOnly = false;

            string sql2 = "select * from T_Material3 where status = 0";
            DataTable Dt2 = Gettablebysql2(sql2);
            Dictionary<string, object> mlist = new Dictionary<string, object>();
            foreach (DataRow item in Dt2.Rows)
            {
                if (!mlist.ContainsKey(item["productName"].ToString()))
                {
                    mlist.Add(item["productName"].ToString(), item["price"]);
                }
                else
                {
                    mlist[item["productName"].ToString()] = item["price"];
                }
            }
            foreach (DataRow item in Dt.Rows) {
                if (mlist.ContainsKey(item["productName"].ToString()))
                {
                    item["price"] = Convert.ToDecimal(mlist[item["productName"].ToString()].ToString());
                }
            }
            
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            Dt = getOnePageTable(Dt, page, limit);
            response.data = JsonConvert.SerializeObject(Dt, jsSettings);
            response.code = 0;
            response.msg = "获取成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
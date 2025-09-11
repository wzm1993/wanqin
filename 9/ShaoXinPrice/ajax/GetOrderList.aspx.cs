using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetOrderList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventoryID = Request["inventory"] == null ? "" : Request["inventory"];
            //string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            //string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            string batch = Request["batch"] == null ? "" : Request["batch"];

            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 10 : Convert.ToInt32(Request["limit"]);
            string where = "";
            where+=(" and inventoryID = '" + inventoryID + "' and batch = '" + batch + "' ");
            //if (startDate != "") {
            //    where += " and testDate >='" + startDate + "'";
            //}
            //if (endDate != "")
            //{
            //    where += " and testDate <'" + endDate + "'";
            //}
            where += " order by id desc";
            //string sql = "select distinct inventory,batch,testDate from V_Order where status = 0 and batch is not null order by testDate desc ";
            string sql = "select * from V_Inventory where status = 0 " + where;
            DataTable Dt = Gettablebysql(sql);
            Dt.Columns.Add("status2");
            string sql2 = "select orderid,COUNT(*) as counts from T_Order where status = 0 and value <> '' and inventory = '"+ inventoryID + "' and batch = '"+ batch + "' and field not in (39,40)  group by orderid";
            DataTable Dt2 = Gettablebysql(sql2);
            Dictionary<string, object> orderlist = new Dictionary<string, object>();
            foreach (DataRow item in Dt2.Rows)
            {
                orderlist.Add(item["orderid"].ToString(), item["counts"]);
            }
            foreach (DataRow item in Dt.Rows) {
                object val;
                if (orderlist.TryGetValue(item["id"].ToString(), out val))
                {
                    item["status2"] = "已质检";
                }
                else {
                    item["status2"] = "";
                }
            }


            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            response.totalRow = Dt.Rows.Count;
            response.count = Dt.Rows.Count;
            Dt = getOnePageTable(Dt, page, limit);
            response.data = JsonConvert.SerializeObject(Dt, jsSettings);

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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_GetBatch : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventoryID = Request["inventoryID"] == null ? "" : Request["inventoryID"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string status = Request["status"] == null ? "" : Request["status"];

            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 10 : Convert.ToInt32(Request["limit"]);
            string where = "";
            where += (" and inventory like '%" + inventoryID + "%' and batch like '%" + batch + "%' ");
            if (startDate != "")
            {
                where += " and createDate >='" + startDate + "'";
            }
            if (endDate != "")
            {
                where += " and createDate <'" + endDate + "'";
            }
            if (status == "0")
            {
                //未完成
                where += " and batch in ( select batch from(select COUNT(*) as ct, batch from T_Inventory where status = 0 and(inCode is null or inCode = '') group by batch) as b ) ";
                where += " or batch not in (select distinct batch from T_Inventory where status = 0) ";
            }
            else if (status == "1")
            {
                //已完成
                where += " and batch not in ( select batch from(select COUNT(*) as ct, batch from T_Inventory where status = 0 and(inCode is null or inCode = '') group by batch) as b ) ";
                where += " and batch in (select distinct batch from T_Inventory where status = 0) ";
            }
            else if (status == "2")
            {
                //全部
            }
            else
            {
                //未完成
                where += " and batch in ( select batch from(select COUNT(*) as ct, batch from T_Inventory where status = 0 and(inCode is null or inCode = '') group by batch) as b ) ";
                where += " or batch not in (select distinct batch from T_Inventory where status = 0) ";
            }
            
            where += " order by id desc";
            //string sql = "select distinct inventory,batch,testDate from V_Order where status = 0 and batch is not null order by testDate desc ";
            string sql = "select * from V_Batch where status = 0 " + where;
            DataTable Dt = Gettablebysql(sql);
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
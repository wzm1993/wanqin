using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetScheduleList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string mid = Request["mid"] == null ? "" : Request["mid"];
            string processname = Request["processname"] == null ? "" : Request["processname"];
            string productcode = Request["productcode"] == null ? "" : Request["productcode"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string sql0 = "select * from T_Schedule where status = 0  ";
            if (!string.IsNullOrEmpty(mid)) {
                sql0 += " and productId = '"+mid+"' ";
            }
            if (!string.IsNullOrEmpty(processname))
            {
                sql0 += " and inventoryName like '%" + processname + "%' ";
            }
            if (!string.IsNullOrEmpty(productcode))
            {
                sql0 += " and productcode like '%" + productcode + "%' ";
            }
            if (!string.IsNullOrEmpty(processCode))
            {
                sql0 += " and processCode like '%" + processCode + "%' ";
            }
            if (!string.IsNullOrEmpty(worker))
            {
                sql0 += " and worker like '%" + worker + "%' ";
            }
            if (!string.IsNullOrEmpty(startDate))
            {
                sql0 += " and beginDate >= '" + startDate + "' ";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                sql0 += " and endDate <= '" + endDate + "' ";
            }
            DataTable Dt = Gettablebysql2(sql0);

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
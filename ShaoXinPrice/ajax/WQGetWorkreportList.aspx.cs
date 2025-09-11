using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_WQGetWorkreportList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string inventoryname = Request["inventoryname"] == null ? "" : Request["inventoryname"];
            string productcode = Request["productcode"] == null ? "" : Request["productcode"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string sql0 = "SELECT a.*,b.productCode,b.processCode,b.inventoryCode,b.inventoryName,b.heatNum,b.needNum,b.worker FROM T_ReprotWork a left join T_Schedule b on a.scheduleID = b.id where a.status = 0 and b.status = 0 ";
            if (!string.IsNullOrEmpty(id))
            {
                sql0 += " and scheduleID = '" + id + "' ";
            }
            if (!string.IsNullOrEmpty(inventoryname))
            {
                sql0 += " and inventoryName like '%" + inventoryname + "%' ";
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
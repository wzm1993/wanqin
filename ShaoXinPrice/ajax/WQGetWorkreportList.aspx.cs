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
            string inventoryCode = Request["inventoryCode"] == null ? "" : Request["inventoryCode"];
            string productcode = Request["productcode"] == null ? "" : Request["productcode"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            string dep = Request["dep"] == null ? "" : Request["dep"];
            string cx = Request["cx"] == null ? "" : Request["cx"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string sql0 = "SELECT a.*,b.productCode,b.processCode,b.inventoryCode,b.inventoryName,b.heatNum,b.needNum,b.worker,b.bomName,b.processdate FROM T_ReprotWork a left join T_Schedule b on a.scheduleID = b.id where a.status = 0 and b.status = 0 ";
            if (!string.IsNullOrEmpty(id))
            {
                sql0 += " and scheduleID = '" + id + "' ";
            }
            if (!string.IsNullOrEmpty(inventoryname))
            {
                sql0 += " and inventoryName like '%" + inventoryname + "%' ";
            }
            if (!string.IsNullOrEmpty(cx))
            {
                sql0 += " and b.cx like '%" + cx + "%' ";
            }
            if (!string.IsNullOrEmpty(dep))
            {
                sql0 += " and a.worker in (select a.cPersonName from [UFDATA_002_2025].[dbo].Person a left join [UFDATA_002_2025].[dbo].Department b on a.cDepCode = b.cDepCode where b.cDepName = '"+dep+"') ";
            }
            if (!string.IsNullOrEmpty(inventoryCode))
            {
                sql0 += " and (inventoryCode like '%" + inventoryCode + "%' or inventoryName like '%" + inventoryCode + "%') ";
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
                sql0 += " and a.worker like '%" + worker + "%' ";
            }
            if (!string.IsNullOrEmpty(startDate))
            {
                sql0 += " and reportDate >= '" + startDate + "' ";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                sql0 += " and reportDate <= '" + endDate + "' ";
            }
            DataTable Dt = Gettablebysql2(sql0);
            Dt.Columns["uid"].ReadOnly = false;
            Dt.Columns["uid2"].ReadOnly = false;
            Dt.Columns["uid3"].ReadOnly = false;
            string sql2 = "select ID,cCode from RdRecord10";
            DataTable Dt2 = Gettablebysql(sql2);
            Dictionary<string, string> clist = new Dictionary<string, string>();
            foreach (DataRow item in Dt2.Rows)
            {
                clist[item["ID"].ToString()] = item["cCode"].ToString();
            }
            foreach (DataRow item in Dt.Rows)
            {
                string ccode = "";
                string ccode2 = "";
                string ccode3 = "";
                if (clist.TryGetValue(item["uid"].ToString(), out ccode))
                {
                    item["uid"] = ccode;
                }
                else
                {
                    item["uid"] = "";
                }

                if (clist.TryGetValue(item["uid2"].ToString(), out ccode2))
                {
                    item["uid2"] = ccode2;
                }
                else
                {
                    item["uid2"] = "";
                }

                if (clist.TryGetValue(item["uid3"].ToString(), out ccode3))
                {
                    item["uid3"] = ccode3;
                }
                else
                {
                    item["uid3"] = "";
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
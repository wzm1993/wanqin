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
            string cInvCode = Request["cInvCode"] == null ? "" : Request["cInvCode"];
            string status = Request["status"] == null ? "0" : Request["status"];
            string processname = Request["processname"] == null ? "" : Request["processname"];
            string productcode = Request["productcode"] == null ? "" : Request["productcode"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string workerid = Request["workerid"] == null ? "" : Request["workerid"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            string dep = Request["dep"] == null ? "" : Request["dep"];//
            string bomName = Request["bomName"] == null ? "" : Request["bomName"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string bz = Request["bz"] == null ? "" : Request["bz"];
            string cj = Request["cj"] == null ? "" : Request["cj"];
            string workdate = Request["workdate"] == null ? "" : Request["workdate"];
            string isall = Request["isall"] == null ? "0" : Request["isall"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            //,isnull(b.reportNum2,0) as reportNum2,isnull(b.reportNum3,0) as reportNum3
            string sql0 = "select a.*,0 as firstp,0 as endp,isnull(b.reportNum1,0) as reportNum1,isnull(b.reportNum4,0) as reportNum4,isnull(b.reportNum5,0) as reportNum5,isnull(b.reportNum6,0) as reportNum6,isnull(b.reportNum7,0) as reportNum7,isnull(b.reportNum8,0) as reportNum8,isnull(b.reportNum9,0) as reportNum9 from [DB_WanQing].[dbo].[T_Schedule] a left join (select isnull(sum(reportNum1),0) as reportNum1,isnull(sum(reportNum2),0) as reportNum2,isnull(sum(reportNum3),0) as reportNum3,isnull(sum(reportNum4),0) as reportNum4,isnull(sum(reportNum5),0) as reportNum5,isnull(sum(reportNum6),0) as reportNum6,isnull(sum(reportNum7),0) as reportNum7,isnull(sum(reportNum8),0) as reportNum8,isnull(sum(reportNum9),0) as reportNum9,scheduleID from [DB_WanQing].[dbo].[T_ReprotWork] where status = 0 group by scheduleID) b on a.id = b.scheduleID where a.status = 0  ";
            if (dep != "") {
                sql0 += " and a.bomName in (select a.Description from sfc_workcenter a left join Department b on a.DeptCode=b.cDepCode where b.cDepName like '%" + dep + "%') ";
            }
            if (isall == "0") {
                if (status == "0")
                {
                    sql0 += " and a.id not in (select id from [DB_WanQing].[dbo].[T_Schedule] a left join (select sum(reportNum1+reportNum4+reportNum5+reportNum6+reportNum7+reportNum8+reportNum9) as reportNum,scheduleID from [DB_WanQing].[dbo].[T_ReprotWork] where status = 0 group by scheduleID) b on a.id = b.scheduleID where a.status = 0 and b.reportNum >= a.needNum ) ";
                }
                if (status == "1")
                {
                    sql0 += " and a.id in (select id from [DB_WanQing].[dbo].[T_Schedule] a left join (select sum(reportNum1+reportNum4+reportNum5+reportNum6+reportNum7+reportNum8+reportNum9) as reportNum,scheduleID from [DB_WanQing].[dbo].[T_ReprotWork] where status = 0 group by scheduleID) b on a.id = b.scheduleID where a.status = 0 and b.reportNum >= a.needNum ) ";
                }
            }
            
            //string sql3 = "select a.Description from sfc_workcenter a left join Department b on a.DeptCode=b.cDepCode where b.cDepName like '%"+dep+"%'";
            //DataTable Dt3 = Gettablebysql(sql3);
            //if (dep == "割料") {
            //    sql0 += " and bomName in ('割料') ";
            //}
            //if (dep == "锻造")
            //{
            //    sql0 += " and bomName in ('锻造','控温冷却') ";
            //}
            //if (dep == "热处理")
            //{
            //    sql0 += " and bomName in ('热处理','正火','球化退火','调质','淬火') ";
            //}
            //if (dep == "粗车")
            //{
            //    sql0 += " and bomName in ('粗车','粗抛','抛丸') ";
            //}
            //if (dep == "精车")
            //{
            //    sql0 += " and bomName in ('精车','钻孔','铣面','拉花键','硬车','成品车','铣槽','全周倒角','铣轮廓') ";
            //}
            //if (dep == "磨加工")
            //{
            //    sql0 += " and bomName in ('磨加工') ";
            //}
            //if (dep == "外协")
            //{
            //    sql0 += " and bomName in ('黑色电泳') ";
            //}
            //if (dep == "成品检验区")
            //{
            //    sql0 += " and bomName in ('全检','探伤','压螺栓','激光打字') ";
            //}
            if (!string.IsNullOrEmpty(cInvCode))
            {
                sql0 += " and (a.inventoryCode like '%" + cInvCode + "%' or a.inventoryName like '%" + cInvCode + "%')  ";
            }
            if (!string.IsNullOrEmpty(mid))
            {
                sql0 += " and a.productId = '" + mid + "' ";
            }
            if (!string.IsNullOrEmpty(processname))
            {
                sql0 += " and a.inventoryName like '%" + processname + "%' ";
            }
            if (!string.IsNullOrEmpty(productcode))
            {
                sql0 += " and a.productcode like '%" + productcode + "%' ";
            }
            if (!string.IsNullOrEmpty(processCode))
            {
                sql0 += " and a.processCode like '%" + processCode + "%' ";
            }
            if (!string.IsNullOrEmpty(worker))
            {
                sql0 += " and a.worker like '%" + worker + "%' ";
            }
            if (!string.IsNullOrEmpty(workerid))
            {
                sql0 += " and a.workerid = '" + workerid + "' ";
            }
            if (!string.IsNullOrEmpty(startDate))
            {
                sql0 += " and a.beginDate >= '" + startDate + "' ";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                sql0 += " and a.endDate <= '" + endDate + "' ";
            }
            if (!string.IsNullOrEmpty(bomName))
            {
                sql0 += " and a.bomName = '" + bomName + "' ";
            }
            if (!string.IsNullOrEmpty(batch))
            {
                sql0 += " and a.heatNum = '" + batch + "' ";
            }
            if (!string.IsNullOrEmpty(bz))
            {
                sql0 += " and a.bz like '%" + bz + "%' ";
            }
            if (!string.IsNullOrEmpty(cj))
            {
                sql0 += " and a.cj = '" + cj + "' ";
            }
            if (!string.IsNullOrEmpty(workdate))
            {
                sql0 += " and a.processDate = '" + workdate + "' ";
            }
            DataTable Dt = Gettablebysql(sql0);
            Dt.Columns["firstp"].ReadOnly = false;
            Dt.Columns["endp"].ReadOnly = false;
            foreach (DataRow item in Dt.Rows) {
                string sql1 = "select * from v_mom_orderdetail where MoDId ='"+item["productId"]+"'";
                DataTable Dt1 = Gettablebysql(sql1);
                if (Dt1.Rows.Count > 0) {
                    string sql2 = "select * from sfc_proutingdetail where PRoutingId in (select sfc_prouting.PRoutingId from sfc_prouting with (nolock) " +
                "inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId " +
                "inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId " +
                "inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode " +
                "where sfc_prouting.Status = 3 and Inventory.cInvCode = '" + Dt1.Rows[0]["InvCode"] + "' and bas_part.free1 = '" + Dt1.Rows[0]["Free1"] + "') order by OpSeq asc";
                    DataTable Dt2 = Gettablebysql(sql2);
                    if (Dt2.Rows.Count > 0)
                    {
                        if (Dt2.Rows[0]["Description"].ToString() == item["bomName"].ToString())
                        {
                            item["firstp"] = "1";
                        }
                        if (Dt2.Rows[Dt2.Rows.Count - 1]["Description"].ToString() == item["bomName"].ToString())
                        {
                            item["endp"] = "1";
                        }
                    }
                }
                
                
            }
            
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            Dt = getOnePageTable(Dt, page, limit);
            response.data = JsonConvert.SerializeObject(Dt, jsSettings);
            response.code = 0;
            response.msg = "获取成功"+ sql0;
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
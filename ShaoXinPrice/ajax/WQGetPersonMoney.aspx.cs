using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetPersonMoney : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string startDate = Request["startDate"] == null ? DateTime.Now.ToShortDateString() : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 0 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 0 : Convert.ToInt32(Request["limit"]);
            string sql = "select 0 as id,a.workerid, a.worker, b.inventoryCode, b.bomName, c.Free1, b.heatNum, a.reportDate,isnull(d.price1, 0) as price1,isnull(d.price2, 0) as price2," +
                "sum(a.reportNum1) as reportNum1,isnull(d.price1, 0) * sum(a.reportNum1) as amount1,isnull(d.price2, 0) * sum(a.reportNum1) as amount2,isnull(b.bz, '') as remark  " +
                "from [DB_WanQing].[dbo].[T_ReprotWork] a " +
                "left join [DB_WanQing].[dbo].[T_Schedule] b on a.scheduleID = b.id " +
                "left join mom_orderdetail c on b.productId = c.MoDId " +
                "left join(select* from (select*, ROW_NUMBER() OVER (PARTITION BY inventoryCode,inventoryName ORDER BY createDate desc) AS rn from [DB_WanQing].[dbo].[T_Price] where status = 0 and createDate>='" + startDate + "') as a where a.rn = 1) d on b.inventoryCode = d.inventoryCode and b.bomName = d.inventoryName and c.Free1 = d.free1 " +
                "where a.status = 0 "; //--and a.workerid = '007' and a.reportDate >= '' and a.reportDate <= ''
            //if (worker != "") {
                sql += " and a.workerid = '"+ worker +"' ";
            //}
            if (startDate != "")
            {
                sql += " and a.reportDate >= '"+ startDate + "' ";
            }
            if (endDate != "")
            {
                sql += " and a.reportDate <= '"+ endDate + "' ";
            }
            sql +=  " group by a.workerid, a.worker, b.inventoryCode, b.bomName, c.Free1, b.heatNum, a.reportDate, d.price1, d.price2, b.bz";
            DataTable Dt = Gettablebysql(sql);

            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            if (limit > 0)
            {
                Dt = getOnePageTable(Dt, page, limit);
            }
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

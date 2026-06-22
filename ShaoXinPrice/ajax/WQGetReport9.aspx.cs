using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class ajax_WQGetReport9 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 10 : Convert.ToInt32(Request["limit"]);
            string inventoryCode = Request["inventoryCode"] == null ? "" : Request["inventoryCode"];
            string customer = Request["customer"] == null ? "" : Request["customer"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string bomName = Request["bomName"] == null ? "" : Request["bomName"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];


            string sql0 = "SELECT LEFT(CONVERT(VARCHAR, a.reportDate, 120),10) as reportDate,b.inventoryCode,b.inventoryName,b.bomName,c.cCusName,b.cx,a.worker," +
                "sum(isnull(a.reportNum4, 0)) as reportNum4,sum(isnull(a.reportNum5, 0)) as reportNum5,sum(isnull(a.reportNum6, 0)) as reportNum6,sum(isnull(a.reportNum7, 0)) as reportNum7," +
                "sum(isnull(a.reportNum8, 0)) as reportNum8,sum(isnull(a.reportNum9, 0)) as reportNum9 FROM T_ReprotWork a left join T_Schedule b on a.scheduleID = b.id left join(select a.MoDId, " +
                "s.cCusName from [UFDATA_002_2025].[dbo].[v_mom_orderdetail] a left join[UFDATA_002_2025].[dbo].[SO_SOMain] s on a.SoCode = s.cSOCode) c on a.prodcutID = c.MoDId " +
                "where a.status = 0 and b.status = 0 and c.cCusName like '%" + customer + "%' and a.worker like '%" + worker + "%' and b.bomName like '%" + bomName + "%' and b.inventoryCode like '%" + inventoryCode + "%' " +
                " and (a.reportNum4>0 or a.reportNum5>0 or a.reportNum6>0 or a.reportNum7>0 or a.reportNum8>0 or a.reportNum9>0)";
            if (!string.IsNullOrEmpty(startDate)) {
                sql0 += " and a.reportDate >= '"+ startDate + "' ";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                sql0 += " and a.reportDate <= '" + endDate + "' ";
            }
            sql0 += " group by LEFT(CONVERT(VARCHAR, a.reportDate, 120),10),b.inventoryCode,b.inventoryName,b.bomName,c.cCusName,b.cx,a.worker order by LEFT(CONVERT(VARCHAR, a.reportDate, 120),10) desc";
            DataTable Dt = Gettablebysql2(sql0);
            
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            Dt = getOnePageTable(Dt, page, limit);
            response.data = JsonConvert.SerializeObject(Dt, jsSettings);
            response.code = 0;
            //response.msg = "获取成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
    public static string TrimEndZero(decimal num)
    {
        if (num == 0) return "0";
        decimal floorNumber;
        if (num < 0)
        {
            floorNumber = Math.Ceiling(num);
        }
        else
        {
            floorNumber = Math.Floor(num);
        }
        var diff = num - floorNumber;
        if (diff == 0)
        {
            return num.ToString("#");
        }
        else
        {
            return num.ToString().TrimEnd('0');
        }
    }
}
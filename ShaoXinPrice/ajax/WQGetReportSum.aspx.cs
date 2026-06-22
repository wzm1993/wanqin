using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetReportSum : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {

            string sql = "select a.SoCode,a.MoDId,a.MoCode,a.InvName,a.InvCode,a.InvStd,a.Free1,b.Description,convert(nvarchar(50),'') as heatNum,LEFT(CONVERT(VARCHAR, a.StartDate, 120),10) as StartDates," +
                "LEFT(CONVERT(VARCHAR, a.DueDate, 120),10) as DueDates,a.Qty,0.00 as hasdo,a.Qty as needdo from v_mom_orderdetail a " +
                "left join (select a.*,b.cInvCode,b.cInvName,b.free1 from sfc_proutingdetail a " +
                "left join (select sfc_prouting.PRoutingId,Inventory.cInvCode,Inventory.cInvName,bas_part.free1 from sfc_prouting with (nolock) " +
                "inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId " +
                "inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode " +
                "where sfc_prouting.Status = 3) b on a.PRoutingId = b.PRoutingId) b on a.InvCode = b.cInvCode and a.Free1 = b.free1 " +
                "left join SO_SOMain s on a.SoCode = s.cSOCode";
            DataTable Dt = Gettablebysql(sql);
            Dt.Columns["hasdo"].ReadOnly = false;
            Dt.Columns["needdo"].ReadOnly = false;
            Dt.Columns["heatNum"].ReadOnly = false;
            string sql2 = "select a.prodcutID,SUM(a.reportNum1) as reportNum1,b.heatNum,b.bomname from T_ReprotWork a left join T_Schedule b on a.scheduleID = b.id where a.status = 0 group by a.prodcutID,b.heatNum,b.bomname";
            DataTable Dt2 = Gettablebysql2(sql2);
            Dictionary<string, string> rlist = new Dictionary<string, string>();
            Dictionary<string, string> hlist = new Dictionary<string, string>();
            foreach (DataRow item in Dt2.Rows)
            {
                rlist[item["prodcutID"].ToString() + item["bomname"].ToString()] = item["reportNum1"].ToString();
                hlist[item["prodcutID"].ToString() + item["bomname"].ToString()] = item["heatNum"].ToString();
            }
            foreach (DataRow item in Dt.Rows)
            {
                response.msg += item["MoDId"].ToString() + item["Description"].ToString();
                string hasdo = "0";
                if (rlist.TryGetValue(item["MoDId"].ToString() + item["Description"].ToString(), out hasdo))
                {
                    item["hasdo"] = Convert.ToDecimal(hasdo);
                    item["needdo"] = Convert.ToDecimal(item["Qty"].ToString()) - Convert.ToDecimal(hasdo);
                }
                string hnum = "";
                if (hlist.TryGetValue(item["MoDId"].ToString() + item["Description"].ToString(), out hnum))
                {
                    item["heatNum"] = hnum;
                }
            }
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetOrderDetail : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string scode = Request["scode"] == null ? "" : Request["scode"];
            string sql0 = "select * from T_Schedule where status = 0 and processCode = '" + scode + "'  ";
            DataTable Dt = Gettablebysql2(sql0);
            if (Dt.Rows.Count > 0)
            {
                string sql1 = "select a.*,b.MoCode,LEFT(CONVERT(VARCHAR, a.MakeDate, 120),10) as MakeDates,LEFT(CONVERT(VARCHAR, a.DueDate, 120),10) as DueDates,LEFT(CONVERT(VARCHAR, b.CreateDate, 120),10) as CreateDate,c.cInvName,d.cDepName,s.cCusName,'" + scode + "' as processCode,'" + Dt.Rows[0]["worker"] + "' as worker from v_mom_orderdetail a " +
                    "left join mom_order b on a.MoId = b.moid " +
                    "left join Inventory c on a.InvCode = c.cInvCode " +
                    "left join Department d on a.MDept = d.cDepCode " +
                    "left join SO_SOMain s on a.SoCode = s.cSOCode  where a.MoDId = '" + Dt.Rows[0]["productId"] + "'";
                DataTable Dt1 = Gettablebysql(sql1);
                response.totalRow = Dt1.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                //Dt = getOnePageTable(Dt, page, limit);
                response.data = JsonConvert.SerializeObject(Dt1, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
            }
            else {
                response.code = 1;
                response.msg = "获取失败";
            }
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
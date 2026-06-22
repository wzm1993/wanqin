using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetReportDetail : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string scode = Request["scode"] == null ? "" : Request["scode"];
            if (!string.IsNullOrEmpty(scode)) {

            }
            string sql = "selet a.*,b.inventoryCode+b.inventoryName as inventoryName,b.heatNum,b.needNum,isnull(c.quantity,0) as quantity2," +
                "a.reportNum1-isnull(c.quantity,0) as quantity3 from T_ReprotWork a " +
                "left join T_Schedule b on a.scheduleID = b.id " +
                "left join (select outid,sum(quantity) as quantity from T_Out where status = 0 and outtype in ('报工','生产') group by outid ) c on a.id = c.outid " +
                "where a.id = '"+scode+"'";
            DataTable Dt = Gettablebysql(sql);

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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetBZ : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string sql0 = "select * from T_Batch where id = '"+id+"'";
            DataTable Dt0 = Gettablebysql(sql0);
            string sql = "select * from V_Inventory where id in (select orderid from(select orderid, COUNT(*) as counts from T_Order where status = 0 and value <> '' and inventory = '"+ Dt0.Rows[0]["inventoryID"] + "' and batch = '"+ Dt0.Rows[0]["batch"] + "' and field not in (39, 40)  group by orderid) b)";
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
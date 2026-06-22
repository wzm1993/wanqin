using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_WQGetlotall3 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string type = Request["type"] == null ? "" : Request["type"];
            string sql = "select * from Position where iPosGrade = 2 and cWhCode in (select cDefWareHouse from v_inventory where cInvCode = '" + type + "')";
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
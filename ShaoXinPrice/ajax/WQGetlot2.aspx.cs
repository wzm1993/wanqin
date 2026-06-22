using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetlot2 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string cwh = Request["cwh"] == null ? "" : Request["cwh"];
            string sql1 = "select * from T_Schedule where id='" + id + "'";
            DataTable mtable = Gettablebysql2(sql1);
            string sql = "select distinct a.cPosCode,b.cPosName from InvPositionSum a left join Position b on a.cPosCode = b.cPosCode " +
                "where cinvcode in (select InvCode from mom_moallocate where MoDId='" + mtable.Rows[0]["productId"] + "') and a.cbatch='" + batch + "' and a.cWhCode='"+cwh+"'";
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
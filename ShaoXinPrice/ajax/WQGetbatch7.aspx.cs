using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class ajax_WQGetbatch7 : Page_Base
{
    //pda报工查看批次
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            //string sql2 = "select distinct batch from T_Out where status = 0 and outid in (select id from T_Schedule where status = 0 and processCode = '" + id + "')";
            string sql2 = "select distinct batch from T_Out where status = 0 and outid in (select id from T_Schedule where status = 0 and productId in (select distinct productId from T_Schedule where status = 0 and  processCode = '" + id + "'))";
            //string sql2 = "select distinct heatNum as batch from T_Schedule where status = 0 and productId in (select distinct productId from T_Schedule where status = 0 and  processCode = '" + id + "')";
            DataTable Dt2 = Gettablebysql2(sql2);
            response.totalRow = Dt2.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            response.data = JsonConvert.SerializeObject(Dt2, jsSettings);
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
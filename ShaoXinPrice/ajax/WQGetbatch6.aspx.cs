using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetbatch6 : Page_Base
{
    //报工批次
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string sql = "select distinct batch from T_Out where status = 0 and outid in (select id from T_Schedule where status = 0 and productId in (select productId from T_Schedule where id = '" + id + "'))";
            //string sql = "select distinct batch from T_Out where status = 0 and outid = '" + id + "'";
            //string sql = "select distinct heatNum as batch from T_Schedule where status = 0 and productId in (select distinct productId from T_Schedule where id = '" + id + "')";
            DataTable Dt = Gettablebysql2(sql);
            //string sql = "select * from T_Schedule where status = 0 and productId in (select distinct productId from T_Schedule where id = '" + id + "')";
            //DataTable Dt = Gettablebysql2(sql);
            //string sql2 = "select a.*,b.cInvName from mom_moallocate a left join inventory b on a.InvCode = b.cInvCode where a.MoDId ='" + Dt.Rows[0]["productId"] + "'";
            //DataTable btable = Gettablebysql(sql2);
            //string sql3 = "select cBatch from RdRecords11 where iorderdid  = '" + btable.Rows[0]["SoDId"] + "'";
            //DataTable btable = Gettablebysql(sql2);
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
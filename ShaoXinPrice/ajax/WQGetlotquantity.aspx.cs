using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetlotquantity : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string cwh = Request["cwh"] == null ? "" : Request["cwh"];
            string lot = Request["lot"] == null ? "" : Request["lot"];
            string type = Request["type"] == null ? "" : Request["type"];
            string cj = Request["cj"] == null ? "" : Request["cj"];
            if (type == "sc")
            {
                string sql1 = "select * from T_Schedule where id='" + id + "'";
                DataTable mtable = Gettablebysql2(sql1);
                string sql = "select iQuantity from InvPositionSum a left join Position b on a.cPosCode = b.cPosCode " +
                    "where cinvcode in (select InvCode from mom_moallocate where MoDId='" + mtable.Rows[0]["productId"] + "') and a.cbatch='" + batch + "' and a.cWhCode='"
                    + cwh + "' and a.cPosCode = '" + lot + "' and cFree1 in (select Free1 from mom_moallocate where MoDId='" + mtable.Rows[0]["productId"] + "') ";
                
                string sql2 = "select a.*,b.cInvName from mom_moallocate a left join Inventory b on a.InvCode = b.cInvCode where a.MoDId = '" + mtable.Rows[0]["productId"] + "'";
                DataTable Dt2 = Gettablebysql(sql2);
                if (Dt2.Rows[0]["cInvName"].ToString().IndexOf("棒料") > -1) {
                    sql += " and cFree2 = '" + cj + "' ";
                }
                DataTable Dt = Gettablebysql(sql);
                response.totalRow = Dt.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
            }
            else {
                string sql = "select iQuantity from InvPositionSum a left join Position b on a.cPosCode = b.cPosCode " +
                "where cinvcode in (select cInvCode from OM_MOMaterials where MoDetailsID='" + id + "') and a.cbatch='" + batch + "' and a.cWhCode='" + cwh + "' and a.cPosCode = '" + lot + "' " +
                "and cFree1 in (select cFree1 from OM_MOMaterials where MoDetailsID='" + id + "') ";
                string sql2 = "select a.*,b.cInvName from OM_MOMaterials a left join inventory b on a.cInvCode = b.cInvCode where a.MoDetailsID = '" + id + "'";
                DataTable Dt2 = Gettablebysql(sql2);
                if (Dt2.Rows[0]["cInvName"].ToString().IndexOf("棒料") > -1)
                {
                    sql += " and cFree2 = '" + cj + "' ";
                }
                DataTable Dt = Gettablebysql(sql);
                response.totalRow = Dt.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetbatch5 : Page_Base
{
    //pda生产出库查看批次
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string sql1 = "select * from T_Schedule where status = 0 and processCode = '" + id + "'";
            DataTable mtable = Gettablebysql2(sql1);
            string sql2 = "select a.*,b.cInvName from mom_moallocate a left join inventory b on a.InvCode = b.cInvCode where a.MoDId ='" + mtable.Rows[0]["productId"] + "'";
            DataTable btable = Gettablebysql(sql2);
            if (btable.Rows[0]["cInvName"].ToString().IndexOf("棒料") > -1)
            { 
                string sql = " SELECT distinct cBatch,iQuantity FROM InvPositionSum where cFree1='" + btable.Rows[0]["Free1"] + "' and cInvCode in (select InvCode from mom_moallocate where MoDId ='" + mtable.Rows[0]["productId"] + "')";
                if (!string.IsNullOrEmpty(mtable.Rows[0]["cj"].ToString()))
                {
                    sql += " and cFree2 = '" + mtable.Rows[0]["cj"] + "' ";
                }
                DataTable Dt = Gettablebysql(sql);
                response.totalRow = Dt.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
            }
            else
            {
                string sql = "SELECT distinct cBatch,iQuantity FROM InvPositionSum where cFree1='" + btable.Rows[0]["Free1"] + "' and cInvCode = '" + btable.Rows[0]["InvCode"] + "' ";
                    //+ "and cBatch in (select cBatch from RdRecords11 where iorderdid  = '" + btable.Rows[0]["SoDId"] + "')";
 
                DataTable Dt = Gettablebysql(sql);
                response.totalRow = Dt.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
            }
            //string sql = " SELECT distinct cBtach FROM CurrentStock where cInvCode in (select cInvCode from OM_MOMaterials where MoDetailsID = '" + id + "')";

        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
//string sql0 = "select * from T_Schedule where status = 0 and processCode = '" + id + "'  ";
//DataTable Dt0 = Gettablebysql2(sql0);
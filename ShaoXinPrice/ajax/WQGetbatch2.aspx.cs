using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetbatch2 : Page_Base
{
    //生产材料出库获取批次
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string cj = Request["cj"] == null ? "" : Request["cj"];
            string sql1 = "select * from T_Schedule where id='" + id + "'";//"select a.*,b.cInvName from v_mom_orderdetail a left join inventory b on a.InvCode = b.cInvCode  where a.MoDId = '" + id + "'";
            DataTable mtable = Gettablebysql2(sql1);
            string sql2 = "select a.*,b.cInvName from mom_moallocate a left join inventory b on a.InvCode = b.cInvCode where a.MoDId ='" + mtable.Rows[0]["productId"] + "'";
            DataTable btable = Gettablebysql(sql2);
            if (btable.Rows[0]["cInvName"].ToString().IndexOf("棒料") > -1)
            {
                string sql = " SELECT distinct cBatch,iQuantity FROM InvPositionSum where iQuantity > 0 and cFree1='" + btable.Rows[0]["Free1"] + "' and cInvCode in (select InvCode from mom_moallocate where MoDId ='" + mtable.Rows[0]["productId"] + "')";
                if (!string.IsNullOrEmpty(cj))
                {
                    sql += " and cFree2 = '" + cj + "' ";
                }
                else {
                    if (!string.IsNullOrEmpty(mtable.Rows[0]["cj"].ToString()))
                    {
                        sql += " and cFree2 = '" + mtable.Rows[0]["cj"] + "' ";
                    }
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
                //string sql = "SELECT distinct cBatch,iQuantity FROM InvPositionSum where cFree1='" + btable.Rows[0]["Free1"] + "' and cInvCode = '" + btable.Rows[0]["InvCode"] + "' " +
                //    "and cBatch in (select cBatch from RdRecords11 where iorderdid  = '" + btable.Rows[0]["SoDId"] + "')";
                string sql = "SELECT distinct cBatch,0 as iQuantity FROM InvPositionSum where iQuantity > 0 and cFree1='" + btable.Rows[0]["Free1"] + "' and cInvCode = '" + btable.Rows[0]["InvCode"] + "' ";
                   // + " and cBatch in (select cBatch from RdRecords10 where iorderdid  = '" + btable.Rows[0]["SoDId"] + "')  " ;
                //if (!string.IsNullOrEmpty(mtable.Rows[0]["cj"].ToString()))
                //{
                //    sql += " and cFree2 = '" + mtable.Rows[0]["cj"] + "' ";
                //}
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_WQGetbatch3 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //排产获取批次
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string cj = Request["cj"] == null ? "" : Request["cj"];
            string sql2 = "select a.*,b.cInvName from mom_moallocate a left join inventory b on a.InvCode = b.cInvCode where a.MoDId ='" + id + "'";
            DataTable btable = Gettablebysql(sql2);
            if (btable.Rows[0]["cInvName"].ToString().IndexOf("棒料") > -1)
            {
                string sql = " SELECT distinct cBatch,iQuantity,cInvCode,cFree1,cFree2 FROM InvPositionSum where iQuantity > 0 and cFree1='" + btable.Rows[0]["Free1"] + "' and cInvCode in (select InvCode from mom_moallocate where MoDId ='" + id + "') ";
                if (cj != "")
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
            else
            {
                string sql = "SELECT distinct cBatch,0 as iQuantity FROM InvPositionSum where iQuantity > 0 and cFree1='" + btable.Rows[0]["Free1"] + "' and cInvCode = '" + btable.Rows[0]["InvCode"] + "' ";
                    //+ " and cBatch in (select cBatch from RdRecords11 where iorderdid  = '" + btable.Rows[0]["SoDId"] + "') union " +
                   // " select  distinct cBatch,0 as iQuantity from RdRecords11 where iorderdid  = '" + btable.Rows[0]["SoDId"] + "' ";
                //if (cj != "")
                //{
                //    sql += " and cFree2 = '" + cj + "' ";
                //}
                DataTable Dt = Gettablebysql(sql);
                if (Dt.Rows.Count == 0)
                {
                    string sql3 = "select distinct batch as cBatch from T_ReprotWork where status = 0 and prodcutID = '" + id+"'";
                    DataTable Dt3 = Gettablebysql2(sql3);
                    response.totalRow = Dt3.Rows.Count;
                    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    response.data = JsonConvert.SerializeObject(Dt3, jsSettings);
                    response.code = 0;
                    response.msg = "获取成功";
                }
                else {
                    //Dt.Columns["cBatch"].ReadOnly = false;
                    //string sql1 = "select cBatch from RdRecords11 where iorderdid  = '" + btable.Rows[0]["SoDId"] + "'";
                    //DataTable Dt1 = Gettablebysql(sql1);
                    response.totalRow = Dt.Rows.Count;
                    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                    response.code = 0;
                    response.msg = "获取成功";
                }
                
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
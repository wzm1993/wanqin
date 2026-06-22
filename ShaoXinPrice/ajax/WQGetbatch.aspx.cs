using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetbatch : Page_Base
{
    //委外材料出库获取批次
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string cj = Request["cj"] == null ? "" : Request["cj"];
            string sql1 = "select a.*,b.cInvName from OM_MODetails a left join inventory b on a.cInvCode = b.cInvCode  where a.MODetailsID = '" + id + "'";
            DataTable mtable = Gettablebysql(sql1);
            string sql2 = "select a.*,b.cInvName from OM_MOMaterials a left join inventory b on a.cInvCode = b.cInvCode where a.MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "'";
            DataTable btable = Gettablebysql(sql2);
            if (btable.Rows[0]["cInvName"].ToString().IndexOf("棒料") > -1)
            {
                string sql = " SELECT distinct cBatch,iQuantity FROM InvPositionSum where iQuantity > 0 and cFree1='" + btable.Rows[0]["cFree1"] + "' and cInvCode in (select cInvCode from OM_MOMaterials  where MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "')";//= '"+btable.Rows[0]["cInvCode"]+"'";
                if (!string.IsNullOrEmpty(cj))
                {
                    sql += " and cFree2 = '" + cj + "' ";
                }
                else
                {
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
                string sql = "SELECT distinct cBatch FROM InvPositionSum where iQuantity > 0 and cFree1='" + btable.Rows[0]["cFree1"] + "' and cInvCode = '" + btable.Rows[0]["cInvCode"] 
                    + "' and cBatch in (select distinct cBatch from RdRecords11 where iorderdid = '" + mtable.Rows[0]["isosid"] + "') union select distinct cBatch from RdRecords11 where iorderdid = '" + mtable.Rows[0]["isosid"] + "'";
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
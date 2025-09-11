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
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string sql1 = "select * from T_Schedule where id='"+id+"'";//"select a.*,b.cInvName from v_mom_orderdetail a left join inventory b on a.InvCode = b.cInvCode  where a.MoDId = '" + id + "'";
                DataTable mtable = Gettablebysql2(sql1);
                string sql2 = "select a.*,b.cInvName from mom_moallocate a left join inventory b on a.InvCode = b.cInvCode where a.MoDId ='" + mtable.Rows[0]["productId"] + "'";
                DataTable btable = Gettablebysql(sql2);
if(btable.Rows[0]["cInvName"].ToString().IndexOf("棒料") > -1){
	string sql = " SELECT distinct cBatch,iQuantity FROM CurrentStock where cInvCode in (select InvCode from mom_moallocate where a.MoDId ='" + mtable.Rows[0]["productId"] + "')";
            DataTable Dt = Gettablebysql(sql);
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            response.data = JsonConvert.SerializeObject(Dt, jsSettings);
            response.code = 0;
            response.msg = "获取成功";
}else{
string sql = "SELECT distinct cBatch,iQuantity FROM CurrentStock where cInvCode = '"+btable.Rows[0]["InvCode"]+"' and cBatch in (select cBatch from RdRecords11 where iorderdid  = '"+btable.Rows[0]["SoDId"]+"')";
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
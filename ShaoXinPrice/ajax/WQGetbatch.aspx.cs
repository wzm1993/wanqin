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
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string sql1 = "select a.*,b.cInvName from OM_MODetails a left join inventory b on a.cInvCode = b.cInvCode  where a.MODetailsID = '" + id + "'";
                DataTable mtable = Gettablebysql(sql1);
                string sql2 = "select a.*,b.cInvName from OM_MOMaterials a left join inventory b on a.cInvCode = b.cInvCode where a.MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "'";
                DataTable btable = Gettablebysql(sql2);
if(btable.Rows[0]["cInvName"].ToString().IndexOf("棒料") > -1){
	string sql = " SELECT distinct cBtach,iQuantity FROM CurrentStock where cInvCode in (select cInvCode from OM_MOMaterials  where MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "')";//= '"+btable.Rows[0]["cInvCode"]+"'";
            DataTable Dt = Gettablebysql(sql);
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            response.data = JsonConvert.SerializeObject(Dt, jsSettings);
            response.code = 0;
            response.msg = "获取成功";
}else{
string sql = "SELECT distinct cBtach,iQuantity FROM CurrentStock where cInvCode = '"+btable.Rows[0]["cInvCode"]+"' and cBatch in (select cBatch from RdRecord11 where iorderdid = '"+mtable.Rows[0]["isosid"]+"')";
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
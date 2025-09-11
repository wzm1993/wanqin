using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetInventoryDes : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string batch = Request["batch"] == null ? "" : Request["batch"];
            batch = batch.TrimStart('0');
            //string sql = "  select freeItem0,freeItem1,freeItem2,freeItem3,freeItem4,freeItem5,priuserdefdecm1,convert(varchar(12),expiryDate,23) as expiryDate,convert(varchar(12),ProductionDate,23) as ProductionDate,compositionQuantity from ST_RDRecord_b where batch = '"+ batch + "'";
            //DataTable Dt = Gettablebysql2(sql);
            string sql = "select inventory,testDate,id,inventoryID,batch,other1,other2,other3,other4,other5,other6,other7,other8,other9,other10,other11,other12,other13,other14,other15,convert(varchar(12),date,23) as date,convert(varchar(12),date1,23) as date1,status,code from V_Inventory where status = 0 and batch+other9 = '" + batch + "'";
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
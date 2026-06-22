using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetBomDetail : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventoryCode = Request["inventoryCode"] == null ? "" : Request["inventoryCode"];
            string free1 = Request["free1"] == null ? "" : Request["free1"];
            string sql = "select * from sfc_proutingdetail where PRoutingId in (select sfc_prouting.PRoutingId from sfc_prouting with (nolock) " +
                "inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId " +
                "inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId " +
                "inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode " +
                "where sfc_prouting.Status = 3 and Inventory.cInvCode = '" + inventoryCode+"' and bas_part.free1 = '"+free1+"') order by OpSeq asc";
            //,Inventory.cInvCode as cInvCode,Inventory.cInvName as cInvName,base_part.free1 as InvFree_1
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
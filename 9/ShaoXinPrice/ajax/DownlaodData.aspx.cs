using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_downlaodData : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {

            string sql = "SELECT b.name as customer,c.code as inventoryCode,c.name as inventory,a.spec,a.pricetype,a.price FROM V_WZM_Price2 a left join V_AA_Partner b on a.customerID = b.id left join AA_InventoryClass c on a.inventoryID = c.id where a.status = 0 order by customer, inventory, pricetype, spec asc";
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
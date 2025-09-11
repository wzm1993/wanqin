using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetPrice : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string customerID = Request["customerID"] == null ? "" : Request["customerID"];
            string inventoryID = Request["inventoryID"] == null ? "" : Request["inventoryID"];
            string spec = Request["spec"] == null ? "" : Request["spec"];
            string pricetype = Request["pricetype"] == null ? "" : Request["pricetype"];

            
            //string sql = "select price from V_WZM_Price2 where status = 0 and customerID = '" + customerID + "' and inventoryID = '" + inventoryID + "' and pricetype = '" + pricetype + "' and spec = '" + spec + "'";
            //string sql = "select price from V_WZM_Price2 where status = 0 and customerID = '" + customerID + "' and inventoryID = (SELECT idinventoryclass FROM V_AA_Inventory where id = '" + inventoryID + "'  ) and pricetype = '" + pricetype + "' and spec = '" + spec + "'";
            string sql = "select price from V_WZM_Price2 where status = 0 and customerID = '" + customerID + "' and inventoryID = (SELECT id FROM AA_InventoryClass where code = (SELECT left(code,4) FROM V_AA_Inventory where id = '" + inventoryID + "' ) ) and pricetype = '" + pricetype + "' and spec = '" + spec + "'";
            object Dt = Getobjectbysql(sql);

            response.data = Dt;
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

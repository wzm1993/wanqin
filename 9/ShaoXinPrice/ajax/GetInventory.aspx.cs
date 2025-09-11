using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class ajax_GetInventory : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            //string customerID = Request["customerID"] == null ? "" : Request["customerID"];
            //string sql = "select * from V_AA_Inventory where disabled = 0 and idpartner = '" + customerID + "'";
            //string sql = "SELECT * FROM AA_InventoryClass a where isEndNode = 1 and disabled = 0 and(SELECT COUNT(*) FROM V_AA_Inventory where disabled = 0 and idinventoryclass = a.id ) > 0";//and idpartner = '" + customerID + "'
            string sql = " SELECT id,name as name FROM  V_AA_Inventory a where  disabled = 0 order by code asc";
            DataTable Dt = Gettablebysql2(sql);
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
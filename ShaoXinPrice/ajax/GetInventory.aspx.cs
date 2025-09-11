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
            string inventoryType = Request["inventoryType"] == null ? "" : Request["inventoryType"];
            //string sql = "select * from V_AA_Inventory where disabled = 0 and idpartner = '" + customerID + "'";
            //string sql = "SELECT * FROM AA_InventoryClass a where isEndNode = 1 and disabled = 0 and(SELECT COUNT(*) FROM V_AA_Inventory where disabled = 0 and idinventoryclass = a.id ) > 0";//and idpartner = '" + customerID + "'
            //string sql = " SELECT distinct productName as name FROM T_Order where status = 0";
            //DataTable Dt = Gettablebysql2(sql);
            
            //string sql = "SELECT isnull(cInvStd,'') as name FROM Inventory a left join InventoryClass b on a.cInvCCode = b.cInvCCode  where 1=1  ";
            //string sql2 = "select distinct ProductName as name from T_Product_New where status = 0";
            string sql2 = "select distinct inventoryName as name from T_Product where status = 0";
            if (inventoryType != "") {
                //sql += " and b.cInvCName = '"+ inventoryType + "'";
                sql2 += " and inventoryType = '" + inventoryType + "'";
            }
            //DataTable Dt = Gettablebysql(sql);
            DataTable Dt = Gettablebysql2(sql2);
            
            //foreach (DataRow item in Dt2.Rows) {
            //    var newrow = Dt.NewRow();
            //    newrow["name"] = item["name"];
            //    Dt.Rows.Add(newrow);
            //}
            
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
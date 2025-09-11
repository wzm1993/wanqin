using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetOrderProduct : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            //string customerID = Request["customerID"] == null ? "" : Request["customerID"];
            //string sql = "select * from V_AA_Inventory where disabled = 0 and idpartner = '" + customerID + "'";
            //string sql = "SELECT * FROM AA_InventoryClass a where isEndNode = 1 and disabled = 0 and(SELECT COUNT(*) FROM V_AA_Inventory where disabled = 0 and idinventoryclass = a.id ) > 0";//and idpartner = '" + customerID + "'
            string plist = Request["plist"] == null ? "" : Request["plist"];
            string sql0 = "select *,MinventoryName as inventoryName2 from T_Print where fromid in (" + plist+") and status = 0";
            DataTable Dt0 = Gettablebysql2(sql0);
            //string sql = "select a.*,b.inventoryName as inventoryName2 from T_Quote_b a left join T_Quote b on a.pID = b.id where a.status = 0 and b.status = 2 and b.id in (" + plist + ") order by a.pid,a.sort asc";
            string sql = "select a.*,b.inventoryName as inventoryName2,b.stress,b.pRemark as pRemark2,b.batch,b.fname,b.maker,b.gasTemp,b.gasTime,b.wetTemp,b.wetTime,b.pTime,b.sum1,b.sum2,b.sum3,b.sum4,b.sum5,b.sum6,b.sum7,b.sum8,b.sum9,b.sum10  from T_Product_b a left join T_Product b on a.pID = b.id where a.status = 0 and b.id in (" + plist + ") order by a.pid,a.sort asc";
            if (Dt0.Rows.Count > 0)
            {
                sql = "select * from T_Print where fromid in (" + plist + ") and status = 0";
            }
            //string sql = " SELECT * FROM T_Order_Product where orderID = (SELECT top 1 id FROM T_Order where productName = '"+ product + "' and status = 0 order by createDate desc)";
            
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
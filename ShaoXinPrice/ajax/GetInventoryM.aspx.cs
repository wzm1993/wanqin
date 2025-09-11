using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetInventoryM : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventoryType = Request["inventoryType"] == null ? "" : Request["inventoryType"];
            //string sql = "SELECT distinct isnull(cInvName,'') as name FROM Inventory a left join InventoryClass b on a.cInvCCode = b.cInvCCode  where 1=1  ";//(a.cInvCCode like 'Y%' or a.cInvCCode like 'C%')
            //string sql = "SELECT distinct a.name+a.shorthand as name FROM V_AA_Inventory a left join AA_InventoryClass b on a.idinventoryclass = b.id where a.disabled = 0 ";
            //string sql2 = "select distinct ProductName as name from T_Product_New where status = 0";
            string sql2 = "select distinct ProductName as name from T_Material where status = 0";
            if (inventoryType != "")
            {
                //sql += " and b.name = '" + inventoryType + "'";
                sql2 += " and ProductType = '" + inventoryType + "'";
            }
            sql2 += " order by ProductName asc";
            //DataTable Dt = Gettablebysql(sql);
            DataTable Dt = Gettablebysql2(sql2);

            //foreach (DataRow item in Dt2.Rows)
            //{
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
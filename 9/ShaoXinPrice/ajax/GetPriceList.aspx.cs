using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetPriceList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string customerID = Request["customerID"] == null ? "" : Request["customerID"];
            string inventoryID = Request["inventoryID"] == null ? "" : Request["inventoryID"];
            
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 10 : Convert.ToInt32(Request["limit"]);

            string sql = "select * from WZM_Price where status = 0 and customerID='" + customerID + "' and inventoryID='" + inventoryID + "'";// and customerID='"+customerID+"' and inventoryID='"+inventoryID+"'
            DataTable Dt = Gettablebysql(sql);
            //string sql2 = "SELECT * FROM WZM_Spec where status = 0 order by sort asc";
            //DataTable Dt2 = Gettablebysql(sql2);
            //string sql3 = "SELECT * FROM WZM_PriceType where status = 0 order by sort asc";
            //DataTable Dt3 = Gettablebysql(sql3);
            string sql2 = "SELECT Name as name,ID as id FROM eap_EnumItem where IsDeleted = 0 and idEnum = (select top 1 id from eap_Enum where Title = '型号') order by position asc";
            DataTable Dt2 = Gettablebysql(sql2);
            string sql3 = "Select Name as name,ID as id from eap_EnumItem where IsDeleted = 0 and idEnum = (select top 1 id from eap_Enum where Title = '价格类型') order by position asc";
            DataTable Dt3 = Gettablebysql(sql3);
            // spec , type , price
            Dictionary<string, object> planlist = new Dictionary<string, object>();
            foreach (DataRow item in Dt.Rows)
            {
                planlist.Add(item["specID"].ToString() + "," + item["typeID"].ToString() , item["price"]);
            }
            foreach (DataRow item in Dt3.Rows)
            {
                Dt2.Columns.Add(item["id"].ToString());
                Dt2.Columns[item["id"].ToString()].ReadOnly = false;
            }
            //for (var i = 0; i < Dt3.Rows.Count; i++)
            //{
            //    
            //}
            foreach (DataRow item in Dt2.Rows)
            {
                foreach (DataRow item2 in Dt3.Rows) {
                    object val;
                    if (planlist.TryGetValue(item["id"] + "," + item2["id"], out val)) {
                        item[item2["id"].ToString()] = (val==null?"":Math.Round(Convert.ToDecimal(val), 2).ToString());
                    }
                }
            }
            response.totalRow = Dt2.Rows.Count;
            Dt2 = getOnePageTable(Dt2, page, limit);
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

            response.data = JsonConvert.SerializeObject(Dt2, jsSettings);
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
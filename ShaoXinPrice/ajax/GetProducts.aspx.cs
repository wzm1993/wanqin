using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class ajax_GetProducts : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string maker = Request["maker"] == null ? "" : Request["maker"];
            string addDate = Request["addDate"] == null ? "" : Request["addDate"];
            string inventoryType = Request["inventoryType"] == null ? "" : Request["inventoryType"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string sql = " SELECT * FROM T_Product where status = 0 and producter='bj' ";//and inventoryName not in (select distinct inventoryName FROM T_Quote where status in (0,2) and makerID='"+ maker + "' and orderDate = '"+ addDate+"')
            if (inventoryType != "") {
                sql += " and inventoryType in (" + inventoryType + ") ";
            }
            sql += " order by inventoryType,inventoryName";
            DataTable Dt = Gettablebysql2(sql);
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            Dt = getOnePageTable(Dt, page, limit);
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
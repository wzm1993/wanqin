using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetMaterialList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string productName = Request["productName"] == null ? "" : Request["productName"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string isall = Request["isall"] == null ? "0" : Request["isall"];
            string where = "";
            where += (" and productName = '" + productName + "' ");
            string sql = "select * from (select *,ROW_NUMBER() OVER (PARTITION BY productName ORDER BY addDate desc) AS rn from T_Material where status = 0 ) as a where a.rn =1";
            if (!string.IsNullOrEmpty(productName))
            {
                sql = sql + where;
                sql += "order by productName asc";
            }
            if (isall == "1")
            {
                sql = "SELECT distinct  productName FROM T_Material where status = 0";
            }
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
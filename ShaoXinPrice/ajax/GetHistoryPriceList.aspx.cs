using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_GetHistoryPriceList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string addDate = Request["addDate"] == null ? "" : Request["addDate"];
            string userName = Request["userName"] == null ? "" : Request["userName"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 50 : Convert.ToInt32(Request["limit"]);

            string sql = " SELECT distinct CAST(DATEPART(year, addDate) AS varchar) + '-' + RIGHT('0' + CAST(DATEPART(month, addDate) AS varchar), 2) + '-' + RIGHT('0' + CAST(DATEPART(day, addDate) AS varchar), 2) as addDate,createrID  FROM T_Material2 where status = 0 "; 
            if (addDate != "")
            {
                sql += " and addDate='" + addDate + "' ";
            }
            if (userName != "") {
                sql += " and createrID = '" + userName + "' ";
            }
            sql += " order by addDate desc";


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
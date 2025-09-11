using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetProductList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string idlist = Request["idlist"] == null ? "" : Request["idlist"];
            string weight = Request["weight"] == null ? "" : Request["weight"];
            string userName = Request["userName"] == null ? "" : Request["userName"];
            string pname = Request["pname"] == null ? "" : Request["pname"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string sql0 = "select * from T_SaleOrder where status = 0 ";//PP_POMain  PP_PODetails 生产加工
            DataTable Dt = Gettablebysql(sql0);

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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetInList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string type = Request["type"] == null ? "" : Request["type"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string sql0 = "select * from T_In where status = 0  and outtype = '" + type + "' and outid ='" + id + "'";
            DataTable Dt = Gettablebysql2(sql0);
            Dt.Columns["uid"].ReadOnly = false;
            string sql2 = "select ID,cCode from RdRecord01";
            DataTable Dt2 = Gettablebysql(sql2);
            Dictionary<string, string> clist = new Dictionary<string, string>();
            foreach (DataRow item in Dt2.Rows)
            {
                clist[item["ID"].ToString()] = item["cCode"].ToString();
            }
            foreach (DataRow item in Dt.Rows)
            {
                string ccode = "";
                if (clist.TryGetValue(item["uid"].ToString(), out ccode))
                {
                    item["uid"] = ccode;
                }
                else
                {
                    item["uid"] = "";
                }
            }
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
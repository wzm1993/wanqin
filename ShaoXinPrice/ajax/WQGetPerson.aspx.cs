using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetPerson : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string pName = Request["pName"] == null ? "" : Request["pName"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 0 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 0 : Convert.ToInt32(Request["limit"]);
            string sql = " SELECT *,convert(nvarchar(50),'')  as role FROM Person where cPersonName like '%" + pName + "%'";
            DataTable Dt = Gettablebysql(sql);
            Dt.Columns["role"].ReadOnly = false;
            string sql2 = "select * from T_Users where state = 0 ";
            DataTable Dt2 = Gettablebysql2(sql2);
            Dictionary<string, string> rlist = new Dictionary<string, string>();
            foreach (DataRow item in Dt2.Rows) {
                string ritem = "";
                if (!rlist.TryGetValue(item["username"].ToString(),out ritem)) {
                    rlist[item["username"].ToString()] = item["roleid"].ToString();
                }
            }
            foreach (DataRow item in Dt.Rows)
            {
                string ritem = "";
                if (rlist.TryGetValue(item["cPersonCode"].ToString(), out ritem))
                {
                    if (ritem == "1") {
                        item["role"] = "管理员";
                    }
                    if (ritem == "2")
                    {
                        item["role"] = "员工";
                    }
                }
            }
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            if (limit > 0) {
                Dt = getOnePageTable(Dt, page, limit);
            }
            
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
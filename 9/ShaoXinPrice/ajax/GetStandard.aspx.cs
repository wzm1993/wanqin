using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetStandard : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventory = Request["inventory"] == null ? "" : Request["inventory"];
            string customer = Request["customer"] == null ? "" : Request["customer"];

            string sql = "select * from T_Standard where status = 0 and inventory = '" + inventory + "' and customer = '" + customer + "' order by sort asc;";
            DataTable Dt = Gettablebysql(sql);
            string sql00 = "select distinct sort from T_Standard where status = 0 and inventory = '" + inventory + "' and customer = '" + customer + "' order by sort asc;";
            DataTable Dt00 = Gettablebysql(sql00);
            string sql1 = "select * from T_Title where status = 0 order by sort asc";
            DataTable Dt1 = Gettablebysql(sql1);
            Dictionary<string, object> orderlist = new Dictionary<string, object>();
            Dictionary<string, object> orderlist2 = new Dictionary<string, object>();
            foreach (DataRow item in Dt.Rows)
            {
                orderlist.Add(item["sort"].ToString() + "," + item["field"].ToString(), item["value"]);
            }
            foreach (DataRow item in Dt1.Rows)
            {
                Dt00.Columns.Add(item["id"].ToString());
            }
            foreach (DataRow item in Dt00.Rows)
            {
                foreach (DataRow items in Dt1.Rows)
                {
                    if (items["name"].ToString() != "检测日期" && items["name"].ToString() != "生产批号")
                    {
                        object val;
                        if (orderlist.TryGetValue(item["sort"].ToString() + "," + items["id"].ToString(), out val))
                        {
                            item[items["id"].ToString()] = (val == null ? "" : val.ToString());
                        }
                    }
                    else
                    {
                        item[items["id"].ToString()] = "";
                    }
                }
            }
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

            response.data = JsonConvert.SerializeObject(Dt00, jsSettings);
            response.totalRow = Dt00.Rows.Count;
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
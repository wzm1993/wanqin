using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetOutList : Page_Base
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
            string sql0 = "select *,quantity as quantity2 from T_Out where status = 0  and outtype = '" + type + "' and outid ='"+ id + "'";
            DataTable Dt = Gettablebysql2(sql0);
            Dt.Columns["uid"].ReadOnly = false;
            Dt.Columns["quantity2"].ReadOnly = false;
            string sql2 = "select ID,cCode from RdRecord11";
            DataTable Dt2 = Gettablebysql(sql2);
            string sql3 = "select id,needNum from T_Schedule where status = 0 and id in (select outid from T_Out where status = 0 and outtype='生产'  and outtype = '" + type + "' and outid ='" + id + "')";
            DataTable Dt3 = Gettablebysql2(sql3);
            string sql4 = "select MODetailsID,iQuantity from OM_MODetails where MODetailsID in (select outid from [DB_WanQing].[dbo].[T_Out] where status = 0 and outtype='委外'  and outtype = '" + type + "' and outid ='" + id + "')";
            DataTable Dt4 = Gettablebysql(sql4);
            Dictionary<string, string> clist2 = new Dictionary<string, string>();
            Dictionary<string, string> clist3 = new Dictionary<string, string>();
            Dictionary<string, string> clist = new Dictionary<string, string>();
            foreach (DataRow item in Dt2.Rows) {
                clist[item["ID"].ToString()] = item["cCode"].ToString();
            }
            foreach (DataRow item in Dt3.Rows)
            {
                clist2[item["id"].ToString()] = item["needNum"].ToString();
            }
            foreach (DataRow item in Dt4.Rows)
            {
                clist3[item["MODetailsID"].ToString()] = item["iQuantity"].ToString();
            }
            foreach (DataRow item in Dt.Rows)
            {
                string ccode = "";
                if (clist.TryGetValue(item["uid"].ToString(), out ccode))
                {
                    item["uid"] = ccode;
                }
                else {
                    item["uid"] = "";
                }
                if (item["outtype"].ToString()=="生产") {
                    string ccode2 = "";
                    if (clist2.TryGetValue(item["outid"].ToString(), out ccode2))
                    {
                        item["quantity2"] = ccode2;
                    }
                }
                if (item["outtype"].ToString() == "委外") {
                    string ccode3 = "";
                    if (clist3.TryGetValue(item["outid"].ToString(), out ccode3))
                    {
                        item["quantity2"] = ccode3;
                    }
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
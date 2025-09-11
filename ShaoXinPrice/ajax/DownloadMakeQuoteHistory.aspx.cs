using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_DownloadMakeQuoteHistory : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            //参数 ：制单人 日期
            string maker = Request["maker"] == null ? "" : Request["maker"];
            string addDate = Request["addDate"] == null ? "" : Request["addDate"];
            string isall = Request["isall"] == null ? "" : Request["isall"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 20 : Convert.ToInt32(Request["limit"]);
            string sql1 = "select id,inventoryName,sum1,sum2,sum3,0.00 as sum5,0.00 as sum6 from T_Quote where status = 2 and orderDate='" + addDate + "' and makerID = '" + maker + "'";
            DataTable Dt1 = Gettablebysql2(sql1);
            Dt1.Columns["sum3"].ReadOnly = false;
            Dt1.Columns["sum5"].ReadOnly = false;
            Dt1.Columns["sum6"].ReadOnly = false;
            Decimal sum = 0;

            foreach (DataRow item in Dt1.Rows)
            {
                string sql2 = "select * from T_Quote_b where status = 0 and sort >13 and pid ='" + item["id"] + "'";
                DataTable Dt2 = Gettablebysql2(sql2);
                foreach (DataRow items in Dt2.Rows)
                {
                    if (items["sort"].ToString() == "14")
                    {
                        item["sum5"] = items["pAmount"];
                        sum += Convert.ToDecimal(items["pAmount"].ToString());
                    }
                    if (items["sort"].ToString() == "15")
                    {
                        item["sum6"] = items["pAmount"];
                        sum += Convert.ToDecimal(items["pAmount"].ToString());
                    }
                }
                sum += (Convert.ToDecimal(item["sum1"].ToString()) + Convert.ToDecimal(item["sum2"].ToString()));
                item["sum3"] = sum;
            }
            Dt1.Columns.Remove("id");
            response.totalRow = Dt1.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            if (isall != "1")
            {
                Dt1 = getOnePageTable(Dt1, page, limit);
            }
            response.data = JsonConvert.SerializeObject(Dt1, jsSettings);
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
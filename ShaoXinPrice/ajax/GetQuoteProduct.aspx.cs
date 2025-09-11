using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_GetQuoteProduct : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventoryID = Request["inventoryID"] == null ? "" : Request["inventoryID"];
            string addDate = Request["addDate"] == null ? "" : Request["addDate"];
            string userName = Request["userName"] == null ? "" : Request["userName"];
            //判断今天是否已经有了报价单，有就读取今天的
            string sql0 = "SELECT a.*,a.pAmount as pSumPrice,1 as hasp FROM T_Quote_b a left join T_Quote b on a.pID = b.id where a.status = 0 and b.status = 0 and b.makerID = '" + userName + "' and b.orderDate = '" + addDate + "' and b.inventoryName='" + inventoryID + "'";
            DataTable Dt0 = Gettablebysql2(sql0);
            if (Dt0.Rows.Count > 0)
            {
                response.totalRow = Dt0.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                response.data = JsonConvert.SerializeObject(Dt0, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
            }
            else
            {
                string sql = " SELECT *,0 as hasp FROM T_Product_b where status = 0 and pID in (select top 1 id from T_Product where producter = 'bj' and status = 0 and inventoryID='" + inventoryID + "') order by sort asc";
                DataTable Dt = Gettablebysql2(sql);
                response.totalRow = Dt.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
            }

        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
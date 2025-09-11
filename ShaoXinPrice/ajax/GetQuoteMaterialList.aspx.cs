using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_GetQuoteMaterialList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string userName = Request["userName"] == null ? "" : Request["userName"];
            string makeTime = Request["makeTime"] == null ? "" : Request["makeTime"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string isAll = Request["isAll"] == null ? "0" : Request["isAll"];
            //string sql0 = "SELECT a.id,a.inventoryName as productName,isnull(b.price,0) as Price FROM T_Product_b a " +
            //    "left join (select * from (select *,ROW_NUMBER() OVER (PARTITION BY productName ORDER BY addDate desc) AS rn from T_Material where status = 0 ) as b where rn = 1 and createrID = '" + userName + "') b on a.inventoryName = b.productName " +
            //    "where a.status =0 and a.sort<10 and a.pID in ( SELECT id FROM T_Product where status = 0 and inventoryName in (select distinct inventoryName from T_Quote where status = 0 and makerID = '"+ userName + "' and orderDate = '"+ makeTime + "' ))";
            string sql0 = "select * from ( select *, ROW_NUMBER() OVER (PARTITION BY productName ORDER BY id desc) AS rn from (SELECT a.id, a.inventoryName as productName, isnull(b.price, 0) as Price FROM T_Product_b a " +
                "left join(select * from(select *, ROW_NUMBER() OVER(PARTITION BY productName ORDER BY addDate desc) AS rn from T_Material where status = 0 ) as b where rn = 1 and createrID = '" + userName 
                + "') b on a.inventoryName = b.productName where a.status = 0 and a.sort < 10 and a.pID in (SELECT id FROM T_Product where status = 0 and producter = 'bj' and " +
                "inventoryName in (select distinct inventoryName from T_Quote where status = 0 and makerID = '" + userName + "' and orderDate = '"+ makeTime + "'))) as c  )as d where rn = 1 order by productName asc";
            DataTable Dt0 = Gettablebysql2(sql0);
            
            response.totalRow = Dt0.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            if (isAll == "1")
            {

            }
            else {
                Dt0 = getOnePageTable(Dt0, page, limit);
            }
            
            response.data = JsonConvert.SerializeObject(Dt0, jsSettings);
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
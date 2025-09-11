using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_AddProductType : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventoryType = Request["inventoryType"] == null ? "" : Request["inventoryType"];
            string userName = Request["userName"] == null ? "" : Request["userName"];
            if ((!string.IsNullOrEmpty(inventoryType)))
            {
                //判断是否已有存货
                string sql = " SELECT * FROM T_ProductType where status = 0 and productType = '" + inventoryType + "'";
                DataTable Dt = Gettablebysql2(sql);
                if (Dt.Rows.Count > 0)
                {
                    string sql2 = " update T_ProductType set status = 2 where status = 0 and productType = '" + inventoryType + "'";
                    int up = Updatebysqlgetcount2(sql2);
                }
                string sql001 = "insert into T_ProductType (productType) values ('" + inventoryType + "'); select @@identity;";
                object adds = Addbysqlgetid2(sql001);
                response.code = 0;
                response.msg = "新增成功";
            }
            else
            {
                response.code = 1;
                response.msg = "新增失败";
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
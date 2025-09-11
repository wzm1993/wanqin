using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_AddMaterial : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventoryID = Request["inventoryID"] == null ? "" : Request["inventoryID"];
            string price = Request["price"] == null ? "0" : Request["price"];
            string userName = Request["userName"] == null ? "" : Request["userName"];
            if ((!string.IsNullOrEmpty(inventoryID)) && (!string.IsNullOrEmpty(price)))
            {
                //判断是否已有存货
                string sql = " SELECT * FROM T_Material where status = 0 and productName = '"+ inventoryID + "'";
                DataTable Dt = Gettablebysql2(sql);
                if (Dt.Rows.Count > 0) {
                    string sql2 = " update T_Material set status = 2,updaterID='" + userName + "',updateDate='" + DateTime.Now + "' where status = 0 and productName = '" + inventoryID + "'";
                    int up = Updatebysqlgetcount2(sql2);
                }
                string sql001 = "insert into T_Material (productName,price,addDate,createrID,createDate) values ('"+ inventoryID + "','" + price + "','"+DateTime.Now.ToShortDateString()+ "','"+ userName + "','" + DateTime.Now + "'); select @@identity;";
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
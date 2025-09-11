using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_UpdatePrice : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string price = Request["price"] == null ? "1" : Request["price"];
            string userName = Request["userName"] == null ? "" : Request["userName"];
            
            string getsql = "select * from T_Material where id ='" + id + "'";
            DataTable Dt = Gettablebysql2(getsql);
            string sql = " update T_Material set status = 2,updaterID='" + userName + "',updateDate='" + DateTime.Now + "' where productName = '" + Dt.Rows[0]["productName"] + "' and addDate ='" + Dt.Rows[0]["addDate"] + "'";//id = '" + id + "'
            int up = Updatebysqlgetcount2(sql);
            string addsql = "insert into T_Material (productName,price,addDate,updaterID,updateDate) values ('" + Dt.Rows[0]["productName"] + "','" + price + "','"+Dt.Rows[0]["addDate"] + "','"+ userName + "','"+DateTime.Now + "'); select @@identity;";
            var addcount = Addbysqlgetid2(addsql);
            response.code = 0;
            response.msg = "修改成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
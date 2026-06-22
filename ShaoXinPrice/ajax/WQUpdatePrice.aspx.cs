using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_WQUpdatePrice : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string InvCode = Request["InvCode"] == null ? "" : Request["InvCode"];
            string InvName = Request["InvName"] == null ? "" : Request["InvName"];
            string free1 = Request["free1"] == null ? "" : Request["free1"];
            string price1 = Request["price1"] == null ? "0" : Request["price1"];
            string price2 = Request["price2"] == null ? "0" : Request["price2"];
            string username = Request["username"] == null ? "" : Request["username"];
            string sql = " update T_Price set status = 1 where inventoryCode = '" + InvCode + "' and inventoryName ='"+ InvName + "' and free1='" + free1+"'";//price1 ='" + price1 + "',price2='',createDate=''
            int up = Updatebysqlgetcount2(sql);
            string sql001 = "insert into T_Price (inventoryCode,inventoryName,free1,price1,price2,createrID,createDate) values ('" + InvCode + "','" + InvName + "','"+free1+"','" + price1 + "','" + price2 + "','"+ username + "','"+DateTime.Now.ToShortDateString()+"'); select @@identity;";
            object adds = Addbysqlgetid2(sql001);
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
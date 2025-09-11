using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class WQSchedule : Page_Base
{
    DataTable Dt;
    string gx;
    string gpnum;
    string mid;
    string username;
    protected void Page_Load(object sender, EventArgs e)
    {
        var user = (string)Session["loginUser"];
        if (string.IsNullOrEmpty(user))
        {
            var response = base.Response;
            response.Redirect("login.aspx", false);
        }
        username = user;
        string id = Request["id"] == null ? "0" : Request["id"];
        mid = id;
        string sql = "select '生产订单'as orderType,a.*,b.MoCode,b.CreateDate,c.cInvName from mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode where MoDId = '"+id+"'";
        Dt = Gettablebysql(sql);
        if (Dt.Rows.Count > 0) {
            gx = Dt.Rows[0]["cInvName"].ToString();
        }
        
        if (gx.Contains("割料"))
        {
            gx = "割料";
        }
        else if (gx.Contains("锻造"))
        {
            gx = "锻造";
        }
        else if (gx.Contains("热处理"))
        {
            gx = "热处理";
        }
        else if (gx.Contains("粗车"))
        {
            gx = "粗车";
        }
        else if (gx.Contains("精车"))
        {
            gx = "精车";
        }
        else {
            
        }
        string sql2 = "select * from T_Schedule where status = 0 and productId ='"+ id + "'";
        DataTable Dt2 = Gettablebysql2(sql2);
        gpnum =  "GP" + id + "-" + (Dt2.Rows.Count+1).ToString().PadLeft(3, '0') ;
    }
    public DataTable gett()
    {
        return Dt;
    }
    public string getgx()
    {
        return gx;
    }
    public string getgpnum()
    {
        return gpnum;
    }
    public string getid()
    {
        return mid;
    }
    public string GetUsername()
    {
        return username;
    }
    
}

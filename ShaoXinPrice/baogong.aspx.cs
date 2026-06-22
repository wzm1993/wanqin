using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class baogong : Page_Base
{
    string username;
    string username2;

    protected void Page_Load(object sender, EventArgs e)
    {
        var user = (string)Session["loginUser"];
        if (string.IsNullOrEmpty(user))
        {
            var response = base.Response;
            //response.Redirect("login2.aspx", false);
        }
        string sql = "select * from T_Users where username = '" + user + "'";
        DataTable Dt = Gettablebysql2(sql);
        if (Dt.Rows.Count > 0)
        {
            username = Dt.Rows[0]["username"].ToString();
            username2 = Dt.Rows[0]["username"].ToString() + Dt.Rows[0]["loginname"].ToString();
        }
        else {
            username = user;
            username2 = user;
        }
        
    }
    public string GetUsername()
    {
        return username;
    }
    public string GetUsername2()
    {
        return username2;
    }
    public DateTime GetDate()
    {
        return DateTime.Now;
    }
}
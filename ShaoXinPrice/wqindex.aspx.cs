using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class wqindex : Page_Base
{
    string username;
    string role;
    protected void Page_Load(object sender, EventArgs e)
    {
        var user = (string)Session["loginUser"];
        if (string.IsNullOrEmpty(user))
        {
            var response = base.Response;
            //response.Redirect("login.aspx", false);
        }
        username = user;
        string sql = " SELECT top 1 roleid FROM T_Users where state = 0 and loginname='" + user + "'";
        object robject = Getobjectbysql2(sql);
        role = (robject == null ? "" : robject.ToString());
    }
    public string GetUsername()
    {
        return username;
    }
    public string GetRole()
    {
        return role;
    }
}
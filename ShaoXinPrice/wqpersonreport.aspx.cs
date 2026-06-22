using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class wqpersonreport : Page_Base
{
    DataTable Dt;
    string username;
    string sid;
    protected void Page_Load(object sender, EventArgs e)
    {
        var user = (string)Session["loginUser"];
        if (string.IsNullOrEmpty(user))
        {
            var response = base.Response;
            //response.Redirect("login.aspx", false);
        }
        username = user;
        string id = Request["id"] == null ? "0" : Request["id"];
        sid = id;
        string sql = "select * from T_Schedule where id = '" + id + "'";
        Dt = Gettablebysql2(sql);
    }
    public DataTable gett()
    {
        return Dt;
    }
    public string GetUsername()
    {
        return username;
    }
    public string getid()
    {
        return sid;
    }
}
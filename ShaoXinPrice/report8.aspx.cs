using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class report8 : System.Web.UI.Page
{
    string username;

    protected void Page_Load(object sender, EventArgs e)
    {
        var user = (string)Session["loginUser"];
        if (string.IsNullOrEmpty(user))
        {
            var response = base.Response;
            //response.Redirect("login.aspx", false);
        }
        username = user;
    }
    public string GetUsername()
    {
        return username;
    }
    public DateTime GetDate()
    {
        return DateTime.Now;
    }
}
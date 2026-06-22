using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class SearchSchedule : Page_Base
{
    string id;
    protected void Page_Load(object sender, EventArgs e)
    {
        id = Request["id"] == null ? "0" : Request["id"];
    }
    public string getid()
    {
        return id;
    }
}
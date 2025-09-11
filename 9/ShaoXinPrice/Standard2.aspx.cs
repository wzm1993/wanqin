using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class Standard2 : Page_Base
{
    DataTable Dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        string id = Request["id"] == null ? "0" : Request["id"];
        string sql = "select * from V_Customer where id = '" + id + "'";
        Dt = Gettablebysql(sql);
    }
    public DataTable gett()
    {
        return Dt;
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class WQPrint3 : Page_Base
{
    DataTable Dt;
    int dtcount = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        string id = Request["id"] == null ? "0" : Request["id"];
        if (id != "0") {
            id = id.Substring(0, id.Length - 1);
        }
        string sql0 = "select * from Person where  cPersonCode in ("+id+") ";
        Dt = Gettablebysql(sql0);
        dtcount = Dt.Rows.Count;
    }
    public DataTable gett()
    {
        return Dt;
    }
    public int getcount()
    {
        return dtcount;
    }
}
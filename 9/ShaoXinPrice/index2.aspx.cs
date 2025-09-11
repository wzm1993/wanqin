using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class index2 : Page_Base
{
    DataTable Dt;
    string roleID;
    protected void Page_Load(object sender, EventArgs e)
    {
        string id = Request["id"] == null ? "0" : Request["id"];
        string sql = "select * from V_Inventory where id = '"+id+"'";
        Dt = Gettablebysql(sql);

        string role = Request["role"] == null ? "0" : Request["role"];
        roleID = role;        
        //string user = Request["user"] == null ? "0" : Request["user"];
        //string sql2 = "select roleID from V_User where status = 0 and name = '" + user + "'";
        //object Dt2 = Getobjectbysql(sql2);
        //if (Dt2 == null)
        //{
        //    roleID = "";
        //}
        //else
        //{
        //    roleID = Dt2.ToString();
        //}
    }
    public DataTable gett()
    {
        return Dt;
    }
    public string GetroleID()
    {
        return roleID;
    }
}
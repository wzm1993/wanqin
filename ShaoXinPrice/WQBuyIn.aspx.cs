using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class WQBuyIn : Page_Base
{
    DataTable Dt;
    DataTable Dt2;
    string username;
    string id;
    string batch;
    protected void Page_Load(object sender, EventArgs e)
    {
        var user = (string)Session["loginUser"];
        if (string.IsNullOrEmpty(user))
        {
            var response = base.Response;
            //response.Redirect("login.aspx", false);
        }
        username = user;
        id = Request["id"] == null ? "0" : Request["id"];
        string sql = "select '委外订单' as orderType,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1,c.cDefWareHouse,b.dDate as modate,a.dStartDate,a.dArriveDate," +
            "a.iQuantity,s.cCusName,v.cVenName from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode " +
            "left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode where a.MODetailsID = '" + id + "'";
        Dt = Gettablebysql(sql);
        string sql2 = "select a.*,b.cInvName from OM_MOMaterials a left join Inventory b on a.cInvCode = b.cInvCode where a.MoDetailsID = '" + id + "'";
        Dt2 = Gettablebysql(sql2);
        string sql3 = "select cBatch from rdrecords11 where iOMoDID = '" + id + "'";
        DataTable Dt3 = Gettablebysql(sql3);
        if (Dt3.Rows.Count > 0)
        {
            batch = Dt3.Rows[0]["cBatch"].ToString();
        }
        else {
            batch = "";
        }
        
    }
    public DataTable gett()
    {
        return Dt;
    }
    public DataTable gett2()
    {
        return Dt2;
    }
    public string getbatch()
    {
        return batch;
    }
    public string GetUsername()
    {
        return username;
    }
    public string getid()
    {
        return id;
    }
}
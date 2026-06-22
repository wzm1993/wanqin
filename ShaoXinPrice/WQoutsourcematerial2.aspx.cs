using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class WQoutsourcematerial2 : Page_Base
{
    DataTable Dt0;
    DataTable Dt;
    DataTable Dt2;
    string username;
    string id;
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
        string sql0 = "select * from T_Schedule where id = '"+id+"'";
        Dt0 = Gettablebysql2(sql0);
        string sql = "select a.*,b.MoCode,LEFT(CONVERT(VARCHAR, a.MakeDate, 120),10) as MakeDates,LEFT(CONVERT(VARCHAR, a.DueDate, 120),10) as DueDates,LEFT(CONVERT(VARCHAR, b.CreateDate, 120),10) as CreateDate," +
            "c.cInvName,d.cDepName,s.cCusName from v_mom_orderdetail a " +
                    "left join mom_order b on a.MoId = b.moid " +
                    "left join Inventory c on a.InvCode = c.cInvCode " +
                    "left join Department d on a.MDept = d.cDepCode " +
                    "left join SO_SOMain s on a.SoCode = s.cSOCode  where a.MoDId = '" + Dt0.Rows[0]["productId"] + "'";
        Dt = Gettablebysql(sql);
        string sql2 = "select a.*,b.cInvName,a.BaseQtyN*"+Dt0.Rows[0]["needNum"]+ " as BaseQtyD2,b.cDefWareHouse from mom_moallocate a left join Inventory b on a.InvCode = b.cInvCode where a.MoDId = '" + Dt0.Rows[0]["productId"] + "'";
        Dt2 = Gettablebysql(sql2);
    }
    public DataTable gett0()
    {
        return Dt0;
    }
    public DataTable gett()
    {
        return Dt;
    }
    public DataTable gett2()
    {
        return Dt2;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class WQPrint : Page_Base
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
            response.Redirect("login.aspx", false);
        }
        username = user;
        string id = Request["id"] == null ? "0" : Request["id"];
        sid = id;
        string sql0 = "select * from T_Schedule where status = 0 and id = '" + id + "'  ";
        DataTable Dt1 = Gettablebysql2(sql0);
        if (Dt1.Rows.Count > 0)
        {
            string sql1 = "select a.*,b.MoCode,LEFT(CONVERT(VARCHAR, a.MakeDate, 120),10) as MakeDates,LEFT(CONVERT(VARCHAR, a.DueDate, 120),10) as DueDates,LEFT(CONVERT(VARCHAR, b.CreateDate, 120),10) as CreateDate,c.cInvName,d.cDepName,s.cCusName,'" + Dt1.Rows[0]["processCode"] + "' as processCode,'" + Dt1.Rows[0]["worker"] + "' as worker from v_mom_orderdetail a " +
                "left join mom_order b on a.MoId = b.moid " +
                "left join Inventory c on a.InvCode = c.cInvCode " +
                "left join Department d on a.MDept = d.cDepCode " +
                "left join SO_SOMain s on a.SoCode = s.cSOCode  where a.MoDId = '" + Dt1.Rows[0]["productId"] + "'";
            Dt = Gettablebysql(sql1);
        }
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
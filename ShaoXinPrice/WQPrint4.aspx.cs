using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class WQPrint4 : Page_Base
{
    DataTable Dt;
    DataTable Dt1;
    DataTable Dt2;
    string username;
    string sid;
    string ph;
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
        string sql0 = "select * from T_Schedule where status = 0 and id in (select scheduleID from T_ReprotWork where id ='"+id+"') ";
        Dt1 = Gettablebysql2(sql0);
        string sql2 = "select isnull(sum(reportNum1),0) as reportNum1,isnull(sum(reportNum4),0) as reportNum2,isnull(sum(reportNum5+reportNum6+reportNum7+reportNum8),0) as reportNum3,STRING_AGG(reason1, ', ') AS reason1,STRING_AGG(reason2, ', ') AS reason2,STRING_AGG(LEFT(CONVERT(VARCHAR, reportDate, 120),10), ', ') AS reportDate from T_ReprotWork where status = 0 and scheduleID = '" + id + "'";
        //string sql2 = "select *,a.reportNum4 as reportNum2s,(a.reportNum5+a.reportNum6+a.reportNum7+a.reportNum8) as reportNum3s from T_ReprotWork where id ='" + id + "' ";//a.reportNum4 as reportNum2s,(a.reportNum5+a.reportNum6+a.reportNum7+a.reportNum8) as reportNum3s,
        Dt2 = Gettablebysql2(sql2);
        if (Dt1.Rows.Count > 0)
        {
            string sql1 = "select a.*,b.MoCode,LEFT(CONVERT(VARCHAR, a.MakeDate, 120),10) as MakeDates,LEFT(CONVERT(VARCHAR, a.DueDate, 120),10) as DueDates,LEFT(CONVERT(VARCHAR, b.CreateDate, 120),10) as CreateDate,c.cInvName,d.cDepName,s.cCusName,'" + Dt1.Rows[0]["processCode"] + "' as processCode,'" + Dt1.Rows[0]["worker"] + "' as worker from v_mom_orderdetail a " +
                "left join mom_order b on a.MoId = b.moid " +
                "left join Inventory c on a.InvCode = c.cInvCode " +
                "left join Department d on a.MDept = d.cDepCode " +
                "left join SO_SOMain s on a.SoCode = s.cSOCode  where a.MoDId = '" + Dt1.Rows[0]["productId"] + "'";
            Dt = Gettablebysql(sql1);
            string sql3 = "select cBatch from Rdrecords11 where iorderdid in (select SODID from mom_orderdetail where MoDId = '" + Dt1.Rows[0]["productId"] + "')";
            DataTable Dt3 = Gettablebysql(sql3);
            ph = "";
            if (Dt3.Rows.Count > 0)
            {
                ph += Dt3.Rows[0]["cBatch"].ToString() + "/";
            }
            if (ph != "")
            {
                ph = ph.Substring(0, ph.Length - 1);
            }
        }
    }
    public DataTable gett()
    {
        return Dt;
    }
    public DataTable gett1()
    {
        return Dt1;
    }
    public DataTable gett2()
    {
        return Dt2;
    }
    public string getph()
    {
        return ph;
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
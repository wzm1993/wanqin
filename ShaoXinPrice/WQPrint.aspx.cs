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
    DataTable Dt1;
    DataTable Dt4;
    string username;
    string sid;
    string ph;
    string pname;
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
        string sql0 = "select * from T_Schedule where status = 0 and id = '" + id + "'  ";
        Dt1 = Gettablebysql2(sql0);
        string sql2 = "select a.*,b.cInvName from mom_moallocate a left join Inventory b on a.InvCode = b.cInvCode where a.MoDId = '" + Dt1.Rows[0]["productId"] + "'";
        DataTable Dt2 = Gettablebysql(sql2);
        string sql4 = "select isnull(sum(reportNum1),0) as reportNum1,isnull(sum(reportNum4),0) as reportNum2,isnull(sum(reportNum5+reportNum6+reportNum7+reportNum8),0) as reportNum3,STRING_AGG(reason1, ', ') AS reason1,STRING_AGG(reason2, ', ') AS reason2,STRING_AGG(LEFT(CONVERT(VARCHAR, reportDate, 120),10), ', ') AS reportDate from T_ReprotWork where status = 0 and scheduleID = '" + id + "'";
        Dt4 = Gettablebysql2(sql4);
        pname = "";
        if (Dt2.Rows.Count > 0) {
            pname = Dt2.Rows[0]["InvCode"].ToString()+ Dt2.Rows[0]["cInvName"].ToString();
        }
        if (Dt1.Rows.Count > 0)
        {
            string sql1 = "select a.*,isnull(f.iQuantity,0) as saleQuantity,b.MoCode,LEFT(CONVERT(VARCHAR, a.MakeDate, 120),10) as MakeDates,LEFT(CONVERT(VARCHAR, a.DueDate, 120),10) as DueDates,LEFT(CONVERT(VARCHAR, b.CreateDate, 120),10) as CreateDate,c.cInvName,d.cDepName,s.cCusName,'" + Dt1.Rows[0]["processCode"] + "' as processCode,'" + Dt1.Rows[0]["worker"] + "' as worker from v_mom_orderdetail a " +
                "left join mom_order b on a.MoId = b.moid " +
                "left join Inventory c on a.InvCode = c.cInvCode " +
                "left join Department d on a.MDept = d.cDepCode " +
                "left join SO_SODetails f on a.SoCode = f.cSOCode and a.SoSeq = f.iRowNo " +
                "left join SO_SOMain s on a.SoCode = s.cSOCode  where a.MoDId = '" + Dt1.Rows[0]["productId"] + "'";
            Dt = Gettablebysql(sql1);
            string sql3 = "select distinct cBatch from Rdrecords11 where iorderdid in (select SODID from mom_orderdetail where MoDId = '" + Dt1.Rows[0]["productId"] + "')";
            DataTable Dt3 = Gettablebysql(sql3);
            ph = Dt1.Rows[0]["heatNum"].ToString();
            if (Dt3.Rows.Count > 0)
            {
                ph = Dt3.Rows[0]["cBatch"].ToString()+"/";
            }
            if (ph != "") {
                if (ph.IndexOf("/") > 0) {
                    ph = ph.Substring(0, ph.Length - 1);
                }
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
        return Dt4;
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
    public string getpanme()
    {
        return pname;
    }
}
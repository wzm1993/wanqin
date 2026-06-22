using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class WQPrint2 : Page_Base
{
    DataTable Dt;
    DataTable Dt0;
    DataTable Dt1;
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
        //string sql0 = "select * from T_Schedule where status = 0 and id = '" + id + "'  ";
        //Dt1 = Gettablebysql2(sql0);
        //if (Dt1.Rows.Count > 0)
        //{

        //}
        //string sql1 = "select a.*,b.MoCode,LEFT(CONVERT(VARCHAR, a.MakeDate, 120),10) as MakeDates,LEFT(CONVERT(VARCHAR, a.DueDate, 120),10) as DueDates,LEFT(CONVERT(VARCHAR, b.CreateDate, 120),10) as CreateDate,c.cInvName,d.cDepName,s.cCusName,'" + Dt1.Rows[0]["processCode"] + "' as processCode,'" + Dt1.Rows[0]["worker"] + "' as worker from v_mom_orderdetail a " +
        //        "left join mom_order b on a.MoId = b.moid " +
        //        "left join Inventory c on a.InvCode = c.cInvCode " +
        //        "left join Department d on a.MDept = d.cDepCode " +
        //        "left join SO_SOMain s on a.SoCode = s.cSOCode  where a.MoDId = '" + Dt1.Rows[0]["productId"] + "'";
        string sql1 = "select a.*,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1,b.dDate as modate,LEFT(CONVERT(VARCHAR, a.dStartDate, 120),10) as dStartDate,LEFT(CONVERT(VARCHAR, a.dArriveDate, 120),10) as dArriveDate," +
            "a.iQuantity,s.cCusName,v.cVenName from OM_MODetails a " +
            "left join OM_MOMain b on a.MOID = b.MOID " +
            "left join Inventory c on a.cInvCode = c.cInvCode " +
            "left join SO_SOMain s on a.csocode = s.cSOCode " +
            "left join Vendor v on b.cVenCode = v.cVenCode where a.MODetailsID = '" + id + "'";
        Dt = Gettablebysql(sql1);
        ph = "";
        Dt0 = new DataTable();
        if (Dt.Rows.Count > 0)
        {
            string sql3 = "select distinct cBatch from Rdrecords11 where iOMoDID = '" + Dt.Rows[0]["MODetailsID"] + "'";
            DataTable Dt3 = Gettablebysql(sql3);
            if (Dt3.Rows.Count > 0)
            {
                ph += Dt3.Rows[0]["cBatch"].ToString() + "/";
            }
        }
        if (ph != "")
        {
            ph = ph.Substring(0, ph.Length - 1);
        }
        if (!string.IsNullOrEmpty(id))
        {
            string sql0 = "SELECT t.outid, SUM(t.quantity) AS quantity, STUFF((SELECT DISTINCT ',' + p.cPersonName FROM T_In a2 LEFT JOIN [UFDATA_002_2025].[dbo].[Person] p ON a2.worker = p.cPersonCode WHERE a2.outid = t.outid FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS cPersonNames FROM T_In t where t.status = 0  and t.outtype = '委外' and t.outid ='" + id + "' GROUP BY t.outid; ";
            Dt0 = Gettablebysql2(sql0);
        }
    }
    public DataTable gett0()
    {
        return Dt0;
    }
    public DataTable gett()
    {
        return Dt;
    }
    public DataTable gett1()
    {
        return Dt1;
    }
    public string getph()
    {
        return ph;
    }
    public string GetUsername()
    {
        return username;
    }
    public string GetMainValue(string columnName)
    {
        return GetTableValue(Dt, columnName);
    }
    public string GetReceiveValue(string columnName)
    {
        return GetTableValue(Dt0, columnName);
    }
    private string GetTableValue(DataTable table, string columnName)
    {
        if (table == null || table.Rows.Count == 0 || !table.Columns.Contains(columnName))
        {
            return string.Empty;
        }

        return table.Rows[0][columnName].ToString();
    }
    public string getid()
    {
        return sid;
    }
}

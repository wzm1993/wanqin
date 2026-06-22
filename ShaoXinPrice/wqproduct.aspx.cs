using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class wqproduct : Page_Base
{
    string username;

    string num1 = "0";
    string num2 = "0";
    string num3 = "0";

    protected void Page_Load(object sender, EventArgs e)
    {
        var user = (string)Session["loginUser"];
        if (string.IsNullOrEmpty(user))
        {
            var response = base.Response;
            //response.Redirect("login.aspx", false);
        }
        username = user;
        string sql = "select * from mom_orderdetail where MoDId not in (select distinct productId from [DB_WanQing].[dbo].[T_Schedule] where status = 0 )";
        DataTable Dt = Gettablebysql(sql);
        num1 = Dt.Rows.Count.ToString();
        string sql2 = "select * from mom_orderdetail where MoDId in (select distinct productId from [DB_WanQing].[dbo].[T_Schedule] where status = 0 )";
        DataTable Dt2 = Gettablebysql(sql2);
        num2 = Dt2.Rows.Count.ToString();
        string sql3 = "select * from mom_orderdetail where MoDId in (select distinct productId from [DB_WanQing].[dbo].[T_Schedule] where status = 0 ) ";
        DataTable Dt3 = Gettablebysql(sql3);
        string sql4 = "select isnull(sum(reportNum1),0) as reportNum1,prodcutId from T_ReprotWork where  status = 0  group by prodcutId";
        DataTable Dt4 = Gettablebysql2(sql4);
        Dictionary<string, decimal> rlist = new Dictionary<string, decimal>();
        foreach (DataRow item in Dt4.Rows) {
            rlist["prodcutId"] = Convert.ToDecimal(item["reportNum1"].ToString());
        }
        int num3s = 0;
        foreach (DataRow item in Dt3.Rows)
        {
            decimal rnum = 0;
            if (rlist.TryGetValue(item["MoDId"].ToString(), out rnum)){
                if (Convert.ToDecimal(item["Qty"].ToString()) < rnum) {
                    num3s++;
                }
            }
        }
        num3 = num3s.ToString();
        //num3 = Dt3.Rows.Count.ToString();
    }
    public string GetUsername()
    {
        return username;
    }
    public DateTime GetDate()
    {
        return DateTime.Now;
    }
    public string GetNum1()
    {
        return num1;
    }
    public string GetNum2()
    {
        return num2;
    }
    public string GetNum3()
    {
        return num3;
    }
}
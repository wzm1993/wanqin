using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class WQSchedule : Page_Base
{
    DataTable Dt;
    DataTable Dt2;
    string gx;
    string gpnum;
    string mid;
    string username;
    string ph;
    string MaterialCode;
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
        mid = id;
        gx = "";
        gpnum = "GP" + id + "-001";
        ph = "";
        MaterialCode = "";
        string sql = "select '生产订单'as orderType,a.*,b.MoCode,b.CreateDate,c.cInvName from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode where MoDId = '"+id+"'";
        Dt = Gettablebysql(sql);
        if (Dt.Rows.Count > 0) {
            gx = Dt.Rows[0]["cInvName"].ToString();
        }
        //string[] plist1 = { "割料" };
        //string[] plist2 = { };
        //if (gx.Contains("割料"))
        //{
        //    gx = "割料";
        //}
        //else if(gx.Contains("碾扩"))
        //{
        //    gx = "碾扩";
        //}
        //else if(gx.Contains("套锻"))
        //{
        //    gx = "套锻";
        //}
        //else if (gx.Contains("单打"))
        //{
        //    gx = "单打";
        //}
        //else if (gx.Contains("锻造"))
        //{
        //    gx = "锻造";
        //}
        //else if (gx.Contains("控温冷却"))
        //{
        //    gx = "控温冷却";
        //}
        //else if (gx.Contains("抛丸"))
        //{
        //    gx = "抛丸";
        //}
        //else if (gx.Contains("粗车1"))
        //{
        //    gx = "粗车1";
        //}
        //else if (gx.Contains("粗车2"))
        //{
        //    gx = "粗车2";
        //}
        //else if (gx.Contains("正火"))
        //{
        //    gx = "正火";
        //}
        //else if (gx.Contains("等温正火"))
        //{
        //    gx = "等温正火";
        //}
        //else if (gx.Contains("球化退火"))
        //{
        //    gx = "球化退火";
        //}
        //else if (gx.Contains("调质"))
        //{
        //    gx = "调质";
        //}
        //else if (gx.Contains("黑色电泳"))
        //{
        //    gx = "黑色电泳";
        //}
        //else if (gx.Contains("粗精车1"))
        //{
        //    gx = "粗精车1";
        //}
        //else if (gx.Contains("粗精车2"))
        //{
        //    gx = "粗精车2";
        //}
        //else if (gx.Contains("磨加工"))
        //{
        //    gx = "磨加工";
        //}
        //else if (gx.Contains("精车1"))
        //{
        //    gx = "精车1";
        //}
        //else if (gx.Contains("精车2"))
        //{
        //    gx = "精车2";
        //}
        //else if (gx.Contains("淬火+回火"))
        //{
        //    gx = "淬火+回火";
        //}
        //else if (gx.Contains("全周倒角"))
        //{
        //    gx = "全周倒角";
        //}
        //else if (gx.Contains("钻孔"))
        //{
        //    gx = "钻孔";
        //}
        //else if (gx.Contains("钻孔2"))
        //{
        //    gx = "钻孔2";
        //}
        //else if (gx.Contains("铣面"))
        //{
        //    gx = "铣面";
        //}
        //else if (gx.Contains("拉花键"))
        //{
        //    gx = "拉花键";
        //}
        //else if (gx.Contains("硬车"))
        //{
        //    gx = "硬车";
        //}
        //else if (gx.Contains("成品车"))
        //{
        //    gx = "成品车";
        //}
        //else if (gx.Contains("精车3"))
        //{
        //    gx = "精车3";
        //}
        //else if (gx.Contains("精车4"))
        //{
        //    gx = "精车4";
        //}
        //else if (gx.Contains("铣槽"))
        //{
        //    gx = "铣槽";
        //}
        //else if (gx.Contains("激光打字"))
        //{
        //    gx = "激光打字";
        //}
        string sql2 = "select * from T_Schedule where status = 0 and productId ='"+ id + "' order by processCode desc";
        Dt2 = Gettablebysql2(sql2);
        if (Dt2.Rows.Count > 0)
        {
            string lastThreeChars = Dt2.Rows[0]["processCode"].ToString().Substring(Dt2.Rows[0]["processCode"].ToString().Length - 3);
            gpnum = "GP" + id + "-" + (int.Parse(lastThreeChars) + 1).ToString().PadLeft(3, '0');
        }
        else {
            gpnum = "GP" + id + "-" + (Dt2.Rows.Count + 1).ToString().PadLeft(3, '0');
        }
        
        string sql3 = "select cBatch from Rdrecords11 where iorderdid in (select SODID from mom_orderdetail where MoDId = '" + id+"')";
        DataTable Dt3 = Gettablebysql(sql3);
        if (Dt3.Rows.Count > 0) {
            ph = Dt3.Rows[0]["cBatch"].ToString();
        }

        string sql4 = "select a.*,b.cDefWareHouse from mom_moallocate a left join Inventory b on a.InvCode = b.cInvCode where a.MoDId = '" + id + "'";
        DataTable Dt4 = Gettablebysql(sql4);
        if (Dt4.Rows.Count > 0) {
            MaterialCode = Dt4.Rows[0]["InvCode"].ToString();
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
    public string getgx()
    {
        return gx;
    }
    public string getph()
    {
        return ph;
    }
    public string getgpnum()
    {
        return gpnum;
    }
    public string getid()
    {
        return mid;
    }
    public string GetUsername()
    {
        return username;
    }
    public string GetMaterialCode()
    {
        return MaterialCode;
    }
    public string GetOrderValue(string columnName)
    {
        if (Dt == null || Dt.Rows.Count == 0 || !Dt.Columns.Contains(columnName))
        {
            return string.Empty;
        }

        return Dt.Rows[0][columnName].ToString();
    }

}

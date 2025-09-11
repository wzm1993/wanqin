using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetReport2 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {

            string sql = "select MoDId,MoCode,InvName,InvCode,InvStd,convert(nvarchar(50),'') as heatNum,LEFT(CONVERT(VARCHAR, MakeDate, 120),10) as MakeDates,LEFT(CONVERT(VARCHAR, DueDate, 120),10) as DueDates,Qty,0.00 as hasdo,Qty as needdo from v_mom_orderdetail where invName like '%" + ""+"%'";
            DataTable Dt = Gettablebysql(sql);
            Dt.Columns["hasdo"].ReadOnly = false;
            Dt.Columns["needdo"].ReadOnly = false;
            Dt.Columns["heatNum"].ReadOnly = false;
            string sql2 = "select a.prodcutID,SUM(a.reportNum1) as reportNum1,b.heatNum from T_ReprotWork  a  left join T_Schedule b on a.scheduleID = b.id where a.status = 0 group by a.prodcutID,b.heatNum";
            DataTable Dt2 = Gettablebysql2(sql2);
            Dictionary<string, string> rlist = new Dictionary<string, string>();
            Dictionary<string, string> hlist = new Dictionary<string, string>();
            foreach (DataRow item in Dt2.Rows) {
                rlist[item["prodcutID"].ToString()] = item["reportNum1"].ToString();
                hlist[item["prodcutID"].ToString()] = item["heatNum"].ToString();
            }
            foreach (DataRow item in Dt.Rows)
            {
                string hasdo = "0";
                if (rlist.TryGetValue(item["MoDId"].ToString(), out hasdo)) {
                    item["hasdo"] = Convert.ToDecimal(hasdo);
                    item["needdo"] = Convert.ToDecimal(item["Qty"].ToString()) - Convert.ToDecimal(hasdo);
                }
                string hnum = "";
                if (hlist.TryGetValue(item["MoDId"].ToString(), out hnum))
                {
                    item["heatNum"] = hnum;
                }
            }
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            response.data = JsonConvert.SerializeObject(Dt, jsSettings);
            response.code = 0;
            response.msg = "获取成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
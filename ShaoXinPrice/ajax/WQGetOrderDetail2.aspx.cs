using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetOrderDetail2 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string scode = Request["scode"] == null ? "" : Request["scode"];
            if (scode != "")
            {
                scode = scode.Substring(2, scode.Length - 2);
                string sql2 = "select a.*,b.cInvName from OM_MOMaterials a left join Inventory b on a.cInvCode = b.cInvCode where a.MoDetailsID = '" + scode + "'";
                DataTable Dt2 = Gettablebysql(sql2);
                string sql3 = "select STRING_AGG(cBatch,',') as cBatch,sum(iQuantity) as iQuantity2 from rdrecords11 where iOMoDID = '" + scode + "'";
                DataTable Dt3 = Gettablebysql(sql3);
                //string sql = "select a.*,'" + Dt3.Rows[0]["cBatch"] + "' as batch,'" + Dt2.Rows[0]["iSendQTY"] + "' as iSendQTY,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1,b.dDate as modate,LEFT(CONVERT(VARCHAR, a.dStartDate, 120),10) as dStartDate,LEFT(CONVERT(VARCHAR, a.dArriveDate, 120),10) as dArriveDate," +
                //"a.iQuantity,s.cCusName,v.cVenName from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode " +
                //"left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode where a.MODetailsID = '" + scode + "'";
                string sql = "select a.*,'" + Dt3.Rows[0]["cBatch"] + "' as batch,'" + Dt3.Rows[0]["iQuantity"] + "' as iSendQTY,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1,b.dDate as modate,LEFT(CONVERT(VARCHAR, a.dStartDate, 120),10) as dStartDate,LEFT(CONVERT(VARCHAR, a.dArriveDate, 120),10) as dArriveDate," +
                "a.iQuantity,s.cCusName,v.cVenName from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode " +
                "left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode where a.MODetailsID = '" + scode + "'";
                DataTable Dt1 = Gettablebysql(sql);
                
                response.totalRow = Dt1.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                //Dt = getOnePageTable(Dt, page, limit);
                response.data = JsonConvert.SerializeObject(Dt1, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
                //string sql0 = "select * from T_Schedule where status = 0 and processCode = '" + scode + "'  ";
                //DataTable Dt = Gettablebysql2(sql0);
                //if (Dt.Rows.Count > 0)
                //{
                //    string sql3 = "select * from mom_moallocate where MoDId = '" + Dt.Rows[0]["productId"] + "'";
                //    DataTable Dt3 = Gettablebysql(sql3);
                //    string sql1 = "select a.*,b.MoCode," + Dt3.Rows[0]["Qty"] + " as Qty1," + Dt3.Rows[0]["IssQty"] + " as Qty2,LEFT(CONVERT(VARCHAR, a.MakeDate, 120),10) as MakeDates,LEFT(CONVERT(VARCHAR, a.StartDate, 120),10) as StartDates,LEFT(CONVERT(VARCHAR, a.DueDate, 120),10) as DueDates,LEFT(CONVERT(VARCHAR, b.CreateDate, 120),10) as CreateDate,c.cInvName,d.cDepName,s.cCusName,'" + scode + "' as processCode,'" + Dt.Rows[0]["worker"] + "' as worker from v_mom_orderdetail a " +
                //        "left join mom_order b on a.MoId = b.moid " +
                //        "left join Inventory c on a.InvCode = c.cInvCode " +
                //        "left join Department d on a.MDept = d.cDepCode " +
                //        "left join SO_SOMain s on a.SoCode = s.cSOCode  where a.MoDId = '" + Dt.Rows[0]["productId"] + "'";
                //    DataTable Dt1 = Gettablebysql(sql1);
                //    response.totalRow = Dt1.Rows.Count;
                //    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                //    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                //    //Dt = getOnePageTable(Dt, page, limit);
                //    response.data = JsonConvert.SerializeObject(Dt1, jsSettings);
                //    response.code = 0;
                //    response.msg = "获取成功";
                //}
                //else
                //{
                //    response.code = 1;
                //    response.msg = "获取失败";
                //}
            }
            else
            {
                response.code = 1;
                response.msg = "获取失败";
            }
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
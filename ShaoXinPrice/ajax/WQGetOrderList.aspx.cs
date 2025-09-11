using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetOrderList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
        MessageResponse response = new MessageResponse();
        try
        {
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string MoCode = Request["MoCode"] == null ? "" : Request["MoCode"];
            string SoCode = Request["SoCOde"] == null ? "" : Request["SoCOde"];
            string cInvName = Request["cInvName"] == null ? "" : Request["cInvName"];
            string cInvCode = Request["cInvCode"] == null ? "" : Request["cInvCode"];
            string customer = Request["customer"] == null ? "" : Request["customer"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            //未开始 材料出库 完工入库
            string sql0 = "select '未开始' as state,'生产订单'as orderType,a.MoSeq,a.SoCode,b.MoCode,c.cInvCode,c.cInvName,a.Free1,b.CreateDate as modate,a.StartDate,a.DueDate,a.Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark" +
                ",s.cCusName,convert(nvarchar(50),'') as cCusName2,a.MoDId,c.cInvName as cInvName2,0.00 as Qty3 from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  left join SO_SOMain s on a.SoCode = s.cSOCode ";
            sql0 += " where b.MoCode like '%" + MoCode+ "%' and c.cInvName like '%"+ cInvName + "%' and a.InvCode like '%"+ cInvCode + "%'  ";
            if (customer != "")
            {
                sql0 += " and s.cCusName like '%" + customer + "%' ";
            }
            if (SoCode != "")
            {
                sql0 += " and a.SoCode like '%" + SoCode + "%' ";
            }
            if (startDate != "") {
                sql0 += " and b.CreateDate >='" + startDate + "' ";
            }
            if (endDate != "")
            {
                sql0 += " and b.CreateDate <='" + endDate + "' ";
            }
            sql0 += " order by a.Moseq desc";
            //sortseq
            DataTable Dt = Gettablebysql(sql0);
            Dt.Columns["state"].ReadOnly = false;
            Dt.Columns["cInvName2"].ReadOnly = false;
            Dt.Columns["Qty3"].ReadOnly = false;
            Dt.Columns["Qty2"].ReadOnly = false;
            if (Dt.Rows.Count > 0)
            {
                foreach (DataRow item in Dt.Rows)
                {
                    string sql11 = "select * from T_Schedule where status = 0 and  productId ='" + item["MoDId"] + "'";
                    DataTable Dt11 = Gettablebysql2(sql11);
                    if (Dt11.Rows.Count > 0)
                    {
                        item["state"] = "材料出库";
                    }
                    string sql12 = "select isnull(sum(reportNum1),0) as reportNum1 from T_ReprotWork where  status = 0 and  prodcutId ='" + item["MoDId"] + "'";
                    DataTable Dt12 = Gettablebysql2(sql12);
                    if (Convert.ToDecimal(Dt12.Rows[0]["reportNum1"].ToString()) > 0)
                    {
                        item["state"] = "完工入库";
                        item["Qty2"] = Dt12.Rows[0]["reportNum1"];
                    }
                    if (item["MoSeq"].ToString() == "1")
                    {
                        item["cInvName2"] = "";
                        item["Qty3"] = 0;
                    }
                    else {
                        string sql13 = "select a.*,c.cInvName from v_mom_orderdetail a left join Inventory c on a.InvCode = c.cInvCode where a.MoCode ='" + item["MoCode"] + "' and a.MoSeq = '" + (Convert.ToDecimal(item["MoSeq"].ToString())+1)+"'";
                        DataTable Dt13 = Gettablebysql(sql13);
                        if (Dt13.Rows.Count > 0)
                        {
                            item["cInvName2"] = Dt13.Rows[0]["cInvName"];
                            string sql14 = "select isnull(sum(reportNum1),0) as reportNum1 from T_ReprotWork where  status = 0 and  prodcutId ='" + Dt13.Rows[0]["MoDId"] + "'";
                            DataTable Dt14 = Gettablebysql2(sql14);
                            if (Dt14.Rows.Count > 0)
                            {
                                item["Qty3"] = Dt14.Rows[0]["reportNum1"];
                            }
                        }
                        
                    }
                    
                }

            }
            // 未开始 材料出库 采购入库
            string sql1 = "select '未开始' as state,'委外订单' as orderType,0 as MoSeq,a.csocode as SoCode,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1 as Free1,b.dDate as modate,a.dStartDate as StartDate,a.dArriveDate as DueDate,a.iQuantity as Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark," +
                "s.cCusName,v.cVenName as cCusName2,a.MODetailsID as MoDId,convert(nvarchar(50),'') as cInvName2,0.00 as Qty3 from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode ";
            sql0 += " where b.cCode like '%" + MoCode + "%' and c.cInvName like '%" + cInvName + "%' and c.cInvCode like '%" + cInvCode + "%'  ";
            if (customer != "")
            {
                sql0 += " and v.cVenName like '%" + customer + "%' ";
            }
            if (SoCode != "")
            {
                sql0 += " and a.csocode like '%" + SoCode + "%' ";
            }
            if (startDate != "")
            {
                sql0 += " and b.dDate >='" + startDate + "' ";
            }
            if (endDate != "")
            {
                sql0 += " and b.dDate <='" + endDate + "' ";
            }
            DataTable Dt1 = Gettablebysql(sql1);
            Dt1.Columns["state"].ReadOnly = false;
            if (Dt1.Rows.Count > 0) {
                foreach (DataRow item in Dt1.Rows) {
                    string sql11 = "select * from RdRecords11 where comCode ='" +item["MoCode"] + "'";
                    DataTable Dt11 = Gettablebysql(sql11);
                    if (Dt11.Rows.Count > 0)
                    {
                        item["state"] = "材料出库";
                    }
                    string sql12 = "select * from RdRecords01 where cPOID ='" + item["MoCode"] + "'";
                    DataTable Dt12 = Gettablebysql(sql12);
                    if (Dt12.Rows.Count > 0)
                    {
                        item["state"] = "采购入库";
                    }
                    Dt.ImportRow(item);
                }
                
            }
            DataTable Dts = Dt.Clone();
            DataView dv = Dt.DefaultView;
            dv.Sort = " SoCode desc,MoSeq asc ";
            Dts = dv.ToTable();
            response.totalRow = Dts.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            Dts = getOnePageTable(Dts, page, limit);
            response.data = JsonConvert.SerializeObject(Dts, jsSettings);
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
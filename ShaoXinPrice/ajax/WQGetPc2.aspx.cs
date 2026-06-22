using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_WQGetPc2 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string sid = Request["sid"] == null ? "" : Request["sid"];
            string bomname = Request["bomname"] == null ? "" : Request["bomname"];
            string batch = Request["batch"] == null ? "" : Request["batch"];

            decimal sdq = 0;
            string sdq2 = "";
            string sdq3 = "";
            string productId = "";
            productId = sid;
            //if (!string.IsNullOrEmpty(sid))
            //{
            //    string sql = " select * from T_Schedule where status = 0 and id = '" + sid + "'";
            //    DataTable Dt = Gettablebysql2(sql);
            //    if (Dt.Rows.Count > 0)
            //    {
            //        productId = Dt.Rows[0]["productId"].ToString();
            //    }
            //}

            string sql00 = "select a.bomid,a.DInvCode,a.DInvName,b.InvCode,b.InvName,b.bomid as bomid2,0 as sort,0.00 as price1,0.00 as price2,GETDATE() as createDate from v_bom_detail a left join v_bom_head b on a.bomid = b.bomid";
            DataTable Dt00 = Gettablebysql(sql00);
            Dictionary<string, string> flist = new Dictionary<string, string>();
            foreach (DataRow item in Dt00.Rows)
            {
                string pp = "";
                if (!flist.TryGetValue(item["InvCode"].ToString(), out pp))
                {
                    //第一道-》第二道
                    flist[item["InvCode"].ToString()] = item["DInvCode"].ToString();
                }
            }

            string sql99 = "select '未开始' as state,'生产订单'as orderType,CAST(a.MoSeq AS decimal(10, 2)) as MoSeq,a.SoCode,a.SoDId as SODID,l.iQuantity as SONum,b.MoCode,c.cInvCode,c.cInvName,a.Free1,b.CreateDate as modate,a.StartDate,a.DueDate,a.Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark" +
                        ",s.cCusName,convert(nvarchar(50),'') as cCusName2,a.MoDId,c.cInvName as cInvName2,0.00 as Qty3,k.bomid,a.QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  left join SO_SOMain s on a.SoCode = s.cSOCode left join mom_orderdetail k on a.MoDId = k.MoDId left join SO_SODetails l on a.SoDId = l.iSOsID ";
            sql99 += " where a.SoDId in (select SoDId from v_mom_orderdetail where MoDId = '" + productId + "') ";
            sql99 += " union ";
            // 未开始 材料出库 采购入库
            sql99 += "select '未开始' as state,'委外订单' as orderType,0.00 as MoSeq,a.csocode as SoCode,a.SODID,l.iQuantity as SONum,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1 as Free1,b.dDate as modate,a.dStartDate as StartDate,a.dArriveDate as DueDate,a.iQuantity as Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark," +
                "s.cCusName,v.cVenName as cCusName2,a.MODetailsID as MoDId,convert(nvarchar(50),'') as cInvName2,0.00 as Qty3,a.bomid,isnull(k.iQuantity,0) as QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode left join SO_SODetails l on a.SODID = l.isosid " +
                "left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID  where b.cSource = '委外订单' and b.cBusType='委外加工' group by a.iOMoDID) as k on a.MODetailsID = k.iOMoDID ";
            sql99 += " where a.SODID in (select SoDId from v_mom_orderdetail where MoDId = '" + productId + "')  ";
            DataTable Dt99 = Gettablebysql(sql99);
            Dictionary<string, string> sbq = new Dictionary<string, string>();
            Dictionary<string, string> sbq1 = new Dictionary<string, string>();
            foreach (DataRow item in Dt99.Rows)
            {
                string pp2 = "";
                if (!sbq.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out pp2))
                {
                    sbq[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["MoDId"].ToString();
                    sbq1[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["cInvCode"].ToString() + "|" + item["Free1"].ToString();
                }
            }

            string sql88 = "select * from v_mom_orderdetail where MoDId = '" + productId + "'";
            DataTable Dt88 = Gettablebysql(sql88);
            if (Dt88.Rows.Count > 0)
            {
                string pp4 = "";
                if (flist.TryGetValue(Dt88.Rows[0]["InvCode"].ToString(), out pp4))
                {
                    string pp6 = "";
                    if (sbq.TryGetValue(Dt88.Rows[0]["SODID"].ToString() + "|" + pp4, out pp6))
                    {
                        sdq2 = pp6;
                    }
                    string pp7 = "";
                    if (sbq1.TryGetValue(Dt88.Rows[0]["SODID"].ToString() + "|" + pp4, out pp7))
                    {
                        sdq3 = pp7;
                    }
                }
            }
            string sql7777 = "select * from (SELECT sfc_proutingdetail.Description,Inventory.cInvCode, bas_part.free1, sfc_proutingdetail.OpSeq, " +
                "ROW_NUMBER() OVER(PARTITION BY Inventory.cInvCode, bas_part.free1 ORDER BY sfc_proutingdetail.OpSeq DESC) AS rn FROM sfc_proutingdetail " +
                "INNER JOIN sfc_prouting WITH(NOLOCK) ON sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId INNER JOIN sfc_proutingpart WITH(NOLOCK) ON sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId " +
                "INNER JOIN bas_part WITH(NOLOCK) ON sfc_proutingpart.PartId = bas_part.PartId INNER JOIN Inventory WITH(NOLOCK) ON bas_part.InvCode = Inventory.cInvCode WHERE sfc_prouting.Status = 3) as t " +
                "where rn = 1 and (cInvCode+'|'+free1) = '"+ sdq3 + "'";
            DataTable Dt7777 = Gettablebysql(sql7777);
            string bname = "";
            if (Dt7777.Rows.Count > 0) {
                bname = Dt7777.Rows[0]["Description"].ToString();
            }
            string sql8888 = "SELECT  isnull(SUM( COALESCE(a.reportNum1, 0) + COALESCE(a.reportNum4, 0) + COALESCE(a.reportNum5, 0) + COALESCE(a.reportNum6, 0) + COALESCE(a.reportNum7, 0) + COALESCE(a.reportNum8, 0) "+
                "+ COALESCE(a.reportNum9, 0) ),0) AS totalReportNum FROM T_ReprotWork a LEFT JOIN T_Schedule b ON a.scheduleID = b.id where a.status = 0 and b.status = 0 and a.prodcutID = '" + sdq2 + "' and a.batch = '" + batch + "' and b.bomName = '"+ bname + "';";
            DataTable Dt8888 = Gettablebysql2(sql8888);
            string sql9999 = "SELECT  isnull(SUM( COALESCE(a.reportNum1, 0) + COALESCE(a.reportNum4, 0) + COALESCE(a.reportNum5, 0) + COALESCE(a.reportNum6, 0) + COALESCE(a.reportNum7, 0) + COALESCE(a.reportNum8, 0) " +
                    "+ COALESCE(a.reportNum9, 0) ),0) AS totalReportNum FROM T_ReprotWork a LEFT JOIN T_Schedule b ON a.scheduleID = b.id  " +
                    "WHERE a.status = 0 and b.status = 0 AND a.prodcutId =  '" + sid + "' and a.batch = '" + batch + "'; ";
            DataTable Dt9999 = Gettablebysql2(sql9999);
            response.msg = sdq2+batch+ bname;
            response.code = 0;
            response.data = Convert.ToDecimal(Dt8888.Rows[0]["totalReportNum"].ToString()) - Convert.ToDecimal(Dt9999.Rows[0]["totalReportNum"].ToString());
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
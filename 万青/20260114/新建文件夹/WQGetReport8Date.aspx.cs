using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetReport8Date : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventoryCode = Request["inventoryCode"] == null ? "" : Request["inventoryCode"];
            string saleCode = Request["saleCode"] == null ? "" : Request["saleCode"];
            string productCode = Request["productCode"] == null ? "" : Request["productCode"];
            string bomName = Request["bomName"] == null ? "" : Request["bomName"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            if (startDate == "" && endDate == "")
            {
                startDate = Convert.ToDateTime("2000-01-01").ToShortDateString();
                endDate = DateTime.Now.ToShortDateString();
                //startDate = DateTime.Now.AddDays(-15).ToShortDateString();
                //endDate = DateTime.Now.AddDays(15).ToShortDateString();
            }
            if (startDate != "" && endDate == "")
            {
                endDate = DateTime.Now.ToShortDateString();
                //endDate = Convert.ToDateTime(startDate).AddDays(30).ToShortDateString();
            }
            if (startDate == "" && endDate != "")
            {
                startDate = Convert.ToDateTime("2000-01-01").ToShortDateString();
                //startDate = Convert.ToDateTime(endDate).AddDays(-30).ToShortDateString();
            }
            if (startDate != "" && endDate != "")
            {

            }
            //select a.MODetailsID from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join (select sfc_proutingdetail.Description,Inventory.cInvCode,bas_part.free1,OpSeq from sfc_proutingdetail inner join sfc_prouting with (nolock) on sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) m on a.cInvCode = m.cInvCode and a.cFree1=m.free1 where  a.csocode like '%" + saleCode + "%' and b.cCode like '%" + productCode + "%' and m.Description like '%" + bomName + "%' 
            //select a.MoDId from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join (select sfc_proutingdetail.Description,Inventory.cInvCode,bas_part.free1,OpSeq from sfc_proutingdetail inner join sfc_prouting with (nolock) on sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) m on a.InvCode = m.cInvCode and a.Free1=m.free1 where a.SoCode like '%" + saleCode + "%' and b.MoCode like '%" + productCode + "%' and m.Description like '%" + bomName + "%'
            //string sql0 = "select '生产订单'as orderType,CAST(a.MoSeq AS decimal(10, 2)) as MoSeq,a.SoCode,a.SoDId as SODID,l.iQuantity as SONum,b.MoCode,c.cInvCode,c.cInvName,a.Free1,b.CreateDate as modate,a.StartDate,a.DueDate,a.Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark" +
            //           ",s.cCusName,convert(nvarchar(50),'') as cCusName2,a.MoDId,c.cInvName as cInvName2,0.00 as Qty3,k.bomid,a.QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail,m.Description from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  left join SO_SOMain s on a.SoCode = s.cSOCode left join mom_orderdetail k on a.MoDId = k.MoDId " +
            //           "left join SO_SODetails l on a.SoDId = l.iSOsID left join (select sfc_proutingdetail.Description,Inventory.cInvCode,bas_part.free1,OpSeq from sfc_proutingdetail inner join sfc_prouting with (nolock) on sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) m on a.InvCode = m.cInvCode and a.Free1=m.free1 ";
            //sql0 += " where a.InvCode like '%" + inventoryCode + "%' and a.SoCode like '%" + saleCode + "%' and b.MoCode like '%" + productCode + "%' and m.Description like '%" + bomName + "%' ";
            //sql0 += " union ";
            //string sql1 = "select '委外订单' as orderType,0.00 as MoSeq,a.csocode as SoCode,a.SODID,l.iQuantity as SONum,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1 as Free1,b.dDate as modate,a.dStartDate as StartDate,a.dArriveDate as DueDate,a.iQuantity as Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark," +
            //            "s.cCusName,v.cVenName as cCusName2,a.MODetailsID as MoDId,convert(nvarchar(50),'') as cInvName2,0.00 as Qty3,a.bomid,isnull(k.iQuantity,0) as QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail,m.Description from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode " +
            //            "left join SO_SODetails l on a.SODID = l.isosid " +
            //            "left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID " +
            //            " where b.cSource = '委外订单' and b.cBusType='委外加工' group by a.iOMoDID) as k on a.MODetailsID = k.iOMoDID " +
            //            "left join (select sfc_proutingdetail.Description,Inventory.cInvCode,bas_part.free1,OpSeq from sfc_proutingdetail inner join sfc_prouting with (nolock) on sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) m on a.cInvCode = m.cInvCode and a.cFree1=m.free1 ";
            //sql1 += " where  c.cInvCode like '%" + inventoryCode + "%'  and a.csocode like '%" + saleCode + "%' and b.cCode like '%" + productCode + "%' and m.Description like '%" + bomName + "%' ";
            //sql0 += sql1;
            TimeSpan difference = Convert.ToDateTime(endDate) - Convert.ToDateTime(startDate);
            int daysDifference = difference.Days;
            string sqldt = "select distinct dDate from (select b.dDate from rdrecords01 a left join rdrecord01 b on a.ID = b.ID " +
                "where b.cSource = '委外订单' and b.cBusType='委外加工' and a.cInvCode like '%" + inventoryCode + "%' and b.dDate>= '" + startDate + "' and b.dDate <='" + endDate + "' and a.iOMoDID in (select a.MODetailsID from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join (select sfc_proutingdetail.Description,Inventory.cInvCode,bas_part.free1,OpSeq from sfc_proutingdetail inner join sfc_prouting with (nolock) on sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) m on a.cInvCode = m.cInvCode and a.cFree1=m.free1 where  a.csocode like '%" + saleCode + "%' and b.cCode like '%" + productCode + "%' and m.Description like '%" + bomName + "%' ) " +
                "union select a.reportDate as dDate from [DB_WanQing].[dbo].[T_ReprotWork] a left join [DB_WanQing].[dbo].[T_Schedule] b on a.scheduleID = b.id " +
                "where a.status = 0 and b.status = 0 and b.inventoryCode like '%" + inventoryCode + "%' and a.reportDate>= '" + startDate + "' and a.reportDate <='" + endDate + "' and a.prodcutId in (select a.MoDId from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join (select sfc_proutingdetail.Description,Inventory.cInvCode,bas_part.free1,OpSeq from sfc_proutingdetail inner join sfc_prouting with (nolock) on sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) m on a.InvCode = m.cInvCode and a.Free1=m.free1 where a.SoCode like '%" + saleCode + "%' and b.MoCode like '%" + productCode + "%' and m.Description like '%" + bomName + "%')) c  order by dDate asc";
            //string sqldt = "select distinct dDate from (select b.dDate from rdrecords01 a left join rdrecord01 b on a.ID = b.ID " +
            //    "where b.cSource = '委外订单' and b.cBusType='委外加工' and a.cInvCode like '%" + inventoryCode + "%' and b.dDate>= '" + startDate + "' and b.dDate <='" + endDate + "' " +
            //    "union select b.dDate from rdrecords10 a left join rdrecord10 b on a.ID = b.ID " +
            //    "where b.cSource = '生产订单' and a.cInvCode like '%" + inventoryCode + "%' and b.dDate>= '" + startDate + "' and b.dDate<='" + endDate + "' ) c order by dDate asc";
            //if (!string.IsNullOrEmpty(startDate))
            //{
            //    sqldt += " and b.dDate>= '" + startDate + "' ";
            //}
            //if (!string.IsNullOrEmpty(endDate))
            //{
            //    sqldt += " and b.dDate<='" + endDate + "' ";
            //}
            //sqldt += ") c order by dDate asc";
            DataTable Dtdt = Gettablebysql(sqldt);

            response.totalRow = Dtdt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            response.data = JsonConvert.SerializeObject(Dtdt, jsSettings);
            response.code = 0;
            //response.msg = "获取成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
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
        string sqlssss = "";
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
            string status = Request["status"] == null ? "0" : Request["status"];//0 未完工 1 完工
            string status2 = Request["status2"] == null ? "0" : Request["status2"];//0 未完工 1 完工
            string status3 = Request["status3"] == null ? "0" : Request["status3"];
            string dep = Request["dep"] == null ? "" : Request["dep"];
            string bomname = Request["bomname"] == null ? "" : Request["bomname"];
            Dictionary<string, string> alllist = new Dictionary<string, string>();
            string sql00 = "select a.bomid,a.DInvCode,a.DInvName,b.InvCode,b.InvName,b.bomid as bomid2,0 as sort,0.00 as price1,0.00 as price2,GETDATE() as createDate from v_bom_detail a left join v_bom_head b on a.bomid = b.bomid";
            DataTable Dt00 = Gettablebysql(sql00);
            Dictionary<string, string> flist = new Dictionary<string, string>();
            Dictionary<string, string> zlist = new Dictionary<string, string>();
            //Dictionary<string, string> flist2 = new Dictionary<string, string>();
            //Dictionary<string, string> zlist2 = new Dictionary<string, string>();
            //bom上下级关系
            foreach (DataRow item in Dt00.Rows)
            {
                string pp = "";
                if (!flist.TryGetValue(item["InvCode"].ToString(), out pp))
                {
                    //第一道-》第二道
                    flist[item["InvCode"].ToString()] = item["DInvCode"].ToString();
                }
                string pp2 = "";
                if (!zlist.TryGetValue(item["DInvCode"].ToString(), out pp2))
                {
                    //第二道-》第一道
                    zlist[item["DInvCode"].ToString()] = item["InvCode"].ToString();
                }
                //string pp3 = "";
                //if (!flist2.TryGetValue(item["bomid2"].ToString(), out pp3))
                //{
                //    //第一道-》第二道
                //    flist2[item["bomid2"].ToString()] = item["bomid"].ToString();
                //}
                //string pp4 = "";
                //if (!zlist2.TryGetValue(item["bomid"].ToString(), out pp4))
                //{
                //    //第二道-》第一道
                //    zlist2[item["bomid"].ToString()] = item["bomid2"].ToString();
                //}

            }
            Dictionary<string, string> wclist = new Dictionary<string, string>();
            Dictionary<string, string> wrlist = new Dictionary<string, string>();
            Dictionary<string, string> sclist = new Dictionary<string, string>();
            Dictionary<string, string> srlist = new Dictionary<string, string>();
            //委外出库
            string sqlwc = "select sum(iQuantity) as iQuantity,a.ipesodid from rdrecords11 a left join rdrecord11 b on a.ID = b.ID where b.cSource = '委外订单' group by a.ipesodid";
            DataTable Dtwc = Gettablebysql(sqlwc);
            //委外入库
            string sqlwr = "select sum(iQuantity) as iQuantity,a.iOMoDID,c.cInvCode,c.cInvName from rdrecords01 a left join rdrecord01 b on a.ID = b.ID left join Inventory c on a.cInvCode = c.cInvCode where b.cSource = '委外订单' and b.cBusType='委外加工' group by a.iOMoDID,c.cInvCode,c.cInvName";
            DataTable Dtwr = Gettablebysql(sqlwr);
            //生产出库
            string sqlsc = "select sum(iQuantity) as iQuantity,a.cmocode,a.imoseq from rdrecords11 a left join rdrecord11 b on a.ID = b.ID where b.cSource = '生产订单' group by a.cmocode,a.imoseq";
            DataTable Dtsc = Gettablebysql(sqlsc);
            //生产入库
            string sqlsr = "select QualifiedInQty,MoDId,SoDId from v_mom_orderdetail where QualifiedInQty > 0";
            DataTable Dtsr = Gettablebysql(sqlsr);
            foreach (DataRow item in Dtwc.Rows)
            {
                string pp = "";
                if (!wclist.TryGetValue(item["ipesodid"].ToString(), out pp))
                {
                    wclist[item["ipesodid"].ToString()] = item["iQuantity"].ToString();
                }
            }
            foreach (DataRow item in Dtwr.Rows)
            {
                string pp = "";
                if (!wrlist.TryGetValue(item["iOMoDID"].ToString(), out pp))
                {
                    wrlist[item["iOMoDID"].ToString()] = item["iQuantity"].ToString();
                }
            }
            foreach (DataRow item in Dtsc.Rows)
            {
                string pp = "";
                if (!sclist.TryGetValue(item["cmocode"].ToString() + item["imoseq"].ToString(), out pp))
                {
                    sclist[item["cmocode"].ToString() + item["imoseq"].ToString()] = item["iQuantity"].ToString();
                }
            }
            foreach (DataRow item in Dtsr.Rows)
            {
                string pp = "";
                if (!srlist.TryGetValue(item["MoDId"].ToString(), out pp))
                {
                    srlist[item["MoDId"].ToString()] = item["QualifiedInQty"].ToString();
                }
            }

            //工序具体小工序
            string sqlxgx = "select (cInvCode+free1) as cInvCode,STRING_AGG(Description,'-') AS Description from (select sfc_proutingdetail.Description,Inventory.cInvCode,bas_part.free1,OpSeq from sfc_proutingdetail inner join sfc_prouting with (nolock) on sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) as d GROUP BY cInvCode+free1";
            DataTable Dtxgx = Gettablebysql(sqlxgx);
            Dictionary<string, string> bomlist = new Dictionary<string, string>();
            foreach (DataRow item in Dtxgx.Rows)
            {
                string pp = "";
                if (!bomlist.TryGetValue(item["cInvCode"].ToString(), out pp))
                {
                    bomlist[item["cInvCode"].ToString()] = item["Description"].ToString();
                }
            }
            if (dep == "委外")
            {
                //未开始 材料出库 完工入库
                string sql999 = "select '未开始' as state,'生产订单'as orderType,CAST(a.MoSeq AS decimal(10, 2)) as MoSeq,a.SoCode,a.SoDId as SODID,l.iQuantity as SONum,b.MoCode,c.cInvCode,c.cInvName,a.Free1,b.CreateDate as modate,a.StartDate,a.DueDate,a.Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark" +
                    ",s.cCusName,convert(nvarchar(50),'') as cCusName2,a.MoDId,c.cInvName as cInvName2,0.00 as Qty3,k.bomid,a.QualifiedInQty from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  left join SO_SOMain s on a.SoCode = s.cSOCode left join mom_orderdetail k on a.MoDId = k.MoDId left join SO_SODetails l on a.SoDId = l.iSOsID ";
                sql999 += " where b.MoCode like '%" + MoCode + "%' and c.cInvName like '%" + cInvName + "%' and a.InvCode like '%" + cInvCode + "%'  ";
                if (customer != "")
                {
                    sql999 += " and s.cCusName like '%" + customer + "%' ";
                }
                if (SoCode != "")
                {
                    sql999 += " and a.SoCode like '%" + SoCode + "%' ";
                }
                if (startDate != "")
                {
                    sql999 += " and b.CreateDate >='" + startDate + "' ";
                }
                if (endDate != "")
                {
                    sql999 += " and b.CreateDate <='" + endDate + "' ";
                }
                //sql0 += " order by a.Moseq desc";
                if (status == "0")
                {
                    sql999 += " and a.SoDId  in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                }
                if (status == "1")
                {
                    sql999 += " and a.SoDId in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                }
                sql999 += " union ";
                // 未开始 材料出库 采购入库
                string sql1000 = "select '未开始' as state,'委外订单' as orderType,0.00 as MoSeq,a.csocode as SoCode,a.SODID,l.iQuantity as SONum,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1 as Free1,b.dDate as modate,a.dStartDate as StartDate,a.dArriveDate as DueDate,a.iQuantity as Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark," +
                    "s.cCusName,v.cVenName as cCusName2,a.MODetailsID as MoDId,convert(nvarchar(50),'') as cInvName2,0.00 as Qty3,a.bomid,isnull(k.iQuantity,0) as QualifiedInQty from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode left join SO_SODetails l on a.SODID = l.isosid " +
                    "left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID  where b.cSource = '委外订单' and b.cBusType='委外加工' group by a.iOMoDID) as k on a.MODetailsID = k.iOMoDID ";
                sql1000 += " where b.cCode like '%" + MoCode + "%' and c.cInvName like '%" + cInvName + "%' and c.cInvCode like '%" + cInvCode + "%'  ";
                if (customer != "")
                {
                    sql1000 += " and (v.cVenName like '%" + customer + "%' or s.cCusName like '%" + customer + "%' ) ";
                }
                if (SoCode != "")
                {
                    sql1000 += " and a.csocode like '%" + SoCode + "%' ";
                }
                if (startDate != "")
                {
                    sql1000 += " and b.dDate >='" + startDate + "' ";
                }
                if (endDate != "")
                {
                    sql1000 += " and b.dDate <='" + endDate + "' ";
                }
                if (status == "0")
                {
                    sql1000 += " and a.SODID in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                    //sql1000 += " and a.MODetailsID in (select MODetailsID from OM_MODetails a left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID where b.cSource='委外订单' and b.cBusType='委外加工' group by a.iOMoDID) b on a.MODetailsID = b.iOMoDID left join Inventory c on a.cInvCode = c.cInvCode where c.cInvName = '全检' and b.iQuantity < a.iQuantity ) ";
                }
                if (status == "1")
                {
                    sql1000 += " and a.SODID in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                    //sql1000 += " and a.MODetailsID in (select MODetailsID from OM_MODetails a left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID where b.cSource='委外订单' and b.cBusType='委外加工' group by a.iOMoDID) b on a.MODetailsID = b.iOMoDID left join Inventory c on a.cInvCode = c.cInvCode where c.cInvName = '全检' and b.iQuantity >= a.iQuantity ) ";
                }
                sql999 += sql1000;
                //sqlssss = sql0;
                DataTable Dt999 = Gettablebysql(sql999);
                Dictionary<string, string> sbi = new Dictionary<string, string>();
                Dictionary<string, string> sbq = new Dictionary<string, string>();
                foreach (DataRow item in Dt999.Rows)
                {
                    string pp = "";
                    if (!sbi.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out pp))
                    {
                        sbi[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["cInvCode"].ToString() + item["cInvName"].ToString();
                    }
                    string pp2 = "";
                    if (!sbq.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out pp2))
                    {
                        sbq[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["QualifiedInQty"].ToString();
                    }
                }
                // 未开始 材料出库 采购入库
                string sql1 = "select '未开始' as state,'委外订单' as orderType,0 as MoSeq,a.csocode as SoCode,a.SODID,l.iQuantity as SONum,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1 as Free1,b.dDate as modate,a.dStartDate as StartDate,a.dArriveDate as DueDate,a.iQuantity as Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark," +
                    "s.cCusName,v.cVenName as cCusName2,a.MODetailsID as MoDId,convert(nvarchar(50),'') as cInvName2,0.00 as Qty3,CONVERT(VARCHAR(500),'') as bomdetail from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode left join SO_SODetails l on a.SODID = l.isosid ";
                sql1 += " where b.cCode like '%" + MoCode + "%' and c.cInvName like '%" + cInvName + "%' and c.cInvCode like '%" + cInvCode + "%'  ";
                if (customer != "")
                {
                    sql1 += " and v.cVenName like '%" + customer + "%' ";
                }
                if (SoCode != "")
                {
                    sql1 += " and a.csocode like '%" + SoCode + "%' ";
                }
                if (startDate != "")
                {
                    sql1 += " and b.dDate >='" + startDate + "' ";
                }
                if (endDate != "")
                {
                    sql1 += " and b.dDate <='" + endDate + "' ";
                }
                if (status == "0")
                {
                    sql1 += " and a.SODID in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                    //sql1 += " and a.MODetailsID in (select MODetailsID from OM_MODetails a left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID where b.cSource='委外订单' and b.cBusType='委外加工' group by a.iOMoDID) b on a.MODetailsID = b.iOMoDID left join Inventory c on a.cInvCode = c.cInvCode where c.cInvName = '全检' and b.iQuantity < a.iQuantity ) ";
                }
                if (status == "1")
                {
                    sql1 += " and a.SODID in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                    //sql1 += " and a.MODetailsID in (select MODetailsID from OM_MODetails a left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID where b.cSource='委外订单' and b.cBusType='委外加工' group by a.iOMoDID) b on a.MODetailsID = b.iOMoDID left join Inventory c on a.cInvCode = c.cInvCode where c.cInvName = '全检' and b.iQuantity >= a.iQuantity ) ";
                }
                DataTable Dt1 = Gettablebysql(sql1);
                Dt1.Columns["state"].ReadOnly = false;
                Dt1.Columns["cInvName2"].ReadOnly = false;
                Dt1.Columns["Qty3"].ReadOnly = false;
                Dt1.Columns["Qty2"].ReadOnly = false;
                Dt1.Columns["MoSeq"].ReadOnly = false;
                Dt1.Columns["bomdetail"].ReadOnly = false;
                List<DataRow> rowsToDelete = new List<DataRow>();
                if (Dt1.Rows.Count > 0)
                {
                    foreach (DataRow item in Dt1.Rows)
                    {
                        string bb = "";
                        if (flist.TryGetValue(item["cInvCode"].ToString(), out bb))
                        {
                            //如果有子集
                            string cc = "0";
                            if (alllist.TryGetValue(item["SODID"].ToString() + "|" + bb, out cc))
                            {
                                item["MoSeq"] = (Convert.ToInt32(cc) - 1).ToString();
                            }
                            else
                            {
                                item["MoSeq"] = "9999";
                            }
                        }
                        string pp = "";
                        if (wclist.TryGetValue(item["MoDId"].ToString(), out pp))
                        {
                            item["state"] = "材料出库";
                        }
                        string pp2 = "";
                        if (wrlist.TryGetValue(item["MoDId"].ToString(), out pp2))
                        {
                            item["state"] = "采购入库";
                            item["Qty2"] = pp2;
                        }
                        string pp4 = "";
                        if (flist.TryGetValue(item["cInvCode"].ToString(), out pp4))
                        {
                            string pp5 = "";
                            if (sbi.TryGetValue(item["SODID"].ToString() + "|" + pp4, out pp5))
                            {
                                item["cInvName2"] = pp5;
                            }
                            else
                            {
                                item["cInvName2"] = "";
                                if (status2 == "1")
                                {
                                    rowsToDelete.Add(item);
                                }
                            }
                            string pp6 = "";
                            if (sbq.TryGetValue(item["SODID"].ToString() + "|" + pp4, out pp6))
                            {
                                item["Qty3"] = pp6;
                                if (status2 == "0")
                                {
                                    if (Convert.ToDecimal(pp6) <= 0)
                                    {
                                        rowsToDelete.Add(item);
                                    }
                                }
                                else if (status2 == "1")
                                {
                                    if (Convert.ToDecimal(pp6) > 0)
                                    {
                                        rowsToDelete.Add(item);
                                    }
                                }
                            }
                        }
                        else
                        {
                            item["cInvName2"] = "";
                            item["Qty3"] = 0;
                            if (status2 == "1")
                            {
                                rowsToDelete.Add(item);
                            }
                        }
                        string bm = "";
                        if (bomlist.TryGetValue(item["cInvCode"].ToString() + item["Free1"].ToString(), out bm))
                        {
                            item["bomdetail"] = bm;
                        }
                        //string sql11 = "select * from RdRecords11 where comCode ='" + item["MoCode"] + "'";
                        //DataTable Dt11 = Gettablebysql(sql11);
                        //if (Dt11.Rows.Count > 0)
                        //{
                        //    item["state"] = "材料出库";
                        //}
                        //string sql12 = "select isnull(sum(iQuantity),0) as iQuantity from RdRecords01 where cPOID ='" + item["MoCode"] + "'";
                        //DataTable Dt12 = Gettablebysql(sql12);
                        //if (Convert.ToDecimal(Dt12.Rows[0]["iQuantity"].ToString()) > 0)
                        //{
                        //    item["state"] = "采购入库";
                        //    item["Qty2"] = Dt12.Rows[0]["iQuantity"];
                        //}
                        //Dt.ImportRow(item);
                    }

                }
                foreach (DataRow row in rowsToDelete)
                {
                    row.Delete();
                }
                Dt1.AcceptChanges();
                //Dt1.Select(" bomdetail like '%" + bomname + "%' ");
                //response.totalRow = Dt1.Rows.Count;
                //JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                //jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                //Dt1 = getOnePageTable(Dt1, page, limit);
                //response.data = JsonConvert.SerializeObject(Dt1, jsSettings);
                //response.code = 0;
                //response.msg = "获取成功";


                DataTable Dts = Dt1.Clone();
                DataView dv = Dt1.DefaultView;
                dv.Sort = " SODID desc,MoSeq asc ";
                dv.RowFilter = " bomdetail like '%" + bomname + "%' ";
                Dts = dv.ToTable();
                response.totalRow = Dts.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                Dts = getOnePageTable(Dts, page, limit);
                response.data = JsonConvert.SerializeObject(Dts, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
            }
            else
            {
                if (dep == "")
                {
                    //未开始 材料出库 完工入库
                    string sql0 = "select '未开始' as state,'生产订单'as orderType,CAST(a.MoSeq AS decimal(10, 2)) as MoSeq,a.SoCode,a.SoDId as SODID,l.iQuantity as SONum,b.MoCode,c.cInvCode,c.cInvName,a.Free1,b.CreateDate as modate,a.StartDate,a.DueDate,a.Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark" +
                        ",s.cCusName,convert(nvarchar(50),'') as cCusName2,a.MoDId,c.cInvName as cInvName2,0.00 as Qty3,k.bomid,a.QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  left join SO_SOMain s on a.SoCode = s.cSOCode left join mom_orderdetail k on a.MoDId = k.MoDId left join SO_SODetails l on a.SoDId = l.iSOsID ";
                    sql0 += " where b.MoCode like '%" + MoCode + "%' and c.cInvName like '%" + cInvName + "%' and a.InvCode like '%" + cInvCode + "%' ";
                    if (customer != "")
                    {
                        sql0 += " and s.cCusName like '%" + customer + "%' ";
                    }
                    if (SoCode != "")
                    {
                        sql0 += " and a.SoCode like '%" + SoCode + "%' ";
                    }
                    if (startDate != "")
                    {
                        sql0 += " and b.CreateDate >='" + startDate + "' ";
                    }
                    if (endDate != "")
                    {
                        sql0 += " and b.CreateDate <='" + endDate + "' ";
                    }
                    if (status == "0")
                    {
                        sql0 += " and a.SoDId  in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                    }
                    if (status == "1")
                    {
                        sql0 += " and a.SoDId in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                    }
                    //if (status == "0") {
                    //    sql0 += " and b.MoCode in (select MoCode from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                    //}
                    //if (status == "1")
                    //{
                    //    sql0 += " and b.MoCode in (select MoCode from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                    //}
                    //sql0 += " order by a.Moseq desc";

                    sql0 += " union ";
                    // 未开始 材料出库 采购入库
                    string sql1 = "select '未开始' as state,'委外订单' as orderType,0.00 as MoSeq,a.csocode as SoCode,a.SODID,l.iQuantity as SONum,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1 as Free1,b.dDate as modate,a.dStartDate as StartDate,a.dArriveDate as DueDate,a.iQuantity as Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark," +
                        "s.cCusName,v.cVenName as cCusName2,a.MODetailsID as MoDId,convert(nvarchar(50),'') as cInvName2,0.00 as Qty3,a.bomid,isnull(k.iQuantity,0) as QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode left join SO_SODetails l on a.SODID = l.isosid " +
                        "left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID  where b.cSource = '委外订单' and b.cBusType='委外加工' group by a.iOMoDID) as k on a.MODetailsID = k.iOMoDID ";
                    sql1 += " where b.cCode like '%" + MoCode + "%' and c.cInvName like '%" + cInvName + "%' and c.cInvCode like '%" + cInvCode + "%'  ";
                    if (customer != "")
                    {
                        sql1 += " and (v.cVenName like '%" + customer + "%' or s.cCusName like '%" + customer + "%' ) ";
                    }
                    if (SoCode != "")
                    {
                        sql1 += " and a.csocode like '%" + SoCode + "%' ";
                    }
                    if (startDate != "")
                    {
                        sql1 += " and b.dDate >='" + startDate + "' ";
                    }
                    if (endDate != "")
                    {
                        sql1 += " and b.dDate <='" + endDate + "' ";
                    }
                    if (status == "0")
                    {
                        sql1 += " and a.SODID in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                        //sql1 += " and a.MODetailsID not in (select MODetailsID from OM_MODetails a left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID where b.cSource='委外订单' and b.cBusType='委外加工' group by a.iOMoDID) b on a.MODetailsID = b.iOMoDID left join Inventory c on a.cInvCode = c.cInvCode where c.cInvName = '全检' and b.iQuantity < a.iQuantity ) ";
                    }
                    if (status == "1")
                    {
                        sql1 += " and a.SODID in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                        //sql1 += " and a.MODetailsID in (select MODetailsID from OM_MODetails a left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID where b.cSource='委外订单' and b.cBusType='委外加工' group by a.iOMoDID) b on a.MODetailsID = b.iOMoDID left join Inventory c on a.cInvCode = c.cInvCode where c.cInvName = '全检' and b.iQuantity >= a.iQuantity ) ";
                    }
                    sql0 += sql1;
                    //sqlssss = sql0;
                    DataTable Dt1 = Gettablebysql(sql0);
                    
                    Dt1.Columns["state"].ReadOnly = false;
                    Dt1.Columns["cInvName2"].ReadOnly = false;
                    Dt1.Columns["Qty3"].ReadOnly = false;
                    Dt1.Columns["Qty2"].ReadOnly = false;
                    Dt1.Columns["MoSeq"].ReadOnly = false;
                    Dt1.Columns["bomdetail"].ReadOnly = false;
                    Dictionary<string, string> sbi = new Dictionary<string, string>();
                    Dictionary<string, string> sbq = new Dictionary<string, string>();
                    foreach (DataRow item in Dt1.Rows)
                    {
                        string pp = "";
                        if (!sbi.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out pp))
                        {
                            sbi[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["cInvCode"].ToString() + item["cInvName"].ToString();
                        }
                        string pp2 = "";
                        if (!sbq.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out pp2))
                        {
                            sbq[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["QualifiedInQty"].ToString();
                        }
                    }
                    List<DataRow> rowsToDelete = new List<DataRow>();
                    if (Dt1.Rows.Count > 0)
                    {
                        foreach (DataRow item in Dt1.Rows)
                        {
                            string bm = "";
                            if (bomlist.TryGetValue(item["cInvCode"].ToString() + item["Free1"].ToString(), out bm))
                            {
                                item["bomdetail"] = bm;
                            }
                            if (item["orderType"].ToString() == "生产订单")
                            {
                                //MoCodeMoSeqMoDId
                                string aa = "";
                                if (!alllist.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out aa))
                                {
                                    alllist[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["MoSeq"].ToString();
                                }
                                //判断是否材料出库
                                string pp = "";
                                if (sclist.TryGetValue(item["MoCode"].ToString() + item["MoSeq"].ToString(), out pp))
                                {
                                    item["state"] = "材料出库";
                                }
                                //判断是否产成品入库
                                string pp2 = "";
                                if (srlist.TryGetValue(item["MoDId"].ToString(), out pp2))
                                {
                                    item["state"] = "完工入库";
                                    item["Qty2"] = pp2;
                                }
                                //上一道工序的bomid   上一道工序的name  上一道工序的报工量
                                string pp4 = "";
                                if (flist.TryGetValue(item["cInvCode"].ToString(), out pp4))
                                {
                                    string pp5 = "";
                                    if (sbi.TryGetValue(item["SODID"].ToString() + "|" + pp4, out pp5))
                                    {
                                        item["cInvName2"] = pp5;
                                    }
                                    else
                                    {
                                        item["cInvName2"] = "";
                                        if (status2 == "1")
                                        {
                                            rowsToDelete.Add(item);
                                        }
                                    }
                                    string pp6 = "";
                                    if (sbq.TryGetValue(item["SODID"].ToString() + "|" + pp4, out pp6))
                                    {
                                        item["Qty3"] = pp6;
                                        if (status2 == "0")
                                        {
                                            if (Convert.ToDecimal(pp6) <= 0)
                                            {
                                                rowsToDelete.Add(item);
                                            }
                                        }
                                        else if (status2 == "1")
                                        {
                                            if (Convert.ToDecimal(pp6) > 0)
                                            {
                                                rowsToDelete.Add(item);
                                            }
                                        }

                                    }
                                }
                                else
                                {
                                    item["cInvName2"] = "";
                                    item["Qty3"] = 0;
                                    if (status2 == "1")
                                    {
                                        rowsToDelete.Add(item);
                                    }
                                }
                                //if (item["MoSeq"].ToString() == "1")
                                //{
                                //    item["cInvName2"] = "";
                                //    item["Qty3"] = 0;
                                //}
                            }
                            if (item["orderType"].ToString() == "委外订单")
                            {
                                //MoDId
                                string bb = "";
                                if (flist.TryGetValue(item["cInvCode"].ToString(), out bb))
                                {
                                    //如果有子集,就取子集的上一集
                                    string cc = "0";
                                    if (alllist.TryGetValue(item["SODID"].ToString() + "|" + bb, out cc))
                                    {
                                        item["MoSeq"] = (Convert.ToDouble(cc) - 0.1).ToString();
                                    }
                                    else
                                    {
                                        //没有就排最前面
                                        item["MoSeq"] = "9999";
                                    }
                                }
                                //判断是否材料出库
                                string pp = "";
                                if (wclist.TryGetValue(item["MoDId"].ToString(), out pp))
                                {
                                    item["state"] = "材料出库";
                                }
                                //判断是否采购入库
                                string pp2 = "";
                                if (wrlist.TryGetValue(item["MoDId"].ToString(), out pp2))
                                {
                                    item["state"] = "采购入库";
                                    item["Qty2"] = pp2;
                                }
                                //判断有没有上一道工序
                                string pp4 = "";
                                if (flist.TryGetValue(item["cInvCode"].ToString(), out pp4))
                                {
                                    string pp5 = "";
                                    if (sbi.TryGetValue(item["SODID"].ToString() + "|" + pp4, out pp5))
                                    {
                                        item["cInvName2"] = pp5;
                                    }
                                    else
                                    {
                                        item["cInvName2"] = "";
                                        if (status2 == "1")
                                        {
                                            rowsToDelete.Add(item);
                                        }
                                    }
                                    string pp6 = "";
                                    if (sbq.TryGetValue(item["SODID"].ToString() + "|" + pp4, out pp6))
                                    {
                                        item["Qty3"] = pp6;
                                        if (status2 == "0")
                                        {
                                            if (Convert.ToDecimal(pp6) <= 0)
                                            {
                                                rowsToDelete.Add(item);
                                            }
                                        }
                                        else if (status2 == "1")
                                        {
                                            if (Convert.ToDecimal(pp6) > 0)
                                            {
                                                rowsToDelete.Add(item);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    item["cInvName2"] = "";
                                    item["Qty3"] = 0;
                                    if (status2 == "1")
                                    {
                                        rowsToDelete.Add(item);
                                    }
                                }
                            }
                            //string bb = "";
                            //if (flist.TryGetValue(item["cInvCode"].ToString(), out bb))
                            //{
                            //    //如果有子集
                            //    string cc = "0";
                            //    if (alllist.TryGetValue(item["SODID"].ToString() + "|" + bb, out cc))
                            //    {
                            //        item["MoSeq"] = (Convert.ToInt32(cc) - 1).ToString();
                            //    }
                            //    else
                            //    {
                            //        item["MoSeq"] = "9999";
                            //    }
                            //}
                            //string sql11 = "select * from RdRecords11 where comCode ='" + item["MoCode"] + "'";
                            //DataTable Dt11 = Gettablebysql(sql11);
                            //if (Dt11.Rows.Count > 0)
                            //{
                            //    item["state"] = "材料出库";
                            //}
                            //string sql12 = "select isnull(sum(iQuantity),0) as iQuantity from RdRecords01 where cPOID ='" + item["MoCode"] + "'";
                            //DataTable Dt12 = Gettablebysql(sql12);
                            //if (Convert.ToDecimal(Dt12.Rows[0]["iQuantity"].ToString()) > 0)
                            //{
                            //    item["state"] = "采购入库";
                            //    item["Qty2"] = Dt12.Rows[0]["iQuantity"];
                            //}
                            //Dt.ImportRow(item);
                        }

                    }
                    foreach (DataRow row in rowsToDelete)
                    {
                        row.Delete();
                    }
                    Dt1.AcceptChanges();
                    //Dt1.Select(" bomdetail like '%"+bomname+"%' ");
                    
                    DataTable Dts = Dt1.Clone();
                    DataView dv = Dt1.DefaultView;
                    dv.Sort = " SODID desc,MoSeq asc ";
                    if (status3 == "1")
                    {
                        dv.RowFilter=" Qty2 < Qty ";
                    }
                    if (status3 == "2")
                    {
                        dv.RowFilter = " Qty2 = Qty ";
                    }
                    if (status3 == "3")
                    {
                        dv.RowFilter = " Qty2 > Qty ";
                    }
                    dv.RowFilter = " bomdetail like '%" + bomname + "%' ";
                    Dts = dv.ToTable();

                    
                    response.totalRow = Dts.Rows.Count;
                    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    Dts = getOnePageTable(Dts, page, limit);
                    response.data = JsonConvert.SerializeObject(Dts, jsSettings);
                    response.code = 0;
                    response.msg = "获取成功";
                }
                else
                {
                    //未开始 材料出库 完工入库
                    string sql999 = "select '未开始' as state,'生产订单'as orderType,CAST(a.MoSeq AS decimal(10, 2)) as MoSeq,a.SoCode,a.SoDId as SODID,l.iQuantity as SONum,b.MoCode,c.cInvCode,c.cInvName,a.Free1,b.CreateDate as modate,a.StartDate,a.DueDate,a.Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark" +
                        ",s.cCusName,convert(nvarchar(50),'') as cCusName2,a.MoDId,c.cInvName as cInvName2,0.00 as Qty3,k.bomid,a.QualifiedInQty from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  left join SO_SOMain s on a.SoCode = s.cSOCode left join mom_orderdetail k on a.MoDId = k.MoDId left join SO_SODetails l on a.SoDId = l.iSOsID ";
                    sql999 += " where b.MoCode like '%" + MoCode + "%' and c.cInvName like '%" + cInvName + "%' and a.InvCode like '%" + cInvCode + "%'  ";
                    if (customer != "")
                    {
                        sql999 += " and s.cCusName like '%" + customer + "%' ";
                    }
                    if (SoCode != "")
                    {
                        sql999 += " and a.SoCode like '%" + SoCode + "%' ";
                    }
                    if (startDate != "")
                    {
                        sql999 += " and b.CreateDate >='" + startDate + "' ";
                    }
                    if (endDate != "")
                    {
                        sql999 += " and b.CreateDate <='" + endDate + "' ";
                    }
                    //sql0 += " order by a.Moseq desc";
                    if (status == "0")
                    {
                        sql999 += " and a.SoDId  in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                    }
                    if (status == "1")
                    {
                        sql999 += " and a.SoDId in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                    }
                    //if (status == "0")
                    //{
                    //    sql999 += " and b.MoCode in (select MoCode from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                    //}
                    //if (status == "1")
                    //{
                    //    sql999 += " and b.MoCode in (select MoCode from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                    //}
                    sql999 += " union ";
                    // 未开始 材料出库 采购入库
                    string sql1000 = "select '未开始' as state,'委外订单' as orderType,0.00 as MoSeq,a.csocode as SoCode,a.SODID,l.iQuantity as SONum,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1 as Free1,b.dDate as modate,a.dStartDate as StartDate,a.dArriveDate as DueDate,a.iQuantity as Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark," +
                        "s.cCusName,v.cVenName as cCusName2,a.MODetailsID as MoDId,convert(nvarchar(50),'') as cInvName2,0.00 as Qty3,a.bomid,isnull(k.iQuantity,0) as QualifiedInQty from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode left join SO_SODetails l on a.SODID = l.isosid " +
                        "left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID  where b.cSource = '委外订单' and b.cBusType='委外加工' group by a.iOMoDID) as k on a.MODetailsID = k.iOMoDID ";
                    sql1000 += " where b.cCode like '%" + MoCode + "%' and c.cInvName like '%" + cInvName + "%' and c.cInvCode like '%" + cInvCode + "%'  ";
                    if (customer != "")
                    {
                        sql1000 += " and (v.cVenName like '%" + customer + "%' or s.cCusName like '%" + customer + "%' ) ";
                    }
                    if (SoCode != "")
                    {
                        sql1000 += " and a.csocode like '%" + SoCode + "%' ";
                    }
                    if (startDate != "")
                    {
                        sql1000 += " and b.dDate >='" + startDate + "' ";
                    }
                    if (endDate != "")
                    {
                        sql1000 += " and b.dDate <='" + endDate + "' ";
                    }

                    if (status == "0")
                    {
                        sql1000 += " and a.SODID in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                        //sql1000 += " and a.MODetailsID in (select MODetailsID from OM_MODetails a left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID where b.cSource='委外订单' and b.cBusType='委外加工' group by a.iOMoDID) b on a.MODetailsID = b.iOMoDID left join Inventory c on a.cInvCode = c.cInvCode where c.cInvName = '全检' and b.iQuantity < a.iQuantity ) ";
                    }
                    if (status == "1")
                    {
                        sql1000 += " and a.SODID in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                        //sql1000 += " and a.MODetailsID in (select MODetailsID from OM_MODetails a left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID where b.cSource='委外订单' and b.cBusType='委外加工' group by a.iOMoDID) b on a.MODetailsID = b.iOMoDID left join Inventory c on a.cInvCode = c.cInvCode where c.cInvName = '全检' and b.iQuantity >= a.iQuantity ) ";
                    }
                    sql999 += sql1000;
                    //sqlssss = sql0;
                    DataTable Dt999 = Gettablebysql(sql999);
                    Dictionary<string, string> sbi = new Dictionary<string, string>();
                    Dictionary<string, string> sbq = new Dictionary<string, string>();
                    foreach (DataRow item in Dt999.Rows)
                    {
                        string pp = "";
                        if (!sbi.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out pp))
                        {
                            sbi[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["cInvCode"].ToString() + item["cInvName"].ToString();
                        }
                        string pp2 = "";
                        if (!sbq.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out pp2))
                        {
                            sbq[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["QualifiedInQty"].ToString();
                        }
                    }

                    //未开始 材料出库 完工入库
                    string sql0 = "select '未开始' as state,'生产订单'as orderType,a.MoSeq,a.SoCode,a.SoDId as SODID,l.iQuantity as SONum,b.MoCode,c.cInvCode,c.cInvName,a.Free1,b.CreateDate as modate,a.StartDate,a.DueDate,a.Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark" +
                        ",s.cCusName,convert(nvarchar(50),'') as cCusName2,a.MoDId,c.cInvName as cInvName2,0.00 as Qty3,CONVERT(VARCHAR(500),'') as bomdetail from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  left join SO_SOMain s on a.SoCode = s.cSOCode left join SO_SODetails l on a.SoDId = l.iSOsID ";
                    sql0 += " where b.MoCode like '%" + MoCode + "%' and c.cInvName like '%" + cInvName + "%' and a.InvCode like '%" + cInvCode + "%' and a.DeptName like '%" + dep + "%' ";
                    if (customer != "")
                    {
                        sql0 += " and s.cCusName like '%" + customer + "%' ";
                    }
                    if (SoCode != "")
                    {
                        sql0 += " and a.SoCode like '%" + SoCode + "%' ";
                    }
                    if (startDate != "")
                    {
                        sql0 += " and b.CreateDate >='" + startDate + "' ";
                    }
                    if (endDate != "")
                    {
                        sql0 += " and b.CreateDate <='" + endDate + "' ";
                    }
                    if (status == "0")
                    {
                        sql0 += " and a.SoDId  in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                    }
                    if (status == "1")
                    {
                        sql0 += " and a.SoDId in (select SoDId from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                    }
                    //if (status == "0")
                    //{
                    //    sql0 += " and b.MoCode in (select MoCode from v_mom_orderdetail where InvName = '全检' and QualifiedInQty < Qty) ";
                    //}
                    //if (status == "1")
                    //{
                    //    sql0 += " and b.MoCode in (select MoCode from v_mom_orderdetail where InvName = '全检' and QualifiedInQty >= Qty) ";
                    //}
                    sql0 += " order by a.Moseq desc";

                    //sortseq
                    DataTable Dt = Gettablebysql(sql0);
                    Dt.Columns["state"].ReadOnly = false;
                    Dt.Columns["cInvName2"].ReadOnly = false;
                    Dt.Columns["Qty3"].ReadOnly = false;
                    Dt.Columns["Qty2"].ReadOnly = false;
                    Dt.Columns["bomdetail"].ReadOnly = false;
                    List<DataRow> rowsToDelete = new List<DataRow>();
                    if (Dt.Rows.Count > 0)
                    {
                        foreach (DataRow item in Dt.Rows)
                        {
                            string bm = "";
                            if (bomlist.TryGetValue(item["cInvCode"].ToString() + item["Free1"].ToString(), out bm))
                            {
                                item["bomdetail"] = bm;
                            }
                            string aa = "";
                            if (!alllist.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out aa))
                            {
                                alllist[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["MoSeq"].ToString();
                            }
                            string pp = "";
                            if (sclist.TryGetValue(item["MoCode"].ToString() + item["MoSeq"].ToString(), out pp))
                            {
                                item["state"] = "材料出库";
                            }
                            string pp2 = "";
                            if (srlist.TryGetValue(item["MoDId"].ToString(), out pp2))
                            {
                                item["state"] = "完工入库";
                                item["Qty2"] = pp2;
                            }
                            string pp4 = "";
                            if (flist.TryGetValue(item["cInvCode"].ToString(), out pp4))
                            {
                                string pp5 = "";
                                if (sbi.TryGetValue(item["SODID"].ToString() + "|" + pp4, out pp5))
                                {
                                    item["cInvName2"] = pp5;
                                }
                                else
                                {
                                    item["cInvName2"] = "";
                                    if (status2 == "1")
                                    {
                                        rowsToDelete.Add(item);
                                    }
                                }
                                string pp6 = "";
                                if (sbq.TryGetValue(item["SODID"].ToString() + "|" + pp4, out pp6))
                                {
                                    item["Qty3"] = pp6;
                                    if (status2 == "0")
                                    {
                                        if (Convert.ToDecimal(pp6) <= 0)
                                        {
                                            rowsToDelete.Add(item);
                                        }
                                    }
                                    else if (status2 == "1")
                                    {
                                        if (Convert.ToDecimal(pp6) > 0)
                                        {
                                            rowsToDelete.Add(item);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                item["cInvName2"] = "";
                                item["Qty3"] = 0;
                                if (status2 == "1")
                                {
                                    rowsToDelete.Add(item);
                                }
                            }
                            //string sql11 = "select * from T_Schedule where status = 0 and  productId ='" + item["MoDId"] + "'";
                            //DataTable Dt11 = Gettablebysql2(sql11);
                            //if (Dt11.Rows.Count > 0)
                            //{
                            //    item["state"] = "材料出库";
                            //}
                            //string sql12 = "select isnull(sum(reportNum1),0) as reportNum1 from T_ReprotWork where  status = 0 and  prodcutId ='" + item["MoDId"] + "'";
                            //DataTable Dt12 = Gettablebysql2(sql12);
                            //if (Convert.ToDecimal(Dt12.Rows[0]["reportNum1"].ToString()) > 0)
                            //{
                            //    item["state"] = "完工入库";
                            //    item["Qty2"] = Dt12.Rows[0]["reportNum1"];
                            //}
                            //if (item["MoSeq"].ToString() == "1")
                            //{
                            //    item["cInvName2"] = "";
                            //    item["Qty3"] = 0;
                            //}
                            //else
                            //{
                            //    string sql13 = "select a.*,c.cInvName from v_mom_orderdetail a left join Inventory c on a.InvCode = c.cInvCode where a.MoCode ='" + item["MoCode"] + "' and a.MoSeq = '" + (Convert.ToDecimal(item["MoSeq"].ToString()) + 1) + "'";
                            //    DataTable Dt13 = Gettablebysql(sql13);
                            //    if (Dt13.Rows.Count > 0)
                            //    {
                            //        item["cInvName2"] = Dt13.Rows[0]["cInvName"];
                            //        string sql14 = "select isnull(sum(reportNum1),0) as reportNum1 from T_ReprotWork where  status = 0 and  prodcutId ='" + Dt13.Rows[0]["MoDId"] + "'";
                            //        DataTable Dt14 = Gettablebysql2(sql14);
                            //        //if (Dt14.Rows.Count > 0)
                            //        if (Convert.ToDecimal(Dt14.Rows[0]["reportNum1"].ToString()) > 0)
                            //        {
                            //            item["Qty3"] = Dt14.Rows[0]["reportNum1"];
                            //        }
                            //    }

                            //}

                        }

                    }
                    foreach (DataRow row in rowsToDelete)
                    {
                        row.Delete();
                    }
                    Dt.AcceptChanges();
                    //Dt.Select(" bomdetail like '%" + bomname + "%' ");
                    DataTable Dts = Dt.Clone();
                    DataView dv = Dt.DefaultView;
                    dv.Sort = " SODID desc,MoSeq asc ";
                    dv.RowFilter = " bomdetail like '%" + bomname + "%' ";
                    Dts = dv.ToTable();
                    response.totalRow = Dts.Rows.Count;
                    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    Dts = getOnePageTable(Dts, page, limit);
                    response.data = JsonConvert.SerializeObject(Dts, jsSettings);
                    response.code = 0;
                    response.msg = "获取成功";
                }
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
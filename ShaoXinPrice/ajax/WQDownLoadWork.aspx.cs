using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Net;
using System.Net.Http;
using System.Collections;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
public partial class ajax_WQDownLoadWork : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            response.msg = "文件下载成功";
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet1");
            #region 获取数据
            string inventoryCode = Request["inventoryCode"] == null ? "" : Request["inventoryCode"];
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
            TimeSpan difference = Convert.ToDateTime(endDate) - Convert.ToDateTime(startDate);
            int daysDifference = difference.Days;
            Dictionary<string, string> alllist = new Dictionary<string, string>();
            string sql00 = "select a.bomid,a.DInvCode,a.DInvName,b.InvCode,b.InvName,b.bomid as bomid2,0 as sort,0.00 as price1,0.00 as price2,GETDATE() as createDate from v_bom_detail a left join v_bom_head b on a.bomid = b.bomid";
            DataTable Dt00 = Gettablebysql(sql00);
            Dictionary<string, string> flist = new Dictionary<string, string>();
            Dictionary<string, string> zlist = new Dictionary<string, string>();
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
            }

            //string sqldt = "select distinct dDate from (select b.dDate from rdrecords01 a left join rdrecord01 b on a.ID = b.ID " +
            //    "where b.cSource = '委外订单' and b.cBusType='委外加工' and a.cInvCode like '%" + inventoryCode + "%' and b.dDate>= '" + startDate + "' and b.dDate <='" + endDate + "' " +
            //    "union select b.dDate from rdrecords10 a left join rdrecord10 b on a.ID = b.ID " +
            //    "where b.cSource = '生产订单' and a.cInvCode like '%" + inventoryCode + "%' and b.dDate>= '" + startDate + "' and b.dDate <='" + endDate + "') c order by dDate asc";
            string sqldt = "select distinct dDate from (select b.dDate from rdrecords01 a left join rdrecord01 b on a.ID = b.ID " +
                "where b.cSource = '委外订单' and b.cBusType='委外加工' and a.cInvCode like '%" + inventoryCode + "%' and b.dDate>= '" + startDate + "' and b.dDate <='" + endDate + "' " +
                "union select a.reportDate as dDate from [DB_WanQing].[dbo].[T_ReprotWork] a left join [DB_WanQing].[dbo].[T_Schedule] b on a.scheduleID = b.id " +
                "where a.status = 0 and b.status = 0 and b.inventoryCode like '%" + inventoryCode + "%' and a.reportDate>= '" + startDate + "' and a.reportDate <='" + endDate + "') c order by dDate asc";
            DataTable Dtdt = Gettablebysql(sqldt);
            List<string> dlist = new List<string>();
            foreach (DataRow item in Dtdt.Rows)
            {
                DateTime stringdate = Convert.ToDateTime(item["dDate"].ToString());
                string strdate = stringdate.Year + "-" + stringdate.Month + "-" + stringdate.Day;
                dlist.Add(strdate);

            }
            Dictionary<string, string> wrlist = new Dictionary<string, string>();
            Dictionary<string, string> srlist = new Dictionary<string, string>();

            Dictionary<string, string> datelist = new Dictionary<string, string>();
            //委外入库 按天
            string sqlwr = "select sum(iQuantity) as iQuantity,a.iOMoDID,b.dDate from rdrecords01 a " +
                "left join rdrecord01 b on a.ID = b.ID " +
                "left join Inventory c on a.cInvCode = c.cInvCode " +
                "where b.cSource = '委外订单' and b.cBusType='委外加工' and a.cInvCode like '%" + inventoryCode + "%' and b.dDate>= '" + startDate + "' and b.dDate <='" + endDate + "' group by a.iOMoDID,c.cInvCode,c.cInvName,b.dDate";
            DataTable Dtwr = Gettablebysql(sqlwr);
            //生产入库 按天
            //string sqlsr = "select sum(a.iQuantity) as iQuantity,a.cmocode,CAST(a.imoseq AS decimal(10, 2)) as imoseq,b.dDate from rdrecords10 a " +
            //    "left join rdrecord10 b on a.ID = b.ID " +
            //    "where b.cSource = '生产订单' and a.cInvCode like '%" + inventoryCode + "%' and b.dDate>= '" + startDate + "' and b.dDate <='" + endDate + "' group by a.cmocode,a.imoseq,b.dDate";
            string sqlsr = "select sum(a.reportNum1+a.reportNum4+a.reportNum5+a.reportNum6+a.reportNum7+a.reportNum8) as iQuantity,a.prodcutID,a.reportDate,b.bomName from T_ReprotWork a left join T_Schedule b on a.scheduleID = b.id where a.status = 0 and b.status = 0 group by a.prodcutID,a.reportDate,b.bomName";
            DataTable Dtsr = Gettablebysql2(sqlsr);
            foreach (DataRow item in Dtwr.Rows)
            {
                DateTime stringdate = Convert.ToDateTime(item["dDate"].ToString());
                string strdate = stringdate.Year + "-" + stringdate.Month + "-" + stringdate.Day;
                string pp = "";
                if (!wrlist.TryGetValue(item["iOMoDID"].ToString() + strdate, out pp))
                {
                    wrlist[item["iOMoDID"].ToString() + strdate] = item["iQuantity"].ToString();
                }
            }
            foreach (DataRow item in Dtsr.Rows)
            {
                //DateTime stringdate = Convert.ToDateTime(item["dDate"].ToString());
                //string strdate = stringdate.Year + "-" + stringdate.Month + "-" + stringdate.Day;

                //string pp = "";
                //if (!srlist.TryGetValue(item["cmocode"].ToString() + item["imoseq"].ToString() + strdate, out pp))
                //{
                //    srlist[item["cmocode"].ToString() + item["imoseq"].ToString() + strdate] = item["iQuantity"].ToString();
                //    //response.msg += item["cmocode"].ToString() + item["imoseq"].ToString() + strdate;
                //}
                DateTime stringdate = Convert.ToDateTime(item["reportDate"].ToString());
                string strdate = stringdate.Year + "-" + stringdate.Month + "-" + stringdate.Day;

                string pp = "";
                if (!srlist.TryGetValue(item["prodcutID"].ToString() + item["bomName"].ToString() + strdate, out pp))
                {
                    srlist[item["prodcutID"].ToString() + item["bomName"].ToString() + strdate] = item["iQuantity"].ToString();
                    //response.msg += item["cmocode"].ToString() + item["imoseq"].ToString() + strdate;
                }
            }
            //response.msg += "-------------------------------";
            string sql0 = "select '生产订单'as orderType,CAST(a.MoSeq AS decimal(10, 2)) as MoSeq,a.SoCode,a.SoDId as SODID,l.iQuantity as SONum,b.MoCode,c.cInvCode,c.cInvName,a.Free1,b.CreateDate as modate,a.StartDate,a.DueDate,a.Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark" +
                        ",s.cCusName,convert(nvarchar(50),'') as cCusName2,a.MoDId,c.cInvName as cInvName2,0.00 as Qty3,k.bomid,a.QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail,m.Description from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  left join SO_SOMain s on a.SoCode = s.cSOCode left join mom_orderdetail k on a.MoDId = k.MoDId " +
                        "left join SO_SODetails l on a.SoDId = l.iSOsID left join (select sfc_proutingdetail.Description,Inventory.cInvCode,bas_part.free1,OpSeq from sfc_proutingdetail inner join sfc_prouting with (nolock) on sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) m on a.InvCode = m.cInvCode and a.Free1=m.free1 ";
            sql0 += " where a.InvCode like '%" + inventoryCode + "%' ";
            sql0 += " union ";
            string sql1 = "select '委外订单' as orderType,0.00 as MoSeq,a.csocode as SoCode,a.SODID,l.iQuantity as SONum,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1 as Free1,b.dDate as modate,a.dStartDate as StartDate,a.dArriveDate as DueDate,a.iQuantity as Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark," +
                        "s.cCusName,v.cVenName as cCusName2,a.MODetailsID as MoDId,convert(nvarchar(50),'') as cInvName2,0.00 as Qty3,a.bomid,isnull(k.iQuantity,0) as QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail,m.Description from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode " +
                        "left join SO_SODetails l on a.SODID = l.isosid " +
                        "left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID " +
                        " where b.cSource = '委外订单' and b.cBusType='委外加工' group by a.iOMoDID) as k on a.MODetailsID = k.iOMoDID " +
                        "left join (select sfc_proutingdetail.Description,Inventory.cInvCode,bas_part.free1,OpSeq from sfc_proutingdetail inner join sfc_prouting with (nolock) on sfc_proutingdetail.PRoutingId = sfc_prouting.PRoutingId inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) m on a.cInvCode = m.cInvCode and a.cFree1=m.free1 ";
            sql1 += " where  c.cInvCode like '%" + inventoryCode + "%'  ";
            sql0 += sql1;
            DataTable Dt = Gettablebysql(sql0);
            Dt.Columns.Add("QuantitySum", typeof(string));
            Dt.Columns["QuantitySum"].ReadOnly = false;
            Dt.Columns["MoSeq"].ReadOnly = false;
            if (Dt.Rows.Count > 0)
            {
                if (dlist.Count > 0)
                {
                    foreach (DataRow item in Dt.Rows)
                    {
                        decimal iquantitysum = 0;
                        for (var i = 0; i < dlist.Count; i++)
                        {
                            if (!Dt.Columns.Contains(dlist[i]))
                            {
                                Dt.Columns.Add(dlist[i], typeof(string));
                                Dt.Columns[dlist[i]].ReadOnly = false;
                            }

                            if (item["ordertype"].ToString() == "生产订单")
                            {

                                string pp1 = "";
                                if (srlist.TryGetValue(item["MoDId"].ToString() + item["Description"].ToString() + dlist[i], out pp1))
                                {

                                    item[dlist[i]] = TrimEndZero(Convert.ToDecimal(pp1));
                                    iquantitysum += Convert.ToDecimal(pp1);
                                }
                                //if (srlist.TryGetValue(item["MoCode"].ToString() + item["MoSeq"].ToString() + dlist[i], out pp1))
                                //{

                                //    item[dlist[i]] = TrimEndZero(Convert.ToDecimal(pp1));
                                //    iquantitysum += Convert.ToDecimal(pp1);
                                //}
                            }
                            if (item["orderType"].ToString() == "委外订单")
                            {
                                string pp1 = "";
                                if (srlist.TryGetValue(item["MoDId"].ToString() + dlist[i], out pp1))
                                {
                                    item[dlist[i]] = TrimEndZero(Convert.ToDecimal(pp1));
                                    iquantitysum += Convert.ToDecimal(pp1);
                                }
                            }
                        }
                        item["QuantitySum"] = TrimEndZero(iquantitysum);
                    }

                }
                else
                {
                    foreach (DataRow item in Dt.Rows)
                    {
                        item["QuantitySum"] = "0";
                        if (item["orderType"].ToString() == "生产订单")
                        {

                        }
                        if (item["orderType"].ToString() == "委外订单")
                        {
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
                                    item["MoSeq"] = "9999";
                                }
                            }
                        }
                    }
                }
            }
            DataTable Dts = Dt.Clone();
            DataView dv = Dt.DefaultView;
            dv.Sort = " SODID desc,MoSeq asc ";
            Dts = dv.ToTable();
            #endregion
            int rownum = 1;
            IRow row0 = sheet.CreateRow(0);
            ICell cells = row0.CreateCell(0);
            cells.SetCellValue("存货编号");
            ICell cells2 = row0.CreateCell(1);
            cells2.SetCellValue("销售订单号");
            ICell cells3 = row0.CreateCell(2);
            cells3.SetCellValue("生产订单号");
            ICell cells4 = row0.CreateCell(3);
            cells4.SetCellValue("生产类型");
            ICell cells5 = row0.CreateCell(4);
            cells5.SetCellValue("订单数量");
            ICell cells6 = row0.CreateCell(5);
            cells6.SetCellValue("生产数量");
            ICell cells7 = row0.CreateCell(6);
            cells7.SetCellValue("生产工序");
            ICell cells8 = row0.CreateCell(7);
            cells8.SetCellValue("详细工序");
            ICell cells9 = row0.CreateCell(8);
            cells9.SetCellValue("合计");
            for (var i = 0; i < dlist.Count; i++) {
                ICell cells10 = row0.CreateCell(9+i);
                cells10.SetCellValue(dlist[i]);
            }
            foreach (DataRow item in Dts.Rows)
            {
                IRow row = sheet.CreateRow(rownum);
                ICell cell = row.CreateCell(0);
                cell.SetCellValue(item["cInvCode"].ToString());
                ICell cell2 = row.CreateCell(1);
                cell2.SetCellValue(item["SoCode"].ToString());
                ICell cell3 = row.CreateCell(2);
                cell3.SetCellValue(item["MoCode"].ToString());
                ICell cell4 = row.CreateCell(3);
                cell4.SetCellValue(item["orderType"].ToString());
                ICell cell5 = row.CreateCell(4);
                cell5.SetCellValue(item["SONum"].ToString());
                ICell cell6 = row.CreateCell(5);
                cell6.SetCellValue(item["Qty"].ToString());
                ICell cell7 = row.CreateCell(6);
                cell7.SetCellValue(item["cInvName"].ToString());
                ICell cell8 = row.CreateCell(7);
                cell8.SetCellValue(item["Description"].ToString());
                ICell cell9 = row.CreateCell(8);
                cell9.SetCellValue(item["QuantitySum"].ToString());
                for (var i = 0; i < dlist.Count; i++)
                {
                    ICell cells10 = row.CreateCell(9 + i);
                    cells10.SetCellValue(item[dlist[i]].ToString());
                }
                //cell6.SetCellValue(DateTime.Now.Year+"/"+DateTime.Now.Month + "/"+ DateTime.Now.Day );
                rownum++;
            }
            string fname = "工作日报表" + DateTime.Now.ToLongDateString() + ".xlsx";
            string relativePath = "images\\" + fname;
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            using (FileStream stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(stream);
            }
            workbook.Close();
            response.msg = fname;

        }
        catch (Exception ex)
        {
            response.msg = "文件下载失败" + ex.ToString();
            response.code = 1;
        }

        ResponseWriteJson(response);
    }
    public static string TrimEndZero(decimal num)
    {
        if (num == 0) return "0";
        decimal floorNumber;
        if (num < 0)
        {
            floorNumber = Math.Ceiling(num);
        }
        else
        {
            floorNumber = Math.Floor(num);
        }
        var diff = num - floorNumber;
        if (diff == 0)
        {
            return num.ToString("#");
        }
        else
        {
            return num.ToString().TrimEnd('0');
        }
    }
}
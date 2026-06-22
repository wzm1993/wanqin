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

public partial class ajax_WQDownLoadReportWork : Page_Base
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
            string id = Request["id"] == null ? "" : Request["id"];
            string inventoryname = Request["inventoryname"] == null ? "" : Request["inventoryname"];
            string inventoryCode = Request["inventoryCode"] == null ? "" : Request["inventoryCode"];
            string productcode = Request["productcode"] == null ? "" : Request["productcode"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            string dep = Request["dep"] == null ? "" : Request["dep"];
            string cx = Request["cx"] == null ? "" : Request["cx"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string sql0 = "SELECT a.*,b.productCode,b.processCode,b.inventoryCode,b.inventoryName,b.heatNum,b.needNum,b.worker,b.bomName,b.processdate FROM T_ReprotWork a left join T_Schedule b on a.scheduleID = b.id where a.status = 0 and b.status = 0 ";
            if (!string.IsNullOrEmpty(id))
            {
                sql0 += " and scheduleID = '" + id + "' ";
            }
            if (!string.IsNullOrEmpty(inventoryname))
            {
                sql0 += " and inventoryName like '%" + inventoryname + "%' ";
            }
            if (!string.IsNullOrEmpty(cx))
            {
                sql0 += " and b.cx like '%" + cx + "%' ";
            }
            if (!string.IsNullOrEmpty(dep))
            {
                sql0 += " and a.worker in (select a.cPersonName from [UFDATA_002_2025].[dbo].Person a left join [UFDATA_002_2025].[dbo].Department b on a.cDepCode = b.cDepCode where b.cDepName = '" + dep + "') ";
            }
            if (!string.IsNullOrEmpty(inventoryCode))
            {
                sql0 += " and (inventoryCode like '%" + inventoryCode + "%' or inventoryName like '%" + inventoryCode + "%') ";
            }
            if (!string.IsNullOrEmpty(productcode))
            {
                sql0 += " and productcode like '%" + productcode + "%' ";
            }
            if (!string.IsNullOrEmpty(processCode))
            {
                sql0 += " and processCode like '%" + processCode + "%' ";
            }
            if (!string.IsNullOrEmpty(worker))
            {
                sql0 += " and a.worker like '%" + worker + "%' ";
            }
            if (!string.IsNullOrEmpty(startDate))
            {
                sql0 += " and reportDate >= '" + startDate + "' ";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                sql0 += " and reportDate <= '" + endDate + "' ";
            }
            DataTable Dt = Gettablebysql2(sql0);
            Dt.Columns["uid"].ReadOnly = false;
            Dt.Columns["uid2"].ReadOnly = false;
            Dt.Columns["uid3"].ReadOnly = false;
            string sql2 = "select ID,cCode from RdRecord10";
            DataTable Dt2 = Gettablebysql(sql2);
            Dictionary<string, string> clist = new Dictionary<string, string>();
            foreach (DataRow item in Dt2.Rows)
            {
                clist[item["ID"].ToString()] = item["cCode"].ToString();
            }
            foreach (DataRow item in Dt.Rows)
            {
                string ccode = "";
                string ccode2 = "";
                string ccode3 = "";
                if (clist.TryGetValue(item["uid"].ToString(), out ccode))
                {
                    item["uid"] = ccode;
                }
                else
                {
                    item["uid"] = "";
                }

                if (clist.TryGetValue(item["uid2"].ToString(), out ccode2))
                {
                    item["uid2"] = ccode2;
                }
                else
                {
                    item["uid2"] = "";
                }

                if (clist.TryGetValue(item["uid3"].ToString(), out ccode3))
                {
                    item["uid3"] = ccode3;
                }
                else
                {
                    item["uid3"] = "";
                }
            }
            #endregion
            int rownum = 1;
            IRow row0 = sheet.CreateRow(0);
            ICell cells = row0.CreateCell(0);
            cells.SetCellValue("工票号");
            ICell cells2 = row0.CreateCell(1);
            cells2.SetCellValue("工票日期");
            ICell cells3 = row0.CreateCell(2);
            cells3.SetCellValue("生产订单号");
            ICell cells4 = row0.CreateCell(3);
            cells4.SetCellValue("产品编号");
            ICell cells5 = row0.CreateCell(4);
            cells5.SetCellValue("产品名称");
            ICell cells6 = row0.CreateCell(5);
            cells6.SetCellValue("小工序");
            ICell cells7 = row0.CreateCell(6);
            cells7.SetCellValue("报工人");
            ICell cells8 = row0.CreateCell(7);
            cells8.SetCellValue("合格数量");
            ICell cells9 = row0.CreateCell(8);
            cells9.SetCellValue("责废数量");
            ICell cells10 = row0.CreateCell(9);
            cells10.SetCellValue("锻废数量");
            ICell cells11 = row0.CreateCell(10);
            cells11.SetCellValue("上工序废数量");
            ICell cells12 = row0.CreateCell(11);
            cells12.SetCellValue("调试废数量");
            ICell cells13 = row0.CreateCell(12);
            cells13.SetCellValue("其它数量");
            ICell cells14 = row0.CreateCell(13);
            cells14.SetCellValue("返工数量");
            ICell cells15 = row0.CreateCell(14);
            cells15.SetCellValue("产成品入库单");
            ICell cells16 = row0.CreateCell(15);
            cells16.SetCellValue("责废入库单");
            ICell cells17 = row0.CreateCell(16);
            cells17.SetCellValue("料废入库单");
            foreach (DataRow item in Dt.Rows)
            {
                IRow row = sheet.CreateRow(rownum);
                ICell cell = row.CreateCell(0);
                cell.SetCellValue(item["processCode"].ToString());
                ICell cell2 = row.CreateCell(1);
                cell2.SetCellValue(item["processDate"].ToString());
                ICell cell3 = row.CreateCell(2);
                cell3.SetCellValue(item["productCode"].ToString());
                ICell cell4 = row.CreateCell(3);
                cell4.SetCellValue(item["inventoryCode"].ToString());
                ICell cell5 = row.CreateCell(4);
                cell5.SetCellValue(item["inventoryName"].ToString());
                ICell cell6 = row.CreateCell(5);
                cell6.SetCellValue(item["bomName"].ToString());
                ICell cell7 = row.CreateCell(6);
                cell7.SetCellValue(item["worker"].ToString());
                ICell cell8 = row.CreateCell(7);
                cell8.SetCellValue(item["reportNum1"].ToString());
                ICell cell9 = row.CreateCell(8);
                cell9.SetCellValue(item["reportNum4"].ToString());
                ICell cell10 = row.CreateCell(9);
                cell10.SetCellValue(item["reportNum5"].ToString());
                ICell cell11 = row.CreateCell(10);
                cell11.SetCellValue(item["reportNum6"].ToString());
                ICell cell12 = row.CreateCell(11);
                cell12.SetCellValue(item["reportNum7"].ToString());
                ICell cell13 = row.CreateCell(12);
                cell13.SetCellValue(item["reportNum8"].ToString());
                ICell cell14 = row.CreateCell(13);
                cell14.SetCellValue(item["reportNum9"].ToString());
                ICell cell15 = row.CreateCell(14);
                cell15.SetCellValue(item["uid"].ToString());
                ICell cell16 = row.CreateCell(15);
                cell16.SetCellValue(item["uid2"].ToString());
                ICell cell17 = row.CreateCell(16);
                cell17.SetCellValue(item["uid3"].ToString());
                rownum++;
            }
            string fname = "报工记录" + DateTime.Now.ToLongDateString() + ".xlsx";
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
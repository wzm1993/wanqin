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
public partial class ajax_WQDownLoadWork2 : Page_Base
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
            string customer = Request["customer"] == null ? "" : Request["customer"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string bomName = Request["bomName"] == null ? "" : Request["bomName"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];

            string sql0 = "SELECT LEFT(CONVERT(VARCHAR, a.reportDate, 120),10) as reportDate,b.inventoryCode,b.inventoryName,b.bomName,c.cCusName,b.cx,a.worker," +
                "sum(isnull(a.reportNum4, 0)) as reportNum4,sum(isnull(a.reportNum5, 0)) as reportNum5,sum(isnull(a.reportNum6, 0)) as reportNum6,sum(isnull(a.reportNum7, 0)) as reportNum7," +
                "sum(isnull(a.reportNum8, 0)) as reportNum8,sum(isnull(a.reportNum9, 0)) as reportNum9 FROM T_ReprotWork a left join T_Schedule b on a.scheduleID = b.id left join(select a.MoDId, " +
                "s.cCusName from [UFDATA_002_2025].[dbo].[v_mom_orderdetail] a left join[UFDATA_002_2025].[dbo].[SO_SOMain] s on a.SoCode = s.cSOCode) c on a.prodcutID = c.MoDId " +
                "where a.status = 0 and b.status = 0 and c.cCusName like '%" + customer + "%' and a.worker like '%" + worker + "%' and b.bomName like '%" + bomName + "%' and b.inventoryCode like '%" + inventoryCode + "%' " +
                " and (a.reportNum4>0 or a.reportNum5>0 or a.reportNum6>0 or a.reportNum7>0 or a.reportNum8>0 or a.reportNum9>0)";
            if (!string.IsNullOrEmpty(startDate))
            {
                sql0 += " and a.reportDate >= '" + startDate + "' ";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                sql0 += " and a.reportDate <= '" + endDate + "' ";
            }
            sql0 += " group by LEFT(CONVERT(VARCHAR, a.reportDate, 120),10),b.inventoryCode,b.inventoryName,b.bomName,c.cCusName,b.cx,a.worker order by LEFT(CONVERT(VARCHAR, a.reportDate, 120),10) desc";
            DataTable Dt = Gettablebysql2(sql0);
            #endregion
            int rownum = 1;
            IRow row0 = sheet.CreateRow(0);
            ICell cells = row0.CreateCell(0);
            cells.SetCellValue("时间");
            ICell cells2 = row0.CreateCell(1);
            cells2.SetCellValue("产品型号");
            ICell cells3 = row0.CreateCell(2);
            cells3.SetCellValue("工序");
            ICell cells4 = row0.CreateCell(3);
            cells4.SetCellValue("详细工序");
            ICell cells5 = row0.CreateCell(4);
            cells5.SetCellValue("客户名称");
            ICell cells6 = row0.CreateCell(5);
            cells6.SetCellValue("产线");
            ICell cells7 = row0.CreateCell(6);
            cells7.SetCellValue("操作人");
            ICell cells8 = row0.CreateCell(7);
            cells8.SetCellValue("报废");
            ICell cells9 = row0.CreateCell(8);
            cells9.SetCellValue("锻废");
            ICell cells10 = row0.CreateCell(9);
            cells10.SetCellValue("上工序废");
            ICell cells11 = row0.CreateCell(10);
            cells11.SetCellValue("调废");
            ICell cells12 = row0.CreateCell(11);
            cells12.SetCellValue("其它");
            ICell cells13 = row0.CreateCell(12);
            cells13.SetCellValue("返工");
            foreach (DataRow item in Dt.Rows)
            {
                IRow row = sheet.CreateRow(rownum);
                ICell cell = row.CreateCell(0);
                cell.SetCellValue(item["reportDate"].ToString());
                ICell cell2 = row.CreateCell(1);
                cell2.SetCellValue(item["inventoryCode"].ToString());
                ICell cell3 = row.CreateCell(2);
                cell3.SetCellValue(item["inventoryName"].ToString());
                ICell cell4 = row.CreateCell(3);
                cell4.SetCellValue(item["bomName"].ToString());
                ICell cell5 = row.CreateCell(4);
                cell5.SetCellValue(item["cCusName"].ToString());
                ICell cell6 = row.CreateCell(5);
                cell6.SetCellValue(item["cx"].ToString());
                ICell cell7 = row.CreateCell(6);
                cell7.SetCellValue(item["worker"].ToString());
                ICell cell8 = row.CreateCell(7);
                cell8.SetCellValue(item["reportNum4"].ToString());
                ICell cell9 = row.CreateCell(8);
                cell9.SetCellValue(item["reportNum5"].ToString());
                ICell cell10 = row.CreateCell(9);
                cell10.SetCellValue(item["reportNum6"].ToString());
                ICell cell11 = row.CreateCell(10);
                cell11.SetCellValue(item["reportNum7"].ToString());
                ICell cell12 = row.CreateCell(11);
                cell12.SetCellValue(item["reportNum8"].ToString());
                ICell cell13 = row.CreateCell(12);
                cell13.SetCellValue(item["reportNum9"].ToString());
                rownum++;
            }
            string fname = "不良件登记表" + DateTime.Now.ToLongDateString() + ".xlsx";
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
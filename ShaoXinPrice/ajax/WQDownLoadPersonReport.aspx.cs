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

public partial class ajax_WQDownLoadPersonReport : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string beginDate = Request["startDate"] == null ? "" : Request["startDate"];
        string endDate = Request["endDate"] == null ? "" : Request["endDate"];
        MessageResponse response = new MessageResponse();
        try {
            IWorkbook workbook = new XSSFWorkbook();
            //查询每个工序的最新报价存入字典
            //string sql1 = "select * from T_Price where status = 0 ";
            string sql1 = "select * from( select *, ROW_NUMBER() OVER (PARTITION BY inventoryCode,free1 ORDER BY createDate desc,id desc) AS rn from T_Price ";
                
            if (string.IsNullOrEmpty(beginDate))
            {
                sql1 += " where createDate<='" + DateTime.Now.ToShortDateString() + "' ";
            }
            else {
                sql1 += " where createDate<='" + beginDate + "' ";
            }
            sql1 +=  ") as a where a.rn = 1";
            DataTable Dt1 = Gettablebysql2(sql1);
            Dictionary<string, string> plist1 = new Dictionary<string, string>();
            Dictionary<string, string> plist2 = new Dictionary<string, string>();
            foreach (DataRow item in Dt1.Rows) {
                string p1 = "0";
                string p2 = "0";
                if (!plist1.TryGetValue(item["inventoryCode"].ToString() + "|" + item["inventoryName"].ToString() + "|" + item["free1"].ToString(), out p1)) {
                    plist1[item["inventoryCode"].ToString() + "|" + item["inventoryName"].ToString() + "|" + item["free1"].ToString()] = item["price1"].ToString();
                }
                if (!plist2.TryGetValue(item["inventoryCode"].ToString() + "|" + item["inventoryName"].ToString() + "|" + item["free1"].ToString(), out p2))
                {
                    plist2[item["inventoryCode"].ToString() + "|" + item["inventoryName"].ToString() + "|" + item["free1"].ToString()] = item["price2"].ToString();
                }
            }
            //循环时间内所有员工工作量 员工code+日期+产品code
            string sql5 = "select a.workerid,LEFT(CONVERT(VARCHAR, a.reportDate, 120),10) as reportDate,b.inventoryCode,b.bomName,sum(a.reportNum1) as reportNum1,sum(a.workTime) as  workTime " +
                "from T_ReprotWork a left join T_Schedule b on a.scheduleID = b.id where a.status = 0 and b.status = 0 ";
            if (!string.IsNullOrEmpty(beginDate)) {
                sql5 += " and  a.reportDate>='"+ beginDate + "' ";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                sql5 += " and  a.reportDate<='" + endDate + "' ";
            }
            sql5 += " group by a.workerid,LEFT(CONVERT(VARCHAR, a.reportDate, 120),10),b.inventoryCode,b.bomName ";
            DataTable Dt5 = Gettablebysql2(sql5);
            Dictionary<string, string> alllist1 = new Dictionary<string, string>();
            Dictionary<string, string> alllist2 = new Dictionary<string, string>();
            foreach (DataRow item in Dt5.Rows) {
                alllist1[item["workerid"].ToString() + "-" + item["reportDate"].ToString() + "-" + item["inventoryCode"].ToString() + "-" + item["bomName"].ToString()] = item["reportNum1"].ToString();
                alllist2[item["workerid"].ToString() + "-" + item["reportDate"].ToString() + "-" + item["inventoryCode"].ToString() + "-" + item["bomName"].ToString()] = item["workTime"].ToString();
            }
            //循环所有员工作为sheet
            string sql2 = "select * from Person";//cPersonName cPersonCode
            DataTable Dt2 = Gettablebysql(sql2);
            foreach (DataRow item2 in Dt2.Rows) {
                string pcode = item2["cPersonCode"].ToString();
                ISheet sheet = workbook.CreateSheet(item2["cPersonCode"].ToString()+item2["cPersonName"].ToString());
                //查询该员工时间内所有产品
                string sql3 = "select distinct b.inventoryCode,b.bomName,c.Free1 from [DB_WanQing].[dbo].[T_ReprotWork] a left join [DB_WanQing].[dbo].[T_Schedule] b on a.scheduleID = b.id left join mom_orderdetail c on b.productId = c.MoDId where a.status = 0 and a.workerid = '" + pcode + "'";
                if (!string.IsNullOrEmpty(beginDate))
                {
                    sql3 += " and  a.reportDate>='" + beginDate + "' ";
                }
                if (!string.IsNullOrEmpty(endDate))
                {
                    sql3 += " and  a.reportDate<='" + endDate + "' ";
                }
                DataTable Dt3 = Gettablebysql(sql3);
                IRow row0 = sheet.CreateRow(0);
                ICell cells = row0.CreateCell(0);
                cells.SetCellValue("日期");
                int i = 1;
                //创建表头
                foreach (DataRow item3 in Dt3.Rows) {
                    ICell cells2 = row0.CreateCell(i);
                    string p1 = "0";
                    string p2 = "0";
                    string p3 = "计件单价：0";
                    string p4 = "计时单价：0";
                    if (plist1.TryGetValue(item3["inventoryCode"].ToString() + "|" + item3["bomName"].ToString() + "|" + item3["Free1"].ToString(), out p1))
                    {
                        p3 = "计件单价：" + p1 ;
                    }
                    if (plist2.TryGetValue(item3["inventoryCode"].ToString() + "|" + item3["bomName"].ToString() + "|" + item3["Free1"].ToString(), out p2))
                    {
                        p4 = "计时单价：" + p2;
                    }
                    cells2.SetCellValue(item3["inventoryCode"].ToString() + "|" + item3["bomName"].ToString() + "|" + item3["Free1"].ToString() + " " +p3+"/"+p4);
                    i++;
                }
                ICell cells3 = row0.CreateCell(i);
                cells3.SetCellValue("合计金额");
                //查询该员工时间内所有工作日期
                string sql4 = "select distinct LEFT(CONVERT(VARCHAR, reportDate, 120),10) as reportDate  from T_ReprotWork where status = 0 and workerid = '"+ pcode + "'";
                if (!string.IsNullOrEmpty(beginDate))
                {
                    sql4 += " and  reportDate>='" + beginDate + "' ";
                }
                if (!string.IsNullOrEmpty(endDate))
                {
                    sql4 += " and  reportDate<='" + endDate + "' ";
                }
                DataTable Dt4 = Gettablebysql2(sql4);
                //循环工作日期计算工资 及当日合计
                int j = 1;
                Decimal allprice = 0;
                foreach (DataRow item4 in Dt4.Rows) {
                    Decimal sumprice = 0;
                    IRow rowj = sheet.CreateRow(j);
                    ICell cellj = rowj.CreateCell(0);
                    cellj.SetCellValue(item4["reportDate"].ToString());
                    int jj = 1;
                    foreach (DataRow item3 in Dt3.Rows) {
                        ICell celljj = rowj.CreateCell(jj);
                        string worknum = "0";
                        string worknum2 = "0";
                        string pr1 = "0";
                        string pr2 = "0";
                        string shownum = "";
                        if (alllist1.TryGetValue(pcode + "-" + item4["reportDate"].ToString() + "-" + item3["inventoryCode"].ToString() + "-" + item3["bomName"].ToString(), out worknum))
                        {
                            //有计件工作量
                            shownum += worknum;
                        }
                        else {
                            worknum = "0";
                            shownum += "0";
                        }
                        if (alllist2.TryGetValue(pcode + "-" + item4["reportDate"].ToString() + "-" + item3["inventoryCode"].ToString() + "-" + item3["bomName"].ToString(), out worknum2)) {
                            //有计时工作量
                            shownum += ("/"+worknum2);
                        }
                        else
                        {
                            worknum2 = "0";
                            shownum += "/0";
                        }
                        celljj.SetCellValue(shownum);
                        if (plist1.TryGetValue(item3["inventoryCode"].ToString() + "|" + item3["bomName"].ToString() + "|" + item3["Free1"].ToString(), out pr1))
                        {
                            //有计时单价
                        }
                        else {
                            pr1 = "0";
                        }
                        if (plist2.TryGetValue(item3["inventoryCode"].ToString() + "|" + item3["bomName"].ToString() + "|" + item3["Free1"].ToString(), out pr2))
                        {
                            //有计件单价
                        }
                        else {
                            pr2 = "0";
                        }
                        
                        if (Convert.ToDecimal(pr1) == 0 && Convert.ToDecimal(pr2) != 0 && Convert.ToDecimal(worknum2) !=0) {
                            sumprice = sumprice + Convert.ToDecimal(worknum2) * Convert.ToDecimal(pr2);
                        }
                        if (Convert.ToDecimal(pr1) != 0 && Convert.ToDecimal(pr2) != 0 && Convert.ToDecimal(worknum) == 0 && Convert.ToDecimal(worknum2) != 0)
                        {
                            sumprice = sumprice + Convert.ToDecimal(worknum2) * Convert.ToDecimal(pr2);
                        }
                        if (Convert.ToDecimal(pr1) != 0 && Convert.ToDecimal(worknum) != 0)
                        {
                            sumprice = sumprice + Convert.ToDecimal(worknum) * Convert.ToDecimal(pr1);
                        }
                        //string worknum = "0";
                        ////计件优先
                        //if (alllist1.TryGetValue(pcode + "-" + item4["reportDate"].ToString() + "-" + item3["inventoryCode"].ToString() + "-" + item3["bomName"].ToString(), out worknum))
                        //{
                        //    celljj.SetCellValue(worknum);
                        //    string pr1 = "0";
                        //    if (plist1.TryGetValue(item3["inventoryCode"].ToString() + "|" + item3["bomName"].ToString() + "|" + item3["Free1"].ToString(), out pr1))
                        //    {
                        //        sumprice = sumprice + Convert.ToDecimal(worknum) * Convert.ToDecimal(pr1);
                        //    }
                        //}
                        //else {
                        //    //计时
                        //    string worknum2 = "0";
                        //    if (alllist2.TryGetValue(pcode + "-" + item4["reportDate"].ToString() + "-" + item3["inventoryCode"].ToString() + "-" + item3["bomName"].ToString(), out worknum2))
                        //    {
                        //        celljj.SetCellValue(worknum2);
                        //        string pr1 = "0";
                        //        if (plist2.TryGetValue(item3["inventoryCode"].ToString() + "|" + item3["bomName"].ToString() + "|" + item3["Free1"].ToString(), out pr1))
                        //        {
                        //            sumprice = sumprice + Convert.ToDecimal(worknum2) * Convert.ToDecimal(pr1);
                        //        }
                        //    }
                        //    else {
                        //        celljj.SetCellValue("0");
                        //    }
                        //}
                        jj++;
                    }
                    allprice += sumprice;
                    ICell cellj2 = rowj.CreateCell(jj);
                    cellj2.SetCellValue(sumprice.ToString());
                    j++;
                }
                IRow rowj3 = sheet.CreateRow(j);
                ICell cellj3 = rowj3.CreateCell(0);
                cellj3.SetCellValue("合计工资");
                ICell cellj3s = rowj3.CreateCell(1);
                cellj3s.SetCellValue(allprice.ToString());
            }
            string fname = "员工工资导出" + DateTime.Now.ToLongDateString() + ".xlsx";
            string relativePath = "images\\" + fname;
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            using (FileStream stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(stream);
            }
            workbook.Close();
            response.msg = fname;
        }
        catch (Exception ex) {
            response.msg = "文件下载失败" + ex.ToString();
            response.code = 1;
        }
        ResponseWriteJson(response);
    }
}
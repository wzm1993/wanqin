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

public partial class ajax_UploadSale : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string userName = Request["userName"] == null ? "" : Request["userName"];
        MessageResponse response = new MessageResponse();
        var filelist = HttpContext.Current.Request.Files;
        var file = filelist[0];
        int strindex = file.FileName.LastIndexOf('.');
        string fileExtension = file.FileName.Substring(strindex, file.FileName.Length - strindex);
        string filename = file.FileName;
        string lowerExtension = fileExtension.ToLower();
        string[] field = { "销售订单号", "订单日期", "业务类型", "销售类型", "客户", "付款条件",
            "销售部门", "业务员", "税率", "币种",  "汇率", "备注",
            "存货名称", "存货编码", "项目等级",  "数量", "计量单位", "预完工日期",
            "预发货日期", "单价", "含税单价", "税额", "含税金额", "金额" };
        var dataTable = new DataTable();
        var excellist = new List<Sale>();
        try
        {
            using (var fs = file.InputStream)
            {
                var xssfworkbook = new XSSFWorkbook(fs);
                var sheet = xssfworkbook.GetSheetAt(0);
                //表头  判断是否包含备注
                var firstRowNum = sheet.FirstRowNum;
                var header = sheet.GetRow(firstRowNum);
                var columns = new List<int>();
                for (var q = 0; q < header.LastCellNum; q++)
                {
                    var obj = ExcelHelper.GetValueTypeForXLSX(header.GetCell(q) as XSSFCell);
                    if (!((IList)field).Contains(obj))
                    {
                        response.code = 1;
                        response.msg = "第" + (q + 1) + "列的字段" + obj + "错误，请确认字段";
                        ResponseWriteJson(response);
                    }
                    if (obj == null || obj.ToString() == string.Empty)
                    {
                        dataTable.Columns.Add(new DataColumn("Columns" + q.ToString()));
                        //continue;
                    }
                    else
                        dataTable.Columns.Add(new DataColumn(obj.ToString()));
                    columns.Add(q);
                }
                //数据
                for (var q = firstRowNum + 1; q <= sheet.LastRowNum; q++)
                {
                    var dr = dataTable.NewRow();
                    var hasValue = false;
                    if (sheet.GetRow(q) == null)
                    {
                        continue;
                    }
                    foreach (var j in columns)
                    {
                        var aaa = sheet.GetRow(q);
                        var cell = sheet.GetRow(q).GetCell(j);
                        if (cell != null && cell.CellType == CellType.Numeric)
                        {
                            //NPOI中数字和日期都是NUMERIC类型的，这里对其进行判断是否是日期类型
                            if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell)) //日期类型
                            {
                                dr[j] = cell.DateCellValue;
                            }
                            else //其他数字类型
                            {
                                dr[j] = cell.NumericCellValue;
                            }
                        }
                        else
                        {
                            dr[j] = ExcelHelper.GetValueTypeForXLSX(sheet.GetRow(q).GetCell(j) as XSSFCell);
                        }
                        if (dr[j] != null && dr[j].ToString() != string.Empty)
                        {
                            hasValue = true;
                        }
                    }
                    if (hasValue)
                    {
                        dataTable.Rows.Add(dr);
                    }
                }
            }
        }
        catch (Exception exp)
        {
            response.code = 1;
            response.msg = exp.ToString();
            ResponseWriteJson(response);
        }
        excellist = ExcelHelper.ToDataList<Sale>(dataTable);
        //获取所有客户
        Dictionary<string, string> customerlist = new Dictionary<string, string>();
        string strsql = "select * from Customer ";
        DataTable Dt = Gettablebysql(strsql);
        foreach (DataRow item in Dt.Rows)
        {
            customerlist[item["cCusName"].ToString()] = item["cCusName"].ToString();
        }

        //获取所有存货
        Dictionary<string, string> inventorylist = new Dictionary<string, string>();
        string strsql2 = "SELECT cInvCode,cInvName FROM Inventory ";
        DataTable Dt2 = Gettablebysql(strsql2);
        foreach (DataRow item in Dt2.Rows)
        {
            inventorylist[item["cInvCode"].ToString()] = item["cInvName"].ToString();
        }
        //获取所有项目等级
        Dictionary<string, string> speclist = new Dictionary<string, string>();
        string strsql3 = "SELECT cValue FROM UserDefine ";
        DataTable Dt3 = Gettablebysql(strsql3);
        foreach (DataRow item in Dt3.Rows)
        {
            speclist[item["cValue"].ToString()] = item["cValue"].ToString();
        }
        //获取所有销售类型
        Dictionary<string, string> salelist = new Dictionary<string, string>();
        string strsql4 = "SELECT cSTName FROM SaleType ";
        DataTable Dt4 = Gettablebysql(strsql4);
        foreach (DataRow item in Dt4.Rows)
        {
            salelist[item["cSTName"].ToString()] = item["cSTName"].ToString();
        }
        //获取所有部门
        Dictionary<string, string> dlist = new Dictionary<string, string>();
        string strsql5 = "SELECT cDepName FROM Department ";
        DataTable Dt5 = Gettablebysql(strsql5);
        foreach (DataRow item in Dt5.Rows)
        {
            dlist[item["cDepName"].ToString()] = item["cDepName"].ToString();
        }
        //获取所有业务员
        Dictionary<string, string> ylist = new Dictionary<string, string>();
        string strsql6 = "SELECT cPersonName,cPersonCode FROM Person ";
        DataTable Dt6 = Gettablebysql(strsql6);
        foreach (DataRow item in Dt6.Rows)
        {
            ylist[item["cPersonName"].ToString()] = item["cPersonCode"].ToString();
        }
        Dictionary<string, string> ywlist = new Dictionary<string, string>();
        ywlist["分期收款"] = "分期收款";
        ywlist["普通销售"] = "普通销售";
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr2"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            SqlTransaction sqltra = connection.BeginTransaction();

            SqlCommand cmd0 = new SqlCommand();
            cmd0.Connection = connection;
            cmd0.Transaction = sqltra;

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connection;
            cmd.Transaction = sqltra;

            SqlCommand cmd4 = new SqlCommand();
            cmd4.Connection = connection;
            cmd4.Transaction = sqltra;
            cmd4.Transaction = sqltra;

            SqlCommand cmd5 = new SqlCommand();
            cmd5.Connection = connection;
            cmd5.Transaction = sqltra;
            cmd5.Transaction = sqltra;

            SqlCommand cmd6 = new SqlCommand();
            cmd6.Connection = connection;
            cmd6.Transaction = sqltra;
            cmd6.Transaction = sqltra;
            try
            {
                #region 插入记录
                var sql0 = "insert into T_Sale_Log (createDate,excel) values ";
                sql0 += "('" + DateTime.Now.ToString() + "','" + filename + "');SELECT @@IDENTITY;";
                cmd0.CommandText = sql0;
                int eid = Convert.ToInt32(cmd0.ExecuteScalar());
                #endregion
                for (var i = 0; i < excellist.Count; i++)
                {
                    //try
                    //{
                        #region 必填判断
                        if (string.IsNullOrEmpty(excellist[i].客户))
                        {
                            response.code = 1;
                            response.msg = "客户名称不能为空！";
                            ResponseWriteJson(response);
                        }
                        if (string.IsNullOrEmpty(excellist[i].订单日期))
                        {
                            response.code = 1;
                            response.msg = "订单日期不能为空！";
                            ResponseWriteJson(response);
                        }
                        if (string.IsNullOrEmpty(excellist[i].业务类型))
                        {
                            response.code = 1;
                            response.msg = "业务类型不能为空！";
                            ResponseWriteJson(response);
                        }
                        if (string.IsNullOrEmpty(excellist[i].销售类型))
                        {
                            response.code = 1;
                            response.msg = "销售类型不能为空！";
                            ResponseWriteJson(response);
                        }
                        if (string.IsNullOrEmpty(excellist[i].销售部门))
                        {
                            response.code = 1;
                            response.msg = "销售部门不能为空！";
                            ResponseWriteJson(response);
                        }
                        #endregion
                        #region 数据库匹配
                        if (!string.IsNullOrEmpty(excellist[i].客户))
                        {
                            string itemvalue = "";
                            if (customerlist.TryGetValue(excellist[i].客户.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].客户 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 客户名称字段错误,错误值为" + excellist[i].客户;
                                ResponseWriteJson(response);
                            }
                        }
                        if (!string.IsNullOrEmpty(excellist[i].存货编码))
                        {
                            string itemvalue = "";
                            if (inventorylist.TryGetValue(excellist[i].存货编码.Replace(" ", ""), out itemvalue))
                            {
                                //excellist[i].存货编码 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 存货编码字段错误,错误值为" + excellist[i].存货编码;
                                ResponseWriteJson(response);
                            }
                        }
                        if (!string.IsNullOrEmpty(excellist[i].项目等级))
                        {
                            string itemvalue = "";
                            if (speclist.TryGetValue(excellist[i].项目等级.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].项目等级 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 项目等级字段错误,错误值为" + excellist[i].项目等级;
                                ResponseWriteJson(response);
                            }
                        }
                        if (!string.IsNullOrEmpty(excellist[i].销售类型))
                        {
                            string itemvalue = "";
                            if (salelist.TryGetValue(excellist[i].销售类型.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].销售类型 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 销售类型字段错误,错误值为" + excellist[i].销售类型;
                                ResponseWriteJson(response);
                            }
                        }
                        if (!string.IsNullOrEmpty(excellist[i].销售部门))
                        {
                            string itemvalue = "";
                            if (dlist.TryGetValue(excellist[i].销售部门.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].销售部门 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 销售部门字段错误,错误值为" + excellist[i].销售部门;
                                ResponseWriteJson(response);
                            }
                        }
                        if (!string.IsNullOrEmpty(excellist[i].业务类型))
                        {
                            string itemvalue = "";
                            if (ywlist.TryGetValue(excellist[i].业务类型.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].业务类型 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 业务类型字段错误,错误值为" + excellist[i].业务类型;
                                ResponseWriteJson(response);
                            }
                        }
                        if (!string.IsNullOrEmpty(excellist[i].业务员))
                        {
                            string itemvalue = "";
                            if (ylist.TryGetValue(excellist[i].业务员.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].业务员 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 业务员字段错误,错误值为" + excellist[i].业务员;
                                ResponseWriteJson(response);
                            }
                        }
                    #endregion
                    string sqlhas = "select * from T_SaleOrder where status = 0 and saleCode ='"+ excellist[i].销售订单号 + "'";
                    DataTable Dthas = Gettablebysql2(sqlhas);
                    if (Dthas.Rows.Count > 0)
                    {
                        response.code = 1;
                        response.msg = "保存失败，已有"+ excellist[i].销售订单号;
                        ResponseWriteJson(response);
                    }
                    else {
                        string sql5 = "INSERT INTO T_SaleOrder(saleCode,saleDate,customer,business,saleType,payType,department,saler,exchange,price,taxprice,amount,taxamount,quantity,currency," +
                            "tax,taxamounts,completeDate ,sendDate,inventoryCode,inventoryName,spec,unit,remark,createrID,createDate) VALUES ('" + excellist[i].销售订单号 + "','" + excellist[i].订单日期 + "','" + excellist[i].客户
                            + "','" + excellist[i].业务类型 + "','" + excellist[i].销售类型 + "','" + excellist[i].付款条件 + "','" + excellist[i].销售部门 + "','" + excellist[i].业务员 + "','" + excellist[i].汇率 + "','"
                            + excellist[i].单价 + "','" + excellist[i].含税单价 + "','" + excellist[i].金额 + "','" + excellist[i].含税金额 + "','" + excellist[i].数量 + "','" + excellist[i].币种 + "','" + excellist[i].税率
                            + "','" + excellist[i].税额 + "','" + excellist[i].预完工日期 + "','" + excellist[i].预发货日期 + "','" + excellist[i].存货编码 + "','" + excellist[i].存货名称 + "','" + excellist[i].项目等级
                            + "','" + excellist[i].计量单位 + "','" + excellist[i].备注 + "','" + userName + "','" + DateTime.Now.ToShortDateString() + "'); select @@identity; ";
                        //cmd4.CommandText = sql4;
                        //int count = Convert.ToInt32(cmd4.ExecuteScalar());
                        cmd5.CommandText = sql5;
                        int count2 = Convert.ToInt32(cmd5.ExecuteScalar());
                    }
                    //userName string sql4 = "update WZM_Price set status = 1 where customerID='" + excellist[i].客户名称 + "' and inventoryID='" + excellist[i].存货分类编码 + "' and typeID='" + excellist[i].价格类型 + "' and specID='" + excellist[i].型号 + "'";
                    
                    //}
                    //catch (Exception exp)
                    //{
                    //    response.code = 1;
                    //    response.msg = exp.ToString();
                    //    ResponseWriteJson(response);
                    //}

                }
                sqltra.Commit();
                response.code = 0;
                response.msg = "保存成功";
            }
            catch (Exception ex)
            {
                response.code = 1;
                response.msg = ex.ToString();
                sqltra.Rollback();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
            ResponseWriteJson(response);
        }
    }
    public class Sale
    {
        public string 销售订单号 { set; get; }
        public string 订单日期 { set; get; }
        public string 业务类型 { set; get; }
        public string 销售类型 { set; get; }
        public string 客户 { set; get; }
        public string 付款条件 { set; get; }
        public string 销售部门 { set; get; }
        public string 业务员 { set; get; }
        public string 税率 { set; get; }
        public string 币种 { set; get; }
        public string 汇率 { set; get; }
        public string 备注 { set; get; }
        public string 存货编码 { set; get; }
        public string 存货名称 { set; get; }
        public string 项目等级 { set; get; }
        public string 数量 { set; get; }
        public string 计量单位 { set; get; }
        public string 含税单价 { set; get; }
        public string 单价 { set; get; }
        public string 含税金额 { set; get; }
        public string 金额 { set; get; }
        public string 税额 { set; get; }
        public string 预完工日期 { set; get; }
        public string 预发货日期 { set; get; }


    }
}
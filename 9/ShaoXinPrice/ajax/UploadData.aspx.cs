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
public partial class ajax_UploadData : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        var filelist = HttpContext.Current.Request.Files;
        var file = filelist[0];
        int strindex = file.FileName.LastIndexOf('.');
        string fileExtension = file.FileName.Substring(strindex, file.FileName.Length - strindex);
        string filename = file.FileName;
        string lowerExtension = fileExtension.ToLower();
        string[] field = {"客户名称","存货分类编码","存货分类名称","型号","价格类型","型号价格" };
        var dataTable = new DataTable();
        var excellist = new List<Price>();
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
                        //restr = Rmsg.NodataPostback(1, "第" + (q + 1) + "列的字段" + obj + "错误，请确认字段");
                        //response.Content = new StringContent(restr, System.Text.Encoding.GetEncoding("UTF-8"), "application/json");  // 响应内容
                        //return response;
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
        excellist = ExcelHelper.ToDataList<Price>(dataTable);//datatable转成list
        //获取所有客户
        Dictionary<string, string> departmentlist = new Dictionary<string, string>();
        string strsql = "select * from V_AA_Partner where disabled = 0";
        DataTable Dt = Gettablebysql(strsql);
        foreach (DataRow item in Dt.Rows)
        {
            departmentlist[item["name"].ToString()] = item["id"].ToString();
        }

        //获取所有存货
        Dictionary<string, string> inventorylist = new Dictionary<string, string>();
        //string strsql2 = "select * from V_AA_Inventory where disabled = 0";
        string strsql2 = "SELECT id,name,code FROM AA_InventoryClass a where  disabled = 0 and len(code) = 4 order by code asc";
        DataTable Dt2 = Gettablebysql(strsql2);
        foreach (DataRow item in Dt2.Rows)
        {
            inventorylist[item["code"].ToString()] = item["id"].ToString();
        }
        //获取所有型号
        Dictionary<string, string> speclist = new Dictionary<string, string>();
        string strsql3 = "SELECT Name as name,ID as id FROM eap_EnumItem where IsDeleted = 0 and idEnum = (select top 1 id from eap_Enum where Title = '型号') order by position asc";
        DataTable Dt3 = Gettablebysql(strsql3);
        foreach (DataRow item in Dt3.Rows)
        {
            speclist[item["name"].ToString()] = item["id"].ToString();
        }
        //获取所有价格类型
        Dictionary<string, string> typelist = new Dictionary<string, string>();
        string strsql4 = "Select Name as name,ID as id from eap_EnumItem where IsDeleted = 0 and idEnum = (select top 1 id from eap_Enum where Title = '价格类型') order by position asc";
        DataTable Dt4 = Gettablebysql(strsql4);
        foreach (DataRow item in Dt4.Rows)
        {
            typelist[item["name"].ToString()] = item["id"].ToString();
        }
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString()))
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
                var sql0 = "insert into WZM_Excel (createDate,excel) values ";
                sql0 += "('" + DateTime.Now.ToString() + "','" + filename + "');SELECT @@IDENTITY;";
                cmd0.CommandText = sql0;
                int eid = Convert.ToInt32(cmd0.ExecuteScalar());
                #endregion
                for (var i = 0; i < excellist.Count; i++)
                {
                    try
                    {
                        #region 必填判断
                        if (string.IsNullOrEmpty(excellist[i].客户名称))
                        {
                            response.code = 1;
                            response.msg = "客户名称不能为空！";
                            ResponseWriteJson(response);
                        }
                        if (string.IsNullOrEmpty(excellist[i].存货分类编码))
                        {
                            response.code = 1;
                            response.msg = "存货分类编码不能为空";
                            ResponseWriteJson(response);
                        }
                        if (string.IsNullOrEmpty(excellist[i].型号))
                        {
                            response.code = 1;
                            response.msg = "型号不能为空";
                            ResponseWriteJson(response);
                        }
                        if (string.IsNullOrEmpty(excellist[i].价格类型))
                        {
                            response.code = 1;
                            response.msg = ")不能为空";
                            ResponseWriteJson(response);
                        }
                        if (string.IsNullOrEmpty(excellist[i].型号价格))
                        {
                            response.code = 1;
                            response.msg = "型号价格不能为空";
                            ResponseWriteJson(response);
                        }
                        #endregion
                        #region 数据库匹配
                        if (!string.IsNullOrEmpty(excellist[i].客户名称))
                        {
                            string itemvalue = "";
                            if (departmentlist.TryGetValue(excellist[i].客户名称.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].客户名称 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 客户名称字段错误,错误值为"+ excellist[i].客户名称;
                                ResponseWriteJson(response);
                            }
                        }
                        if (!string.IsNullOrEmpty(excellist[i].存货分类编码))
                        {
                            string itemvalue = "";
                            if (inventorylist.TryGetValue(excellist[i].存货分类编码.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].存货分类编码 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 存货分类编码字段错误,错误值为"+ excellist[i].存货分类编码;
                                ResponseWriteJson(response);
                            }
                        }
                        if (!string.IsNullOrEmpty(excellist[i].型号))
                        {
                            string itemvalue = "";
                            if (speclist.TryGetValue(excellist[i].型号.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].型号 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + "行 型号字段错误,错误值为"+ excellist[i].型号;
                                ResponseWriteJson(response);
                            }
                        }
                        if (!string.IsNullOrEmpty(excellist[i].价格类型))
                        {
                            string itemvalue = "";
                            if (typelist.TryGetValue(excellist[i].价格类型.Replace(" ", ""), out itemvalue))
                            {
                                excellist[i].价格类型 = itemvalue;
                            }
                            else
                            {
                                response.code = 1;
                                response.msg = "第" + (i + 2) + " 行 价格类型字段错误,错误值为" + excellist[i].价格类型;
                                ResponseWriteJson(response);
                            }
                        }
                        #endregion
                        string sql4 = "update WZM_Price set status = 1 where customerID='" + excellist[i].客户名称 + "' and inventoryID='" + excellist[i].存货分类编码 + "' and typeID='" + excellist[i].价格类型 + "' and specID='" + excellist[i].型号 + "'";
                        string sql5 = "insert into WZM_Price (customerID,inventoryID,typeID,specID,price) values ('" + excellist[i].客户名称 + "','" + excellist[i].存货分类编码 + "','" + excellist[i].价格类型 + "','" + excellist[i].型号 + "','" + excellist[i].型号价格 + "');select @@identity; ";
                        cmd4.CommandText = sql4;
                        int count = Convert.ToInt32(cmd4.ExecuteScalar());
                        cmd5.CommandText = sql5;
                        int count2 = Convert.ToInt32(cmd5.ExecuteScalar());
                    }
                    catch (Exception exp)
                    {
                        response.code = 1;
                        //response.msg = exp.ToString();
                        ResponseWriteJson(response);
                    }

                }
                sqltra.Commit();
                response.code = 0;
                response.msg = "保存成功";
            }
            catch (Exception ex)
            {
                sqltra.Rollback();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
            ResponseWriteJson(response);
        }
    }

    public class Price {
        public string 客户名称 { set; get; }
        public string 存货分类编码 { set; get; }
        public string 存货分类名称 { set; get; }
        public string 型号 { set; get; }
        public string 价格类型 { set; get; }
        public string 型号价格 { set; get; }
    }
}
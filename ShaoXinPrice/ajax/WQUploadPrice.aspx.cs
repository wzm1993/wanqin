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

public partial class ajax_WQUploadPrice : Page_Base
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
        string[] field = { "存货编号", "存货名称", "项目等级", "计件单价", "计时单价", "生效时间" };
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


        //获取所有存货
        Dictionary<string, string> inventorylist = new Dictionary<string, string>();
        string strsql2 = "SELECT cInvCode,cInvName FROM Inventory ";
        DataTable Dt2 = Gettablebysql(strsql2);
        foreach (DataRow item in Dt2.Rows)
        {
            inventorylist[item["cInvCode"].ToString()] = item["cInvName"].ToString();
        }
        
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr2"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            SqlTransaction sqltra = connection.BeginTransaction();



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

                for (var i = 0; i < excellist.Count; i++)
                {
                    //try
                    //{
                    #region 必填判断
                    if (string.IsNullOrEmpty(excellist[i].存货编号))
                    {
                        response.code = 1;
                        response.msg = "存货编号不能为空！";
                        ResponseWriteJson(response);
                    }
                    if (string.IsNullOrEmpty(excellist[i].项目等级))
                    {
                        response.code = 1;
                        response.msg = "项目等级不能为空！";
                        ResponseWriteJson(response);
                    }
                    if (string.IsNullOrEmpty(excellist[i].计件单价))
                    {
                        response.code = 1;
                        response.msg = "计件单价不能为空！";
                        ResponseWriteJson(response);
                    }
                    if (string.IsNullOrEmpty(excellist[i].计时单价))
                    {
                        response.code = 1;
                        response.msg = "计时单价不能为空！";
                        ResponseWriteJson(response);
                    }
                    if (string.IsNullOrEmpty(excellist[i].生效时间))
                    {
                        response.code = 1;
                        response.msg = "生效时间不能为空！";
                        ResponseWriteJson(response);
                    }
                    
                    #endregion
                    #region 数据库匹配

                    if (!string.IsNullOrEmpty(excellist[i].存货编号))
                    {
                        string itemvalue = "";
                        if (inventorylist.TryGetValue(excellist[i].存货编号.Replace(" ", ""), out itemvalue))
                        {
                            //excellist[i].存货编码 = itemvalue;
                        }
                        else
                        {
                            response.code = 1;
                            response.msg = "第" + (i + 2) + "行 存货编码字段错误,错误值为" + excellist[i].存货编号;
                            ResponseWriteJson(response);
                        }
                    }

                    #endregion
                    string sql6 = " update T_Price set status = 1 where inventoryCode = '" + excellist[i].存货编号 + "' and inventoryName =  '" + excellist[i].存货名称 + "' and free1 = '" + excellist[i].项目等级 + "'";//price1 ='" + price1 + "',price2='',createDate=''
                    //int up = Updatebysqlgetcount2(sql);
                    cmd6.CommandText = sql6;
                    cmd6.ExecuteNonQuery();
                    string sql5 = "insert into T_Price (inventoryCode,inventoryName,free1,price1,price2,createrID,createDate) values ('" + excellist[i].存货编号 + "','" + excellist[i].存货名称 + "','" + excellist[i].项目等级 + "','" + excellist[i].计件单价 + "','" + excellist[i].计时单价 + "','" + userName + "','" + excellist[i].生效时间 + "'); select @@identity;";
                    cmd5.CommandText = sql5;
                    int count2 = Convert.ToInt32(cmd5.ExecuteScalar());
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
        public string 存货编号 { set; get; }
        public string 存货名称 { set; get; }
        public string 项目等级 { set; get; }
        public string 计件单价 { set; get; }
        public string 计时单价 { set; get; }
        public string 生效时间 { set; get; }


    }
}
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

public partial class ajax_UploadResource : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //SELECT [orderid],[ordercode],[customerid],[ordertime],[cardcode],[poscode],[Longitude],[Latitude],[villageid],[paytype],[points],[money],[status],[userid] FROM [DB_Resource].[dbo].[T_Order]
        //SELECT [orderdetailid],[orderid],[customerid],[resourceid],[amount],[points],[price],[pointssum],[moneysum],[status] FROM [DB_Resource].[dbo].[T_OrderDetail]
        MessageResponse response = new MessageResponse();
        var filelist = HttpContext.Current.Request.Files;
        var file = filelist[0];
        int strindex = file.FileName.LastIndexOf('.');
        string fileExtension = file.FileName.Substring(strindex, file.FileName.Length - strindex);
        string filename = file.FileName;
        string lowerExtension = fileExtension.ToLower();
        string[] field = { "日期", "纸板", "书本纸", "塑料", "铁", "铝", "不锈钢", "铜", "纺织物", "小家电", "备注" };
        var dataTable = new DataTable();
        var excellist = new List<Resource>();
        var customer="";
        var months="";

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

                //回收人 及 月份
                 customer = sheet.GetRow(1).GetCell(1).ToString();
                 months = sheet.GetRow(1).GetCell(18).ToString();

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
        excellist = ExcelHelper.ToDataList<Resource>(dataTable);//datatable转成list
        //获取所有回收人员
        Dictionary<string, string> departmentlist = new Dictionary<string, string>();
        string strsql = "select username,userid from T_Users where status = 0";
        DataTable Dt = Gettablebysql(strsql);
        foreach (DataRow item in Dt.Rows)
        {
            departmentlist[item["username"].ToString()] = item["userid"].ToString();
        }

        //获取所有小区
        Dictionary<string, string> inventorylist = new Dictionary<string, string>();
        //string strsql2 = "select * from V_AA_Inventory where disabled = 0";
        string strsql2 = "SELECT villageid,villagename FROM T_Village a where  status = 1 order by villageid asc";
        DataTable Dt2 = Gettablebysql(strsql2);
        foreach (DataRow item in Dt2.Rows)
        {
            inventorylist[item["villagename"].ToString()] = item["villageid"].ToString();
        }
        //获取所有回收人员
        Dictionary<string, string> speclist = new Dictionary<string, string>();
        string strsql3 = "SELECT username as name,userid as id FROM T_Users where status = 0";
        DataTable Dt3 = Gettablebysql(strsql3);
        foreach (DataRow item in Dt3.Rows)
        {
            speclist[item["name"].ToString()] = item["id"].ToString();
        }
        //获取所有回收物资信息
        Dictionary<string, string> typelist = new Dictionary<string, string>();
        Dictionary<string, string> pricelist = new Dictionary<string, string>();
        Dictionary<string, string> pointslist = new Dictionary<string, string>();
        string strsql4 = "Select resourcename as name,resourceid as id,price,points from V_Resource where status = 1";
        DataTable Dt4 = Gettablebysql(strsql4);
        foreach (DataRow item in Dt4.Rows)
        {
            typelist[item["name"].ToString()] = item["id"].ToString();
            pricelist[item["id"].ToString()] = item["price"].ToString();
            pointslist[item["id"].ToString()] = item["points"].ToString();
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
                //var sql0 = "insert into WZM_Excel (createDate,excel) values ";
                //sql0 += "('" + DateTime.Now.ToString() + "','" + filename + "');SELECT @@IDENTITY;";
                //cmd0.CommandText = sql0;
                //int eid = Convert.ToInt32(cmd0.ExecuteScalar());
                #endregion
                for (var i = 0; i < excellist.Count; i++)
                {
                    try
                    {
                        #region 必填判断
                        if (string.IsNullOrEmpty(excellist[i].日期))
                        {
                            response.code = 1;
                            response.msg = "日期不能为空！";
                            ResponseWriteJson(response);
                        }

                        #endregion
                        #region 数据库匹配
                        string customerid = "";
                        
                        if (!departmentlist.TryGetValue(customer,out customerid))
                        {
                            response.code = 1;
                            response.msg = "请注册回收人员！";
                            ResponseWriteJson(response);
                        }


                        #endregion
                        string ordercode = "";
                        decimal amounts = 0;
                        for (var j = 0; j < 9; j++)
                        {
                            //纸板33 书35报纸36  塑料52 铁37 铝39 不锈钢59/60 铜40/41 纺织物43 小家电44
                            string resource = "";
                            
                            string price = "";
                            int k = 1 + j * 2;
                            if (j == 0)
                            {
                                resource = "33";
                                pricelist.TryGetValue(resource, out price);
                                amounts += Convert.ToDecimal(excellist[k].纸板)* Convert.ToDecimal(price);
                            }
                            else if (j == 1)
                            {
                                resource = "35";
                                pricelist.TryGetValue(resource, out price);
                                amounts += Convert.ToDecimal(excellist[k].书本纸) * Convert.ToDecimal(price);

                            }
                            else if (j == 2)
                            {
                                resource = "52";
                                pricelist.TryGetValue(resource, out price);
                                amounts += Convert.ToDecimal(excellist[k].塑料) * Convert.ToDecimal(price);

                            }
                            else if (j == 3)
                            {
                                resource = "37";
                                pricelist.TryGetValue(resource, out price);
                                amounts += Convert.ToDecimal(excellist[k].铁) * Convert.ToDecimal(price);

                            }
                            else if (j == 4)
                            {
                                resource = "39";
                                pricelist.TryGetValue(resource, out price);
                                amounts += Convert.ToDecimal(excellist[k].铝) * Convert.ToDecimal(price);

                            }
                            else if (j == 5)
                            {
                                resource = "59";
                                pricelist.TryGetValue(resource, out price);
                                amounts += Convert.ToDecimal(excellist[k].不锈钢) * Convert.ToDecimal(price);

                            }
                            else if (j == 6)
                            {
                                resource = "40";
                                pricelist.TryGetValue(resource, out price);
                                amounts += Convert.ToDecimal(excellist[k].铜) * Convert.ToDecimal(price);
 
                            }
                            else if (j == 7)
                            {
                                resource = "43";
                                pricelist.TryGetValue(resource, out price);
                                amounts += Convert.ToDecimal(excellist[k].纺织物) * Convert.ToDecimal(price);

                            }
                            else if (j == 8)
                            {
                                resource = "44";
                                pricelist.TryGetValue(resource, out price);
                                amounts += Convert.ToDecimal(excellist[k].小家电) * Convert.ToDecimal(price);

                            }
                        }
                            //SELECT [orderid],[ordercode],[customerid],[ordertime],[cardcode],[poscode],[Longitude],[Latitude],[villageid],[paytype],[points],[money],[status],[userid] FROM [DB_Resource].[dbo].[T_Order]
                            //SELECT [orderdetailid],[orderid],[customerid],[resourceid],[amount],[points],[price],[pointssum],[moneysum],[status] FROM [DB_Resource].[dbo].[T_OrderDetail]
                            string sql4 = "insert into T_Order (ordercode,customerid,ordertime,cardcode,poscode,Longitude,Latitude,villageid,paytype,points,money,status,userid) values ('" +
                            ordercode +
                            "','1" + 
                            "','" + DateTime.Now.Year+"-"+ months+"-"+ excellist[i].日期 +
                            "','" +
                            "','PC" +
                            "','0" +
                            "','0" +
                            "','1" +
                            "','1" +
                            "','0" +
                            "','0" +
                            "'," + amounts.ToString()+//总金额
                            ",'0" +
                            "','" + customerid +
                            "');select @@identity;";
                        
                        cmd4.CommandText = sql4;
                        int count = Convert.ToInt32(cmd4.ExecuteScalar());

                        for (var j = 0; j < 9; j++) {
                            //纸板33 书35报纸36  塑料52 铁37 铝39 不锈钢59/60 铜40/41 纺织物43 小家电44
                            string resource = "";
                            string amount = "";
                            string points = "";
                            string price = "";
                            int k = 1 + j * 2;
                            if (j == 0)
                            {
                                amount = excellist[k].纸板;
                                resource = "33";
                            }
                            else if (j == 1)
                            {
                                amount = excellist[k].书本纸;
                                resource = "35";
                            }
                            else if (j == 2)
                            {
                                amount = excellist[k].塑料;
                                resource = "52";
                            }
                            else if (j == 3)
                            {
                                amount = excellist[k].铁;
                                resource = "37";
                            }
                            else if (j == 4)
                            {
                                amount = excellist[k].铝;
                                resource = "39";
                            }
                            else if (j == 5)
                            {
                                amount = excellist[k].不锈钢;
                                resource = "59";
                            }
                            else if (j == 6)
                            {
                                amount = excellist[k].铜;
                                resource = "40";
                            }
                            else if (j == 7)
                            {
                                amount = excellist[k].纺织物;
                                resource = "43";
                            }
                            else if (j == 8)
                            {
                                amount = excellist[k].小家电;
                                resource = "44";
                            }

                            pricelist.TryGetValue(resource, out price);
                            pointslist.TryGetValue(resource, out points);
                            string sql5 = "insert into T_OrderDetail (orderid,customerid,resourceid,amount,points,price,pointssum,moneysum,status) values ('"
                            + count + "','"
                            + "1" + "','"
                            + resource + "','"
                            + amount + "','"
                            + points + "','"
                            + price + "',"
                            + Convert.ToDecimal(amount) * Convert.ToDecimal(points) + ","
                            + Convert.ToDecimal(amount) * Convert.ToDecimal(price) + ",'"
                            + "0"
                            + "');select @@identity; ";
                            cmd5.CommandText = sql5;
                            int count2 = Convert.ToInt32(cmd5.ExecuteScalar());
                        }
                        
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
    public class Resource
    {
        public string 日期 { set; get; }
        public string 纸板 { set; get; }
        public string 书本纸 { set; get; }
        public string 塑料 { set; get; }
        public string 铁 { set; get; }
        public string 铝 { set; get; }
        public string 不锈钢 { set; get; }
        public string 铜 { set; get; }
        public string 纺织物 { set; get; }
        public string 小家电 { set; get; }
        public string 备注 { set; get; }
    }
}
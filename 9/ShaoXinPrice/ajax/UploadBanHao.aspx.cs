using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
//using NPOI.XSSF.UserModel;
using NPOI.XSSF.UserModel;
using System.Net;
using System.Net.Http;
using System.Collections;
using System.Data.SqlClient;
using System.Configuration;

public partial class ajax_UploadBanHao : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();

        string inventoryID = Request.Form["inventoryID"];
        string batch = Request.Form["batch"];
        response.code = 0;
        var filelist = HttpContext.Current.Request.Files;
        var file = filelist[0];
        int strindex = file.FileName.LastIndexOf('.');
        string fileExtension = file.FileName.Substring(strindex, file.FileName.Length - strindex);
        string filename = file.FileName;
        string lowerExtension = fileExtension.ToLower();
        var dataTable = new DataTable();
        var inventory = inventoryID;
        try
        {
            using (var fs = file.InputStream)
            {
                var xssfworkbook = new XSSFWorkbook(fs);
                var sheet = xssfworkbook.GetSheetAt(0);
                var firstRowNum = 0;
                var header = sheet.GetRow(firstRowNum);
                var columns = new List<int>();
                //inventory = sheet.GetRow(0).GetCell(0).ToString();
                for (var q = 0; q < header.LastCellNum; q++)
                {
                    var obj = ExcelHelper.GetValueTypeForXLS2(header.GetCell(q) as XSSFCell);
                    if (obj == null || obj.ToString() == string.Empty)
                    {
                        dataTable.Columns.Add(new DataColumn("Columns" + q.ToString()));
                    }
                    else
                        dataTable.Columns.Add(new DataColumn(obj.ToString()));
                    columns.Add(q);
                }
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
                            dr[j] = ExcelHelper.GetValueTypeForXLS2(sheet.GetRow(q).GetCell(j) as XSSFCell);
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
        Dictionary<string, string> inventorylist = new Dictionary<string, string>();
        //string strsql2 = "select * from V_AA_Inventory where disabled = 0";
        string strsql2 = "SELECT id,name FROM AA_Inventory where  disabled = 0";
        DataTable Dt2 = Gettablebysql2(strsql2);
        foreach (DataRow item in Dt2.Rows)
        {
            inventorylist[item["name"].ToString()] = item["id"].ToString();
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

            SqlCommand cmd1 = new SqlCommand();
            cmd1.Connection = connection;
            cmd1.Transaction = sqltra;
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = connection;
            cmd2.Transaction = sqltra;
            try
            {
                #region 插入记录
                var sql0 = "insert into WZM_Excel (createDate,excel) values ";
                sql0 += "('" + DateTime.Now.ToString() + "','" + filename + "');SELECT @@IDENTITY;";
                cmd0.CommandText = sql0;
                int eid = Convert.ToInt32(cmd0.ExecuteScalar());
                #endregion

                string inventoryid = "";
                if (!inventorylist.TryGetValue(inventory, out inventoryid))
                {
                    response.code = 1;
                    response.msg = "该存货不存在，导入失败！";
                }
                else
                {
                    Dictionary<string, string> batchlist = new Dictionary<string, string>();
                    string sql2 = "select * from T_Inventory where inventoryID = '" + inventoryid + "' and batch = '" + batch + "' and status = 0";
                    DataTable Dt3 = Gettablebysql(sql2);
                    foreach (DataRow item in Dt3.Rows)
                    {
                        batchlist[item["other9"].ToString()] = item["id"].ToString();
                    }
                    for (var i = 0; i < dataTable.Rows.Count; i++)
                    {
                        try
                        {
                            string banhao = "";
                            int iid = 0;
                            if (!batchlist.TryGetValue(dataTable.Rows[i]["板号"].ToString(), out banhao))
                            {

                                string sql5 = "insert into T_Inventory (inventoryID,batch,other1,other2,other3,other4,other5,other6,other7,other8,other9,other10,other11,other12,other13,other14,other15,excelID) values "
                                + "('" + inventoryid + "','" + batch + "','" + dataTable.Rows[i]["有效长"] + "','" + dataTable.Rows[i]["有效宽"] + "','" + dataTable.Rows[i]["有效高"] + "','" + dataTable.Rows[i]["有效密度"]
                                + "','" + dataTable.Rows[i]["体积"] + "','" + dataTable.Rows[i]["质量"] + "','" + dataTable.Rows[i]["等级"] + "','" + dataTable.Rows[i]["质量描述"] + "','" + dataTable.Rows[i]["板号"] + "','" + dataTable.Rows[i]["订单号"]
                                + "','" + dataTable.Rows[i]["炮孔"] + "','" + dataTable.Rows[i]["毛坯长"] + "','" + dataTable.Rows[i]["毛坯宽"] + "','" + dataTable.Rows[i]["毛坯高"] + "','" + dataTable.Rows[i]["毛坯密度"] + "','" + eid + "');select @@identity; ";
                                cmd.CommandText = sql5;
                                int count = Convert.ToInt32(cmd.ExecuteScalar());
                                iid = count;
                            }
                            else
                            {
                                string sql5 = "update T_Inventory set other1='" + dataTable.Rows[i]["有效长"] + "',other2='" + dataTable.Rows[i]["有效宽"] + "',other3='" + dataTable.Rows[i]["有效高"] + "',other4='" + dataTable.Rows[i]["有效密度"]
                                    + "',other5='" + dataTable.Rows[i]["体积"] + "',other6='" + dataTable.Rows[i]["质量"] + "',other7='" + dataTable.Rows[i]["等级"] + "',other8='" + dataTable.Rows[i]["质量描述"] + "',other10='" + dataTable.Rows[i]["订单号"]
                                    + "',other11='" + dataTable.Rows[i]["炮孔"] + "',other12='" + dataTable.Rows[i]["毛坯长"] + "',other13='" + dataTable.Rows[i]["毛坯宽"] + "',other14='" + dataTable.Rows[i]["毛坯高"] + "',other15='" + dataTable.Rows[i]["毛坯密度"]
                                    + "',excelID='" + eid + "', where inventoryID = '" + inventoryid + "' and batch = '" + batch + "' and other9 = '" + dataTable.Rows[i]["板号"] + "'";
                                cmd.CommandText = sql5;
                                int count = Convert.ToInt32(cmd.ExecuteScalar());
                                iid = count;
                            }
                            string sql03 = "insert into T_Order (orderID,inventory,batch,testDate,field,value,sort) values ('" + iid + "','" + inventoryid + "','" + batch + "','" + DateTime.Now + "','39','" + DateTime.Now.ToShortDateString() + "','" + 0 + "');select @@identity; ";
                            cmd1.CommandText = sql03;
                            int count03 = Convert.ToInt32(cmd1.ExecuteScalar());
                            string sql04 = "insert into T_Order (orderID,inventory,batch,testDate,field,value,sort) values ('" + iid + "','" + inventoryid + "','" + batch + "','" + DateTime.Now + "','40','" + batch + "','" + 0 + "');select @@identity; ";
                            cmd2.CommandText = sql04;
                            int count04 = Convert.ToInt32(cmd2.ExecuteScalar());


                            if (dataTable.Rows[i]["订单号"].ToString().Length >= 7)
                            {
                                string customerCode = dataTable.Rows[i]["订单号"].ToString().Substring(0, 7);
                                string sqlc = "select id from AA_Partner where disabled = 0 and code = '" + customerCode + "'";
                                string customerID = Getobjectbysql2(sqlc).ToString();
                                string hasbatch2 = "select count(*) from T_Customer where status = 0 and inventoryID = '" + inventoryid + "' and customerID = '" + customerID + "'";
                                int hasb2 = Convert.ToInt32(Getobjectbysql(hasbatch2));
                                if (hasb2 == 0)
                                {
                                    string sql22 = "insert into T_Customer (inventoryID,customerID) " +
                                        " values ('" + inventoryid + "','" + customerID + "');select @@identity; ";
                                    int Dt22 = Addbysqlgetid(sql22);
                                    //插入表体
                                    for (var j = 0; j < 4; j++)
                                    {
                                        var testitem = "";
                                        if (j == 3)
                                        {
                                            testitem = "典型值";
                                        }
                                        if (j == 2)
                                        {
                                            testitem = "常规标准";
                                        }
                                        if (j == 1)
                                        {
                                            testitem = "HT标准";
                                        }
                                        if (j == 0)
                                        {
                                            testitem = "客户标准";
                                        }
                                        string sql02 = "insert into T_Standard (orderID,inventory,customer,field,value,sort) values ('" + Dt22 + "','" + inventoryid + "','" + customerID + "','41','" + testitem + "','" + (j + 1) + "');select @@identity; ";
                                        int counts2 = Addbysqlgetid(sql02);
                                    }
                                }
                            }

                        }
                        catch (Exception exp)
                        {
                            response.code = 1;
                            response.msg = exp.ToString();
                            //response.msg = exp.ToString();
                            ResponseWriteJson(response);
                        }

                    }

                }
                sqltra.Commit();
                if (response.code != 1)
                {
                    response.code = 0;
                    response.msg = "保存成功";
                }

            }
            catch (Exception ex)
            {
                sqltra.Rollback();
                response.code = 1;
                response.msg = ex.ToString();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
            ResponseWriteJson(response);
        }
    }
}
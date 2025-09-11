using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
using System.Net;
using System.Net.Http;
using System.Collections;
using System.Data.SqlClient;
using System.Configuration;

public partial class ajax_UploadQiChu : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        response.code = 0;
        var filelist = HttpContext.Current.Request.Files;
        var file = filelist[0];
        int strindex = file.FileName.LastIndexOf('.');
        string fileExtension = file.FileName.Substring(strindex, file.FileName.Length - strindex);
        string filename = file.FileName;
        string lowerExtension = fileExtension.ToLower();
        var dataTable = new DataTable();
        var inventory = "";
        try
        {
            using (var fs = file.InputStream)
            {
                var xssfworkbook = new HSSFWorkbook(fs);
                var sheet = xssfworkbook.GetSheetAt(0);
                var firstRowNum = 0;
                var header = sheet.GetRow(firstRowNum);
                var columns = new List<int>();
                inventory = sheet.GetRow(0).GetCell(0).ToString();
                for (var q = 0; q < header.LastCellNum; q++)
                {
                    var obj = ExcelHelper.GetValueTypeForXLS(header.GetCell(q) as HSSFCell);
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
                            dr[j] = ExcelHelper.GetValueTypeForXLS(sheet.GetRow(q).GetCell(j) as HSSFCell);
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
        string strsql2 = "SELECT id,name FROM V_AA_Inventory where  disabled = 0";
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

            SqlCommand cmd01 = new SqlCommand();
            cmd01.Connection = connection;
            cmd01.Transaction = sqltra;
            SqlCommand cmd0101 = new SqlCommand();
            cmd0101.Connection = connection;
            cmd0101.Transaction = sqltra;
            SqlCommand cmd02 = new SqlCommand();
            cmd02.Connection = connection;
            cmd02.Transaction = sqltra;
            SqlCommand cmd03 = new SqlCommand();
            cmd03.Connection = connection;
            cmd03.Transaction = sqltra;
            SqlCommand cmd05 = new SqlCommand();
            cmd05.Connection = connection;
            cmd05.Transaction = sqltra;
            SqlCommand cmd06 = new SqlCommand();
            cmd06.Connection = connection;
            cmd06.Transaction = sqltra;
            try
            {
                #region 插入记录
                var sql0 = "insert into WZM_Excel (createDate,excel) values ";
                sql0 += "('" + DateTime.Now.ToString() + "','" + filename + "');SELECT @@IDENTITY;";
                cmd0.CommandText = sql0;
                int eid = Convert.ToInt32(cmd0.ExecuteScalar());
                #endregion
                for (var i = 0; i < dataTable.Rows.Count; i++)
                {
                    try
                    {
                        string inventoryName = dataTable.Rows[i][0].ToString();
                        string batch = dataTable.Rows[i][1].ToString();
                        string banhao = dataTable.Rows[i][2].ToString();
                        string inventoryid = "";
                        //inventoryid = dataTable.Rows[i][0].ToString();
                        if (!inventorylist.TryGetValue(inventoryName, out inventoryid))
                        {
                            response.code = 1;
                            response.msg = "该存货不存在，导入失败！";
                            //ResponseWriteJson(response);
                        }
                        else
                        {
                            //判断该存货该批次
                            string sql01 = "select count(*) from T_Batch where inventoryID = '" + inventoryid + "' and batch = '" + batch + "'";
                            cmd01.CommandText = sql01;
                            if (Convert.ToInt32(cmd01.ExecuteScalar()) >= 1) {
                                //已存在该存货该批次
                            }
                            else
                            {
                                //不存在该存货该批次
                                string sql0101 = "insert into T_Batch (inventoryID,batch,excelID) values";
                                sql0101 += "('" + inventoryid + "','" + batch + "','"+ eid + "');SELECT @@IDENTITY;";
                                cmd0101.CommandText = sql0101;
                                int bid = Convert.ToInt32(cmd0101.ExecuteScalar());
                            }
                            int invenid = 0;
                            //判断该板号
                            string sql02 = "select count(*) from T_Inventory where inventoryID = '" + inventoryid + "' and batch = '" + batch + "' and other9='" + banhao + "'";
                            cmd02.CommandText = sql02;
                            if (Convert.ToInt32(cmd02.ExecuteScalar()) >= 1)
                            {
                                //有板号则注释以前的结果及质检
                                //string sql06 = "update T_Order set status = 1 where orderID in (select id from T_inventory where inventoryID = '" + inventoryid + "' and batch = '" + batch + "' and other9='" + banhao + "')";
                                //cmd06.CommandText = sql06;
                                //cmd06.ExecuteNonQuery();
                                //string sql05 = "update T_inventory set status = 1 where inventoryID = '" + inventoryid + "' and batch = '" + batch + "' and other9='" + banhao + "' ";
                                //cmd05.CommandText = sql05;
                                //cmd05.ExecuteNonQuery();
                                string testdate = "NULL";
                                if (dataTable.Rows[i][13].ToString() != "") {
                                    testdate = "'" + dataTable.Rows[i][13].ToString() + "'";
                                }
                                string sql03 = "insert into T_inventory (inventoryID,batch,other1,other2,other3,other4,other5,other6,other7,other8,other9,other10,other11,other12,other13,other14,other15,other16,excelID,testDate) " +
                            " values ('" + inventoryid + "','" + batch + "','" + dataTable.Rows[i][4] + "','" + dataTable.Rows[i][5] + "','" + dataTable.Rows[i][6] + "','" + dataTable.Rows[i][8] + "','" + dataTable.Rows[i][10] + "','" + dataTable.Rows[i][11] + "','" + dataTable.Rows[i][7] + "','" + dataTable.Rows[i][9] + "','" + dataTable.Rows[i][2] + "','','" + dataTable.Rows[i][12] + "','','','','','','"+eid+ "'," + testdate + ");select @@identity; ";
                                cmd03.CommandText = sql03;
                                invenid = Convert.ToInt32(cmd03.ExecuteScalar());
                            }
                            else {
                                string testdate = "NULL";
                                if (dataTable.Rows[i][13].ToString() != "")
                                {
                                    testdate = "'" + dataTable.Rows[i][13].ToString() + "'";
                                }
                                //无板号则插入质检结果
                                string sql03 = "insert into T_inventory (inventoryID,batch,other1,other2,other3,other4,other5,other6,other7,other8,other9,other10,other11,other12,other13,other14,other15,other16,excelID,testDate) " +
                            " values ('" + inventoryid + "','" + batch + "','" + dataTable.Rows[i][4] + "','" + dataTable.Rows[i][5] + "','" + dataTable.Rows[i][6] + "','" + dataTable.Rows[i][8] + "','" + dataTable.Rows[i][10] + "','" + dataTable.Rows[i][11] + "','" + dataTable.Rows[i][7] + "','" + dataTable.Rows[i][9] + "','" + dataTable.Rows[i][2] + "','','" + dataTable.Rows[i][12] + "','','','','','','"+eid+ "'," + testdate + ");select @@identity; ";
                                cmd03.CommandText = sql03;
                                invenid = Convert.ToInt32(cmd03.ExecuteScalar());
                            }
                            for (int j = 0; j < 25; j++)
                            {
                                int colnum = 13 + j;

                                switch (j)
                                {
                                    case 0:
                                        string sql07 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','39','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql07);
                                        break;
                                    case 1:
                                        string sql08 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','41','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql08);
                                        break;
                                    case 2:
                                        string sql09 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','1','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql09);
                                        break;
                                    case 3:
                                        string sql10 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','2','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql10);
                                        break;
                                    case 4:
                                        string sql11 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','3','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql11);
                                        break;
                                    case 5:
                                        string sql12 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','4','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql12);
                                        break;
                                    case 6:
                                        string sql13 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','5','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql13);
                                        break;
                                    case 7:
                                        string sql14 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','6','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql14);
                                        break;
                                    case 8:
                                        string sql15 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','7','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql15);
                                        break;
                                    case 9:
                                        string sql16 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','8','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql16);
                                        break;
                                    case 10:
                                        string sql17 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','9','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql17);
                                        break;
                                    case 11:
                                        string sql18 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','10','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql18);
                                        break;
                                    case 12:
                                        string sql19 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','11','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql19);
                                        break;
                                    case 13:
                                        string sql20 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','12','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql20);
                                        break;
                                    case 14:
                                        string sql21 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','13','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql21);
                                        break;
                                    case 15:
                                        string sql22 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','14','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql22);
                                        break;
                                    case 16:
                                        string sql23 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','15','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql23);
                                        break;
                                    case 17:
                                        string sql24 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','16','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql24);
                                        break;
                                    case 18:
                                        string sql25 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','17','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql25);
                                        break;
                                    case 19:
                                        string sql26 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','18','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql26);
                                        break;
                                    case 20:
                                        string sql27 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','19','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql27);
                                        break;
                                    case 21:
                                        string sql28 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','20','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql28);
                                        break;
                                    case 22:
                                        string sql31 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','22','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql31);
                                        break;
                                    case 23:
                                        string sql29 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','42','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql29);
                                        break;
                                    case 24:
                                        string sql30 = "insert into T_Order (orderID,inventory,customer,field,value,sort,excelID,batch) values ('" + invenid + "','" + inventoryid + "','0','43','" + dataTable.Rows[i][colnum] + "','0','" + eid + "','" + batch + "');select @@identity; ";
                                        Addbysqlgetid(sql30);
                                        break;

                                    default:
                                        break;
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
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
            ResponseWriteJson(response);
        }
    }
}
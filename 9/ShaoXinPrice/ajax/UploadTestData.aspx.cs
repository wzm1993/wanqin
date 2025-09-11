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
using NPOI.HSSF.UserModel;
using System.Net;
using System.Net.Http;
using System.Collections;
using System.Data.SqlClient;
using System.Configuration;

public partial class ajax_UploadTestData : Page_Base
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
        try {
            using (var fs = file.InputStream) {
                var xssfworkbook = new HSSFWorkbook(fs);
                var sheet = xssfworkbook.GetSheetAt(0);
                var firstRowNum = 1;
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
                for (var q = firstRowNum + 1; q <= sheet.LastRowNum; q++) {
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
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString())) {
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
            try {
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
                        string inventoryid = "";

                        if (!inventorylist.TryGetValue(inventory, out inventoryid))
                        {
                            response.code = 1;
                            response.msg = "该存货不存在，导入失败！";
                            //ResponseWriteJson(response);
                        }
                        else {
                            if (i < 4)
                            {
                                //var testitem = "";
                                //if (i == 0) {
                                //    testitem = "典型值";
                                //}
                                //if (i == 1)
                                //{
                                //    testitem = "常规标准";
                                //}
                                //if (i == 2)
                                //{
                                //    testitem = "HT标准";
                                //}
                                //if (i == 3)
                                //{
                                //    testitem = "客户标准";
                                //}
                                string sql5 = "insert into T_Order_b (inventory,testDate,batch,testItem,sort,ys1,ys2,ys3,ys4,ls1,ls2,ls3,ls4,ls5,jq1,jq2,jq3,jq4,rb1,rb2,rb3,rb4,wq1,wq2,wq3,wd,pk,lj,remark,excelID) values "
                                + "('" + inventoryid + "'," + (dataTable.Rows[i][0].ToString() == "" ? "null" : "'" + dataTable.Rows[i][0] + "'") + ",'" + dataTable.Rows[i][1] + "','" + dataTable.Rows[i][2] + "','" + (4 - i) + "','" + dataTable.Rows[i][3] + "','" + dataTable.Rows[i][4]
                                + "','" + dataTable.Rows[i][5] + "','" + dataTable.Rows[i][6] + "','" + dataTable.Rows[i][7] + "','" + dataTable.Rows[i][8] + "','" + dataTable.Rows[i][9] + "','" + dataTable.Rows[i][10] + "','" + dataTable.Rows[i][11]
                                + "','" + dataTable.Rows[i][12] + "','" + dataTable.Rows[i][13] + "','" + dataTable.Rows[i][14] + "','" + dataTable.Rows[i][15] + "','" + dataTable.Rows[i][16] + "','" + dataTable.Rows[i][17]
                                + "','" + dataTable.Rows[i][18] + "','" + dataTable.Rows[i][19] + "','" + dataTable.Rows[i][20] + "','" + dataTable.Rows[i][21] + "','" + dataTable.Rows[i][22] + "','" + dataTable.Rows[i][23]
                                + "','" + dataTable.Rows[i][24] + "','" + dataTable.Rows[i][25] + "','','" + eid + "');select @@identity; ";
                                cmd.CommandText = sql5;
                                int count = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                            else
                            {
                                string sql5 = "insert into T_Order_b (inventory,testDate,batch,testItem,sort,ys1,ys2,ys3,ys4,ls1,ls2,ls3,ls4,ls5,jq1,jq2,jq3,jq4,rb1,rb2,rb3,rb4,wq1,wq2,wq3,wd,pk,lj,remark,excelID) values "
                                + "('" + inventoryid + "'," + (dataTable.Rows[i][0].ToString() == "" ? "null" : "'" + dataTable.Rows[i][0] + "'") + ",'" + dataTable.Rows[i][1] + "','" + dataTable.Rows[i][2] + "','0','" + dataTable.Rows[i][3] + "','" + dataTable.Rows[i][4]
                                + "','" + dataTable.Rows[i][5] + "','" + dataTable.Rows[i][6] + "','" + dataTable.Rows[i][7] + "','" + dataTable.Rows[i][8] + "','" + dataTable.Rows[i][9] + "','" + dataTable.Rows[i][10] + "','" + dataTable.Rows[i][11]
                                + "','" + dataTable.Rows[i][12] + "','" + dataTable.Rows[i][13] + "','" + dataTable.Rows[i][14] + "','" + dataTable.Rows[i][15] + "','" + dataTable.Rows[i][16] + "','" + dataTable.Rows[i][17]
                                + "','" + dataTable.Rows[i][18] + "','" + dataTable.Rows[i][19] + "','" + dataTable.Rows[i][20] + "','" + dataTable.Rows[i][21] + "','" + dataTable.Rows[i][22] + "','" + dataTable.Rows[i][23]
                                + "','" + dataTable.Rows[i][24] + "','" + dataTable.Rows[i][25] + "','" + dataTable.Rows[i][26] + "','" + eid + "');select @@identity; ";
                                cmd.CommandText = sql5;
                                int count = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }
                        //string sql4 = "update T_Order_b set status = 1 where inventory='' ";
                        
                        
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
                if (response.code!= 1) {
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
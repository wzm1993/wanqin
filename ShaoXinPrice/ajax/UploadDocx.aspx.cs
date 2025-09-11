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
using System.IO;

public partial class ajax_UploadDocx : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();

        string inventoryID = Request.Form["inventoryID"];
        response.code = 0;
        var filelist = HttpContext.Current.Request.Files;
        var fnum = 1;
        fnum = filelist.Count;
        for (var i=0; i<fnum; i++) {
            var file = filelist[i];
            var filevalue = file.InputStream;
            int strindex = file.FileName.LastIndexOf('.');
            string fileExtension = file.FileName.Substring(strindex, file.FileName.Length - strindex);
            string lowerExtension = fileExtension.ToLower();
            string filename = DateTime.Now.ToString("yyyyMMddHHmmssfff") +file.FileName;//+ + lowerExtension
            var filepath = "~/images/";//@"D:\GZW\GzwOA\UploadFile\";Server.MapPath(Path.Combine(savePath,fileUploadEspace.FileName))
            file.SaveAs(Server.MapPath(Path.Combine(filepath, filename)));
            var inventory = inventoryID;

            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString()))
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                SqlTransaction sqltra = connection.BeginTransaction();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = connection;
                cmd.Transaction = sqltra;

                try
                {
                    #region 插入记录
                    var sql0 = "insert into T_DownLoad (productName,showUrl,downUrl,printNum,uploadDate) values ";
                    sql0 += "('" + inventoryID + "','"+ file.FileName + "','" + filename + "','1','" + DateTime.Now.ToString() + "');SELECT @@IDENTITY;";
                    cmd.CommandText = sql0;
                    int eid = Convert.ToInt32(cmd.ExecuteScalar());
                    #endregion

                    sqltra.Commit();
                    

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
                
            }
        }
        if (response.code != 1)
        {
            response.code = 0;
            response.msg = "保存成功";
        }
        ResponseWriteJson(response);


    }
}
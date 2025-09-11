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
//using Microsoft.Office.Interop.Word;
using Aspose.Words;
public partial class ajax_PrintDocx : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            List<string> documents = new List<string>();
            string ID = Request["id"] == null ? "" : Request["id"];
            if (ID == "")
            {
                response.code = 1;
                response.msg = "请选择正确数据";
                ResponseWriteJson(response);
            }
            else {
                var filepath = "~/images/";
                ID = ID.Substring(0, ID.Length - 1);
                string sql = "Select * from T_DownLoad where status = 0  and id in (" + ID + ")";
                DataTable Dt = Gettablebysql(sql);
                foreach (DataRow item in Dt.Rows)
                {
                    var xunhuan = 1;
                    xunhuan = Convert.ToInt32(item["printNum"].ToString());
                    for (var i = 0; i < xunhuan; i++) {
                        //documents.Add(@"D:\GZW\GzwOA\UploadFile\" + item["downUrl"]);
                        //documents.Add("/images/" + item["downUrl"]);
                        documents.Add(Server.MapPath(Path.Combine(filepath, item["downUrl"].ToString())));
                        
                    }
                }
                foreach (string document in documents)
                {
                    // 加载 Word 文档
                    Document doc = new Document(document);

                    // 打印文档
                    doc.Print();
                }
            }
            
            // 文档路径列表
            
            
            //string[] documents = { @"D:\GZW\GzwOA\UploadFile\123.docx" };

            // 遍历文档列表进行打印
            
            //Application wordApp = new Application();
            //wordApp.Visible = false;

            //object missing = System.Reflection.Missing.Value;
            //object readOnly = false;
            //object isVisible = false;
            //object fileName = "";

            //for (int i = 0; i < 1; i++) // 假设有10个文档需要打印
            //{
            //    //fileName = @"C:\path\to\your\word\documents\document" + i + ".docx";
            //    fileName = @"D:\GZW\GzwOA\UploadFile\123.docx";
            //    Document doc = wordApp.Documents.Open(ref fileName, ref missing, ref readOnly, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref isVisible, ref missing, ref missing, ref missing);

            //    // 执行打印操作
            //    wordApp.ActiveWindow.View.Type = WdViewType.wdPrintView;
            //    wordApp.ActiveWindow.View.Type = WdViewType.wdNormalView;
            //    wordApp.ActivePrinter = "Canon MF110/910 Series UFRII LT"; // 设置打印机名称
            //    doc.PrintOut(ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);

            //    doc.Close(ref missing, ref missing, ref missing);
            //}

            //wordApp.Quit(ref missing, ref missing, ref missing);
            //System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }



        ResponseWriteJson(response);
    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

public partial class ajax_WQAddIn : Page_Base
{
    HttpClient client = new HttpClient();
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string mid = Request["mid"] == null ? "" : Request["mid"];
            string outtype = Request["outtype"] == null ? "" : Request["outtype"];
            string invcode = Request["invcode"] == null ? "" : Request["invcode"];
            string invname = Request["invname"] == null ? "" : Request["invname"];
            string getquantity = Request["getquantity"] == null ? "0" : Request["getquantity"];
            string quantity = Request["quantity"] == null ? "0" : Request["quantity"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string warehouse = Request["warehouse"] == null ? "" : Request["warehouse"];
            
            string inDate = Request["inDate"] == null ? "" : Request["inDate"];
            string username = Request["username"] == null ? "" : Request["username"];
            string sql001 = "insert into T_In (outtype,outid,createrID,createDate,invcode,invname,getquantity,quantity,batch,indate,warehouse) values ('"
                + outtype + "','" + mid + "','" + username + "','" + DateTime.Now
                        + "','" + invcode + "','" + invname + "','" + getquantity + "','" + quantity + "','" + batch + "','" + inDate + "','" + warehouse + "'); select @@identity;";
            object adds = Addbysqlgetid2(sql001);
            //string url = "http://localhost/wqjk/InBound.asmx/AddOrderIn2?id=" + adds; // 替换为你的API URL
            //HttpContent content = new StringContent("", Encoding.UTF8, "text/plain");
            //Task.Run(async () => {
            //    string result = await PostApiDataAsync(url, content); // 在后台线程中调用异步方法获取数据
            //    if (result != null)
            //    {
            //        response.code = 0;
            //        response.msg = "采购入库完成";
            //    }
            //});
            using (HttpClient client = new HttpClient())
            {
                string url = "http://localhost/wqjk/InBound.asmx/AddOrderIn2?id=" + adds; // 替换为你的API URL
                HttpResponseMessage responses = client.GetAsync(url).Result;
                var data = responses.Content.ReadAsStringAsync().Result;
                response.code = 0;
                response.msg = "采购入库完成";
            }
            response.code = 0;
            response.msg = "新增成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
    public async Task<string> PostApiDataAsync(string url, HttpContent content)
    {
        try
        {
            HttpResponseMessage response = await client.PostAsync(url, content);
            response.EnsureSuccessStatusCode(); // 确保请求成功
            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }
        catch (HttpRequestException e)
        {
            // 处理异常，例如显示错误消息
            return null;
        }
    }
}
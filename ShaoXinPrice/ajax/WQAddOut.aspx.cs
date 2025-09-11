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


public partial class ajax_WQAddOut : Page_Base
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
            string changenum = Request["changenum"] == null ? "" : Request["changenum"];
            string free1 = Request["free1"] == null ? "" : Request["free1"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string quantity = Request["quantity"] == null ? "" : Request["quantity"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string outDate = Request["outDate"] == null ? "" : Request["outDate"];
            string username = Request["username"] == null ? "" : Request["username"];
            string sql001 = "insert into T_Out (outtype,outid,createrID,createDate,invcode,invname,changenum,cfree1,quantity,batch,outdate,worker) values ('"
                + outtype + "','" + mid + "','" + username + "','" + DateTime.Now
                        + "','" + invcode + "','" + invname + "','" + changenum + "','" + free1 + "','" + quantity + "','" + batch + "','" + outDate + "','" + worker + "'); select @@identity;";
            object adds = Addbysqlgetid2(sql001);
            if (outtype == "委外") {
                //string url = "http://localhost/wqjk/OutBound.asmx/AddOrderOut2?id=" + adds; // 替换为你的API URL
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
                    string url = "http://localhost/wqjk/OutBound.asmx/AddOrderOut2?id=" + adds;  // 替换为你的API URL
                    HttpResponseMessage responses = client.GetAsync(url).Result;
                    var data = responses.Content.ReadAsStringAsync().Result;
                    response.code = 0;
                    response.msg = "出库完成";
                }
            }
            if (outtype == "生产")
            {
                //string url = "http://localhost/wqjk/OutBound.asmx/AddOrderOut?id=" + adds; // 替换为你的API URL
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
                    string url = "http://localhost/wqjk/OutBound.asmx/AddOrderOut?id=" + adds;  // 替换为你的API URL
                    HttpResponseMessage responses = client.GetAsync(url).Result;
                    var data = responses.Content.ReadAsStringAsync().Result;
                    response.code = 0;
                    response.msg = "出库完成";
                }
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
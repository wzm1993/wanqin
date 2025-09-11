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

public partial class ajax_WQAddMaterialOut2 : Page_Base
{
    HttpClient client = new HttpClient();
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            //try
            //{
            //    string url = "http://localhost/wqjk/OutBound.asmx/AddOrderOut2?id=" + id; // 替换为你的API URL
            //    HttpContent content = new StringContent("", Encoding.UTF8, "text/plain");
            //    Task.Run(async () => {
            //        string result = await PostApiDataAsync(url, content); // 在后台线程中调用异步方法获取数据
            //        if (result != null)
            //        {
            //            response.code = 0;
            //            response.msg = "采购入库完成";
            //        }
            //    });
            //}
            //catch (Exception exp)
            //{
            //    response.code = 1;
            //    response.msg = "新增失败,请将数据填写完整";
            //}
            using (HttpClient client = new HttpClient())
            {
                string url = "http://localhost/wqjk/OutBound.asmx/AddOrderOut2?id=" + id; // 替换为你的API URL
                HttpResponseMessage responses = client.GetAsync(url).Result;
                var data = responses.Content.ReadAsStringAsync().Result;
                response.code = 0;
                response.msg = "出库完成";
            }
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
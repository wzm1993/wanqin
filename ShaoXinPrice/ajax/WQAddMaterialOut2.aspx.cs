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
using System.Xml;
public partial class ajax_WQAddMaterialOut2 : Page_Base
{

    protected async void Page_Load(object sender, EventArgs e)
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
            rt ss = await LoadDataFromApiAsync(id);
            response.code = Convert.ToInt32(ss.state);
            response.msg = ss.ErrorMsg;
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
    private async Task<rt> LoadDataFromApiAsync(string sid)
    {
        rt tt = new rt();
        using (HttpClient client = new HttpClient())
        {
            try
            {
                // 设置API的URL
                string url = "http://192.168.0.41/wqjk/OutBound.asmx/AddOrderOut2?id=" + sid;
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode(); // 确保响应状态码表示成功（200-299）
                string responseBody = await response.Content.ReadAsStringAsync();
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(responseBody);
                XmlNode root = xmlDoc.DocumentElement; // 获取根节点
                string cleanedXml = root.OuterXml;
                string modifiedXmlString = root.InnerText;
                rt dataItem = JsonConvert.DeserializeObject<rt>(modifiedXmlString);
                tt.state = dataItem.state;
                tt.ErrorMsg = dataItem.ErrorMsg;
                return tt;
            }
            catch (HttpRequestException ex)
            {
                tt.state = "1";
                tt.ErrorMsg = ex.ToString();
                return tt;
            }

        }
    }

    public class rt
    {
        public string state { get; set; }
        public string ErrorMsg { get; set; }
    }
}
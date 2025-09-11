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

public partial class ajax_WQAddSaleOrder : Page_Base
{
    
    protected  void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string sid = "0";
            string sql = " select * from T_SaleOrder where status = 0 and  id = '" + id + "'";
            DataTable Dt = Gettablebysql2(sql);
            if (Dt.Rows.Count > 0)
            {
                sid = Dt.Rows[0]["id"].ToString();
                using (HttpClient client = new HttpClient()) {
                    string url = "http://localhost/wqjk/saleorder.asmx/AddSaleOrder?id=" + sid; // 替换为你的API URL
                    HttpResponseMessage responses = client.GetAsync(url).Result;
                    var data = responses.Content.ReadAsStringAsync().Result;
                    response.code = 0;
                    response.msg = data;
                }

                    
                    //HttpContent content = new StringContent("", Encoding.UTF8, "text/plain");
                    //Task.Run(async () => {
                    //    string result = await PostApiDataAsync(url, content); // 在后台线程中调用异步方法获取数据
                    //    if (result != null)
                    //    {
                    //        response.code = 1;
                    //        response.msg = result;
                    //        //this.Invoke((MethodInvoker)delegate {
                    //        //    textBox1.Text = result;
                    //        //    string sqlinsert = "insert into T_Logs (params,status,createDate,msg) values ('调用收款单接口','0','" + DateTime.Now + "','接口同步成功')";
                    //        //    int adds = Addbysqlgetid(sqlinsert);
                    //        //}); // 更新UI显示结果，使用Invoke确保在UI线程中执行更新操作。
                    //    }
                    //});
                
            }

        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
    //public async Task<string> PostApiDataAsync(string url, HttpContent content)
    //{
    //    try
    //    {
    //        HttpResponseMessage response = await client.PostAsync(url, content);
    //        response.EnsureSuccessStatusCode(); // 确保请求成功
    //        string responseBody = await response.Content.ReadAsStringAsync();
    //        return responseBody;
    //    }
    //    catch (HttpRequestException e)
    //    {
    //        // 处理异常，例如显示错误消息
    //        return null;
    //    }
    //}
}
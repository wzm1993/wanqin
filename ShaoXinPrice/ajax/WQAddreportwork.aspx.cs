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
public partial class ajax_WQAddreportwork : Page_Base
{
    HttpClient client = new HttpClient();
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string sid = Request["sid"] == null ? "" : Request["sid"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string classer = Request["classer"] == null ? "" : Request["classer"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string workTime = Request["workTime"] == null ? "" : Request["workTime"];
            string reportNum1 = Request["reportNum1"] == null ? "" : Request["reportNum1"];
            string reportNum2 = Request["reportNum2"] == null ? "" : Request["reportNum2"];
            string reportNum3 = Request["reportNum3"] == null ? "" : Request["reportNum3"];
            string reason1 = Request["reason1"] == null ? "" : Request["reason1"];
            string reason2 = Request["reason2"] == null ? "" : Request["reason2"];
            string reportDate = Request["reportDate"] == null ? "" : Request["reportDate"];
            string username = Request["username"] == null ? "" : Request["username"];
            string workername = "";
            string productId = "";
            if (!string.IsNullOrEmpty(worker))
            {
                string sql = " SELECT * FROM Person where  cPersonCode = '" + worker + "'";
                DataTable Dt = Gettablebysql(sql);
                if (Dt.Rows.Count > 0)
                {
                    workername = Dt.Rows[0]["cPersonName"].ToString();
                }
            }
            if (!string.IsNullOrEmpty(sid))
            {
                string sql = " select * from T_Schedule where status = 0 and id = '"+sid+"'";
                DataTable Dt = Gettablebysql2(sql);
                if (Dt.Rows.Count > 0)
                {
                    productId = Dt.Rows[0]["productId"].ToString();
                }
            }
            if ((!string.IsNullOrEmpty(sid)) && (!string.IsNullOrEmpty(processCode)) && (!string.IsNullOrEmpty(worker)))
            {
                string sql001 = "insert into T_ReprotWork (prodcutID,scheduleID,worker,workerid,classer,workTime,reportNum1,reportNum2,reportNum3,reason1,reason2,reportDate,createrID,createDate) values ('"
                    + productId + "','" + sid + "','" + workername + "','" + worker  + "','" + classer + "','" + workTime + "','" + reportNum1 + "','" + reportNum2 + "','"
                    + reportNum3 + "','" + reason1 + "','" + reason2 + "','" + reportDate + "','" + username + "','" + DateTime.Now + "'); select @@identity;";
                object adds = Addbysqlgetid2(sql001);
                response.code = 0;
                response.msg = "新增成功";

                //try
                //{
                //    string url = "http://localhost/wqjk/InBound.asmx/AddOrderIn?id="+ adds; // 替换为你的API URL
                //    HttpContent content = new StringContent("", Encoding.UTF8, "text/plain");
                //    Task.Run(async () => {
                //        string result = await PostApiDataAsync(url, content); // 在后台线程中调用异步方法获取数据
                //        if (result != null)
                //        {
                //            //this.Invoke((MethodInvoker)delegate {
                //            //    textBox1.Text = result;
                //            //    string sqlinsert = "insert into T_Logs (params,status,createDate,msg) values ('调用收款单接口','0','" + DateTime.Now + "','接口同步成功')";
                //            //    int adds = Addbysqlgetid(sqlinsert);
                //            //}); // 更新UI显示结果，使用Invoke确保在UI线程中执行更新操作。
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
                    string url = "http://localhost/wqjk/InBound.asmx/AddOrderIn?id=" + adds;    // 替换为你的API URL
                    HttpResponseMessage responses =client.GetAsync(url).Result;
                    var data = responses.Content.ReadAsStringAsync().Result;
                    response.code = 0;
                    response.msg = "入库完成";
                }
            }
            else
            {
                response.code = 1;
                response.msg = "新增失败,请将数据填写完整";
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
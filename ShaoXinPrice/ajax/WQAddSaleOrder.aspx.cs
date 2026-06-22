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


using System.IO;
public partial class ajax_WQAddSaleOrder : Page_Base
{
    
    protected async void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        string rmsg = "";
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string sid = "0";
            string sql = " select * from T_SaleOrder where status = 0 and  id = '" + id + "'";
            DataTable Dt = Gettablebysql2(sql);
            
            if (Dt.Rows.Count > 0)
            {
                sid = Dt.Rows[0]["id"].ToString();
                rt ss = await LoadDataFromApiAsync(sid);
                response.code = Convert.ToInt32(ss.state);
                response.msg = ss.ErrorMsg;
                if (ss.state == "1")
                {
                    string sql2 = "delete from T_SaleOrder where id ='" + sid + "'";
                    int ii = Updatebysqlgetcount2(sql2);
                }
            }
            
        }
        catch (Exception ex)
        {
            rt ss = new rt();
            ss.state = "1";
            ss.ErrorMsg = ex.ToString();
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
                string url = "http://192.168.0.41/wqjk/saleorder.asmx/AddSaleOrder?id=" + sid;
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

    public class rt {
        public string state { get; set; }
        public string ErrorMsg { get; set; }
    }
}
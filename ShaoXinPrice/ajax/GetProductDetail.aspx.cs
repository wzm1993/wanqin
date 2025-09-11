using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetProductDetail : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string sql0 = "select * from T_Print where status = 0 and fromID ='"+id+"'";
            DataTable Dt0 = Gettablebysql2(sql0);
            if (Dt0.Rows.Count > 0)
            {
                response.totalRow = Dt0.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                response.data = JsonConvert.SerializeObject(Dt0, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
            }
            else {
                string sql = " SELECT a.*,Convert(varchar(20),case b.weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end) as weights FROM T_Product_b a left join T_Product b on a.pid = b.id where a.status = 0 and a.pid = '" + id + "'";
                DataTable Dt = Gettablebysql2(sql);
                response.totalRow = Dt.Rows.Count;
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                response.code = 0;
                response.msg = "获取成功";
            }
            
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
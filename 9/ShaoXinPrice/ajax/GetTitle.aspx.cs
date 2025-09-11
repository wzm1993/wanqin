using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetTitle : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {

            //string sql = "Select * from WZM_PriceType where status = 0 order by sort asc";
            string sql = "Select * from T_Title where status = 0  order by sort asc";
            DataTable Dt = Gettablebysql(sql);
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

            response.data = JsonConvert.SerializeObject(Dt, jsSettings);
            response.totalRow = Dt.Rows.Count;
            response.code = 0;
            response.msg = "获取成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
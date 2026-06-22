using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_UpdateneedNum : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string needNum = Request["needNum"] == null ? "0" : Request["needNum"];;
            string sql = " update T_Schedule set needNum = "+ needNum + " where id = '" + id + "' ";//price1 ='" + price1 + "',price2='',createDate=''
            int up = Updatebysqlgetcount2(sql);
            response.code = 0;
            response.msg = "修改成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
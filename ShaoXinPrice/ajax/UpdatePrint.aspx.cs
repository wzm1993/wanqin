using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_UpdatePrint : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string printnum = Request["printnum"] == null ? "1" : Request["printnum"];
            string sql = " update T_DownLoad set printNum = "+ printnum + " where id = '"+ id + "'" ;
            int up = Updatebysqlgetcount(sql);
            response.code = 0;
            response.msg = "编辑成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
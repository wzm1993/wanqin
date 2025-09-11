using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_DeleteTitle : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            if ((!string.IsNullOrEmpty(ID)))
            {
                if (ID != "39" || ID != "40" || ID != "41")
                {
                    string sql1 = "update T_Title set status = 1 where id='" + ID + "' ";
                    int Dt1 = Updatebysqlgetcount(sql1);

                    response.code = 0;
                    response.msg = "删除成功";
                }
                else {
                    response.code = 1;
                    response.msg = "该字段无法删除";
                }
                
            }
            else
            {
                response.code = 1;
                response.msg = "删除失败";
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
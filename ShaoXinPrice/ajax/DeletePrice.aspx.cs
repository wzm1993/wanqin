using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_DeletePrice : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            string userName = Request["userName"] == null ? "" : Request["userName"];
            if ((!string.IsNullOrEmpty(ID)))
            {
                //判断是否已使用，使用了则无法删除
                string sql1 = "update T_Material set status = 1,updaterID='" + userName + "',updateDate='" + DateTime.Now + "' where id in ("+ ID + ")";// id = '" + ID + "'
                int Dt1 = Updatebysqlgetcount2(sql1);

                response.code = 0;
                response.msg = "删除成功";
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
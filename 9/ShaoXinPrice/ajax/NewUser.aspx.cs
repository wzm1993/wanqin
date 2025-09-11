using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_NewUser : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string userID = Request.Form["userID"] == null ? "" : Request.Form["userID"];
            string roleID = Request.Form["roleID"] == null ? "" : Request.Form["roleID"];

            if ((!string.IsNullOrEmpty(userID)) && (!string.IsNullOrEmpty(roleID)))
            {
                string sql = "select count(*) from T_User where userID = '" + userID + "' and status = 0";
                int counts = Convert.ToInt32(Getobjectbysql(sql));

                if (counts > 0)
                {
                    response.code = 1;
                    response.msg = "新增失败，重复";
                }
                else
                {
                    string sql1 = "insert into T_User (userID,roleID) values ('" + userID + "','" + roleID + "');select @@identity; ";
                    int Dt1 = Updatebysqlgetcount(sql1);
                    response.code = 0;
                    response.msg = "保存成功";
                }


            }
            else
            {
                response.code = 1;
                response.msg = "编辑失败";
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
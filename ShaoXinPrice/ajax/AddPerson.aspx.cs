using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class ajax_AddPerson : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string loginname = Request["loginname"] == null ? "" : Request["loginname"];
            string userName = Request["userName"] == null ? "" : Request["userName"];
            string userpsd = Request["userpsd"] == null ? "" : Request["userpsd"];
            string roleid = Request["roleid"] == null ? "" : Request["roleid"];
            if ((!string.IsNullOrEmpty(loginname))&& (!string.IsNullOrEmpty(userName))&& (!string.IsNullOrEmpty(userpsd))&& (!string.IsNullOrEmpty(roleid)))
            {
                if (id != "")
                {
                    string sql2 = " update T_Users set loginname = '"+ loginname + "',userName='"+ userName + "',userpsd='"+ userpsd + "',roleid='"+ roleid + "' where userid = '" + id + "'";
                    int up = Updatebysqlgetcount2(sql2);
                }
                else {
                    //判断是否已有存货
                    string sql = " SELECT * FROM T_Users where state = 0 and loginname = '" + loginname + "'";
                    DataTable Dt = Gettablebysql2(sql);
                    if (Dt.Rows.Count > 0)
                    {
                        response.code = 0;
                        response.msg = "新增失败,已有该账号";
                        
                    }
                    else
                    {
                        string sql001 = "insert into T_Users (userName,loginname,userpsd,roleid,state) values ('" + userName + "','" + loginname + "','" + userpsd + "','" + roleid + "','0'); select @@identity;";
                        object adds = Addbysqlgetid2(sql001);
                        response.code = 0;
                        response.msg = "新增成功";
                    }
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
}
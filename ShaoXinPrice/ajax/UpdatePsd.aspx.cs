using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_UpdatePsd : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string psdold = Request["psdold"] == null ? "1" : Request["psdold"];
            string psdnew = Request["psdnew"] == null ? "" : Request["psdnew"];
            string userName = Request["userName"] == null ? "" : Request["userName"];
            string sql = "select * from T_Users where state = 0";
            DataTable Dt = Gettablebysql2(sql);
            Dictionary<string, string> ulist = new Dictionary<string, string>();
            foreach (DataRow item in Dt.Rows) {
                ulist[item["loginname"].ToString()] = item["userpsd"].ToString();
            }
            string psd = "";
            if (!ulist.TryGetValue(userName,out psd)) {
                response.code = 1;
                response.msg = "用户不存在";
            }
            else
            {
                if (psd != psdold)
                {
                    response.code = 1;
                    response.msg = "原始密码不正确";
                }
                else {
                    string sql2 = " update T_Users set userpsd ='" + psdnew + "' where loginname = '" + userName + "'";
                    int up = Updatebysqlgetcount2(sql2);
                }
            }
            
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
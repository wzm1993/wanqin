using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_WQUpdatePerson : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string psd = Request["psd"] == null ? "" : Request["psd"];
            string role = Request["role"] == null ? "" : Request["role"];
            string sql = " SELECT * FROM Person where cPersonCode = '" + id + "'";
            DataTable Dt = Gettablebysql(sql);
            if (Dt.Rows.Count > 0)
            {
                string sql1 = "select * from T_Users where state = 0 and username = '"+ Dt.Rows[0]["cPersonCode"] + "'";
                DataTable Dt1 = Gettablebysql2(sql1);
                if (Dt1.Rows.Count > 0)
                {
                    if (psd == "")
                    {
                        string sql2 = " update T_Users set roleid = '"+ role + "' where state = 0 and username = '" + Dt.Rows[0]["cPersonCode"] + "' ";//price1 ='" + price1 + "',price2='',createDate=''
                        int up = Updatebysqlgetcount2(sql2);
                    }
                    else {
                        string sql2 = " update T_Users set userpsd = '"+ psd + "',roleid = '" + role + "' where state = 0 and username = '" + Dt.Rows[0]["cPersonCode"] + "'";//price1 ='" + price1 + "',price2='',createDate=''
                        int up = Updatebysqlgetcount2(sql2);
                    }
                    
                }
                else {
                    string sql001 = "insert into T_Users (username,loginname,userpsd,state,roleid,companylist,allowcompany) values ('" + Dt.Rows[0]["cPersonCode"] + "','" + Dt.Rows[0]["cPersonName"] + "','123456','0','" + role + "','0','0'); select @@identity;";
                    object adds = Addbysqlgetid2(sql001);
                }
                response.code = 0;
                response.msg = "修改成功";
            }
            else {
                response.code = 1;
                response.msg = "修改失败";
            }
            ResponseWriteJson(response);

        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
            ResponseWriteJson(response);
        }
        
    }
}
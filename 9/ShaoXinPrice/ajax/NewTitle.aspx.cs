using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_NewTitle : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string name = Request.Form["name"] == null ? "" : Request.Form["name"];
            string sort = Request.Form["sort"] == null ? "" : Request.Form["sort"];
            string field = Request.Form["field"] == null ? "" : Request.Form["field"];

            if ((!string.IsNullOrEmpty(name)) && (!string.IsNullOrEmpty(sort)) && (!string.IsNullOrEmpty(field)))
            {
                string sql = "select count(*) from T_Title where field = '"+ field + "'";
                int counts = Convert.ToInt32(Getobjectbysql(sql));
                if(1>1)
                //if (counts>0)
                {
                    response.code = 1;
                    response.msg = "新增失败，字段重复";
                }
                else
                {
                    string sql1 = "insert into T_Title (name,sort,field) values ('" + name + "','" + sort + "','" + field + "');select @@identity; ";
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
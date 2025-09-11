using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ajax_AddUser : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            string typeID = Request["typeID"] == null ? "" : Request["typeID"];
            string datas = Request["datas"] == null ? "" : Request["datas"];

            if ((!string.IsNullOrEmpty(ID)) && (!string.IsNullOrEmpty(typeID)) && (!string.IsNullOrEmpty(datas)))
            {
                if (string.IsNullOrEmpty(ID) || ID == "0")
                {
                    string sql2 = "insert into T_User (" + typeID + ") values ('" + datas + "');select @@identity; ";
                    int Dt2 = Addbysqlgetid(sql2);
                }
                else
                {
                    string sql1 = "update T_User set " + typeID + " = " + datas + " where id='" + ID + "' ";
                    int Dt1 = Updatebysqlgetcount(sql1);
                }

                response.code = 0;
                response.msg = "编辑成功";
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
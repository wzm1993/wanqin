using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_AddStandard : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            string typeID = Request["typeID"] == null ? "" : Request["typeID"];
            string datas = Request["datas"] == null ? "" : Request["datas"];
            string sort = Request["sort"] == null ? "" : Request["sort"];
            string inventory = Request["inventory"] == null ? "" : Request["inventory"];
            string customer = Request["customer"] == null ? "" : Request["customer"];
            string role = Request["role"] == null ? "" : Request["role"];
            if ((!string.IsNullOrEmpty(datas)) && (!string.IsNullOrEmpty(typeID)) && (!string.IsNullOrEmpty(sort)) && (!string.IsNullOrEmpty(inventory) && (!string.IsNullOrEmpty(customer))))
            {
                string sql0 = "update T_Standard set status = 1 where inventory = '" + inventory + "' and customer = '"+ customer + "' and  field = '" + typeID + "' and sort ='" + sort + "'";
                int counts = Updatebysqlgetcount(sql0);
                string sql = "insert into T_Standard (orderID,customer,inventory,field,value,sort) values ('" + ID + "','"+ customer + "','" + inventory + "','" + typeID + "','" + datas + "','" + sort + "');select @@identity;";
                int Dt = Addbysqlgetid(sql);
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
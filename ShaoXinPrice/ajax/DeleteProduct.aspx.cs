using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_DeleteProduct : Page_Base
{ 
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            if ((!string.IsNullOrEmpty(ID)))
            {
                string sql1 = "update T_Product_New set status = 1 where id='" + ID + "' ";
                int Dt1 = Updatebysqlgetcount2(sql1);
                string sql3 = "update T_Product_b set status = 1 where pID in (select id from T_Product where status = 0 and inventoryName in (select productName from T_Product_New where id = '" + ID + "'))";
                int Dt3 = Updatebysqlgetcount2(sql3);
                string sql2 = "update T_Product set status = 1 where status = 0 and inventoryName in (select productName from T_Product_New where id = '" + ID + "') ";
                int Dt2 = Updatebysqlgetcount2(sql2);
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
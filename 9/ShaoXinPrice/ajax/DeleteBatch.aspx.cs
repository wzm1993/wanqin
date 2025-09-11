using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_DeleteBatch : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            if ((!string.IsNullOrEmpty(ID)))
            {
                string sql4 = "select * from T_Batch where id = '" + ID + "'";
                DataTable Dt4 = Gettablebysql(sql4);
                
                string sql2 = "update T_Order set status = 1 where orderID in (select id from T_Inventory  where inventoryID = '" + Dt4.Rows[0]["inventoryID"] + "' and batch = '" + Dt4.Rows[0]["batch"] + "')";
                int Dt2 = Updatebysqlgetcount(sql2);
                string sql1 = "update T_Inventory set status = 1 where inventoryID = '" + Dt4.Rows[0]["inventoryID"] + "' and batch = '" + Dt4.Rows[0]["batch"] + "' ";
                int Dt1 = Updatebysqlgetcount(sql1);
                string sql0 = "delete from T_Batch where id = '" + ID + "'";
                int Dt0 = Deletebysqlgetcount(sql0);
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
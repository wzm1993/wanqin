using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_WQDeleteIn : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            if ((!string.IsNullOrEmpty(ID)))
            {
                string sql2 = "select ID,cCode from RdRecord01 where ID in (select uid from [DB_WanQing].[dbo].[T_In] where id = '" + ID + "')";
                DataTable Dt2 = Gettablebysql(sql2);
                if (Dt2.Rows.Count > 0)
                {
                    response.code = 1;
                    response.msg = "删除失败,请先删除U8入库单";
                }
                else {
                    string sql1 = "update T_In set status = 1 where id='" + ID + "' ";
                    int Dt1 = Updatebysqlgetcount2(sql1);

                    response.code = 0;
                    response.msg = "删除成功";
                }
                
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
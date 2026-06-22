using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQDelReportWoek : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            string username = Request["username"] == null ? "" : Request["username"];
            if ((!string.IsNullOrEmpty(ID)))
            {
                string sql2 = "select ID,cCode from RdRecord10 where ID in (select uid from [DB_WanQing].[dbo].[T_ReprotWork] where id = '" + ID + "')";
                DataTable Dt2 = Gettablebysql(sql2);
                string sql3 = "select ID,cCode from RdRecord10 where ID in (select uid2 from [DB_WanQing].[dbo].[T_ReprotWork] where id = '" + ID + "')";
                DataTable Dt3 = Gettablebysql(sql3);
                string sql4 = "select ID,cCode from RdRecord10 where ID in (select uid3 from [DB_WanQing].[dbo].[T_ReprotWork] where id = '" + ID + "')";
                DataTable Dt4 = Gettablebysql(sql4);
                if (Dt2.Rows.Count > 0 || Dt3.Rows.Count > 0 || Dt4.Rows.Count > 0)
                {
                    response.code = 1;
                    string rmsg = "删除失败,请先删除U8";
                    if (Dt2.Rows.Count > 0) {
                        rmsg += "产成品入库单(合格)";
                    }
                    if (Dt3.Rows.Count > 0)
                    {
                        rmsg += "产成品入库单(责废)";
                    }
                    if (Dt4.Rows.Count > 0)
                    {
                        rmsg += "产成品入库单(料废)";
                    }
                    response.msg = rmsg;
                }
                else
                {
                    string sql1 = "update T_ReprotWork set status = 1 where id='" + ID + "' ";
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
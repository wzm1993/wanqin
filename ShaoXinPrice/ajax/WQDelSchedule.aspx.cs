using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class ajax_WQDelSchedule : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            if ((!string.IsNullOrEmpty(ID)))
            {
                string sql2 = "select * from T_Out where status = 0 and outtype='生产' and outid = '" + ID + "'";
                DataTable Dt2 = Gettablebysql2(sql2);
                string sql3 = "select * from T_ReprotWork where status = 0 and scheduleID = '" + ID + "'";
                DataTable Dt3 = Gettablebysql2(sql3);
                if (Dt2.Rows.Count < 1 && Dt3.Rows.Count < 1)
                {
                    string sql1 = "update T_Schedule set status = 1 where id='" + ID + "' ";
                    int Dt1 = Updatebysqlgetcount2(sql1);

                    response.code = 0;
                    response.msg = "删除成功";
                    
                }
                else {
                    string msg = "";
                    if (Dt2.Rows.Count > 0) {
                        msg += "请先删除领料记录，";
                    }
                    if (Dt3.Rows.Count > 0)
                    {
                        msg += "请先删除报工记录，";
                    }
                    response.code = 1;
                    response.msg = "删除失败,"+msg;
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
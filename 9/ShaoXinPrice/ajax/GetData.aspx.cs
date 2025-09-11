using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetData : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string startDate = (Request["startDate"] == null|| Request["startDate"].ToString()=="") ? "2000-01-01" : Request["startDate"];
            string endDate = (Request["endDate"] == null|| Request["endDate"].ToString() == "") ? DateTime.Now.ToShortDateString() : Request["endDate"];
            string inventory = Request["inventory"] == null ? "" : Request["inventory"];

            
            string sql = "select id,inventory, convert(varchar(12),testDate,23) as testDate,batch,testItem,sort,ys1,ys2,ys3,ys4,ls1,ls2,ls3,ls4,ls5,jq1,jq2,jq3,jq4,rb1,rb2,rb3,rb4,wq1,wq2,wq3,wd,pk,lj,remark,status,excelID from V_Order_b where status = 0 " +
                " and ((testDate>='"+ startDate + "' and testDate <='" + endDate + "') or testDate is null) and inventory = '" + inventory + "' "+
                " order by sort desc,testDate desc";// and inventory='' and testDate>='' and testDate<=''
            DataTable Dt = Gettablebysql(sql);
            //DataRow insertRow = Dt.NewRow();
            //insertRow["testDate"] = "50RS性能汇总";
            //Dt.Rows.InsertAt(insertRow,0);
            response.data = Dt;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

            response.data = JsonConvert.SerializeObject(Dt, jsSettings);
            response.totalRow = Dt.Rows.Count;
            response.code = 0;
            response.msg = "获取成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
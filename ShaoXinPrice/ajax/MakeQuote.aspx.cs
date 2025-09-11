using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_MakeQuote : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string checklist = Request["checklists"] == null ? "" : Request["checklists"];
            string maker = Request["maker"] == null ? "" : Request["maker"];
            string sql0 = "update T_Quote set status = 1 where makerID = '"+ maker + "'";
            int data0 = Updatebysqlgetcount2(sql0);
            if (checklist != "") {
                string sql = "select * from T_Product where status = 0 and id in (" + checklist + ")";
                DataTable Dt = Gettablebysql2(sql);
                foreach (DataRow item in Dt.Rows)
                {
                    string addsql = "insert into T_Quote (pID,inventoryID,inventoryName,sum1,sum2,sum3,sum4,makerID,makeTime,orderDate) values ('" + item["id"] + "','" + item["inventoryID"] + "','" + item["inventoryName"] + "','0','0','0','0','" + maker + "','" + DateTime.Now + "','" + DateTime.Now.ToShortDateString() + "'); select @@identity;";
                    var addcount = Addbysqlgetid2(addsql);
                }
            }
            
            response.code = 0;
            response.msg = "保存成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
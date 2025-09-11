using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_MakeMaterialPrice : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string checkstring = Request["checkstring"] == null ? "" : Request["checkstring"];
            string maker = Request["maker"] == null ? "" : Request["maker"];
            string makeTime = Request["makeTime"] == null ? DateTime.Now.ToShortDateString() : Request["makeTime"];
            if (checkstring != "") {
                string sql = "select * from T_Product_b where id in ("+ checkstring + ")";
                DataTable Dt = Gettablebysql2(sql);
                string mlist = "";
                foreach (DataRow item in Dt.Rows) {
                    mlist += "'"+ item["inventoryName"]+"',";
                }
                //0 使用中 1 作废 2 历史
                string sql3 = "Update T_Material2 set status = 1 where addDate = '"+ makeTime + "' and createrID = '"+ maker + "'";
                if (mlist != "") {
                    mlist = mlist.Substring(0, mlist.Length - 1);
                    sql3 += " and productName in ("+ mlist + ")";
                }
                var upcount = Updatebysqlgetcount2(sql3);
                foreach (DataRow item in Dt.Rows) {
                    //string sql4 = " update T_Material set status = 2,updaterID='" + maker + "',updateDate='" + DateTime.Now + "' where productName = '" + Dt.Rows[0]["inventoryID"] + "' and status = 0";//id = '" + id + "'
                    //int up4 = Updatebysqlgetcount2(sql4);
                    string price = Request[item["id"].ToString()] == null ? "0" : Request[item["id"].ToString()];
                    string sql2 = "insert into T_Material2 (productName,price,addDate,createrID,createDate) " +
                        "values ('"+ item["inventoryName"] +"','"+ price + "','" + makeTime + "','" + maker + "','" + DateTime.Now + "')";
                    var addcount = Addbysqlgetid2(sql2);
                }
            }
            
            //string checklist = Request["checklists"] == null ? "" : Request["checklists"];
            //string maker = Request["maker"] == null ? "" : Request["maker"];
            //string sql = "select * from T_Product where status = 0 and id in (" + checklist + ")";
            //DataTable Dt = Gettablebysql2(sql);
            //foreach (DataRow item in Dt.Rows)
            //{
            //    string addsql = "insert into T_Quote (inventoryID,inventoryName,sum1,sum2,sum3,sum4,makerID,makeTime,orderDate) values ('" + item["inventoryID"] + "','" + item["inventoryName"] + "','0','0','0','0','" + maker + "','" + DateTime.Now + "','" + DateTime.Now.ToShortDateString() + "'); select @@identity;";
            //    var addcount = Addbysqlgetid2(addsql);
            //}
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
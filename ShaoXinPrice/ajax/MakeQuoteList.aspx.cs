using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_MakeQuoteList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string checkstring = Request["checkstring"] == null ? "" : Request["checkstring"];
            string maker = Request["maker"] == null ? "" : Request["maker"];
            string makeTime = Request["makeTime"] == null ? DateTime.Now.ToShortDateString() : Request["makeTime"];
            if (checkstring != "")
            {
                string sql = "select * from T_Quote where id in (" + checkstring + ")";
                DataTable Dt = Gettablebysql2(sql);
                //0 使用中 1 作废
                //string sql3 = "Update T_Quote set status = 1 where addDate = '" + makeTime + "' and createrID = '" + maker + "'";
                //var upcount = Updatebysqlgetcount2(sql3);
                foreach (DataRow item in Dt.Rows)
                {
                    string sum1 = Request[item["id"].ToString() + "sum1"] == null ? "0" : Request[item["id"].ToString() + "sum1"];
                    string sum2 = Request[item["id"].ToString() + "sum2"] == null ? "0" : Request[item["id"].ToString() + "sum2"];
                    string sum3 = Request[item["id"].ToString() + "sum3"] == null ? "0" : Request[item["id"].ToString() + "sum3"];
                    string sum4 = Request[item["id"].ToString() + "sum4"] == null ? "0" : Request[item["id"].ToString() + "sum4"];
                    string sum5 = Request[item["id"].ToString() + "sum5"] == null ? "0" : Request[item["id"].ToString() + "sum5"];
                    string sql2 = "update T_Quote set sum1='"+ sum1 + "',sum2='"+ sum2 + "',sum3='"+ sum5 + "',sum4='"+(Convert.ToDecimal(sum1)+ Convert.ToDecimal(sum2) + Convert.ToDecimal(sum5)) +"',status =2 where id='"+item["id"]+"'";
                    var addcount = Addbysqlgetid2(sql2);
                    string sql5 = "select * from T_Quote_b where pID = '" + item["id"] + "' and sort in (14,15) and status = 0 ";
                    DataTable Dt5 = Gettablebysql2(sql5);
                    if (Dt5.Rows.Count > 1)
                    {
                        foreach (DataRow items in Dt5.Rows)
                        {
                            string sql3 = "update T_Quote_b set status = 1 where id = '" + items["id"] + "' and sort in (14,15) and status = 0 ";
                            int upnum = Updatebysqlgetcount2(sql3);
                            string sql4 = "insert into T_Quote_b (pID,sort,inventoryID,inventoryName,pAmount,pRemark,makerID,makeTime) values ('" + item["id"] + "','14','生产费用','生产费用','" + sum3 + "','" + items["pRemark"] + "','" + maker + "','" + DateTime.Now + "'); select @@identity;";
                            object addnum = Addbysqlgetid2(sql4);
                        }
                    }
                    else {
                        string sql3 = "update T_Quote_b set status = 1 where pid = '" + item["id"] + "' and sort in (14,15) and status = 0 ";
                        int upnum = Updatebysqlgetcount2(sql3);
                        string sql4 = "insert into T_Quote_b (pID,sort,inventoryID,inventoryName,pAmount,pRemark,makerID,makeTime) values ('" + item["id"] + "','14','生产费用','生产费用','" + sum3 + "','','" + maker + "','" + DateTime.Now + "'); select @@identity;";
                        object addnum = Addbysqlgetid2(sql4);
                        string sql6 = "insert into T_Quote_b (pID,sort,inventoryID,inventoryName,pAmount,pRemark,makerID,makeTime) values ('" + item["id"] + "','15','包装费用','包装费用','" + sum4 + "','','" + maker + "','" + DateTime.Now + "'); select @@identity;";
                        object addnum6 = Addbysqlgetid2(sql6);
                    }
                    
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
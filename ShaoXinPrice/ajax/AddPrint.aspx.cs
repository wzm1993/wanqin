using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class ajax_AddPrint : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string pname = Request["pname"] == null ? "" : Request["pname"];
            string weight = Request["weight"] == null ? "" : Request["weight"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string fname = Request["fname"] == null ? "" : Request["fname"];
            string maker = Request["maker"] == null ? "" : Request["maker"];
            string wetTemp = Request["wetTemp"] == null ? "" : Request["wetTemp"];
            string wetTime = Request["wetTime"] == null ? "" : Request["wetTime"];
            string gasTemp = Request["gasTemp"] == null ? "" : Request["gasTemp"];
            string gasTime = Request["gasTime"] == null ? "" : Request["gasTime"];
            string pTime = Request["pTime"] == null ? "" : Request["pTime"];
            string sum1 = Request["sum1"] == null ? "0" : Request["sum1"];
            string sum4 = Request["sum4"] == null ? "0" : Request["sum4"];
            string sum6 = Request["sum6"] == null ? "0" : Request["sum6"];
            if (1==1)
            {
                //新增
                string sql1 = "update T_Print set status = 1 where fromid = '"+id+"'";
                object adds = Updatebysqlgetcount2(sql1);
                for (var i = 1; i < 14; i++)
                {
                    string field1 = "inventoryID" + i;
                    string field2 = "pnum" + i;
                    string field4 = "puse" + i;
                    string field7 = "premark" + i;
                    string inventoryIDs = Request[field1] == null ? "" : Request[field1];
                    string pnum = Request[field2] == null ? "" : Request[field2];
                    string puse = Request[field4] == null ? "" : Request[field4];
                    string premark = Request[field7] == null ? "" : Request[field7];
                    if (i > 9)
                    {
                        if (inventoryIDs != "")
                        {
                            string sql2 = "insert into T_Print (inventoryName, MinventoryName,weight,batch,fname,wetTemp,wetTime,gasTemp,gasTime,pTime,pUse, pNum, pRemark,sum1," +
                    " sum4, sum6, maker, fromID, makeTime,sort) values ('" + inventoryIDs + "','" + pname + "','" + weight + "','" + batch + "','" + fname + "','" + wetTemp + "','" + wetTime + "','" + gasTemp + "','" + gasTime + "','" + pTime + "','" + puse + "','" + pnum + "','" + premark + "','" + sum1 + "','" + sum4 + "','" + sum6 + "','" + maker + "','" + id+ "','" + DateTime.Now + "','"+i+"'); select @@identity;";
                            object adds2 = Addbysqlgetid2(sql2);
                        }

                    }
                    else
                    {
                        if (inventoryIDs != "")
                        {
                            string sql2 = "insert into T_Print (inventoryName, MinventoryName,weight,batch,fname,wetTemp,wetTime,gasTemp,gasTime,pTime,pUse, pNum, pRemark,sum1," +
                    " sum4, sum6, maker, fromID, makeTime,sort) values ('" + inventoryIDs + "','" + pname + "','" + weight + "','" + batch + "','" + fname + "','" + wetTemp + "','" + wetTime + "','" + gasTemp + "','" + gasTime + "','" + pTime + "','" + puse + "','" + pnum + "','" + premark + "','" + sum1 + "','" + sum4 + "','" + sum6 + "','" + maker + "','" + id + "','" + DateTime.Now + "','" + i + "'); select @@identity;";
                            object adds2 = Addbysqlgetid2(sql2);
                        }

                    }

                }
                response.code = 0;
                response.msg = "新增成功";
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
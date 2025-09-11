using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
using System.Text;
public partial class ajax_AddProduct : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string inventoryID = Request["inventoryID"] == null ? "" : Request["inventoryID"];
            string inventoryType = Request["inventoryType"] == null ? "" : Request["inventoryType"];
            string weights = Request["weights"] == null ? "" : Request["weights"];
            string producter = Request["producter"] == null ? "" : Request["producter"];
            string producter2 = Request["producter2"] == null ? "" : Request["producter2"];
            string producter3 = Request["producter3"] == null ? "" : Request["producter3"];
            string yield = Request["yield"] == null ? "1" : Request["yield"];
            string pname = Request["pname"] == null ? "" : Request["pname"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string fname = Request["fname"] == null ? "" : Request["fname"];
            string maker = Request["maker"] == null ? "" : Request["maker"];
            string premark2 = Request["premark"] == null ? "" : Request["premark"];
            string stress = Request["stress"] == null ? "" : Request["stress"];
            string gasTemp = Request["gasTemp"] == null ? "" : Request["gasTemp"];
            string gasTime = Request["gasTime"] == null ? "" : Request["gasTime"];
            string wetTemp = Request["wetTemp"] == null ? "" : Request["wetTemp"];
            string wetTime = Request["wetTime"] == null ? "" : Request["wetTime"];
            string pTime = Request["pTime"] == null ? "" : Request["pTime"];
            string sum1 = Request["sum1"] == "" ? "0" : Request["sum1"];
            string sum2 = Request["sum2"] == "" ? "0" : Request["sum2"];
            string sum3 = Request["sum3"] == "" ? "0" : Request["sum3"];
            string sum4 = Request["sum4"] == "" ? "0" : Request["sum4"];
            string sum5 = Request["sum5"] == "" ? "0" : Request["sum5"];
            string sum6 = Request["sum6"] == "" ? "0" : Request["sum6"];
            string sum7 = Request["sum7"] == "" ? "0" : Request["sum7"];
            string sum8 = Request["sum8"] == "" ? "0" : Request["sum8"];
            string sum9 = Request["sum9"] == "" ? "0" : Request["sum9"];
            string sum10 = Request["sum10"] == "" ? "0" : Request["sum10"];
            if (string.IsNullOrEmpty(id))
            {
                //新增
                string sql1 = "insert into T_Product (inventoryID, inventoryName, inventoryType, weights, producter,producter2,producter3,yield," +
                    " batch, fname, maker,premark,stress,gasTemp,gasTime,wetTemp,wetTime,pTime, sum1, sum2, sum3, sum4, sum5, sum6, sum7, sum8, sum9, sum10, makeTime) values ('" + inventoryID + "','" + pname + "','"+ inventoryType + "','" 
                    + weights + "','"+ producter + "','" + producter2 + "','" + producter3 + "','"+ yield + "','"+ batch + "','"+ fname + "','"+ maker + "','" + premark2 + "','" + stress + "','" + gasTemp + "','" + gasTime + "','" + wetTemp + "','" + wetTime + "','" + pTime + "','" + sum1 
                    + "','"+ sum2 + "','"+ sum3 + "','"+ sum4 + "','"+ sum5 + "','" + sum6 + "','" + sum7 + "','" + sum8 + "','" + sum9 + "','" + sum10 + "','" + DateTime.Now + "'); select @@identity;";
                object adds = Addbysqlgetid2(sql1);
                for (var i = 1; i < 14; i++)
                {
                    string field1 = "inventoryID" + i;
                    string field2 = "pnum" + i;
                    string field3 = "pweight" + i;
                    string field4 = "pprice" + i;
                    string field5 = "psumprice" + i;
                    string field6 = "puse" + i;
                    string field7 = "premark" + i;
                    string inventoryIDs = Request[field1] == null ? "" : Request[field1];
                    string pnum = Request[field2] == "" ? "0" : Request[field2];
                    string pweight = Request[field3] == "" ? "0" : Request[field3];
                    string pprice = Request[field4] == "" ? "0" : Request[field4];
                    string psumprice = Request[field5] == "" ? "0" : Request[field5];
                    string puse = Request[field6] == "" ? "0" : Request[field6];
                    string premark = Request[field7] == null ? "" : Request[field7];
                    if (!string.IsNullOrEmpty(premark))
                    {
                        StringBuilder sb = new StringBuilder(premark);
                        sb.Replace("<table", "<table border=\"1\" style=\"border-collapse:collapse;border:solid 1px;width:100%;\"");
                        premark = sb.ToString();
                    }
                    if (i > 9)
                    {
                        //    if (inventoryIDs != "") {
                        //        string sql2 = "insert into T_Product_b (pID, inventoryID, inventoryName,sort, pNum, pWeight, makerID, makeTime) values ('" + adds.ToString() + "','" + inventoryIDs + "','" + inventoryIDs + "','" + (i ) + "','"
                        //+ pnum + "','" + pweight + "','" + maker
                        //+ "','" + DateTime.Now + "'); select @@identity;";
                        //        object adds2 = Addbysqlgetid2(sql2);
                        //    }
                        if (inventoryIDs != "")
                        {
                            string sql2 = "insert into T_Product_b (pID, inventoryID, inventoryName,sort, pNum, pWeight, pPrice, pSumPrice, pUse, " +
                        "pRemark, makerID, makeTime) values ('" + adds.ToString() + "','" + inventoryIDs + "','" + inventoryIDs + "','" + (i) + "','"
                    + pnum + "','" + pweight + "','" + pprice + "','" + psumprice + "','" + puse + "','" + premark + "','" + maker
                    + "','" + DateTime.Now + "'); select @@identity;";
                            object adds2 = Addbysqlgetid2(sql2);
                        }
                    }
                    else {
                        if(inventoryIDs != ""){
                            string sql2 = "insert into T_Product_b (pID, inventoryID, inventoryName,sort, pNum, pWeight, pPrice, pSumPrice, pUse, " +
                        "pRemark, makerID, makeTime) values ('" + adds.ToString() + "','" + inventoryIDs + "','" + inventoryIDs + "','" + (i ) + "','"
                    + pnum + "','" + pweight + "','" + pprice + "','" + psumprice + "','" + puse + "','" + premark + "','" + maker
                    + "','" + DateTime.Now + "'); select @@identity;";
                            object adds2 = Addbysqlgetid2(sql2);
                        }
                        
                    }
                        
                }
                response.data = adds;
                response.code = 0;
                response.msg = "新增成功";
            }
            else {
                //编辑
                string sql1 = "update T_Product set inventoryID='"+ inventoryID + "', inventoryName='"+ pname + "', inventoryType='"+ inventoryType + "', weights='"
                    + weights + "', producter='"+ producter + "', producter2='" + producter2 + "', producter3='" + producter3 + "',yield='" + yield + "'," + " batch='"+ batch + "', fname='"+ fname + "', maker='"
                    + maker + "',premark='" + premark2 + "',stress='" + stress + "',gasTemp='" + gasTemp + "',gasTime='" + gasTime + "',wetTemp='" + wetTemp + "',wetTime='" + wetTime + "',pTime='" + pTime + "', sum1='" + sum1 + "', sum2='"+ sum2 + "', sum3='"+ sum3 + "', sum4='"+ sum4 + "', sum5='"+ sum5 + "', sum6='" + sum6 + "', sum7='" + sum7 + "', sum8='" + sum8 + "', sum9='" + sum9 + "', sum10='" + sum10 + "', updateTime='"
                    + DateTime.Now + "' where  id = '" + id + "'";
                int up = Updatebysqlgetcount2(sql1);
                string sql2 = "update T_Product_b set status = 1 where pid = '" + id + "'";
                int up2 = Updatebysqlgetcount2(sql2);
                for (var i = 1; i < 15; i++)
                {
                    string field1 = "inventoryID" + i;
                    string field2 = "pnum" + i;
                    string field3 = "pweight" + i;
                    string field4 = "pprice" + i;
                    string field5 = "psumprice" + i;
                    string field6 = "puse" + i;
                    string field7 = "premark" + i;
                    string inventoryIDs = Request[field1] == null ? "" : Request[field1];
                    string pnum = Request[field2] == "" ? "0" : Request[field2];
                    string pweight = Request[field3] == "" ? "0" : Request[field3];
                    string pprice = Request[field4] == "" ? "0" : Request[field4];
                    string psumprice = Request[field5] == "" ? "0" : Request[field5];
                    string puse = Request[field6] == "" ? "0" : Request[field6];
                    string premark = Request[field7] == null ? "" : Request[field7];
                    if (!string.IsNullOrEmpty(premark))
                    {
                        StringBuilder sb = new StringBuilder(premark);
                        sb.Replace("border=\"1\" style=\"border - collapse:collapse; border: solid 1px; width: 100 %;\"", "");
                        sb.Replace("<table", "<table border=\"1\" style=\"border-collapse:collapse;border:solid 1px;width:100%;\"");
                        premark = sb.ToString();
                    }
                    if (i > 9)
                    {
                        if (inventoryIDs != "") {
                            string sql3 = "insert into T_Product_b (pID, inventoryID, inventoryName,sort, pNum, pWeight, pPrice, pSumPrice, pUse, " +
                        "pRemark, makerID, makeTime) values ('" + id + "','" + inventoryIDs + "','" + inventoryIDs + "','" + (i) + "','"
                    + pnum + "','" + pweight + "','" + pprice + "','" + psumprice + "','" + puse + "','" + premark + "','" + maker
                    + "','" + DateTime.Now + "'); select @@identity;";
                            object adds2 = Addbysqlgetid2(sql3);
                        }
                            
                    }
                    else {
                        if (inventoryIDs != "") {
                            string sql3 = "insert into T_Product_b (pID, inventoryID, inventoryName,sort, pNum, pWeight, pPrice, pSumPrice, pUse, " +
                        "pRemark, makerID, makeTime) values ('" + id + "','" + inventoryIDs + "','" + inventoryIDs + "','" + (i ) + "','"
                    + pnum + "','" + pweight + "','" + pprice + "','" + psumprice + "','" + puse + "','" + premark + "','" + maker
                    + "','" + DateTime.Now + "'); select @@identity;";
                            object adds2 = Addbysqlgetid2(sql3);
                        }
                            
                    }

                    response.data = id;
                    response.code = 0;
                    response.msg = "修改成功";
                }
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
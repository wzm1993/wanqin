using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_MakeQuoteDetail : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string maker = Request["maker"] == null ? "" : Request["maker"];
            string addDate = Request["addDate"] == null ? "" : Request["addDate"];
            string id = Request["id"] == null ? "" : Request["id"];
            if (id == "")
            {
                string inventoryID = Request["inventoryID"] == null ? "" : Request["inventoryID"];
                string sum2 = Request["sum2"] == "" ? "0" : Request["sum2"];
                string sum4 = Request["sum4"] == "" ? "0" : Request["sum4"];
                string sum5 = Request["sum5"] == "" ? "0" : Request["sum5"];
                string psum = Request["psum"] == "" ? "0" : Request["psum"];
                string addsql = "insert into T_Quote (inventoryID,inventoryName,sum1,sum2,sum3,sum4,makerID,makeTime,orderDate) " +
                    "values ('" + inventoryID + "','" + inventoryID + "','"+ sum2 + "','" + sum4 + "','" + sum5 + "','"+psum+"','" + maker + "','" + DateTime.Now + "','" + DateTime.Now.ToShortDateString() + "'); select @@identity;";
                object addid = Addbysqlgetid2(addsql);
                id = addid.ToString();
                for (var i = 1; i < 14; i++) {
                    string iname = "inventoryID" + i;
                    string inventoryName = Request[iname] == null ? "" : Request[iname];
                    string pweight = Request["pweight"+i] == "" ? "0" : Request["pweight" + i];
                    string pprice = Request["pprice" + i] == "" ? "0" : Request["pprice" + i];
                    string psumprice = Request["psumprice" + i] == "" ? "0" : Request["psumprice" + i];
                    if (inventoryName != "")
                    {
                        string sql4 = "insert into T_Quote_b (pID,sort,inventoryID,inventoryName,pWeight,pPrice,pAmount,pRemark,makerID,makeTime) values ('" + addid + "','" + i + "','"
                            + inventoryName + "','" + inventoryName + "','" + pweight + "','" + pprice + "','" + psumprice + "','','" + maker + "','" + DateTime.Now + "'); select @@identity;";
                        object addid4 = Addbysqlgetid2(sql4);
                    }
                }
                for (var i = 14; i < 17; i++) {
                    string pprice = Request["pprice" + i] == "" ? "0" : Request["pprice" + i];
                    string premark = Request["premark" + i] == null ? "" : Request["premark" + i];
                    string inventoryName = "";
                    if (i == 14) {
                        inventoryName = "生产费用";
                    }
                    if (i == 15)
                    {
                        inventoryName = "包装费用";
                    }
                    if (i == 16)
                    {
                        inventoryName = "其他费用";
                    }
                    string sql6 = "insert into T_Quote_b (pID,sort,inventoryID,inventoryName,pAmount,pRemark,makerID,makeTime) values ('" + addid + "','" + i + "','"
                            + inventoryName + "','" + inventoryName + "','" + pprice + "','" + premark + "','" + maker + "','" + DateTime.Now + "'); select @@identity;";
                    object addid6 = Addbysqlgetid2(sql6);
                }
            }
            else
            {
                string inventoryID = Request["inventoryID"] == null ? "" : Request["inventoryID"];
                string sum2 = Request["sum2"] == "" ? "0" : Request["sum2"];
                string sum4 = Request["sum4"] == "" ? "0" : Request["sum4"];
                string sum5 = Request["sum5"] == "" ? "0" : Request["sum5"];
                string psum = Request["psum"] == "" ? "0" : Request["psum"];
                string addsql = "update T_Quote set sum1='"+ sum2 + "',sum2='" + sum4 + "',sum3='" + sum5 + "',sum4='" + psum + "' where id = '" + id + "' ";
                object addid = Updatebysqlgetcount2(addsql);
                string upsql = "update T_Quote_b set status = 1 where pid = '" + addid + "'";
                int upnum = Updatebysqlgetcount2(upsql);
                for (var i = 1; i < 14; i++)
                {
                    string iname = "inventoryID" + i;
                    string inventoryName = Request[iname] == null ? "" : Request[iname];
                    string pweight = Request["pweight" + i] == "" ? "0" : Request["pweight" + i];
                    string pprice = Request["pprice" + i] == "" ? "0" : Request["pprice" + i];
                    string psumprice = Request["psumprice" + i] == "" ? "0" : Request["psumprice" + i];
                    if (inventoryName != "")
                    {
                        string sql4 = "insert into T_Quote_b (pID,sort,inventoryID,inventoryName,pWeight,pPrice,pAmount,pRemark,makerID,makeTime) values ('" + addid + "','" + i + "','"
                            + inventoryName + "','" + inventoryName + "','" + pweight + "','" + pprice + "','" + psumprice + "','','" + maker + "','" + DateTime.Now + "'); select @@identity;";
                        object addid4 = Addbysqlgetid2(sql4);
                    }
                }
                for (var i = 14; i < 17; i++)
                {
                    string pprice = Request["pprice" + i] == "" ? "0" : Request["pprice" + i];
                    string premark = Request["premark" + i] == null ? "" : Request["premark" + i];
                    string inventoryName = "";
                    if (i == 14)
                    {
                        inventoryName = "生产费用";
                    }
                    if (i == 15)
                    {
                        inventoryName = "包装费用";
                    }
                    if (i == 16)
                    {
                        inventoryName = "其他费用";
                    }
                    string sql6 = "insert into T_Quote_b (pID,sort,inventoryID,inventoryName,pAmount,pRemark,makerID,makeTime) values ('" + addid + "','" + i + "','"
                            + inventoryName + "','" + inventoryName + "','" + pprice + "','" + premark + "','" + maker + "','" + DateTime.Now + "'); select @@identity;";
                    object addid6 = Addbysqlgetid2(sql6);
                }
            }
            response.data = id;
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
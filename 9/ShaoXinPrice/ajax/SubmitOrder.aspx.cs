using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_SubmitOrder : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            string inventoryID = Request["inventoryID"] == null ? "" : Request["inventoryID"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string other1 = Request["other1"] == null ? "" : Request["other1"];
            string other2 = Request["other2"] == null ? "" : Request["other2"];
            string other3 = Request["other3"] == null ? "" : Request["other3"];
            string other4 = Request["other4"] == null ? "" : Request["other4"];
            string other5 = Request["other5"] == null ? "" : Request["other5"];
            string other6 = Request["other6"] == null ? "" : Request["other6"];
            string other7 = Request["other7"] == null ? "" : Request["other7"];
            string other8 = Request["other8"] == null ? "" : Request["other8"];
            string other9 = Request["other9"] == null ? "" : Request["other9"];
            string other10 = Request["other10"] == null ? "" : Request["other10"];
            string other11 = Request["other11"] == null ? "" : Request["other11"];
            string other12 = Request["other12"] == null ? "" : Request["other12"];
            string other13 = Request["other13"] == null ? "" : Request["other13"];
            string other14 = Request["other14"] == null ? "" : Request["other14"];
            string other15 = Request["other15"] == null ? "" : Request["other15"];
            string other16 = Request["other16"] == null ? "" : Request["other16"];
            string date = (Request["date"] == null|| Request["date"]=="") ? "NULL" : "'" + Request["date"] + "'";
            string date1 = (Request["date1"] == null || Request["date1"] == "") ? "NULL" : "'" + Request["date1"] + "'";
            if ((!string.IsNullOrEmpty(inventoryID)) && (!string.IsNullOrEmpty(batch)))
            {
                string hasbatch = "select count(*) from T_inventory where status = 0 and batch = '" + batch + "' and other9 ='"+ other9 + "' and inventoryID = '"+ inventoryID + "'";
                int hasb = Convert.ToInt32(Getobjectbysql(hasbatch));
                if (hasb > 0 && string.IsNullOrEmpty(ID) && ID == "0")
                {
                    response.code = 1;
                    response.msg = "保存失败，已有该存货的批次板号";
                }
                else {
                    if (string.IsNullOrEmpty(ID) || ID == "0")
                    {
                        string sql2 = "insert into T_inventory (inventoryID,batch,other1,other2,other3,other4,other5,other6,other7,other8,other9,other10,other11,other12,other13,other14,other15,other16,date,date1) " +
                            " values ('" + inventoryID + "','" + batch + "','" + other1 + "','" + other2 + "','" + other3 + "','" + other4 + "','" + other5 + "','" + other6 + "','" + other7 + "','" + other8 + "','" + other9 + "','" + other10 + "','" + other11 + "','" + other12 + "','" + other13 + "','" + other14 + "','" + other15 + "','" + other16 + "'," + date + "," + date1 + ");select @@identity; ";
                        int Dt2 = Addbysqlgetid(sql2);
                        response.data = Dt2;
                        //插入表体
                        //判断是否已经录入存货标准，有则抄入，无则新增
                        //string sql = "select count(*) from T_Order where status = 0 and sort > 0 and inventory = '" + inventoryID + "'";
                        //int counts = Convert.ToInt32(Getobjectbysql(sql));
                        if (1 == 0)
                        {
                            for (var i = 0; i < 4; i++)
                            {
                                var testitem = "";
                                if (i == 3)
                                {
                                    testitem = "典型值";
                                }
                                if (i == 2)
                                {
                                    testitem = "常规标准";
                                }
                                if (i == 1)
                                {
                                    testitem = "HT标准";
                                }
                                if (i == 0)
                                {
                                    testitem = "客户标准";
                                }
                                string sql02 = "insert into T_Order (orderID,inventory,field,value,sort) values ('" + Dt2 + "','" + inventoryID + "','41','" + testitem + "','" + (i + 1) + "');select @@identity; ";
                                int counts2 = Addbysqlgetid(sql02);
                            }
                            //检测日期
                            string sql03 = "insert into T_Order (orderID,inventory,batch,testDate,field,value,sort) values ('" + Dt2 + "','" + inventoryID + "','" + batch + "','" + DateTime.Now + "','39','" + DateTime.Now.ToShortDateString() + "','" + 0 + "');select @@identity; ";
                            int counts3 = Addbysqlgetid(sql03);
                            //批号
                            string sql04 = "insert into T_Order (orderID,inventory,batch,testDate,field,value,sort) values ('" + Dt2 + "','" + inventoryID + "','" + batch + "','" + DateTime.Now + "','40','" + batch + "','" + 0 + "');select @@identity; ";
                            int counts4 = Addbysqlgetid(sql04);

                        }
                        else
                        {
                            //string sql01 = "select * from T_Order where status = 0 and sort > 0 and orderID in (select MAX(orderid) from T_Order where status = 0 and inventory = '"+ inventoryID + "') ";
                            //DataTable Dt = Gettablebysql(sql01);
                            //foreach (DataRow item in Dt.Rows) {
                            //    string sql02 = "insert into T_Order (orderID,inventory,field,value,sort) values ('"+ Dt2 + "','"+item["inventory"] +"','"+ item["field"] + "','"+ item["value"] + "','"+ item["sort"] + "');select @@identity; ";
                            //    int counts2 = Addbysqlgetid(sql02);
                            //}
                            //检测日期
                            string sql03 = "insert into T_Order (orderID,inventory,batch,testDate,field,value,sort) values ('" + Dt2 + "','" + inventoryID + "','" + batch + "','" + DateTime.Now + "','39','" + DateTime.Now.ToShortDateString() + "','" + 0 + "');select @@identity; ";
                            int counts3 = Addbysqlgetid(sql03);
                            //批号
                            string sql04 = "insert into T_Order (orderID,inventory,batch,testDate,field,value,sort) values ('" + Dt2 + "','" + inventoryID + "','" + batch + "','" + DateTime.Now + "','40','" + batch + "','" + 0 + "');select @@identity; ";
                            int counts4 = Addbysqlgetid(sql04);

                        }
                        if (other10.Length >= 7)
                        {
                            string customerCode = other10.Substring(0, 7);
                            string sqlc = "select id from AA_Partner where disabled = 0 and code = '" + customerCode + "'";
                            string customerID = Getobjectbysql2(sqlc).ToString();
                            string hasbatch2 = "select count(*) from T_Customer where status = 0 and inventoryID = '" + inventoryID + "' and customerID = '" + customerID + "'";
                            int hasb2 = Convert.ToInt32(Getobjectbysql(hasbatch2));
                            if (hasb2 == 0)
                            {
                                string sql22 = "insert into T_Customer (inventoryID,customerID) " +
                                    " values ('" + inventoryID + "','" + customerID + "');select @@identity; ";
                                int Dt22 = Addbysqlgetid(sql22);
                                //插入表体
                                for (var i = 0; i < 4; i++)
                                {
                                    var testitem = "";
                                    if (i == 3)
                                    {
                                        testitem = "典型值";
                                    }
                                    if (i == 2)
                                    {
                                        testitem = "常规标准";
                                    }
                                    if (i == 1)
                                    {
                                        testitem = "HT标准";
                                    }
                                    if (i == 0)
                                    {
                                        testitem = "客户标准";
                                    }
                                    string sql02 = "insert into T_Standard (orderID,inventory,customer,field,value,sort) values ('" + Dt22 + "','" + inventoryID + "','" + customerID + "','41','" + testitem + "','" + (i + 1) + "');select @@identity; ";
                                    int counts2 = Addbysqlgetid(sql02);
                                }
                            }
                        }
                    }
                    else
                    {
                        string sql1 = "update T_inventory set inventoryID = '" + inventoryID + "',batch = '" + batch + "',other1 = '" + other1 + "',other2 = '" + other2 + "',other3 = '"
                            + other3 + "',other4 = '" + other4 + "',other5 = '" + other5 + "',other6 = '" + other6 + "',other7 = '" + other7 + "',other8 = '"
                            + other8 + "',other9 = '" + other9 + "',other10 = '" + other10 + "',other11 = '" + other11 + "',other12 = '" + other12 + "',other13 = '" + other13 + "',other14 = '" + other14 + "',other15 = '" + other15 + "',other16 = '" + other16 + "',date = " + date + ",date1 = " + date1 + " where id='" + ID + "' ";
                        int Dt1 = Updatebysqlgetcount(sql1);
                    }
                    
                    

                    
                    response.code = 0;
                    response.msg = "保存成功";
                }
                
            }
            else
            {
                response.code = 1;
                response.msg = "保存失败";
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
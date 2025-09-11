using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_SubmitStandard : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            string inventory = Request["inventory"] == null ? "" : Request["inventory"];
            string customer = Request["customer"] == null ? "" : Request["customer"];
            if ((!string.IsNullOrEmpty(inventory)) && (!string.IsNullOrEmpty(customer)))
            {
                string hasbatch = "select count(*) from T_Customer where status = 0 and inventoryID = '" + inventory + "' and customerID = '" + customer + "'";
                int hasb = Convert.ToInt32(Getobjectbysql(hasbatch));
                if (hasb > 0)
                {
                    response.code = 1;
                    response.msg = "保存失败，已有该客户存货质检标准";
                }
                else
                {
                    if (string.IsNullOrEmpty(ID) || ID == "0")
                    {
                        string sql2 = "insert into T_Customer (inventoryID,customerID) " +
                            " values ('" + inventory + "','" + customer + "');select @@identity; ";
                        int Dt2 = Addbysqlgetid(sql2);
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
                            string sql02 = "insert into T_Standard (orderID,inventory,customer,field,value,sort) values ('" + Dt2 + "','" + inventory + "','" + customer + "','41','" + testitem + "','" + (i + 1) + "');select @@identity; ";
                            int counts2 = Addbysqlgetid(sql02);
                        }
                    }
                    else
                    {
                        string sql1 = "update T_Customer set inventoryID = '" + inventory + "',customerID = '" + customer + "' where id='" + ID + "' ";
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
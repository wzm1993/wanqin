using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_NewBatch : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventoryID = Request.Form["inventoryID"] == null ? "" : Request.Form["inventoryID"];
            string batch = Request.Form["batch"] == null ? "" : Request.Form["batch"];

            if ((!string.IsNullOrEmpty(inventoryID)) && (!string.IsNullOrEmpty(batch)))
            {
                string sql = "select count(*) from T_Batch where inventoryID = '" + inventoryID + "' and batch = '" + batch + "'";
                int counts = Convert.ToInt32(Getobjectbysql(sql));
                if (counts>0)
                {
                    response.code = 1;
                    response.msg = "新增失败，已有该客户产品的质检标准";
                }
                else
                {
                    string sql1 = "insert into T_Batch (inventoryID,batch,createDate) values ('" + inventoryID + "','" + batch + "','"+DateTime.Now+"');select @@identity; ";
                    int Dt1 = Addbysqlgetid(sql1);

                    //for (var i = 0; i < 4; i++)
                    //{
                    //    var testitem = "";
                    //    if (i == 3)
                    //    {
                    //        testitem = "典型值";
                    //    }
                    //    if (i == 2)
                    //    {
                    //        testitem = "常规标准";
                    //    }
                    //    if (i == 1)
                    //    {
                    //        testitem = "HT标准";
                    //    }
                    //    if (i == 0)
                    //    {
                    //        testitem = "客户标准";
                    //    }
                    //    string sql02 = "insert into T_Standard (orderID,inventory,customer,field,value,sort) values ('" + Dt1 + "','" + inventoryID + "','"+ customerID + "','41','" + testitem + "','" + (i + 1) + "');select @@identity; ";
                    //    int counts2 = Addbysqlgetid(sql02);
                    //}

                    response.code = 0;
                    response.msg = "保存成功";
                }


            }
            else
            {
                response.code = 1;
                response.msg = "编辑失败";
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
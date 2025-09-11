using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_AddPrice : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            string typeID = Request["typeID"] == null ? "" : Request["typeID"];
            string datas = Request["datas"] == null ? "" : Request["datas"];
            string sort = Request["sort"] == null ? "" : Request["sort"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            //string dates = Request["dates"] == null ? "" : Request["dates"];
            string inventory = Request["inventory"] == null ? "" : Request["inventory"];
            string role = Request["role"] == null ? "" : Request["role"];
            if (role == "3" || role == "4")
            {
                if ((!string.IsNullOrEmpty(datas)) && (!string.IsNullOrEmpty(typeID)) && (!string.IsNullOrEmpty(sort)) && (!string.IsNullOrEmpty(inventory)))
                {
                    //string sql1 = "update T_Order_b set "+ typeID + " = "+ datas + " where id='" + ID + "' ";
                    //int Dt1 = Updatebysqlgetcount(sql1);

                    //if (string.IsNullOrEmpty(ID)|| ID =="0") {
                    //    if (typeID == "testDate")
                    //    {
                    //        string sql2 = "insert into T_Order_b (" + typeID + ",inventory) values ('" + datas + "','" + inventory + "');select @@identity; ";
                    //        int Dt2 = Addbysqlgetid(sql2);
                    //    }
                    //    else {
                    //        string sql2 = "insert into T_Order_b (" + typeID + ",inventory,testDate) values ('" + datas + "','" + inventory + "','" + dates + "');select @@identity; ";
                    //        int Dt2 = Addbysqlgetid(sql2);
                    //    }

                    //}

                    if (sort == "0")
                    {
                        if (batch == "")
                        {
                            response.code = 1;
                            response.msg = "批次不能为空";
                        }
                        else
                        {
                            //string sql0 = "select count(*) from T_Order where inventory ='" + inventory + "' and batch='" + batch + "'";
                            //int counts = Convert.ToInt32(Getobjectbysql(sql0));
                            //if (counts > 0) {
                            //    response.code = 1;
                            //    response.msg = "批次已存在";
                            //}
                            string sql0 = "update T_Order set status = 1 where inventory = '" + inventory + "' and batch = '" + batch + "' and orderID = '"+ID+"' and field = '" + typeID + "' and sort ='" + sort + "'";
                            int counts = Updatebysqlgetcount(sql0);
                            string sql = "insert into T_Order (orderID,inventory,batch,testDate,field,value,sort) values ('" + ID + "','" + inventory + "','" + batch + "','" + DateTime.Now + "','" + typeID + "','" + datas + "','" + sort + "');select @@identity;";
                            int Dt = Addbysqlgetid(sql);

                            //如果该产品批次的质检标准小于等于1个，则所有都变为改标准
                            string sql1 = " select count(*) from (select distinct orderid from T_Order where status = 0 and value <> '' and inventory = '" + inventory + "' and batch = '" + batch + "' and field not in (39,40) ) a";
                            int hasBZ = Convert.ToInt32(Getobjectbysql(sql1));
                            if (hasBZ <= 1)
                            {
                                string sql2 = "update T_Inventory set standard = (select other9 from T_Inventory where id = '" + ID + "') where inventoryID = '" + inventory + "' and batch = '" + batch + "'";
                                int counts2 = Updatebysqlgetcount(sql2);

                            }
                            response.code = 0;
                            response.msg = "编辑成功";
                        }

                    }
                    else
                    {
                        string sqls = "select other10 from T_Inventory where id = '" + ID + "'";
                        string customerCode = Getobjectbysql(sqls).ToString().Substring(0, 7);
                        string sqlc = "select id from AA_Partner where disabled = 0 and code = '" + customerCode + "'";
                        string customerID = Getobjectbysql2(sqlc).ToString();


                        string sql0 = "update T_Standard set status = 1 where customer = '"+ customerID + "' and inventory = '" + inventory + "' and  field = '" + typeID + "' and sort ='" + sort + "'";
                        int counts = Updatebysqlgetcount(sql0);
                        string sql = "insert into T_Standard (orderID,inventory,customer,field,value,sort) values ('" + ID + "','" + inventory + "','"+ customerID + "','" + typeID + "','" + datas + "','" + sort + "');select @@identity;";
                        int Dt = Addbysqlgetid(sql);
                        response.code = 0;
                        response.msg = "编辑成功";
                        //string sql0 = "update T_Order set status = 1 where inventory = '" + inventory + "' and  field = '" + typeID + "' and sort ='" + sort + "'";
                        //int counts = Updatebysqlgetcount(sql0);
                        //string sql = "insert into T_Order (orderID,inventory,field,value,sort) values ('" + ID + "','" + inventory + "','" + typeID + "','" + datas + "','" + sort + "');select @@identity;";
                        //int Dt = Addbysqlgetid(sql);
                        //response.code = 0;
                        //response.msg = "编辑成功";
                    }


                }
                else
                {
                    response.code = 1;
                    response.msg = "编辑失败";
                }
            }
            else {
                response.code = 1;
                response.msg = "编辑失败,无权限";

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
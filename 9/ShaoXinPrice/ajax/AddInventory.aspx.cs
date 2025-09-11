using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_AddInventory : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string ID = Request["id"] == null ? "" : Request["id"];
            string typeID = Request["typeID"] == null ? "" : Request["typeID"];
            string datas = Request["datas"] == null ? "" : Request["datas"];
            string role = Request["role"] == null ? "" : Request["role"];
            if ((!string.IsNullOrEmpty(ID)) && (!string.IsNullOrEmpty(datas)) && (!string.IsNullOrEmpty(typeID)))
            {
                if (role == "3") {
                    if (typeID == "other7" || typeID == "other8" || typeID == "other11" || typeID == "standard")
                    {
                        string sql1 = "update T_Inventory set " + typeID + " = " + datas + " where id='" + ID + "' ";
                        int Dt1 = Updatebysqlgetcount(sql1);
                        response.code = 0;
                        response.msg = "编辑成功";
                    }
                    else {
                        response.code = 1;
                        response.msg = "该字段修改无权限";
                    }
                }
                else if (role == "2") {
                    if (typeID == "other9" || typeID == "other10" || typeID == "other1" || typeID == "other2" || typeID == "other3" || typeID == "other12" || typeID == "other13" || typeID == "other14" || typeID == "other4" || typeID == "other15" || typeID == "other5" || typeID == "other6" || typeID == "standard")
                    {
                        string sql1 = "update T_Inventory set " + typeID + " = " + datas + " where id='" + ID + "' ";
                        int Dt1 = Updatebysqlgetcount(sql1);
                        response.code = 0;
                        response.msg = "编辑成功";
                    }
                    else
                    {
                        response.code = 1;
                        response.msg = "该字段修改无权限";
                    }
                }
                else if (role == "4") {
                    string sql1 = "update T_Inventory set " + typeID + " = " + datas + " where id='" + ID + "' ";
                    int Dt1 = Updatebysqlgetcount(sql1);
                    response.code = 0;
                    response.msg = "编辑成功";
                }
                else
                {
                    response.code = 1;
                    response.msg = "该字段修改无权限";
                }
                //if (typeID != "status2" )
                //{
                //    if (typeID == "standard")
                //    {
                //        //string sql01 = "update T_Order set status = 1 where orderid = '"+ID+"' and field not in (39, 40)";
                //        //int Dt01 = Updatebysqlgetcount(sql01);
                //        //string sql02 = "select * from T_Inventory where id = '" + ID + "'";
                //        //DataTable Dt02 = Gettablebysql(sql02);
                //        //string sql03 = "select id from T_Inventory where inventoryID = '"+ Dt02.Rows[0]["inventoryID"] + "' and batch = '"+ Dt02.Rows[0]["batch"] + "' and other9 = '"+ datas + "'";
                //        //object Dt03 = Getobjectbysql(sql03);
                //        //string sql04 = "select * from T_Order where orderID = '"+ Dt03 + "' and field not in (39, 40)";
                //        //DataTable Dt04 = Gettablebysql(sql04);
                //        //foreach (DataRow item in Dt04.Rows) {
                //        //    string sql05 = "insert into T_Order (orderID,inventory,batch,field,value,sort) values ('" + ID + "','" + Dt02.Rows[0]["inventoryID"] + "','" + Dt02.Rows[0]["batch"] + "','" + item["field"] + "','" + item["value"] + "','" + item["sort"] + "');select @@identity;";
                //        //    int Dt05 = Addbysqlgetid(sql05);
                //        //}
                //    }
                //    string sql1 = "update T_Inventory set " + typeID + " = " + datas + " where id='" + ID + "' ";
                //    int Dt1 = Updatebysqlgetcount(sql1);
                //    response.code = 0;
                //    response.msg = "编辑成功";

                //}
                //else
                //{
                //    response.code = 1;
                //    response.msg = "该字段无法修改";
                //}



                //if (string.IsNullOrEmpty(ID) || ID == "0")
                //{
                //    string sql2 = "insert into T_Title (" + typeID + ") values ('" + datas + "');select @@identity; ";
                //    int Dt2 = Addbysqlgetid(sql2);
                //    response.code = 0;
                //    response.msg = "编辑成功";
                //}
                //else
                //{
                //    if (ID != "39" || ID != "40" || ID != "41")
                //    {
                //        string sql1 = "update T_Title set " + typeID + " = " + datas + " where id='" + ID + "' ";
                //        int Dt1 = Updatebysqlgetcount(sql1);
                //        response.code = 0;
                //        response.msg = "编辑成功";
                //    }
                //    else
                //    {
                //        response.code = 1;
                //        response.msg = "该字段无法修改";
                //    }
                //}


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
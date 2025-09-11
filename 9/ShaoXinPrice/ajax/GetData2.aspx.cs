using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetData2 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            //存货和客户确定标准  存货和板号other9和批次 订单号other10前7位是客户
            string id = Request["id"] == null ? "" : Request["id"];
            string inventoryID = "";
            string customerID = "";
            string batch = "";
            string banhao = "";
            string customerCode = "";
            string sql01 = "select * from V_Inventory where status = 0 and id = '"+id+"'";
            DataTable Dt01 = Gettablebysql(sql01);

            if (Dt01.Rows.Count>0)
            {
                inventoryID = Dt01.Rows[0]["inventoryID"].ToString();
                batch = Dt01.Rows[0]["batch"].ToString();
                banhao = Dt01.Rows[0]["other9"].ToString();
                if (Dt01.Rows[0]["other10"].ToString().Length < 7)
                {
                    customerCode = Dt01.Rows[0]["other10"].ToString();
                }
                else {
                    customerCode = Dt01.Rows[0]["other10"].ToString().Substring(0, 7);
                }

                string sqlc = "select id from AA_Partner where disabled = 0 and code = '" + customerCode + "'";
                customerID = Getobjectbysql2(sqlc)==null?"": Getobjectbysql2(sqlc).ToString();

                if (customerID == "")
                {
                    string sql1 = "select * from T_Order where status = 0 and orderid in (select id from T_Inventory where inventoryID = '" + inventoryID + "' and batch = '" + batch + "' and other9 = '" + banhao + "')";
                    DataTable Dt1 = Gettablebysql(sql1);
                    string sql2 = "select * from T_Title where status = 0 order by sort asc";
                    DataTable Dt2 = Gettablebysql(sql2);
                    string sql3 = "select distinct batch from T_Order where  status = 0 and orderid in (select id from T_Inventory where inventoryID = '" + inventoryID + "' and batch = '" + batch + "' and other9 = '" + banhao + "')";
                    DataTable Dt3 = Gettablebysql(sql3);
                    Dictionary<string, object> orderlist2 = new Dictionary<string, object>();
                    foreach (DataRow item in Dt1.Rows)
                    {
                        orderlist2.Add(item["batch"].ToString() + "," + item["field"].ToString(), item["value"]);
                    }
                    foreach (DataRow item in Dt2.Rows)
                    {
                        Dt3.Columns.Add(item["id"].ToString());
                        Dt3.Columns[item["id"].ToString()].ReadOnly = false;
                    }
                    foreach (DataRow item in Dt3.Rows)
                    {
                        foreach (DataRow items in Dt2.Rows)
                        {
                            object val;
                            if (orderlist2.TryGetValue(item["batch"].ToString() + "," + items["id"].ToString(), out val))
                            {
                                item[items["id"].ToString()] = (val == null ? "" : val.ToString());
                            }
                        }
                    }
                    response.data = Dt3;
                    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

                    response.data = JsonConvert.SerializeObject(Dt3, jsSettings);
                    response.totalRow = Dt3.Rows.Count;
                    response.code = 0;
                    response.msg = "获取成功";
                }
                else {
                    string sql = "select * from T_Standard where status = 0 and inventory = '" + inventoryID + "' and customer = '" + customerID + "' order by sort asc";
                    DataTable Dt = Gettablebysql(sql);
                    string sql00 = "select distinct sort from T_Standard where status = 0 and inventory='" + inventoryID + "' and customer = '" + customerID + "' order by sort asc";
                    DataTable Dt00 = Gettablebysql(sql00);
                    string sql1 = "select * from T_Order where status = 0 and orderid in (select id from T_Inventory where inventoryID = '" + inventoryID + "' and batch = '" + batch + "' and other9 = '" + banhao + "')";
                    DataTable Dt1 = Gettablebysql(sql1);
                    string sql2 = "select * from T_Title where status = 0 order by sort asc";
                    DataTable Dt2 = Gettablebysql(sql2);
                    string sql3 = "select distinct batch from T_Order where  status = 0 and orderid in (select id from T_Inventory where inventoryID = '" + inventoryID + "' and batch = '" + batch + "' and other9 = '" + banhao + "')";
                    DataTable Dt3 = Gettablebysql(sql3);

                    Dictionary<string, object> orderlist = new Dictionary<string, object>();
                    Dictionary<string, object> orderlist2 = new Dictionary<string, object>();

                    foreach (DataRow item in Dt.Rows)
                    {
                        orderlist.Add(item["sort"].ToString() + "," + item["field"].ToString(), item["value"]);
                    }
                    foreach (DataRow item in Dt1.Rows)
                    {
                        orderlist2.Add(item["batch"].ToString() + "," + item["field"].ToString(), item["value"]);
                    }
                    foreach (DataRow item in Dt2.Rows)
                    {
                        Dt00.Columns.Add(item["id"].ToString());
                        Dt00.Columns[item["id"].ToString()].ReadOnly = false;
                        Dt3.Columns.Add(item["id"].ToString());
                        Dt3.Columns[item["id"].ToString()].ReadOnly = false;
                    }
                    foreach (DataRow item in Dt00.Rows)
                    {
                        foreach (DataRow items in Dt2.Rows)
                        {
                            if (items["name"].ToString() != "检测日期" && items["name"].ToString() != "生产批号")
                            {
                                object val;
                                if (orderlist.TryGetValue(item["sort"].ToString() + "," + items["id"].ToString(), out val))
                                {
                                    item[items["id"].ToString()] = (val == null ? "" : val.ToString());
                                }
                            }
                            else
                            {
                                item[items["id"].ToString()] = "";
                            }
                        }
                    }
                    foreach (DataRow item in Dt3.Rows)
                    {
                        foreach (DataRow items in Dt2.Rows)
                        {
                            object val;
                            if (orderlist2.TryGetValue(item["batch"].ToString() + "," + items["id"].ToString(), out val))
                            {
                                item[items["id"].ToString()] = (val == null ? "" : val.ToString());
                            }
                        }
                    }
                    foreach (DataRow item in Dt3.Rows)
                    {
                        Dt00.ImportRow(item);
                    }


                    response.data = Dt00;
                    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

                    response.data = JsonConvert.SerializeObject(Dt00, jsSettings);
                    response.totalRow = Dt00.Rows.Count;
                    response.code = 0;
                    response.msg = "获取成功";
                }
                
            }
            else {
                DataTable DT007 = new DataTable();
                JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                response.data = JsonConvert.SerializeObject(DT007, jsSettings);
                response.code = 0;
                response.totalRow =0;
                response.msg = "获取失败，请先填写板号详情";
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetTestData : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string inventorys = Request["inventory"] == null ? "" : Request["inventory"];
            //板号
            //string batch = Request["batch"] == null ? "" : Request["batch"];
            //批次加板号
            string banhao = Request["batch"] == null ? "" : Request["batch"];
            banhao = banhao.TrimStart('0');
            //string customers = Request["customer"] == null ? "" : Request["customer"];

            string sql000 = "select top 1 id from AA_Inventory where disabled = 0 and code = '"+ inventorys + "'";
            string inventory = Getobjectbysql2(sql000).ToString();
            //string sql000s = "select top 1 id from AA_Partner where disabled = 0 and code = '" + customers + "'";
            //string customer = Getobjectbysql2(sql000s).ToString();
            //获取板号
            string sql000ss = "select top 1 * from V_Inventory where status = 0 and inventoryID = '"+ inventory + "' and batch+other9 = '" + banhao + "'";
            //string sql000ss = "select top 1 other9 from V_Inventory where status = 0 and id in (select orderid from (select orderid,COUNT(*) as counts from T_Order where status = 0 and value <> '' and inventory='"+ inventory + "' and batch = '"+ batch + "' and field not in (39,40) group by orderid) a where counts >0)";
            DataTable Dt4 = Gettablebysql(sql000ss);
            string customer = "";
            if (Dt4.Rows[0]["other10"].ToString().Length > 7)
            {
                string sql000s = "select top 1 id from AA_Partner where disabled = 0 and code = '" + Dt4.Rows[0]["other10"].ToString().Substring(0, 7) + "'";
                customer = Getobjectbysql2(sql000s) == null ? "" : Getobjectbysql2(sql000s).ToString();
            }
            else {
                customer = "";
            }
            
            if (customer == "")
            {
                string batch = Dt4.Rows[0]["batch"].ToString();
                string banhao2 = Dt4.Rows[0]["standard"].ToString();

                string sql = "select * from T_Standard where status = 0 and inventory = '" + 0 + "' and customer = '" + 0 + "' order by sort asc";
                DataTable Dt = Gettablebysql(sql);
                string sql00 = "select distinct sort from T_Standard where status = 0 and inventory='" + 0 + "' and customer = '" + 0 + "' order by sort asc";
                DataTable Dt00 = Gettablebysql(sql00);
                string sql1 = "select * from T_Order where status = 0 and orderid in (select id from T_Inventory where inventoryID = '" + inventory + "' and batch = '" + batch + "' and other9 = '" + banhao2 + "')";
                DataTable Dt1 = Gettablebysql(sql1);
                string sql2 = "select * from T_Title where status = 0 order by sort asc";
                DataTable Dt2 = Gettablebysql(sql2);
                string sql3 = "select distinct batch from T_Order where  status = 0 and orderid in (select id from T_Inventory where inventoryID = '" + inventory + "' and batch = '" + batch + "' and other9 = '" + banhao2 + "')";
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
            else {
                string batch = Dt4.Rows[0]["batch"].ToString();
                string banhao2 = Dt4.Rows[0]["standard"].ToString();

                string sql = "select * from T_Standard where status = 0 and inventory = '" + inventory + "' and customer = '" + customer + "' order by sort asc";
                DataTable Dt = Gettablebysql(sql);
                string sql00 = "select distinct sort from T_Standard where status = 0 and inventory='" + inventory + "' and customer = '" + customer + "' order by sort asc";
                DataTable Dt00 = Gettablebysql(sql00);
                string sql1 = "select * from T_Order where status = 0 and orderid in (select id from T_Inventory where inventoryID = '" + inventory + "' and batch = '" + batch + "' and other9 = '" + banhao2 + "')";
                DataTable Dt1 = Gettablebysql(sql1);
                string sql2 = "select * from T_Title where status = 0 order by sort asc";
                DataTable Dt2 = Gettablebysql(sql2);
                string sql3 = "select distinct batch from T_Order where  status = 0 and orderid in (select id from T_Inventory where inventoryID = '" + inventory + "' and batch = '" + batch + "' and other9 = '" + banhao2 + "')";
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
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
        //MessageResponse response = new MessageResponse();
        //try
        //{
        //    //string beginDate = Request["beginDate"] == null ? "" : Request["beginDate"];
        //    //string endDate = Request["endDate"] == null ? "" : Request["endDate"];
        //    //string inventory = Request["inventory"] == null ? "" : Request["inventory"];

        //    string batch = Request["batch"] == null ? "" : Request["batch"];

        //    string sql = "select id,inventory, convert(varchar(12),testDate,23) as testDate,batch,testItem,sort,ys1,ys2,ys3,ys4,ls1,ls2,ls3,ls4,ls5,jq1,jq2,jq3,jq4,rb1,rb2,rb3,rb4,wq1,wq2,wq3,wd,pk,lj,remark,status,excelID,inventoryName from V_Order_b " +
        //        "where ((batch = '"+ batch + "') or (inventory in (select top 1 inventory from V_Order_b where batch = '"+batch+"') and sort>0)) and status = 0 order by sort desc,testDate desc  ";// and inventory='' and testDate>='' and testDate<=''
        //    DataTable Dt = Gettablebysql(sql);
        //    //DataRow insertRow = Dt.NewRow();
        //    //insertRow["testDate"] = "50RS性能汇总";
        //    //Dt.Rows.InsertAt(insertRow,0);
        //    response.data = Dt;
        //    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
        //    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

        //    response.data = JsonConvert.SerializeObject(Dt, jsSettings);
        //    response.totalRow = Dt.Rows.Count;
        //    response.code = 0;
        //    response.msg = "获取成功";
        //}
        //catch (Exception ex)
        //{
        //    response.code = 1;
        //    response.msg = ex.ToString();
        //}
        //ResponseWriteJson(response);
    }
}
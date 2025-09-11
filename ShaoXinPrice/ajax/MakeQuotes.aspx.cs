using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
public partial class ajax_MakeQuotes : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            //参数 ：制单人 日期
            string maker = Request["maker"] == null ? "" : Request["maker"];
            string addDate = Request["addDate"] == null ? "" : Request["addDate"];
            string isall = Request["isall"] == null ? "" : Request["isall"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 20 : Convert.ToInt32(Request["limit"]);
            //循环产品 按产品类型排序 （某个日期 某个人）
            string sql1 = "select a.*,0.00 as sum5,0.00 as sum6 from T_Quote a left join T_Product b on a.inventoryName = b.inventoryName where a.status = 0 and b.status = 0 and b.producter = 'bj' and a.makerID='"
                + maker + "' and a.orderDate='"+ addDate + "' order by b.inventoryType asc";
            DataTable Dt1 = Gettablebysql2(sql1);
            //成品求和
            Dt1.Columns["sum1"].ReadOnly = false;
            //次品求和
            Dt1.Columns["sum2"].ReadOnly = false;
            //其他1
            Dt1.Columns["sum3"].ReadOnly = false;
            //其他2
            Dt1.Columns["sum4"].ReadOnly = false;
            //其他求和
            Dt1.Columns["sum5"].ReadOnly = false;
            //最新材料价格
            string sql0 = "select * from (select *,ROW_NUMBER() OVER (PARTITION BY productName ORDER BY addDate desc) AS rn from T_Material where status = 0 ) as a where a.rn =1";//and createrID = '" + maker + "'
            DataTable Dt0 = Gettablebysql2(sql0);

            //最新材料报价（该用户）
            string sql7 = "select * from (select *,ROW_NUMBER() OVER (PARTITION BY productName ORDER BY addDate desc) AS rn from T_Material2 where status = 0 and createrID='" + maker + "') as a where a.rn =1";
            DataTable Dt7= Gettablebysql2(sql7);
            //废弃物价格
            string sql8 = "select * from (select *,ROW_NUMBER() OVER (PARTITION BY productName ORDER BY addDate desc) AS rn from T_Material3 where status = 0 ) as a where a.rn =1";
            DataTable Dt8 = Gettablebysql2(sql8);

            Dictionary<string, object> mlist = new Dictionary<string, object>();
            foreach (DataRow item in Dt0.Rows) {
                if (!mlist.ContainsKey(item["productName"].ToString()))
                {
                    mlist.Add(item["productName"].ToString(), item["price"]);
                }
                else {
                    mlist[item["productName"].ToString()] = item["price"];
                }
            }
            Dictionary<string, object> mlist2 = new Dictionary<string, object>();
            foreach (DataRow item in Dt7.Rows)
            {
                if (!mlist2.ContainsKey(item["productName"].ToString()))
                {
                    mlist2.Add(item["productName"].ToString(), item["price"]);
                }
                else
                {
                    mlist2[item["productName"].ToString()] = item["price"];
                }
            }
            Dictionary<string, object> mlist3 = new Dictionary<string, object>();
            foreach (DataRow item in Dt8.Rows)
            {
                if (!mlist3.ContainsKey(item["productName"].ToString()))
                {
                    mlist3.Add(item["productName"].ToString(), item["price"]);
                }
                else
                {
                    mlist3[item["productName"].ToString()] = item["price"];
                }
            }
            //判断产品配方是否存在，不存在则为0，并添加数据为0的记录
            foreach (DataRow item in Dt1.Rows) {
                Decimal sum1 = 0;
                Decimal sum2 = 0;
                Decimal sum3 = 0;
                Decimal sum4 = 0;
                Decimal sum5 = 0;
                string sqlhas = "select * from T_Quote_b where status = 0 and pid = '"+item["id"]+"'";
                DataTable Dthas = Gettablebysql2(sqlhas);
                if (Dthas.Rows.Count > 0)
                {
                    var has14 = 0;
                    var has15 = 0;
                    //如果原料价格废弃品价格改变则同步改变
                    #region
                    string sql2 = "SELECT * FROM T_Product_b a left join T_Product b on a.pID = b.id where a.status = 0 and b.status = 0 and b.inventoryName = '" + item["inventoryName"] + "' order by a.sort asc";
                    DataTable Dt2 = Gettablebysql2(sql2);
                    foreach (DataRow item2 in Dt2.Rows)
                    {
                        object pprice = 0;
                        if (Convert.ToInt32(item2["sort"].ToString()) < 14)
                        {
                            if (Convert.ToInt32(item2["sort"].ToString()) < 10)
                            {
                                if (mlist2.ContainsKey(item2["inventoryName"].ToString()))
                                {
                                    pprice = Convert.ToDecimal(mlist2[item2["inventoryName"].ToString()].ToString());
                                }
                                else
                                {
                                    if (mlist.ContainsKey(item2["inventoryName"].ToString()))
                                    {
                                        pprice = Convert.ToDecimal(mlist[item2["inventoryName"].ToString()].ToString());
                                    }
                                }
                                sum1 += Convert.ToDecimal(item2["pWeight"].ToString()) * Convert.ToDecimal(pprice);
                            }
                            else
                            {
                                if (mlist3.ContainsKey(item2["inventoryName"].ToString()))
                                {
                                    pprice = Convert.ToDecimal(mlist3[item2["inventoryName"].ToString()].ToString());
                                }
                                sum2 += Convert.ToDecimal(item2["pWeight"].ToString()) * Convert.ToDecimal(pprice);
                            }
                        }
                        
                        
                    }
                    item["sum1"] = sum1;
                    item["sum2"] = sum2;
                    #endregion

                    foreach (DataRow items in Dthas.Rows) {
                        if (items["sort"].ToString() == "14") {
                            item["sum3"] = items["pAmount"];
                            sum5 += Convert.ToDecimal(items["pAmount"].ToString());
                            has14 = 1;
                        }
                        if (items["sort"].ToString() == "15")
                        {
                            item["sum4"] = items["pAmount"];
                            sum5 += Convert.ToDecimal(items["pAmount"].ToString());
                            has15 = 1;
                        }
                        if (has14 == 0) {
                            item["sum3"] = 0;
                        }
                        if (has14 == 0)
                        {
                            item["sum4"] = 0;
                        }
                    }
                    item["sum5"] = Convert.ToDecimal(item["sum1"].ToString()) + Convert.ToDecimal(item["sum2"].ToString()) + sum5;
                }
                else {
                    //string sql3 = "update T_Quote_b set status = 1 where pID = '" + item["id"] + "'";
                    //int upnum = Updatebysqlgetcount2(sql3);
                    //配方
                    string sql2 = "SELECT * FROM T_Product_b a left join T_Product b on a.pID = b.id where a.status = 0 and b.status = 0 and b.inventoryName = '" + item["inventoryName"] + "' order by a.sort asc";
                    DataTable Dt2 = Gettablebysql2(sql2);
                    foreach (DataRow item2 in Dt2.Rows)
                    {
                        object pprice = 0;
                        
                        
                        if (Convert.ToInt32(item2["sort"].ToString()) < 14)
                        {
                            //重新插入表体
                            string sql4 = "insert into T_Quote_b (pID,sort,inventoryID,inventoryName,pWeight,pPrice,pAmount,pRemark,makerID,makeTime) values ('" + item["id"] + "','" + item2["sort"] + "','"
                                + item2["inventoryID"] + "','" + item2["inventoryName"] + "','" + item2["pWeight"] + "','" + pprice + "','" + Convert.ToDecimal(item2["pWeight"].ToString()) * Convert.ToDecimal(pprice) + "','','" + maker + "','" + DateTime.Now + "'); select @@identity;";
                            object addnum = Addbysqlgetid2(sql4);
                            if (Convert.ToInt32(item2["sort"].ToString()) < 10)
                            {
                                //引用该用户最近一次报价，如果没有报价过则取预置的价格，如不含预置价格，则为0
                                if (mlist2.ContainsKey(item2["inventoryName"].ToString()))
                                {
                                    pprice = Convert.ToDecimal(mlist2[item2["inventoryName"].ToString()].ToString());
                                }
                                else
                                {
                                    if (mlist.ContainsKey(item2["inventoryName"].ToString()))
                                    {
                                        pprice = Convert.ToDecimal(mlist[item2["inventoryName"].ToString()].ToString());
                                    }
                                }
                                sum1 += Convert.ToDecimal(item2["pWeight"].ToString()) * Convert.ToDecimal(pprice);
                            }
                            else
                            {
                                if (mlist3.ContainsKey(item2["inventoryName"].ToString()))
                                {
                                    pprice = Convert.ToDecimal(mlist3[item2["inventoryName"].ToString()].ToString());
                                }
                                sum2 += Convert.ToDecimal(item2["pWeight"].ToString()) * Convert.ToDecimal(pprice);
                            }
                        }
                    }
                    item["sum1"] = sum1;
                    item["sum2"] = sum2;
                    //其他费用继承最近的记录
                    string sql5 = "select * from (select *,ROW_NUMBER() OVER (PARTITION BY inventoryName ORDER BY makeTime desc) AS rn from T_Quote_b " +
                        "where status = 0 and pID in (select id from T_Quote where status = 0 and makerID = '" + maker + "' and inventoryName='" + item["inventoryName"] + "') and sort in (14,15,16) and makerID= '" + maker + "') as a where a.rn =1";
                    DataTable Dt5 = Gettablebysql2(sql5);
                    if (Dt5.Rows.Count > 1)
                    {
                        foreach (DataRow item3 in Dt5.Rows)
                        {
                            string sql6 = "insert into T_Quote_b (pID,sort,inventoryID,inventoryName,pAmount,pRemark,makerID,makeTime) values ('" + item["id"] + "','" + item3["sort"] + "','"
                                + item3["inventoryID"] + "','" + item3["inventoryName"] + "','" + item3["pAmount"] + "','" + item3["pRemark"] + "','" + maker + "','" + DateTime.Now + "'); select @@identity;";
                            object addnum = Addbysqlgetid2(sql6);
                            sum3 += Convert.ToDecimal(item3["pAmount"].ToString());
                            //sum5 += Convert.ToDecimal(item3["pAmount"].ToString());
                            if (item3["sort"].ToString() == "14")
                            {
                                item["sum3"] = Convert.ToDecimal(item3["pAmount"].ToString());
                                sum5 += Convert.ToDecimal(item3["pAmount"].ToString());
                            }
                            if (item3["sort"].ToString() == "15")
                            {
                                item["sum4"] = Convert.ToDecimal(item3["pAmount"].ToString());
                                sum5 += Convert.ToDecimal(item3["pAmount"].ToString());
                            }
                        }

                    }
                    sum5 += (sum1 + sum2);
                    sum4 = sum1 + sum2 + sum3;
                    item["sum5"] = sum5;
                    string upsql = "update T_Quote set sum1 = '" + sum1 + "',sum2='" + sum2 + "',sum3='" + sum3 + "',sum4='" + sum4 + "' where id='" + item["id"] + "'";
                    int upnum = Updatebysqlgetcount2(upsql);
                }
                
            }
            foreach (DataRow item in Dt1.Rows) {
                var aaa = item["sum1"];
                var aaa3 = item["sum2"];
                var aaa4 = item["sum3"];
                var aaa5 = item["sum4"];
                var aaa6 = item["sum5"];
            }
                response.totalRow = Dt1.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            if (isall!="1") {
                Dt1 = getOnePageTable(Dt1, page, limit);
            }
            response.data = JsonConvert.SerializeObject(Dt1, jsSettings);
            response.code = 0;
            response.msg = "获取成功";
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
}
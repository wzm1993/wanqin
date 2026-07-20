using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
public partial class ajax_WQAddreportwork : Page_Base
{

    protected async void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string sid = Request["sid"] == null ? "" : Request["sid"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string classer = Request["classer"] == null ? "" : Request["classer"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string lot = Request["lot"] == null ? "" : Request["lot"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string workTime = Request["workTime"] == null ? "" : Request["workTime"];
            string reportNum1 = Request["reportNum1"] == null ? "0" : Request["reportNum1"];
            //string reportNum2 = Request["reportNum2"] == null ? "" : Request["reportNum2"];
            //string reportNum3 = Request["reportNum3"] == null ? "" : Request["reportNum3"];
            string reportNum4 = Request["reportNum4"] == null ? "0" : Request["reportNum4"];
            string reportNum5 = Request["reportNum5"] == null ? "0" : Request["reportNum5"];
            string reportNum6 = Request["reportNum6"] == null ? "0" : Request["reportNum6"];
            string reportNum7 = Request["reportNum7"] == null ? "0" : Request["reportNum7"];
            string reportNum8 = Request["reportNum8"] == null ? "0" : Request["reportNum8"];
            string reportNum9 = Request["reportNum9"] == null ? "0" : Request["reportNum9"];
            //string reason1 = Request["reason1"] == null ? "" : Request["reason1"];
            //string reason2 = Request["reason2"] == null ? "" : Request["reason2"];
            string reportDate = Request["reportDate"] == null ? "" : Request["reportDate"];
            string username = Request["username"] == null ? "" : Request["username"];
            string workername = "";
            string productId = "";
            if (!string.IsNullOrEmpty(worker))
            {
                string sql = " SELECT * FROM Person where  cPersonCode = '" + worker + "'";
                DataTable Dt = Gettablebysql(sql);
                if (Dt.Rows.Count > 0)
                {
                    workername = Dt.Rows[0]["cPersonName"].ToString();
                }
            }
            if (!string.IsNullOrEmpty(sid))
            {
                string sql = " select * from T_Schedule where status = 0 and id = '" + sid + "'";
                DataTable Dt = Gettablebysql2(sql);
                if (Dt.Rows.Count > 0)
                {
                    productId = Dt.Rows[0]["productId"].ToString();
                }
            }
            bool canin = false;
            string sql0 = "select * from T_Schedule where status = 0  and id = '" + sid + "'";
            DataTable Dt0 = Gettablebysql2(sql0);

            #region 报工量不能超过上一道工序的报工量
            //上道报工数量
            decimal sdq = 0;
            bool sdqs = true;
            string sdqs2 = "";
            string sql00 = "select a.bomid,a.DInvCode,a.DInvName,b.InvCode,b.InvName,b.bomid as bomid2,0 as sort,0.00 as price1,0.00 as price2,GETDATE() as createDate from v_bom_detail a left join v_bom_head b on a.bomid = b.bomid";
            DataTable Dt00 = Gettablebysql(sql00);
            Dictionary<string, string> flist = new Dictionary<string, string>();
            //Dictionary<string, string> zlist = new Dictionary<string, string>();
            foreach (DataRow item in Dt00.Rows)
            {
                string pp = "";
                if (!flist.TryGetValue(item["InvCode"].ToString(), out pp))
                {
                    //第一道-》第二道
                    flist[item["InvCode"].ToString()] = item["DInvCode"].ToString();
                }
                //string pp2 = "";
                //if (!zlist.TryGetValue(item["DInvCode"].ToString(), out pp2))
                //{
                //    //第一道-》第二道
                //    zlist[item["DInvCode"].ToString()] = item["InvCode"].ToString();
                //}
            }
            string sql99 = "select '未开始' as state,'生产订单'as orderType,CAST(a.MoSeq AS decimal(10, 2)) as MoSeq,a.SoCode,a.SoDId as SODID,l.iQuantity as SONum,b.MoCode,c.cInvCode,c.cInvName,a.Free1,b.CreateDate as modate,a.StartDate,a.DueDate,a.Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark" +
                        ",s.cCusName,convert(nvarchar(50),'') as cCusName2,a.MoDId,c.cInvName as cInvName2,0.00 as Qty3,k.bomid,a.QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail from v_mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  left join SO_SOMain s on a.SoCode = s.cSOCode left join mom_orderdetail k on a.MoDId = k.MoDId left join SO_SODetails l on a.SoDId = l.iSOsID ";
            sql99 += " where a.SoDId in (select SoDId from v_mom_orderdetail where MoDId = '"+ productId + "') ";
            sql99 += " union ";
            // 未开始 材料出库 采购入库
            sql99  += "select '未开始' as state,'委外订单' as orderType,0.00 as MoSeq,a.csocode as SoCode,a.SODID,l.iQuantity as SONum,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1 as Free1,b.dDate as modate,a.dStartDate as StartDate,a.dArriveDate as DueDate,a.iQuantity as Qty,0.00 as Qty2,convert(nvarchar(500),'') as remark," +
                "s.cCusName,v.cVenName as cCusName2,a.MODetailsID as MoDId,convert(nvarchar(50),'') as cInvName2,0.00 as Qty3,a.bomid,isnull(k.iQuantity,0) as QualifiedInQty,CONVERT(VARCHAR(500),'') as bomdetail from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode left join SO_SODetails l on a.SODID = l.isosid " +
                "left join (select sum(iQuantity) as iQuantity,a.iOMoDID from rdrecords01 a left join rdrecord01 b on a.ID = b.ID  where b.cSource = '委外订单' and b.cBusType='委外加工' group by a.iOMoDID) as k on a.MODetailsID = k.iOMoDID ";
            sql99 += " where a.SODID in (select SoDId from v_mom_orderdetail where MoDId = '" + productId + "')  ";
            DataTable Dt99 = Gettablebysql(sql99);
            Dictionary<string, string> sbq = new Dictionary<string, string>();
            foreach (DataRow item in Dt99.Rows)
            {
                string pp2 = "";
                if (!sbq.TryGetValue(item["SODID"].ToString() + "|" + item["cInvCode"].ToString(), out pp2))
                {
                    sbq[item["SODID"].ToString() + "|" + item["cInvCode"].ToString()] = item["QualifiedInQty"].ToString();
                }
            }
            string sql88 = "select * from v_mom_orderdetail where MoDId = '" + productId + "'";
            DataTable Dt88 = Gettablebysql(sql88);
            if (Dt88.Rows.Count > 0) {
                string pp4 = "";
                if (flist.TryGetValue(Dt88.Rows[0]["InvCode"].ToString(), out pp4))
                {
                    string pp6 = "";
                    if (sbq.TryGetValue(Dt88.Rows[0]["SODID"].ToString() + "|" + pp4, out pp6))
                    {
                        sdq = Convert.ToDecimal(pp6);
                    }
                    //sdqs2 = Dt88.Rows[0]["InvCode"].ToString()+ pp4;
                    string sql77 = "select * from v_mom_orderdetail where InvCode = '" + pp4 + "' and SoDId ='"+ Dt88.Rows[0]["SODID"].ToString() + "'";
                    DataTable Dt77 = Gettablebysql(sql77);
                    if (Dt77.Rows.Count == 0) {
                        sdqs = false;
                    }
                }
                else
                {
                    sdqs = false;
                    sdq = 0;
                }
            }
            #region 新改逻辑 先判断是不是小工序 小工序报工总量不能超过上道大工序
            foreach (DataRow item in Dt0.Rows)
            {
                string sql1 = "select * from v_mom_orderdetail where MoDId ='" + item["productId"] + "'";
                DataTable Dt1 = Gettablebysql(sql1);
                if (Dt1.Rows.Count > 0)
                {
                    string sql2 = "select * from sfc_proutingdetail where PRoutingId in (select sfc_prouting.PRoutingId from sfc_prouting with (nolock) " +
                "inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId " +
                "inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId " +
                "inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode " +
                "where sfc_prouting.Status = 3 and Inventory.cInvCode = '" + Dt1.Rows[0]["InvCode"] + "' and bas_part.free1 = '" + Dt1.Rows[0]["Free1"] + "') order by OpSeq asc";
                    DataTable Dt2 = Gettablebysql(sql2);
                    if (Dt2.Rows.Count > 0)
                    {
                        if (Dt2.Rows[Dt2.Rows.Count - 1]["Description"].ToString() == item["bomName"].ToString())
                        {
                            canin = true;
                        }
                    }
                }
            }
            
            if (canin)
            {
                if (sdqs && sdq < Convert.ToDecimal(Dt88.Rows[0]["QualifiedInQty"].ToString()) + Convert.ToDecimal(reportNum1) + Convert.ToDecimal(reportNum4) + Convert.ToDecimal(reportNum5) + Convert.ToDecimal(reportNum6) + Convert.ToDecimal(reportNum7) + Convert.ToDecimal(reportNum8) + Convert.ToDecimal(reportNum9))
                {
                    rt ss = await LoadDataFromApiAsync("-1");
                    response.code = Convert.ToInt32(ss.state);
                    response.msg = ss.ErrorMsg;
                    ResponseWriteJson(response);
                    return;
                }
                else {
                    //
                    string sql001 = "insert into T_ReprotWork (prodcutID,scheduleID,worker,workerid,classer,lot,batch,workTime,reportNum1,reportNum4,reportNum5,reportNum6,reportNum7,reportNum8,reportNum9,reportDate,createrID,createDate) values ('"
                    + productId + "','" + sid + "','" + workername + "','" + worker + "','" + classer + "','" + lot + "','" + batch + "','" + workTime + "','" + reportNum1 + "','" + reportNum4 + "','"
                    + reportNum5 + "','" + reportNum6 + "','" + reportNum7 + "','" + reportNum8 + "','" + reportNum9 + "','" + reportDate + "','" + username + "','" + DateTime.Now + "'); select SCOPE_IDENTITY();";
                    object adds = Addbysqlgetid2(sql001);
                    response.code = 0;
                    response.msg = "新增成功";
                    rt ss = await LoadDataFromApiAsync(adds.ToString());
                    response.code = Convert.ToInt32(ss.state);
                    response.msg = ss.ErrorMsg;
                    if (ss.state == "1")
                    {
                        string sql2 = "update T_ReprotWork set status = 2 where id ='" + adds + "'";
                        int ii = Updatebysqlgetcount2(sql2);
                    }
                }
            }
            else
            {
                string sql9999 = "SELECT  isnull(SUM( COALESCE(a.reportNum1, 0) + COALESCE(a.reportNum4, 0) + COALESCE(a.reportNum5, 0) + COALESCE(a.reportNum6, 0) + COALESCE(a.reportNum7, 0) + COALESCE(a.reportNum8, 0) " +
                    "+ COALESCE(a.reportNum9, 0) ),0) AS totalReportNum FROM T_ReprotWork a LEFT JOIN T_Schedule b ON a.scheduleID = b.id JOIN T_Schedule ts ON ts.id = '"+ sid + "' " +
                    "WHERE a.status = 0 and b.status = 0 AND b.productId = ts.productId AND b.bomName = ts.bomName; ";
                DataTable Dt9999 = Gettablebysql2(sql9999);
                if (sdqs && sdq < Convert.ToDecimal(Dt9999.Rows[0]["totalReportNum"].ToString()) + Convert.ToDecimal(reportNum1) + Convert.ToDecimal(reportNum4) + Convert.ToDecimal(reportNum5) + Convert.ToDecimal(reportNum6) + Convert.ToDecimal(reportNum7) + Convert.ToDecimal(reportNum8) + Convert.ToDecimal(reportNum9))
                {
                    //不报工不入库
                    rt ss = await LoadDataFromApiAsync("-1");
                    response.code = Convert.ToInt32(ss.state);
                    response.msg = ss.ErrorMsg;
                    ResponseWriteJson(response);
                    return;
                }
                else {
                    string sql001 = "insert into T_ReprotWork (prodcutID,scheduleID,worker,workerid,classer,lot,batch,workTime,reportNum1,reportNum4,reportNum5,reportNum6,reportNum7,reportNum8,reportNum9,reportDate,createrID,createDate) values ('"
                    + productId + "','" + sid + "','" + workername + "','" + worker + "','" + classer + "','" + lot + "','" + batch + "','" + workTime + "','" + reportNum1 + "','" + reportNum4 + "','"
                    + reportNum5 + "','" + reportNum6 + "','" + reportNum7 + "','" + reportNum8 + "','" + reportNum9 + "','" + reportDate + "','" + username + "','" + DateTime.Now + "'); select SCOPE_IDENTITY();";
                    object adds = Addbysqlgetid2(sql001);
                    response.code = 0;
                    response.msg = "新增成功";
                    //只报工不入库
                    rt ss = await LoadDataFromApiAsync("0");
                    response.code = Convert.ToInt32(ss.state);
                    response.msg = ss.ErrorMsg;
                    if (ss.state == "1")
                    {
                        string sql2 = "update T_ReprotWork set status = 2 where id ='" + adds + "'";
                        int ii = Updatebysqlgetcount2(sql2);
                    }
                }
                
                //rt ss = await LoadDataFromApiAsync("0");
                //response.code = 1;
                //response.msg = "无需入库，入库失败";
                //string sql2 = "delete from T_ReprotWork where id ='" + adds + "'";
                //int ii = Updatebysqlgetcount2(sql2);
            }
            ResponseWriteJson(response);
            #endregion
            //if (sdqs && sdq < Convert.ToDecimal(Dt88.Rows[0]["QualifiedInQty"].ToString()) + Convert.ToDecimal(reportNum1) + Convert.ToDecimal(reportNum4) + Convert.ToDecimal(reportNum5) + Convert.ToDecimal(reportNum6) + Convert.ToDecimal(reportNum7) + Convert.ToDecimal(reportNum8) + Convert.ToDecimal(reportNum9))
            //{
            //    rt ss = await LoadDataFromApiAsync("-1");
            //    response.code = Convert.ToInt32(ss.state);
            //    response.msg = ss.ErrorMsg;
            //    ResponseWriteJson(response);
            //}
            //else {
            //    foreach (DataRow item in Dt0.Rows)
            //    {
            //        string sql1 = "select * from v_mom_orderdetail where MoDId ='" + item["productId"] + "'";
            //        DataTable Dt1 = Gettablebysql(sql1);
            //        if (Dt1.Rows.Count > 0)
            //        {
            //            string sql2 = "select * from sfc_proutingdetail where PRoutingId in (select sfc_prouting.PRoutingId from sfc_prouting with (nolock) " +
            //        "inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId " +
            //        "inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId " +
            //        "inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode " +
            //        "where sfc_prouting.Status = 3 and Inventory.cInvCode = '" + Dt1.Rows[0]["InvCode"] + "' and bas_part.free1 = '" + Dt1.Rows[0]["Free1"] + "') order by OpSeq asc";
            //            DataTable Dt2 = Gettablebysql(sql2);
            //            if (Dt2.Rows.Count > 0)
            //            {
            //                if (Dt2.Rows[Dt2.Rows.Count - 1]["Description"].ToString() == item["bomName"].ToString())
            //                {
            //                    canin = true;
            //                }
            //            }
            //        }
            //    }
            //    //string sql001 = "insert into T_ReprotWork (prodcutID,scheduleID,worker,workerid,classer,lot,batch,workTime,reportNum1,reportNum2,reportNum3,reason1,reason2,reportDate,createrID,createDate) values ('"
            //    //    + productId + "','" + sid + "','" + workername + "','" + worker + "','" + classer + "','" + lot + "','" + batch + "','" + workTime + "','" + reportNum1 + "','" + reportNum2 + "','"
            //    //    + reportNum3 + "','" + reason1 + "','" + reason2 + "','" + reportDate + "','" + username + "','" + DateTime.Now + "'); select @@identity;";
            //    string sql001 = "insert into T_ReprotWork (prodcutID,scheduleID,worker,workerid,classer,lot,batch,workTime,reportNum1,reportNum4,reportNum5,reportNum6,reportNum7,reportNum8,reportNum9,reportDate,createrID,createDate) values ('"
            //        + productId + "','" + sid + "','" + workername + "','" + worker + "','" + classer + "','" + lot + "','" + batch + "','" + workTime + "','" + reportNum1 + "','" + reportNum4 + "','"
            //        + reportNum5 + "','" + reportNum6 + "','" + reportNum7 + "','" + reportNum8 + "','" + reportNum9 + "','" + reportDate + "','" + username + "','" + DateTime.Now + "'); select @@identity;";
            //    object adds = Addbysqlgetid2(sql001);
            //    response.code = 0;
            //    response.msg = "新增成功";
            //    if (canin)
            //    {
            //        rt ss = await LoadDataFromApiAsync(adds.ToString());
            //        response.code = Convert.ToInt32(ss.state);
            //        response.msg = ss.ErrorMsg;
            //        if (ss.state == "1")
            //        {
            //            string sql2 = "delete from T_ReprotWork where id ='" + adds + "'";
            //            int ii = Updatebysqlgetcount2(sql2);
            //        }
            //    }
            //    else
            //    {
            //        rt ss = await LoadDataFromApiAsync("0");
            //        response.code = Convert.ToInt32(ss.state);
            //        response.msg = ss.ErrorMsg;
            //        if (ss.state == "1")
            //        {
            //            string sql2 = "delete from T_ReprotWork where id ='" + adds + "'";
            //            int ii = Updatebysqlgetcount2(sql2);
            //        }
            //        //rt ss = await LoadDataFromApiAsync("0");
            //        //response.code = 1;
            //        //response.msg = "无需入库，入库失败";
            //        //string sql2 = "delete from T_ReprotWork where id ='" + adds + "'";
            //        //int ii = Updatebysqlgetcount2(sql2);
            //    }
            //    ResponseWriteJson(response);
            //}
            #endregion


            
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
            ResponseWriteJson(response);
        }

    }
    private async Task<rt> LoadDataFromApiAsync(string sid)
    {
        rt tt = new rt();
        if (sid == "0")
        {
            using (HttpClient client = new HttpClient())
            {
                string url = "http://192.168.0.41/Efwebapi/api/EfWebXmlObj";
                string xmlData = "";
                byte[] byteData = Encoding.UTF8.GetBytes(xmlData);
                using (var content = new ByteArrayContent(byteData))
                {
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(responseBody);
                }
                tt.state = "0";
                tt.ErrorMsg = "报工成功";
                return tt;
            }

        }
        else if (sid == "-1") {
            using (HttpClient client = new HttpClient())
            {
                string url = "http://192.168.0.41/Efwebapi/api/EfWebXmlObj";
                string xmlData = "";
                byte[] byteData = Encoding.UTF8.GetBytes(xmlData);
                using (var content = new ByteArrayContent(byteData))
                {
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(responseBody);
                }
                tt.state = "1";
                tt.ErrorMsg = "报工量超出上道报工，报工失败";
                return tt;
            }
        }
        else
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string sql = "SELECT a.*,a.reportNum4 as reportNum2s,(a.reportNum5+a.reportNum6+a.reportNum7+a.reportNum8) as reportNum3s,b.inventoryCode,b.inventoryName,b.productCode FROM T_ReprotWork a left join T_Schedule b on a.scheduleID = b.id where a.id ='" + sid + "'";
                    DataTable rtable = Gettablebysql2(sql);
                    string wname = "";
                    string wcode = "";
                    string dname = "";
                    string dcode = "";
                    string sql3 = "select a.*,b.unit_name from inventory a left join tc_unit b on a.cComUnitCode = b.unit_id where a.cInvCode = '" + rtable.Rows[0]["inventoryCode"] + "'";
                    DataTable itable = Gettablebysql(sql3);

                    string sqlw = "select * from Warehouse where cWhCode in (select cDefWareHouse from inventory where cInvCode = '" + rtable.Rows[0]["inventoryCode"] + "')";
                    DataTable whtb = Gettablebysql(sqlw);
                    string sqld = "select a.DeptCode,b.cDepName from sfc_workcenter a left join Department b on a.DeptCode=b.cDepCode where a.Description in (select bomName from [DB_WanQing].[dbo].[T_Schedule] where id ='" + rtable.Rows[0]["scheduleID"] + "')";
                    DataTable deptb = Gettablebysql(sqld);
                    if (whtb.Rows.Count > 0)
                    {
                        wname = whtb.Rows[0]["cWhName"].ToString();
                        wcode = whtb.Rows[0]["cWhCode"].ToString();
                    }
                    else
                    {
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("割料") > -1)
                        {
                            wname = "割料件仓";
                            wcode = "0201";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("锻造") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("控温冷却") > -1)
                        {
                            wname = "锻造件仓";
                            wcode = "0202";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("热处理") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("正火") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("球化退火") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("调质") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("淬火") > -1)
                        {
                            wname = "热处理件仓";
                            wcode = "0203";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("粗车") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("粗抛") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("抛丸") > -1)
                        {
                            wname = "粗车件仓";
                            wcode = "0204";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("精车") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("钻孔") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("铣面") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("拉花键") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("硬车") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("成品车") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("铣槽") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("全周倒角") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("铣轮廓") > -1)
                        {
                            wname = "精车件仓";
                            wcode = "0205";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("磨加工") > -1)
                        {
                            wname = "磨加工仓库";
                            wcode = "0206";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("激光打字") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("全检") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("探伤") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("压螺栓") > -1)
                        {
                            wname = "成品检验区仓库";
                            wcode = "0207";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("黑色电泳") > -1)
                        {
                            wname = "外协仓库";
                            wcode = "0208";
                        }
                    }
                    if (deptb.Rows.Count > 0)
                    {
                        dname = deptb.Rows[0]["cDepName"].ToString();
                        dcode = deptb.Rows[0]["DeptCode"].ToString();
                    }
                    else
                    {
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("割料") > -1)
                        {
                            dname = "割料车间";
                            dcode = "0502";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("锻造") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("控温冷却") > -1)
                        {
                            dname = "锻造车间";
                            dcode = "0503";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("热处理") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("正火") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("球化退火") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("调质") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("淬火") > -1)
                        {
                            dname = "热处理车间";
                            dcode = "0504";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("粗车") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("粗抛") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("抛丸") > -1)
                        {
                            dname = "粗车车间";
                            dcode = "0505";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("精车") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("钻孔") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("铣面") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("拉花键") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("硬车") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("成品车") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("铣槽") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("全周倒角") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("铣轮廓") > -1)
                        {
                            dname = "精车车间";
                            dcode = "0506";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("磨加工") > -1)
                        {
                            dname = "磨加工车间";
                            dcode = "0507";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("激光打字") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("全检") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("探伤") > -1 || rtable.Rows[0]["inventoryName"].ToString().IndexOf("压螺栓") > -1)
                        {
                            dname = "成品检验区";
                            dcode = "0508";
                        }
                        if (rtable.Rows[0]["inventoryName"].ToString().IndexOf("黑色电泳") > -1)
                        {
                            dname = "外协";
                            dcode = "0509";
                        }
                    }
                    string sql2 = "select * from mom_orderdetail where MoDId = '" + rtable.Rows[0]["prodcutID"] + "'";//"select * from mom_orderdetail where MoId in (select MoId from mom_order where MoCode ='"+ cmpocode + "' ) and InvCode='"+ item.cinvcode + "' and SortSeq = '"+ item.imoseq + "'";
                    DataTable mtable = Gettablebysql(sql2);
                    string sqlp = "select * from Position where cPosCode ='" + rtable.Rows[0]["lot"] + "'";
                    DataTable ptable = Gettablebysql(sqlp);

                    string cbatch = rtable.Rows[0]["batch"].ToString();
                    if (string.IsNullOrEmpty(cbatch))
                    {
                        string sql4 = "select a.* from rdrecords11 a inner join (select * from V_mom_orderdetail where modid='" + rtable.Rows[0]["prodcutID"] + "') b on a.cmocode = b.MoCode and a.imoseq = b.MoSeq";
                        DataTable ctable = Gettablebysql(sql4);
                        if (ctable.Rows.Count > 0)
                        {
                            cbatch = ctable.Rows[0]["cBatch"].ToString();
                        }
                    }

                    string url = "http://192.168.0.41/Efwebapi/api/EfWebXmlObj";
                    string xmlData = "<ufinterface efserverid=\"EF_002\" eftype=\"0411\" proc=\"Add\" efid1=\"\" efdebug=\"0\" refcardnumber=\" ? \" succeed=\"1\" dsc=\"0411处理成功!查询成功！\" >" +
                        "<voucher cardnumber=\"0411\" ccardname=\"产成品入库单\" xmlns:z=\"EF\">" +
                        "<head>" +
                        "<row id=\"\" brdflag=\"1\" cvouchtype=\"10\" csysbarcode=\"\" cwhcode=\"" + wcode + "\" ddate=\"" + rtable.Rows[0]["reportDate"] + "\" ccode=\"\" " +
                        "crdcode=\"10202\" cdepcode=\"" + dcode + "\" chandler=\"\" cmaker=\"ding\" cwhname=\"" + wname + "\" cdepname=\"" + dname + "\" crdname=\"自制半成品入库\" csource=\"生产订单\" cbustype=\"成品入库\" " +
                        "vt_id=\"63\" bisstqc=\"False\" cmpocode=\"" + rtable.Rows[0]["productCode"] + "\" iproorderid=\"" + mtable.Rows[0]["MoId"] + "\" iswfcontrolled=\"0\" ufts=\"\" cmemo=\"报工ID:" + sid + ";" + rtable.Rows[0]["worker"] + "\" " +
                        "dnmaketime=\"" + DateTime.Now + "\" bomfirst=\"0\" chinvsn=\"\" iPrintCount=\"0\" cchecksignflag=\"\" " +
                        "editprop=\"\"/>" +
                        "</head>" +
                        "<body>" +
                        "<row autoid=\"\" id=\"\" cinvcode=\"" + rtable.Rows[0]["inventoryCode"] + "\" cinvname=\"" + rtable.Rows[0]["inventoryName"] + "\" cinvccode=\"" + itable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + itable.Rows[0]["unit_name"] + "\" " +
                        "cfree1=\"" + mtable.Rows[0]["Free1"] + "\" cbatch=\"" + cbatch + "\" inquantity=\"" + (mtable.Rows[0]["Qty"] == null ? "" : mtable.Rows[0]["Qty"].ToString()) + "\" iquantity=\"" + rtable.Rows[0]["reportNum1"] + "\" impoids=\"" + (mtable.Rows[0]["MoDId"] == null ? "" : mtable.Rows[0]["MoDId"].ToString()) + "\" brelated=\"False\" cmocode=\"" + rtable.Rows[0]["productCode"] + "\" " +
                        "imoseq=\"" + (mtable.Rows[0]["SortSeq"] == null ? "" : mtable.Rows[0]["SortSeq"].ToString()) + "\" corufts=\"\" isodid=\"" + (mtable.Rows[0]["SoDId"] == null ? "" : mtable.Rows[0]["SoDId"].ToString()) + "\" isotype=\"" + (mtable.Rows[0]["SoType"] == null ? "" : mtable.Rows[0]["SoType"].ToString()) + "\" csocode=\"" + (mtable.Rows[0]["SoCode"] == null ? "" : mtable.Rows[0]["SoCode"].ToString()) + "\" isoseq=\"" + (mtable.Rows[0]["SoSeq"] == null ? "" : mtable.Rows[0]["SoSeq"].ToString()) + "\" cdemandmemo=\"\" iordertype=\"" + (mtable.Rows[0]["OrderType"] == null ? "" : mtable.Rows[0]["OrderType"].ToString()) + "\" iorderdid=\"" + (mtable.Rows[0]["OrderDId"] == null ? "" : mtable.Rows[0]["OrderDId"].ToString()) + "\" " +
                        "iordercode=\"" + (mtable.Rows[0]["OrderCode"] == null ? "" : mtable.Rows[0]["OrderCode"].ToString()) + "\" iorderseq=\"" + (mtable.Rows[0]["OrderSeq"] == null ? "" : mtable.Rows[0]["OrderSeq"].ToString()) + "\" bcosting=\"False\" bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"1\" cbsysbarcode=\"\" cPosition=\"" + rtable.Rows[0]["lot"] + "\" iposflag=\"1\" " +
                        "cplanlotcode=\"" + (mtable.Rows[0]["LPlanCode"] == null ? "" : mtable.Rows[0]["LPlanCode"].ToString()) + "\" taskguid=\"\" editprop=\"\"/>" +
                        "</body></voucher><runafter succeed=\"1\" dsc=\"0411处理成功!查询成功！\"/></ufinterface>";
                    string efErrorMsg = "";
                    xmlData = AppendEfLoginXml(xmlData, out efErrorMsg);
                    if (string.IsNullOrEmpty(xmlData))
                    {
                        tt.state = "1";
                        tt.ErrorMsg = efErrorMsg;
                        return tt;
                    }


                    byte[] byteData = Encoding.UTF8.GetBytes(xmlData);


                    string uid = "";
                    string uid2 = "";
                    string uid3 = "";
                    string msg = "";
                    tt.state = "0";
                    bool istrue = true;
                    bool istrue2 = true;
                    bool istrue3 = true;
                    if (Convert.ToDecimal(rtable.Rows[0]["reportNum1"].ToString()) == 0)
                    {
                        xmlData = "";
                        byte[] byteData99 = Encoding.UTF8.GetBytes(xmlData);
                        using (var content = new ByteArrayContent(byteData99))
                        {
                            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            response.EnsureSuccessStatusCode();
                            string responseBody = await response.Content.ReadAsStringAsync();
                            XmlDocument doc = new XmlDocument();
                            doc.LoadXml(responseBody);
                        }
                    }
                    else
                    {
                        using (var content = new ByteArrayContent(byteData))
                        {
                            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            response.EnsureSuccessStatusCode();
                            string responseBody = await response.Content.ReadAsStringAsync();
                            XmlDocument doc = new XmlDocument();
                            doc.LoadXml(responseBody);

                            // 读取最外层元素
                            XmlNode root = doc.DocumentElement;
                            // 读取person节点下的name和address节点
                            //XmlNode  = rpersonNodeoot.SelectSingleNode("runafter");


                            if (root != null)
                            {
                                string tf = root.Attributes["succeed"].Value;
                                if (tf != "1")
                                {
                                    //tt.state = "1";
                                    istrue = false;
                                    msg += "产成品入库" + root.Attributes["dsc"].Value;
                                    //string sql99 = "delete from T_Out where id ='" + sid + "'";
                                    //int ii = Updatebysqlgetcount2(sql99);
                                }
                                else
                                {
                                    uid = (string.IsNullOrEmpty(root.Attributes["retid"].Value) ? "" : root.Attributes["retid"].Value);
                                    Updatebysqlgetcount2("update T_ReprotWork set uid = '" + uid + "' where id = '" + sid + "'");
                                    tt.ErrorMsg = "保存成功";
                                    //string sqlup2 = "update T_Out set uid = '" + (string.IsNullOrEmpty(root.Attributes["retid"].Value) ? "" : root.Attributes["retid"].Value) + "' where id = '" + sid + "'";
                                    //int up2 = Updatebysqlgetcount2(sqlup2);

                                }
                            }

                            //return tt;
                            //// 设置API的URL
                            //string url = "http://192.168.0.41/wqjk/InBound.asmx/AddOrderIn?id=" + sid;
                            //HttpResponseMessage response = await client.GetAsync(url);
                            //response.EnsureSuccessStatusCode(); // 确保响应状态码表示成功（200-299）
                            //string responseBody = await response.Content.ReadAsStringAsync();
                            //XmlDocument xmlDoc = new XmlDocument();
                            //xmlDoc.LoadXml(responseBody);
                            //XmlNode root = xmlDoc.DocumentElement; // 获取根节点
                            //string cleanedXml = root.OuterXml;
                            //string modifiedXmlString = root.InnerText;
                            //rt dataItem = JsonConvert.DeserializeObject<rt>(modifiedXmlString);
                            //tt.state = dataItem.state;
                            //tt.ErrorMsg = dataItem.ErrorMsg;
                            //return tt;
                        }
                    }

                    if (Convert.ToDecimal(rtable.Rows[0]["reportNum2s"].ToString()) > 0)
                    {
                        string xmlData2 = "<ufinterface efserverid=\"EF_002\" eftype=\"0411\" proc=\"Add\" efid1=\"\" efdebug=\"0\" refcardnumber=\" ? \" succeed=\"1\" dsc=\"0411处理成功!查询成功！\">" +
                        "<voucher cardnumber=\"0411\" ccardname=\"产成品入库单\" xmlns:z=\"EF\">" +
                        "<head>" +
                        "<row id=\"\" brdflag=\"1\" cvouchtype=\"10\" csysbarcode=\"\" cwhcode=\"" + wcode + "\" ddate=\"" + rtable.Rows[0]["reportDate"] + "\" ccode=\"\" " +
                        "crdcode=\"107\" cdepcode=\"" + dcode + "\" chandler=\"\" cmaker=\"ding\" cwhname=\"废品仓\" cdepname=\"" + dname + "\" crdname=\"责废入库\" csource=\"生产订单\" cbustype=\"成品入库\" " +
                        "vt_id=\"63\" bisstqc=\"False\" cmpocode=\"" + rtable.Rows[0]["productCode"] + "\" iproorderid=\"" + mtable.Rows[0]["MoId"] + "\" iswfcontrolled=\"0\" ufts=\"\" cmemo=\"报工ID:" + sid + ";" + rtable.Rows[0]["worker"] + rtable.Rows[0]["reason1"] + "\" " +
                        "dnmaketime=\"" + DateTime.Now + "\" bomfirst=\"0\" chinvsn=\"\" iPrintCount=\"0\" cchecksignflag=\"\" editprop=\"\"/>" +
                        "</head>" +
                        "<body>" +
                        "<row autoid=\"\" id=\"\" cinvcode=\"" + rtable.Rows[0]["inventoryCode"] + "\" cinvname=\"" + rtable.Rows[0]["inventoryName"] + "\" cinvccode=\"" + itable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + itable.Rows[0]["unit_name"] + "\" " +
                        "cfree1=\"" + mtable.Rows[0]["Free1"] + "\" cbatch=\"" + cbatch + "\" inquantity=\"" + (mtable.Rows[0]["Qty"] == null ? "" : mtable.Rows[0]["Qty"].ToString()) + "\" iquantity=\"" + rtable.Rows[0]["reportNum2s"] + "\" impoids=\"" + (mtable.Rows[0]["MoDId"] == null ? "" : mtable.Rows[0]["MoDId"].ToString()) + "\" brelated=\"False\" cmocode=\"" + rtable.Rows[0]["productCode"] + "\" " +
                        "imoseq=\"" + (mtable.Rows[0]["SortSeq"] == null ? "" : mtable.Rows[0]["SortSeq"].ToString()) + "\" corufts=\"\" isodid=\"" + (mtable.Rows[0]["SoDId"] == null ? "" : mtable.Rows[0]["SoDId"].ToString()) + "\" isotype=\"" + (mtable.Rows[0]["SoType"] == null ? "" : mtable.Rows[0]["SoType"].ToString()) + "\" csocode=\"" + (mtable.Rows[0]["SoCode"] == null ? "" : mtable.Rows[0]["SoCode"].ToString()) + "\" isoseq=\"" + (mtable.Rows[0]["SoSeq"] == null ? "" : mtable.Rows[0]["SoSeq"].ToString()) + "\" cdemandmemo=\"\" iordertype=\"" + (mtable.Rows[0]["OrderType"] == null ? "" : mtable.Rows[0]["OrderType"].ToString()) + "\" iorderdid=\"" + (mtable.Rows[0]["OrderDId"] == null ? "" : mtable.Rows[0]["OrderDId"].ToString()) + "\" " +
                        "iordercode=\"" + (mtable.Rows[0]["OrderCode"] == null ? "" : mtable.Rows[0]["OrderCode"].ToString()) + "\" iorderseq=\"" + (mtable.Rows[0]["OrderSeq"] == null ? "" : mtable.Rows[0]["OrderSeq"].ToString()) + "\" bcosting=\"False\" bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"1\" cbsysbarcode=\"\" " +
                        "cplanlotcode=\"" + (mtable.Rows[0]["LPlanCode"] == null ? "" : mtable.Rows[0]["LPlanCode"].ToString()) + "\" taskguid=\"\" editprop=\"\"/>" +
                        "</body></voucher><runafter succeed=\"1\" dsc=\"0411处理成功!查询成功！\"/></ufinterface>";
                        xmlData2 = AppendEfLoginXml(xmlData2, out efErrorMsg);
                        if (string.IsNullOrEmpty(xmlData2))
                        {
                            tt.state = "1";
                            tt.ErrorMsg = efErrorMsg;
                            return tt;
                        }
                        byte[] byteData2 = Encoding.UTF8.GetBytes(xmlData2);
                        using (var content = new ByteArrayContent(byteData2))
                        {
                            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            response.EnsureSuccessStatusCode();
                            string responseBody = await response.Content.ReadAsStringAsync();
                            XmlDocument doc = new XmlDocument();
                            doc.LoadXml(responseBody);
                            XmlNode root = doc.DocumentElement;
                            if (root != null)
                            {
                                string tf = root.Attributes["succeed"].Value;
                                if (tf != "1")
                                {
                                    //tt.state = "1";
                                    istrue2 = false;
                                    msg += "责废入库" + root.Attributes["dsc"].Value;
                                }
                                else
                                {
                                    tt.ErrorMsg = "保存成功";
                                    uid2 = (string.IsNullOrEmpty(root.Attributes["retid"].Value) ? "" : root.Attributes["retid"].Value);
                                    Updatebysqlgetcount2("update T_ReprotWork set uid2 = '" + uid2 + "' where id = '" + sid + "'");
                                }
                            }
                        }
                    }
                    if (Convert.ToDecimal(rtable.Rows[0]["reportNum3s"].ToString()) > 0)
                    {
                        string xmlData3 = "<ufinterface efserverid=\"EF_002\" eftype=\"0411\" proc=\"Add\" efid1=\"\" efdebug=\"0\" refcardnumber=\" ? \" succeed=\"1\" dsc=\"0411处理成功!查询成功！\">" +
                        "<voucher cardnumber=\"0411\" ccardname=\"产成品入库单\" xmlns:z=\"EF\">" +
                        "<head>" +
                        "<row id=\"\" brdflag=\"1\" cvouchtype=\"10\" csysbarcode=\"\" cwhcode=\"" + wcode + "\" ddate=\"" + rtable.Rows[0]["reportDate"] + "\" ccode=\"\" " +
                        "crdcode=\"108\" cdepcode=\"" + dcode + "\" chandler=\"\" cmaker=\"ding\" cwhname=\"废品仓\" cdepname=\"" + dname + "\" crdname=\"料废入库\" csource=\"生产订单\" cbustype=\"成品入库\" " +
                        "vt_id=\"63\" bisstqc=\"False\" cmpocode=\"" + rtable.Rows[0]["productCode"] + "\" iproorderid=\"" + mtable.Rows[0]["MoId"] + "\" iswfcontrolled=\"0\" ufts=\"\" cmemo=\"报工ID:" + sid + ";" + rtable.Rows[0]["worker"] + rtable.Rows[0]["reason2"] + "\" " +
                        "dnmaketime=\"" + DateTime.Now + "\" bomfirst=\"0\" chinvsn=\"\" iPrintCount=\"0\" cchecksignflag=\"\" editprop=\"\"/>" +
                        "</head>" +
                        "<body>" +
                        "<row autoid=\"\" id=\"\" cinvcode=\"" + rtable.Rows[0]["inventoryCode"] + "\" cinvname=\"" + rtable.Rows[0]["inventoryName"] + "\" cinvccode=\"" + itable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + itable.Rows[0]["unit_name"] + "\" " +
                        "cfree1=\"" + mtable.Rows[0]["Free1"] + "\" cbatch=\"" + cbatch + "\" inquantity=\"" + (mtable.Rows[0]["Qty"] == null ? "" : mtable.Rows[0]["Qty"].ToString()) + "\" iquantity=\"" + rtable.Rows[0]["reportNum3s"] + "\" impoids=\"" + (mtable.Rows[0]["MoDId"] == null ? "" : mtable.Rows[0]["MoDId"].ToString()) + "\" brelated=\"False\" cmocode=\"" + rtable.Rows[0]["productCode"] + "\" " +
                        "imoseq=\"" + (mtable.Rows[0]["SortSeq"] == null ? "" : mtable.Rows[0]["SortSeq"].ToString()) + "\" corufts=\"\" isodid=\"" + (mtable.Rows[0]["SoDId"] == null ? "" : mtable.Rows[0]["SoDId"].ToString()) + "\" isotype=\"" + (mtable.Rows[0]["SoType"] == null ? "" : mtable.Rows[0]["SoType"].ToString()) + "\" csocode=\"" + (mtable.Rows[0]["SoCode"] == null ? "" : mtable.Rows[0]["SoCode"].ToString()) + "\" isoseq=\"" + (mtable.Rows[0]["SoSeq"] == null ? "" : mtable.Rows[0]["SoSeq"].ToString()) + "\" cdemandmemo=\"\" iordertype=\"" + (mtable.Rows[0]["OrderType"] == null ? "" : mtable.Rows[0]["OrderType"].ToString()) + "\" iorderdid=\"" + (mtable.Rows[0]["OrderDId"] == null ? "" : mtable.Rows[0]["OrderDId"].ToString()) + "\" " +
                        "iordercode=\"" + (mtable.Rows[0]["OrderCode"] == null ? "" : mtable.Rows[0]["OrderCode"].ToString()) + "\" iorderseq=\"" + (mtable.Rows[0]["OrderSeq"] == null ? "" : mtable.Rows[0]["OrderSeq"].ToString()) + "\" bcosting=\"False\" bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"1\" cbsysbarcode=\"\" " +
                        "cplanlotcode=\"" + (mtable.Rows[0]["LPlanCode"] == null ? "" : mtable.Rows[0]["LPlanCode"].ToString()) + "\" taskguid=\"\" editprop=\"\"/>" +
                        "</body></voucher><runafter succeed=\"1\" dsc=\"0411处理成功!查询成功！\"/></ufinterface>";
                        xmlData3 = AppendEfLoginXml(xmlData3, out efErrorMsg);
                        if (string.IsNullOrEmpty(xmlData3))
                        {
                            tt.state = "1";
                            tt.ErrorMsg = efErrorMsg;
                            return tt;
                        }
                        byte[] byteData3 = Encoding.UTF8.GetBytes(xmlData3);
                        using (var content = new ByteArrayContent(byteData3))
                        {
                            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            response.EnsureSuccessStatusCode();
                            string responseBody = await response.Content.ReadAsStringAsync();
                            XmlDocument doc = new XmlDocument();
                            doc.LoadXml(responseBody);
                            XmlNode root = doc.DocumentElement;
                            if (root != null)
                            {
                                string tf = root.Attributes["succeed"].Value;
                                if (tf != "1")
                                {
                                    //tt.state = "1";
                                    istrue3 = false;
                                    msg += "料废入库" + root.Attributes["dsc"].Value;
                                }
                                else
                                {
                                    tt.ErrorMsg = "保存成功";
                                    uid3 = (string.IsNullOrEmpty(root.Attributes["retid"].Value) ? "" : root.Attributes["retid"].Value);
                                    Updatebysqlgetcount2("update T_ReprotWork set uid3 = '" + uid3 + "' where id = '" + sid + "'");
                                }
                            }
                        }
                    }


                    string sqlup2 = "update T_ReprotWork set uid = '" + uid + "',uid2='" + uid2 + "',uid3='" + uid3 + "' where id = '" + sid + "'";
                    int up2 = Updatebysqlgetcount2(sqlup2);

                    if (istrue3 && istrue && istrue2)
                    {
                        tt.state = "0";
                        tt.ErrorMsg = "保存成功";
                        return tt;
                    }
                    else
                    {


                        string emsg = "";
                        if (!istrue)
                        {
                            emsg += "合格失败" + msg;
                        }
                        if (!istrue2)
                        {
                            emsg += "责废失败";
                        }
                        if (!istrue3)
                        {
                            emsg += "料废失败";
                        }
                        tt.state = "1";
                        tt.ErrorMsg = msg;
                        return tt;
                    }
                }
                catch (HttpRequestException ex)
                {
                    tt.state = "1";
                    tt.ErrorMsg = ex.ToString();
                    return tt;
                }
                catch (Exception ex)
                {
                    tt.state = "1";
                    tt.ErrorMsg = ex.ToString();
                    return tt;
                }

            }
        }

    }

    public class rt
    {
        public string state { get; set; }
        public string ErrorMsg { get; set; }
    }

    private string AppendEfLoginXml(string xmlData, out string errorMsg)
    {
        errorMsg = "";
        string loginXml = ConfigurationManager.AppSettings["EfWebXmlLoginXml"];
        if (string.IsNullOrWhiteSpace(loginXml))
        {
            return xmlData;
        }

        int insertIndex = xmlData.IndexOf('>');
        if (insertIndex < 0)
        {
            errorMsg = "EfWebXml请求报文格式不正确";
            return "";
        }

        return xmlData.Insert(insertIndex + 1, loginXml.Trim());
    }
}
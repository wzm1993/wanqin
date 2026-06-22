using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetSaleList : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string salecode = Request["salecode"] == null ? "" : Request["salecode"];
            string startDate = Request["startDate"] == null ? "" : Request["startDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            string customer = Request["customer"] == null ? "" : Request["customer"];
            string remark = Request["remark"] == null ? "" : Request["remark"];
            int page = string.IsNullOrEmpty(Request["page"]) ? 1 : Convert.ToInt32(Request["page"]);
            int limit = string.IsNullOrEmpty(Request["limit"]) ? 100 : Convert.ToInt32(Request["limit"]);
            string sql0 = "select * from T_SaleOrder where status = 0 and salecode like '%"+ salecode + "%' and customer like '%"+ customer + "%' and remark like '%"+ remark + "%' ";
            if (!string.IsNullOrEmpty(startDate)) {
                sql0 += " and saledate >= '"+ startDate + "'";
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                sql0 += " and saledate <= '" + endDate + "'";
            }
            DataTable Dt = Gettablebysql2(sql0);
            //Dictionary<string, string> ids = new Dictionary<string, string>();
            //foreach (DataRow item in Dt0.Rows)
            //{
            //    ids[item["fromID"].ToString()] = item["fromID"].ToString();
            //}
            //string sql1 = "";
            //if (weight == "")
            //{
            //    weight = "-1";
            //    sql1 = "  select id,1 as printnum,'未修改' as status2,inventoryname+'-'+Convert(varchar(20),case weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end) as productName,Convert(varchar(20),case weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end) as weights,status " +
            //    "from T_Product where status = 0 and producter2 = 'sc' and weights in (" + weight + ") order by inventoryType,inventoryName asc ";
            //}
            //else
            //{
            //    sql1 = "  select id,1 as printnum,'未修改' as status2,inventoryname+'-'+Convert(varchar(20),case weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end) as productName,Convert(varchar(20),case weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end) as weights,status " +
            //    "from T_Product where status = 0 and producter2 = 'sc' and weights in (" + weight + ") order by inventoryType,inventoryName asc ";
            //}
            ////string sql = "  select id,1 as printnum,'未修改' as status2,inventoryname+'-'+Convert(varchar(20),weights)+'立方' as productName,Convert(varchar(20),weights)+'立方' as weights,status " +
            ////    "from T_Product where status = 0 and producter2 = 'sc' and weights in (" + weight + ") order by inventoryType,inventoryName asc ";
            ////string sql = "select a.id,a.printnum,a.inventoryname+CAST(DATEPART(year, a.orderDate) AS varchar) + '-' + RIGHT('0' + CAST(DATEPART(month, a.orderDate) AS varchar), 2) + '-' + RIGHT('0' + CAST(DATEPART(day, orderDate) AS varchar), 2) as productName,Convert(varchar(20),b.weights)+'立方' as weights,a.status  from T_Quote a left join T_Product b on a.inventoryName = b.inventoryName where a.status = 2 and a.makerID='" + userName + "' and a.inventoryName in (select inventoryName from T_Product where status = 0 " +
            ////    "and weights in (" + weight + ") ) order by a.orderdate desc";
            //if (idlist != "")
            //{
            //    sql1 = "  select id,1 as printnum,'未修改' as status2,inventoryname+'-'+Convert(varchar(20),case weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end ) as productName,Convert(varchar(20),case weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end) as weights,status " +
            //    "from T_Product where status = 0 and producter2 = 'sc' and id in (" + idlist + ") order by inventoryType,inventoryName asc ";
            //    //sql = "select a.id,a.printnum,a.inventoryname+CAST(DATEPART(year, a.orderDate) AS varchar) + '-' + RIGHT('0' + CAST(DATEPART(month, a.orderDate) AS varchar), 2) + '-' + RIGHT('0' + CAST(DATEPART(day, orderDate) AS varchar), 2) as productName,Convert(varchar(20),b.weights)+'立方' as weights,a.status  from T_Quote a left join T_Product b on a.inventoryName = b.inventoryName where  a.id in (" + idlist + ")";
            //}
            //if (pname != "")
            //{
            //    sql1 = "  select id,1 as printnum,'未修改' as status2,inventoryname+'-'+Convert(varchar(20),case weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end) as productName,Convert(varchar(20),case weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end) as weights,status from T_Product where status = 0 and producter2 = 'sc' and (inventoryname+'-'+Convert(varchar(20),case weights when '0' then '其他' when '99' then '复配助剂' else weights+'立方' end))='" + pname + "' order by inventoryType,inventoryName asc ";
            //    // sql = "select a.id,a.printnum,a.inventoryname+CAST(DATEPART(year, a.orderDate) AS varchar) + '-' + RIGHT('0' + CAST(DATEPART(month, a.orderDate) AS varchar), 2) + '-' + RIGHT('0' + CAST(DATEPART(day, orderDate) AS varchar), 2) as productName,Convert(varchar(20),b.weights)+'立方' as weights,a.status  from T_Quote a left join T_Product b on a.inventoryName = b.inventoryName where (a.inventoryname+CAST(DATEPART(year, a.orderDate) AS varchar) + '-' + RIGHT('0' + CAST(DATEPART(month, a.orderDate) AS varchar), 2) + '-' + RIGHT('0' + CAST(DATEPART(day, orderDate) AS varchar), 2)) = '"+pname+"'"; 
            //}


            //DataTable Dt = Gettablebysql2(sql1);
            //Dt.Columns["status2"].ReadOnly = false;
            //foreach (DataRow item in Dt.Rows)
            //{
            //    string idd = "";
            //    if (ids.TryGetValue(item["id"].ToString(), out idd))
            //    {
            //        item["status2"] = "已修改";
            //    }
            //}
            response.totalRow = Dt.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            Dt = getOnePageTable(Dt, page, limit);
            Dt.Columns["uid"].ReadOnly = false;
            string sql2 = "select ID,cSOCode from SO_SoMain";
            DataTable Dt2 = Gettablebysql(sql2);
            Dictionary<string, string> clist = new Dictionary<string, string>();
            foreach (DataRow item in Dt2.Rows)
            {
                clist[item["ID"].ToString()] = item["cSOCode"].ToString();
            }
            foreach (DataRow item in Dt.Rows)
            {
                string ccode = "";
                if (clist.TryGetValue(item["uid"].ToString(), out ccode))
                {
                    item["uid"] = ccode;
                }
                else
                {
                    item["uid"] = "";
                }
            }
            response.data = JsonConvert.SerializeObject(Dt, jsSettings);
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
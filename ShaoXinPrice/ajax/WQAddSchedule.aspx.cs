using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQAddSchedule : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string mid = Request["mid"] == null ? "" : Request["mid"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string heatNum = Request["heatNum"] == null ? "" : Request["heatNum"];
            string cj = Request["cj"] == null ? "" : Request["cj"];
            string cx = Request["cx"] == null ? "" : Request["cx"];
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string needNum = Request["needNum"] == null ? "" : Request["needNum"];
            string bomName = Request["bomName"] == null ? "" : Request["bomName"];
            string processDate = Request["processDate"] == null ? "" : Request["processDate"];
            string endDate = Request["endDate"] == null ? "" : Request["endDate"];
            string username = Request["username"] == null ? "" : Request["username"];
            string bz = Request["bz"] == null ? "" : Request["bz"];
            string workername = "";
            string productcode = "";
            string inventoryCode = "";
            string inventoryName = "";
            if (!string.IsNullOrEmpty(worker)) {
                string sql = " SELECT * FROM Person where  cPersonCode = '" + worker + "'";
                DataTable Dt = Gettablebysql(sql);
                if (Dt.Rows.Count > 0) {
                    workername = Dt.Rows[0]["cPersonName"].ToString();
                }
            }
            if (!string.IsNullOrEmpty(mid))
            {
                string sql = " select a.*,b.MoCode,c.cInvName from mom_orderdetail a left join mom_order b on a.MoId = b.moid left join Inventory c on a.InvCode = c.cInvCode  where MoDId = '" + mid + "'";
                DataTable Dt = Gettablebysql(sql);
                if (Dt.Rows.Count > 0)
                {
                    productcode = Dt.Rows[0]["MoCode"].ToString();
                    inventoryCode = Dt.Rows[0]["InvCode"].ToString();
                    inventoryName = Dt.Rows[0]["cInvName"].ToString();
                }
            }
            if ((!string.IsNullOrEmpty(mid)) && (!string.IsNullOrEmpty(processCode)) && (!string.IsNullOrEmpty(worker)) && (!string.IsNullOrEmpty(needNum)))
            {
                string sql = " SELECT * FROM T_Schedule where status = 0 and processCode = '" + processCode + "'";
                DataTable Dt = Gettablebysql2(sql);
                if (Dt.Rows.Count > 0)
                {
                    processCode = BuildNextProcessCode(mid);
                    AddScheduleRecord(inventoryCode, inventoryName, productcode, bomName, mid, processCode, processDate, heatNum, cj, cx, endDate, workername, worker, bz, needNum, username);
                    response.code = 0;
                    response.msg = "新增成功";
                    response.data = BuildNextProcessCode(mid);
                }
                else
                {
                    AddScheduleRecord(inventoryCode, inventoryName, productcode, bomName, mid, processCode, processDate, heatNum, cj, cx, endDate, workername, worker, bz, needNum, username);
                    response.code = 0;
                    response.msg = "新增成功";
                    response.data = BuildNextProcessCode(mid);
                }
                //if (id != "")
                //{
                //    string sql2 = " update T_Users set loginname = '" + loginname + "',userName='" + userName + "',userpsd='" + userpsd + "',roleid='" + roleid + "' where userid = '" + id + "'";
                //    int up = Updatebysqlgetcount2(sql2);
                //}
                //else
                //{
                //    //判断是否已有存货
                //    string sql = " SELECT * FROM T_Users where state = 0 and loginname = '" + loginname + "'";
                //    DataTable Dt = Gettablebysql2(sql);
                //    if (Dt.Rows.Count > 0)
                //    {
                //        response.code = 0;
                //        response.msg = "新增失败,已有该账号";

                //    }
                //    else
                //    {
                //        string sql001 = "insert into T_Users (userName,loginname,userpsd,roleid,state) values ('" + userName + "','" + loginname + "','" + userpsd + "','" + roleid + "','0'); select @@identity;";
                //        object adds = Addbysqlgetid2(sql001);
                //        response.code = 0;
                //        response.msg = "新增成功";
                //    }
                //}


            }
            else
            {
                response.code = 1;
                response.msg = "新增失败,请将数据填写完整";
            }
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
    private string BuildNextProcessCode(string mid)
    {
        string sql = "select * from T_Schedule where status = 0 and productId ='" + mid + "' order by processCode desc";
        DataTable dt = Gettablebysql2(sql);
        if (dt.Rows.Count == 0)
        {
            return "GP" + mid + "-001";
        }

        string currentCode = dt.Rows[0]["processCode"].ToString();
        if (currentCode.Length < 3)
        {
            return "GP" + mid + "-001";
        }

        string lastThreeChars = currentCode.Substring(currentCode.Length - 3);
        int nextNumber;
        if (!int.TryParse(lastThreeChars, out nextNumber))
        {
            return "GP" + mid + "-001";
        }

        return "GP" + mid + "-" + (nextNumber + 1).ToString().PadLeft(3, '0');
    }
    private void AddScheduleRecord(string inventoryCode, string inventoryName, string productcode, string bomName, string mid, string processCode, string processDate, string heatNum, string cj, string cx, string endDate, string workername, string worker, string bz, string needNum, string username)
    {
        string sql = "insert into T_Schedule (inventoryCode,inventoryName,productCode,bomName,productId,processCode,processDate,heatNum,cj,cx,beginDate,endDate,worker,workerID,bz,needNum,createrID,createDate) values ('"
            + inventoryCode + "','" + inventoryName + "','" + productcode + "','" + bomName + "','" + mid
            + "','" + processCode + "','" + processDate + "','" + heatNum + "','" + cj + "','" + cx + "','" + DateTime.Now.ToShortDateString()
            + "','" + endDate + "','" + workername + "','" + worker + "','" + bz + "','" + needNum + "','" + username + "','" + DateTime.Now + "'); select @@identity;";
        Addbysqlgetid2(sql);
    }
}

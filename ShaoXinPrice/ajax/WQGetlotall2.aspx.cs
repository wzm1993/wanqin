using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_WQGetlotall2 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string id = Request["id"] == null ? "" : Request["id"];
            string types = Request["type"] == null ? "" : Request["type"];
            if (types == "生产") {
                string sql0 = "select * from T_Schedule where status = 0 and processCode = '" + id + "'  ";
                DataTable Dt0 = Gettablebysql2(sql0);
                if (Dt0.Rows.Count > 0)
                {
                    //string type = "";
                    //if (Dt0.Rows[0]["inventoryName"].ToString().IndexOf("割料") > -1)
                    //{
                    //    type = "21";
                    //}
                    //if (Dt0.Rows[0]["inventoryName"].ToString().IndexOf("锻造") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("控温冷却") > -1)
                    //{
                    //    type = "22";
                    //}
                    //if (Dt0.Rows[0]["inventoryName"].ToString().IndexOf("热处理") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("正火") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("球化退火") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("调质") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("淬火") > -1)
                    //{
                    //    type = "23";
                    //}
                    //if (Dt0.Rows[0]["inventoryName"].ToString().IndexOf("粗车") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("粗抛") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("抛丸") > -1)
                    //{
                    //    type = "24";
                    //}
                    //if (Dt0.Rows[0]["inventoryName"].ToString().IndexOf("精车") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("钻孔") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("铣面") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("拉花键") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("硬车") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("成品车") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("铣槽") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("全周倒角") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("铣轮廓") > -1) 
                    //{
                    //    type = "25";
                    //}
                    //if (Dt0.Rows[0]["inventoryName"].ToString().IndexOf("磨加工") > -1)
                    //{
                    //    type = "26";
                    //}
                    //if (Dt0.Rows[0]["inventoryName"].ToString().IndexOf("激光打字") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("全检") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("探伤") > -1 || Dt0.Rows[0]["inventoryName"].ToString().IndexOf("压螺栓") > -1)
                    //{
                    //    type = "27";
                    //}
                    //if (Dt0.Rows[0]["inventoryName"].ToString().IndexOf("黑色电泳") > -1)
                    //{
                    //    type = "28";
                    //}
                    //string sql = "select * from Position where cPosCode like '" + type + "%' and cPosCode <> '" + type + "'";
                    string sql = "select * from Position where iPosGrade = 2 and cWhCode in (select cDefWareHouse from v_inventory where cInvCode = '"+ Dt0.Rows[0]["inventoryCode"] + "')";
                    DataTable Dt = Gettablebysql(sql);
                    response.totalRow = Dt.Rows.Count;
                    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                }
            }
            if (types == "委外")
            {
                
                    string sql = "select * from Position where cWhCode in (SELECT cWhCode FROM Warehouse where (cWhCode+'-'+cWhName) = '"+id+"')";
                    DataTable Dt = Gettablebysql(sql);
                    response.totalRow = Dt.Rows.Count;
                    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    response.data = JsonConvert.SerializeObject(Dt, jsSettings);
            }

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
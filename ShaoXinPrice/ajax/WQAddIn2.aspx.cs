using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
public partial class ajax_WQAddIn2 : Page_Base
{
    protected async void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string quantity = Request["quantity"] == null ? "" : Request["quantity"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string warehouse = Request["warehouse"] == null ? "" : Request["warehouse"];
            string lot = Request["lot"] == null ? "" : Request["lot"];
            string reportDate = Request["reportDate"] == null ? "" : Request["reportDate"];


            if (processCode != "") {
                string mid = processCode.Substring(2, processCode.Length - 2);
                //string sqlm = "select a.*,b.cInvName from OM_MOMaterials a left join inventory b on a.cInvCode = b.cInvCode where a.MoDetailsID = '" + mid + "'";
                string sqlm = "select '委外订单' as orderType,b.cCode as MoCode,c.cInvCode,c.cInvName,a.cFree1,b.dDate as modate,a.dStartDate,a.dArriveDate," +
            "a.iQuantity,s.cCusName,v.cVenName from OM_MODetails a left join OM_MOMain b on a.MOID = b.MOID left join Inventory c on a.cInvCode = c.cInvCode " +
            "left join SO_SOMain s on a.csocode = s.cSOCode left join Vendor v on b.cVenCode = v.cVenCode where a.MODetailsID = '" + mid + "'";
                DataTable Dtm = Gettablebysql(sqlm);
                string sqlp = "SELECT * FROM Person where (cPersonCode+cPersonName) = '"+ worker + "' ";
                DataTable Dtp = Gettablebysql(sqlp);
                string sqlw = " SELECT * FROM Warehouse where (cWhCode+'-'+cWhName) = '"+ warehouse + "'";
                DataTable Dtw = Gettablebysql(sqlw);
                string sqlpo = "select * from Position where (cPosCode+'-'+cPosName)='"+ lot + "'";
                DataTable Dtpo = Gettablebysql(sqlpo);
                string sql001 = "insert into T_In (outtype,outid,createrID,createDate,worker,invcode,invname,getquantity,quantity,batch,indate,warehouse,lot) values ('委外','" + mid + "','扫码枪','" + DateTime.Now
                        + "','"+ Dtp.Rows[0]["cPersonCode"] + "','" + Dtm.Rows[0]["cInvCode"] + "','" + Dtm.Rows[0]["cInvName"] + "','" + Dtm.Rows[0]["iQuantity"] + "','" + quantity + "','" + batch + "','" + reportDate + "','" + Dtw.Rows[0]["cWhCode"] + "','" + Dtpo.Rows[0]["cPosCode"] + "'); select @@identity;";
                object adds = Addbysqlgetid2(sql001);
                rt ss = await LoadDataFromApiAsync(adds.ToString());
                response.code = Convert.ToInt32(ss.state);
                response.msg = ss.ErrorMsg;
                if (ss.state == "1")
                {
                    string sql2 = "delete from T_In where id ='" + adds + "'";
                    int ii = Updatebysqlgetcount2(sql2);
                }
            }
            
        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
    private async Task<rt> LoadDataFromApiAsync(string sid)
    {
        rt tt = new rt();
        using (HttpClient client = new HttpClient())
        {
            try
            {
                string sql0 = "select * from T_In where id = '" + sid + "'";
                DataTable intable = Gettablebysql2(sql0);
                string sqlp = "select * from Position where cPosCode ='" + intable.Rows[0]["lot"] + "'";
                DataTable ptable = Gettablebysql(sqlp);
                string sql = "select a.*,b.cCode,b.dDate, c.cVenCode,c.cVenName,c.cVenAbbName,c.cVenAccount,b.cDepCode,d.cDepName,b.cPersonCode,f.cPersonName,g.cInvName,g.cComUnitCode from OM_MODetails a " +
                    "left join OM_MOMain b on a.MOID = b.MOID left join Vendor c on b.cVenCode = c.cVenCode left join Department d on b.cDepCode = d.cDepCode " +
                    "left join Person f on b.cPersonCode = f.cPersonCode left join Inventory g on a.cInvCode = g.cInvCode where MODetailsID = '" + intable.Rows[0]["outid"] + "'";
                DataTable mtable = Gettablebysql(sql);
                string wname = "";
                string wcode = "";

                string cbatch = intable.Rows[0]["batch"].ToString();
                string wcode2 = intable.Rows[0]["warehouse"].ToString();
                string sqlwh = "select * from WareHouse where cWhCode = '" + wcode2 + "'";
                DataTable wwtable = Gettablebysql(sqlwh);
                if (wwtable.Rows.Count > 0)
                {
                    wname = wwtable.Rows[0]["cWhName"].ToString();
                    wcode = wcode2;
                }
                else
                {
                    if (mtable.Rows[0]["cInvName"].ToString().IndexOf("割料") > -1)
                    {
                        wname = "割料件仓";
                        wcode = "0201";
                    }
                    if (mtable.Rows[0]["cInvName"].ToString().IndexOf("锻造") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("控温冷却") > -1)
                    {
                        wname = "锻造件仓";
                        wcode = "0202";
                    }
                    if (mtable.Rows[0]["cInvName"].ToString().IndexOf("热处理") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("正火") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("球化退火") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("调质") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("淬火") > -1)
                    {
                        wname = "热处理件仓";
                        wcode = "0203";
                    }
                    if (mtable.Rows[0]["cInvName"].ToString().IndexOf("粗车") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("粗抛") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("抛丸") > -1)
                    {
                        wname = "粗车件仓";
                        wcode = "0204";
                    }
                    if (mtable.Rows[0]["cInvName"].ToString().IndexOf("精车") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("钻孔") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("铣面") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("拉花键") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("硬车") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("成品车") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("铣槽") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("全周倒角") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("铣轮廓") > -1)
                    {
                        wname = "精车件仓";
                        wcode = "0205";
                    }
                    if (mtable.Rows[0]["cInvName"].ToString().IndexOf("磨加工") > -1)
                    {
                        wname = "磨加工仓库";
                        wcode = "0206";
                    }
                    if (mtable.Rows[0]["cInvName"].ToString().IndexOf("激光打字") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("全检") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("探伤") > -1 || mtable.Rows[0]["cInvName"].ToString().IndexOf("压螺栓") > -1)
                    {
                        wname = "成品检验区仓库";
                        wcode = "0207";
                    }
                    if (mtable.Rows[0]["cInvName"].ToString().IndexOf("黑色电泳") > -1)
                    {
                        wname = "外协仓库";
                        wcode = "0208";
                    }
                }
                string sqlpe = "SELECT * FROM Person where cPersonCode = '" + intable.Rows[0]["worker"] + "' ";
                DataTable Dtpe = Gettablebysql(sqlpe);

                string url = "http://192.168.0.41/Efwebapi/api/EfWebXmlObj";
                string xmlData = "<ufinterface efserverid=\"EF_002\" eftype=\"24\" proc=\"Add\" efid1=\"\" efdebug=\"0\" refcardnumber=\" ? \" succeed=\"1\" dsc=\"24处理成功!查询成功！\" >" +
                    "<voucher cardnumber=\"24\" ccardname=\"采购入库单\" xmlns:z=\"EF\">" +
                    "<head>" +
                    "<row id=\"\" brdflag=\"1\" cvouchtype=\"01\" csysbarcode=\"\" cbustype=\"委外加工\" csource=\"委外订单\" cwhcode=\"" + wcode + "\" " +
                    "cwhname=\"" + wname + "\" bincost=\"True\" ddate=\"" + intable.Rows[0]["inDate"] + "\" caddcode=\"02\" ccode=\"\" crdcode=\"104\" crdname=\"委外加工入库\" " +
                    "cdepcode=\"02\" cdepname=\"总经办\" cpersoncode=\"" + Dtpe.Rows[0]["cPersonCode"] + "\" cpersonname=\"" + Dtpe.Rows[0]["cPersonName"] + "\" cptcode=\"77\" cptname=\"委外加工\" cvencode=\"" + mtable.Rows[0]["cVenCode"] + "\" cvenabbname=\"" + mtable.Rows[0]["cVenAbbName"] + "\" " +
                    "cordercode=\"" + mtable.Rows[0]["cCode"] + "\" chandler=\"\" cmaker=\"ding\" idiscounttaxtype=\"0\" vt_id=\"27\" bisstqc=\"False\" ufts=\"\" " +
                    "ipurorderid=\"" + mtable.Rows[0]["MOID"] + "\" bpufirst=\"False\" biafirst=\"False\" itaxrate=\".000000\" iexchrate=\"1\" cexch_name=\"人民币\" ireturncount=\"0\" iverifystate=\"0\" " +
                    "iswfcontrolled=\"0\" cmodifyperson=\"\" dnmaketime=\"" + DateTime.Now + "\" bredvouch=\""+(Convert.ToDecimal(intable.Rows[0]["quantity"].ToString())<0?"1":"0")+"\" cvenfullname=\"" + mtable.Rows[0]["cVenName"] + "\" chinvsn=\"\" " +
                    "iPrintCount=\"0\" cgcroutecode=\"\" cchecksignflag=\"\" editprop=\"\"/>" +
                    "</head>" +
                    "<body>" +
                    "<row autoid=\"\" id=\"\" cinvcode=\"" + mtable.Rows[0]["cInvCode"] + "\" cinvname=\"" + mtable.Rows[0]["cInvName"] + "\" cinvm_unit=\"" + mtable.Rows[0]["cComUnitCode"] + "\" bservice=\"False\" cinvccode=\"" + mtable.Rows[0]["cInvCode"] + "\" " +
                    "iinvexchrate=\".0000000000\" binvbatch=\"True\" iquantity=\"" + intable.Rows[0]["quantity"] + "\" cbatch=\"" + cbatch + "\" cfree1=\"" + mtable.Rows[0]["cFree1"] + "\" inquantity=\"" + mtable.Rows[0]["iQuantity"] + "\" iflag=\"0\" " +
                    "isnum=\".0000000000\" isquantity=\".0000000000\" imoney=\"0\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" binvtype=\"False\" cdefine26=\"0\" cdefine27=\"0\" iomodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" cfree2=\"" + mtable.Rows[0]["cFree2"] + "\" " +
                    "corufts=\"\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" scrapufts=\"\" btaxcost=\"True\" itaxrate=\".000000\" cpoid=\"" + mtable.Rows[0]["cCode"] + "\" iprocesscost=\".0000000000\" iprocessfee=\"0\" " +
                    "imatsettlestate=\"0\" isodid=\"" + mtable.Rows[0]["isosid"] + "\" isotype=\"1\" csocode=\"" + mtable.Rows[0]["CSOCODE"] + "\" isoseq=\"1\" iordertype=\"1\" iorderdid=\"" + mtable.Rows[0]["iorderdid"] + "\" iordercode=\"" + mtable.Rows[0]["csoordercode"] + "\" " +
                    "iorderseq=\"" + mtable.Rows[0]["iorderseq"] + "\" cdemandmemo=\"\" bcosting=\"True\" bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"1\" cbsysbarcode=\"\" " +
                    "iproducttype=\"0\" cplanlotcode=\"" + mtable.Rows[0]["cPlanLotNumber"] + "\" iposflag=\"1\" bgift=\"0\" igcgrouptype=\"0\" cgcgroupcode=\"01\" cWhCodeforBack=\"\" IsRecount=\"0\" avaInQuantity=\"0\" " +
                    "avaInNum=\"0\" taskguid=\"\" editprop=\"\"/>" +
                    "</body></voucher><runafter succeed=\"1\" dsc=\"24处理成功!查询成功！\"/></ufinterface>";
                byte[] byteData = Encoding.UTF8.GetBytes(xmlData);
                using (var content = new ByteArrayContent(byteData))
                {
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(responseBody);

                    XmlNode root = doc.DocumentElement;
                    tt.state = "0";
                    if (root != null)
                    {
                        string tf = root.Attributes["succeed"].Value;
                        if (tf != "1")
                        {
                            tt.state = "1";
                            tt.ErrorMsg = root.Attributes["dsc"].Value;
                            string sql99 = "delete from T_Out where id ='" + sid + "'";
                            int ii = Updatebysqlgetcount2(sql99);
                        }
                        else
                        {
                            tt.ErrorMsg = "保存成功";
                            string sqlup2 = "update T_In set uid = '" + (string.IsNullOrEmpty(root.Attributes["retid"].Value) ? "" : root.Attributes["retid"].Value) + "' where id = '" + sid + "'";
                            int up2 = Updatebysqlgetcount2(sqlup2);

                        }
                    }
                    return tt;
                }
                // 设置API的URL
                //string url = "http://192.168.0.41/wqjk/InBound.asmx/AddOrderIn2?id=" + sid;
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
            catch (HttpRequestException ex)
            {
                tt.state = "1";
                tt.ErrorMsg = ex.ToString();
                return tt;
            }

        }
    }
    public class rt
    {
        public string state { get; set; }
        public string ErrorMsg { get; set; }
    }
}
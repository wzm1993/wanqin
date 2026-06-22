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

public partial class ajax_WQAddMaterialOut3 : Page_Base
{
    protected async void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        response.code = 0;
        response.msg = "新增成功";
        try
        {
            string worker = Request["worker"] == null ? "" : Request["worker"];
            string processCode = Request["processCode"] == null ? "" : Request["processCode"];
            string quantity = Request["quantity"] == null ? "" : Request["quantity"];
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string lot = Request["lot"] == null ? "" : Request["lot"];
            string cj = Request["cj"] == null ? "" : Request["cj"];
            string warehouse = Request["warehouse"] == null ? "" : Request["warehouse"];
            string outDate = Request["outDate"] == null ? "" : Request["outDate"];
            string outtype = Request["outtype"] == null ? "" : Request["outtype"];
            string sqlpo = "select * from Position where (cPosCode+'-'+cPosName)='" + lot + "'";
            DataTable Dtpo = Gettablebysql(sqlpo);
            string sqlp = "SELECT * FROM Person where (cPersonCode+cPersonName) = '" + worker + "' ";
            DataTable Dtp = Gettablebysql(sqlp);
            string sqlw = " SELECT * FROM Warehouse where (cWhCode+'-'+cWhName) = '" + warehouse + "'";
            DataTable Dtw = Gettablebysql(sqlw);
            if (processCode != "")
            {
                string mid = processCode.Substring(2, processCode.Length - 2);
                if (outtype == "生产")
                {
                    bool canout = false;
                    string sql0 = "select * from T_Schedule where status = 0  and processCode = '" + mid + "'";
                    DataTable Dt0 = Gettablebysql2(sql0);
                    string sqlm = "select a.*,b.cInvName from mom_moallocate a left join Inventory b on a.InvCode = b.cInvCode where a.MoDId = '" + Dt0.Rows[0]["productId"] + "'";
                    DataTable Dtm = Gettablebysql(sqlm);
                    
                    string sql001 = "insert into T_Out (outtype,outid,createrID,createDate,invcode,invname,changenum,cfree1,cj,warehouse,quantity,batch,outdate,worker,lot) values ('"
                    + outtype + "','" + Dt0.Rows[0]["id"] + "','扫码枪','" + DateTime.Now + "','" + Dtm.Rows[0]["InvCode"] + "','" + Dtm.Rows[0]["cInvName"] + "','" + Dtm.Rows[0]["BaseQtyN"]
                    + "','" + Dtm.Rows[0]["Free1"] + "','"+cj+"','"+ Dtw.Rows[0]["cWhCode"] + "','" + quantity + "','" + batch + "','" + outDate + "','" + Dtp.Rows[0]["cPersonCode"] + "','" + Dtpo.Rows[0]["cPosCode"] + "'); select @@identity;";
                    
                    object adds = Addbysqlgetid2(sql001);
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
                                if (Dt2.Rows[0]["Description"].ToString() == item["bomName"].ToString())
                                {
                                    canout = true;
                                }
                            }
                        }
                    }
                    if (canout)
                    {
                        rt ss = await LoadDataFromApiAsync2(adds.ToString());
                        response.code = Convert.ToInt32(ss.state);
                        response.msg = ss.ErrorMsg;
                        if (ss.state == "1")
                        {
                            string sql2 = "delete from T_Out where id ='" + adds + "'";
                            int ii = Updatebysqlgetcount2(sql2);
                        }
                    }
                    else
                    {
                        response.code = 1;
                        response.msg = "该工序无需材料出库";
                        string sql2 = "delete from T_Out where id ='" + adds + "'";
                        int ii = Updatebysqlgetcount2(sql2);
                    }
                }
                if (outtype == "委外")
                {
                    string sqlm = "select a.*,b.cInvName from OM_MOMaterials a left join inventory b on a.cInvCode = b.cInvCode where a.MoDetailsID = '" + mid + "'";
                    DataTable Dtm = Gettablebysql(sqlm);
                    string sql001 = "insert into T_Out (outtype,outid,createrID,createDate,invcode,invname,changenum,cfree1,cj,warehouse,quantity,batch,outdate,worker,lot) values ('"
                    + outtype + "','" + mid + "','扫码枪','" + DateTime.Now + "','" + Dtm.Rows[0]["cInvCode"] + "','" + Dtm.Rows[0]["cInvName"] + "','" + Dtm.Rows[0]["iUnitQuantity"]
                    + "','" + Dtm.Rows[0]["cFree1"] + "','"+cj+"','"+ Dtw.Rows[0]["cWhCode"] + "','" + quantity + "','" + batch + "','" + outDate + "','" + Dtp.Rows[0]["cPersonCode"] + "','" + Dtpo.Rows[0]["cPosCode"] + "'); select @@identity;";
                    object adds = Addbysqlgetid2(sql001);
                    rt ss = await LoadDataFromApiAsync(adds.ToString());
                    response.code = Convert.ToInt32(ss.state);
                    response.msg = ss.ErrorMsg;
                    if (ss.state == "1")
                    {
                        string sql2 = "delete from T_Out where id ='" + adds + "'";
                        int ii = Updatebysqlgetcount2(sql2);
                    }
                }
            }
            else
            {
                response.code = 1;
                response.msg = "请确认工票号！";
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
                string sql0 = "select a.*,b.cPersonName from [DB_WanQing].[dbo].[T_Out] a left join Person b on a.worker = b.cPersonCode where a.id = '" + sid + "'";
                DataTable outtable = Gettablebysql(sql0);
                string sqlp = "select * from Position where cPosCode ='" + outtable.Rows[0]["lot"] + "'";
                DataTable ptable = Gettablebysql(sqlp);
                string sql1 = "select a.*,b.cInvName from OM_MODetails a left join inventory b on a.cInvCode = b.cInvCode  where a.MODetailsID = '" + outtable.Rows[0]["outid"] + "'";//"select * from mom_orderdetail where MoId in (select MoId from mom_order where MoCode ='"+ cmpocode + "' ) and InvCode='"+ item.cinvcode + "' and SortSeq = '"+ item.imoseq + "'";
                DataTable mtable = Gettablebysql(sql1);
                string sql = "select * from OM_MOMain where MOID = '" + mtable.Rows[0]["MOID"] + "'";
                DataTable mtable2 = Gettablebysql(sql);
                string sql2 = "select a.*,b.cInvName,b.cInvCCode,b.cInvStd,b.cComUnitCode,b.cSTComUnitCode,isnull(c.iChangRate,1) as iChangRate from OM_MOMaterials a left join inventory b on a.cInvCode = b.cInvCode left join ComputationUnit c on b.cSTComUnitCode = c.cComunitCode  where a.MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "'";
                DataTable btable = Gettablebysql(sql2);
                string sql6 = "select * from Vendor where cVenCode='" + mtable2.Rows[0]["cVenCode"] + "'";
                DataTable vtable = Gettablebysql(sql6);
                // 仓库 & 部门判断
                string wcode = "0101", wname = "主料仓";
                if (outtable.Rows[0]["warehouse"].ToString() != "")
                {
                    string sqlWh = "SELECT * FROM Warehouse WHERE cWhCode = '" + outtable.Rows[0]["warehouse"] + "'";
                    DataTable whtb = Gettablebysql(sqlWh);
                    wcode = whtb.Rows[0]["cWhCode"].ToString();
                    wname = whtb.Rows[0]["cWhName"].ToString();
                }
                else
                {
                    string sqlWh = "select * from Warehouse where cWhCode in (select cDefWareHouse from inventory where cInvCode = '" + btable.Rows[0]["cInvCode"].ToString() + "')";
                    DataTable whtb = Gettablebysql(sqlWh);
                    if (whtb.Rows.Count > 0) { wcode = whtb.Rows[0]["cWhCode"].ToString(); wname = whtb.Rows[0]["cWhName"].ToString(); }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("棒料")) { wcode = "0101"; wname = "主料仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("割料")) { wcode = "0201"; wname = "割料件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("锻造") || btable.Rows[0]["cInvName"].ToString().Contains("控温冷却")) { wcode = "0202"; wname = "锻造件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("热处理")) { wcode = "0203"; wname = "热处理件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("粗车")) { wcode = "0204"; wname = "粗车件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("精车")) { wcode = "0205"; wname = "精车件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("磨加工")) { wcode = "0206"; wname = "磨加工仓库"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("激光打字") || btable.Rows[0]["cInvName"].ToString().Contains("全检")) { wcode = "0207"; wname = "成品检验区仓库"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("黑色电泳")) { wcode = "0208"; wname = "外协仓库"; }
                }
                //string wcode = "0101", wname = "主料仓";
                //string sqlw = "select * from Warehouse where cWhCode in (select cDefWareHouse from inventory where cInvCode = '" + btable.Rows[0]["cInvCode"].ToString() + "')";
                //DataTable whtb = Gettablebysql(sqlw);
                //if (whtb.Rows.Count > 0) { wcode = whtb.Rows[0]["cWhCode"].ToString(); wname = whtb.Rows[0]["cWhName"].ToString(); }
                //else if (btable.Rows[0]["cInvName"].ToString().Contains("棒料")) { wcode = "0101"; wname = "主料仓"; }
                //else if (btable.Rows[0]["cInvName"].ToString().Contains("割料")) { wcode = "0201"; wname = "割料件仓"; }
                //else if (btable.Rows[0]["cInvName"].ToString().Contains("锻造") || btable.Rows[0]["cInvName"].ToString().Contains("控温冷却")) { wcode = "0202"; wname = "锻造件仓"; }
                //else if (btable.Rows[0]["cInvName"].ToString().Contains("热处理")) { wcode = "0203"; wname = "热处理件仓"; }
                //else if (btable.Rows[0]["cInvName"].ToString().Contains("粗车")) { wcode = "0204"; wname = "粗车件仓"; }
                //else if (btable.Rows[0]["cInvName"].ToString().Contains("精车")) { wcode = "0205"; wname = "精车件仓"; }
                //else if (btable.Rows[0]["cInvName"].ToString().Contains("磨加工")) { wcode = "0206"; wname = "磨加工仓库"; }
                //else if (btable.Rows[0]["cInvName"].ToString().Contains("激光打字") || btable.Rows[0]["cInvName"].ToString().Contains("全检")) { wcode = "0207"; wname = "成品检验区仓库"; }
                //else if (btable.Rows[0]["cInvName"].ToString().Contains("黑色电泳")) { wcode = "0208"; wname = "外协仓库"; }
                string cbatch = outtable.Rows[0]["batch"].ToString();
                string sql4 = "select * from InvPositionSum where cBatch='" + cbatch + "' and cFree1 = '" + outtable.Rows[0]["cfree1"] + "' and cFree2 = '" + outtable.Rows[0]["cj"]
                    + "' and cWhCode ='" + outtable.Rows[0]["warehouse"] + "' and cPosCode = '" + outtable.Rows[0]["lot"]
                    + "' and  cInvCode in (select cInvCode from OM_MOMaterials where MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "') ";
                DataTable ctable = Gettablebysql(sql4);
                string bxml = "";
                if (Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString()) < 0)
                {
                    int ii = 0;
                    if (btable.Rows[0]["cSTComUnitCode"] == null || btable.Rows[0]["cSTComUnitCode"].ToString() == "")
                    {
                        bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["cInvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
                        "cfree1=\"" + btable.Rows[0]["cFree1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + cbatch + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["iQuantity"] + "\" impoids=\"\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"\" " +
                        "imoseq=\"\" iopseq=\"\" invcode=\"" + mtable.Rows[0]["cInvCode"] + "\" invname=\"" + mtable.Rows[0]["cInvName"] + "\" corufts=\"\" isotype=\"" + mtable.Rows[0]["SOType"] + "\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"" + mtable.Rows[0]["iorderdid"] + "\" bcosting=\"False\" iordercode=\"" + mtable.Rows[0]["csoordercode"] + "\" iorderseq=\"" + mtable.Rows[0]["iorderseq"] + "\" " +
                        "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + (ii) + "\" ipesodid=\"\" ipesotype=\"\" cpesocode=\"\" ipesoseq=\"\" cbsysbarcode=\"\" cplanlotcode=\"" + mtable.Rows[0]["cPlanLotNumber"] + "\" iomomid=\"" + mtable.Rows[0]["MOID"] + "\" iomodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" comcode=\"" + mtable2.Rows[0]["cCode"] + "\" " +
                        "iNum=\"\" iNNum=\"\" cAssUnit=\"\" iinvexchrate=\"\" isodid=\"" + mtable.Rows[0]["isosid"] + "\"  csocode=\"" + mtable.Rows[0]["csocode"] + "\" isoseq=\"" + mtable.Rows[0]["iorderseq"] + "\"  " +
                        "bcanreplace=\"\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"A\"/>";
                    }
                    else
                    {
                        bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["cInvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
                        "cfree1=\"" + btable.Rows[0]["cFree1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + cbatch + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["iQuantity"] + "\" impoids=\"\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"\" " +
                        "imoseq=\"\" iopseq=\"\" invcode=\"" + mtable.Rows[0]["cInvCode"] + "\" invname=\"" + mtable.Rows[0]["cInvName"] + "\" corufts=\"\" isotype=\"" + mtable.Rows[0]["SOType"] + "\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"" + mtable.Rows[0]["iorderdid"] + "\" bcosting=\"False\" iordercode=\"" + mtable.Rows[0]["csoordercode"] + "\" iorderseq=\"" + mtable.Rows[0]["iorderseq"] + "\" " +
                        "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + (ii) + "\" ipesodid=\"\" ipesotype=\"\" cpesocode=\"\" ipesoseq=\"\" cbsysbarcode=\"\" cplanlotcode=\"" + mtable.Rows[0]["cPlanLotNumber"] + "\" iomomid=\"" + mtable.Rows[0]["MOID"] + "\" iomodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" comcode=\"" + mtable2.Rows[0]["cCode"] + "\" " +
                        "iNum=\"" + (Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" iNNum=\"" + (Convert.ToDecimal(btable.Rows[0]["iQuantity"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" cAssUnit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" iinvexchrate=\"" + btable.Rows[0]["iChangRate"] + "\" isodid=\"" + mtable.Rows[0]["isosid"] + "\"  csocode=\"" + mtable.Rows[0]["csocode"] + "\" isoseq=\"" + mtable.Rows[0]["iorderseq"] + "\"  " +
                        "bcanreplace=\"\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"A\"/>";
                    }
                }
                else
                {
                    if (ctable.Rows.Count < 1)
                    {
                        tt.state = "1";
                        tt.ErrorMsg = btable.Rows[0]["cInvCode"] + "现存量不足";
                        return tt;
                    }
                    else
                    {
                        int ii = 0;
                        decimal neednums = Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString());// * Convert.ToDecimal(btable.Rows[0]["fBaseQtyN"].ToString());
                        string sql5 = "select sum(iQuantity) as iQuantity from InvPositionSum where cBatch='" + cbatch + "' and cFree1 = '" + outtable.Rows[0]["cfree1"] + "' and cFree2 = '" + outtable.Rows[0]["cj"]
                        + "' and cWhCode ='" + outtable.Rows[0]["warehouse"] + "' and cPosCode = '" + outtable.Rows[0]["lot"]
                        + "' and  cInvCode in (select cInvCode from OM_MOMaterials where MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "') ";
                        DataTable ctable2 = Gettablebysql(sql5);
                        if (Convert.ToDecimal(ctable2.Rows[0]["iQuantity"].ToString()) < neednums)
                        {
                            tt.state = "1";
                            tt.ErrorMsg = ctable.Rows[0]["cInvCode"] + "现存量不足";
                            return tt;
                        }
                        //iNum iNQuantity iNNum cAssUnit iinexchrate corufts isodid isotype csocode isoseq ipesoseq
                        foreach (DataRow item in ctable.Rows)
                        {
                            neednums = neednums - Convert.ToDecimal(item["iQuantity"].ToString());
                            decimal usenum = Convert.ToDecimal(item["iQuantity"].ToString());
                            if (neednums <= 0)
                            {
                                usenum = neednums + Convert.ToDecimal(item["iQuantity"].ToString());
                            }
                            ii++;
                            if (btable.Rows[0]["cSTComUnitCode"] == null || btable.Rows[0]["cSTComUnitCode"].ToString() == "")
                            {
                                bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["cInvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
                        "cfree1=\"" + btable.Rows[0]["cFree1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + cbatch + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["iQuantity"] + "\" impoids=\"\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"\" " +
                        "imoseq=\"\" iopseq=\"\" invcode=\"" + mtable.Rows[0]["cInvCode"] + "\" invname=\"" + mtable.Rows[0]["cInvName"] + "\" corufts=\"\" isotype=\"" + mtable.Rows[0]["SOType"] + "\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"" + mtable.Rows[0]["iorderdid"] + "\" bcosting=\"False\" iordercode=\"" + mtable.Rows[0]["csoordercode"] + "\" iorderseq=\"" + mtable.Rows[0]["iorderseq"] + "\" " +
                        "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + (ii) + "\" ipesodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" ipesotype=\"8\" cpesocode=\"" + mtable2.Rows[0]["cCode"] + "\" ipesoseq=\"" + mtable.Rows[0]["iVouchRowNo"] + "\" cbsysbarcode=\"\" cplanlotcode=\"" + mtable.Rows[0]["cPlanLotNumber"] + "\" iomomid=\"" + mtable.Rows[0]["MOID"] + "\" iomodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" comcode=\"" + mtable2.Rows[0]["cCode"] + "\" " +
                        "iNum=\"\" iNNum=\"\" cAssUnit=\"\" iinvexchrate=\"\" isodid=\"" + mtable.Rows[0]["isosid"] + "\"  csocode=\"" + mtable.Rows[0]["csocode"] + "\" isoseq=\"" + mtable.Rows[0]["iorderseq"] + "\"  " +
                        "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"A\"/>";
                            }
                            else
                            {
                                bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["cInvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
                        "cfree1=\"" + btable.Rows[0]["cFree1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + cbatch + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["iQuantity"] + "\" impoids=\"\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"\" " +
                        "imoseq=\"\" iopseq=\"\" invcode=\"" + mtable.Rows[0]["cInvCode"] + "\" invname=\"" + mtable.Rows[0]["cInvName"] + "\" corufts=\"\" isotype=\"" + mtable.Rows[0]["SOType"] + "\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"" + mtable.Rows[0]["iorderdid"] + "\" bcosting=\"False\" iordercode=\"" + mtable.Rows[0]["csoordercode"] + "\" iorderseq=\"" + mtable.Rows[0]["iorderseq"] + "\" " +
                        "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + (ii) + "\" ipesodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" ipesotype=\"8\" cpesocode=\"" + mtable2.Rows[0]["cCode"] + "\" ipesoseq=\"" + mtable.Rows[0]["iVouchRowNo"] + "\" cbsysbarcode=\"\" cplanlotcode=\"" + mtable.Rows[0]["cPlanLotNumber"] + "\" iomomid=\"" + mtable.Rows[0]["MOID"] + "\" iomodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" comcode=\"" + mtable2.Rows[0]["cCode"] + "\" " +
                        "iNum=\"" + (Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" iNNum=\"" + (Convert.ToDecimal(btable.Rows[0]["iQuantity"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" cAssUnit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" iinvexchrate=\"" + btable.Rows[0]["iChangRate"] + "\" isodid=\"" + mtable.Rows[0]["isosid"] + "\"  csocode=\"" + mtable.Rows[0]["csocode"] + "\" isoseq=\"" + mtable.Rows[0]["iorderseq"] + "\"  " +
                        "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"A\"/>";
                            }

                            if (neednums <= 0)
                            {
                                break;
                            }
                        }

                    }
                }

                string url = "http://192.168.0.41/Efwebapi/api/EfWebXmlObj";
                string xmlData = "<ufinterface efserverid=\"EF_002\" eftype=\"0412\" proc=\"add\" efdebug=\"1\" refcardnumber=\"?\" succeed=\"1\" dsc=\"0412处理成功!查询成功！\">" +
                    "<voucher cardnumber=\"0412\" ccardname=\"材料出库单\" xmlns:z=\"EF\">" +
                    "<head>" +
                    "<row id=\"\" brdflag=\"0\" cvouchtype=\"11\" csysbarcode=\"\" cwhcode=\"" + wcode + "\" ddate=\"" + outtable.Rows[0]["outdate"] + "\" ccode=\"\" crdcode=\"203\" cdepcode=\"02\" cpersoncode=\"" + outtable.Rows[0]["worker"] + "\" " +
                    "cmaker=\"ding\" cwhname=\"" + wname + "\" cdepname=\"总经办\" cpersonname=\"" + outtable.Rows[0]["cPersonName"] + "\" crdname=\"委外材料出库\" csource=\"委外订单\" cbustype=\"委外发料\" bisstqc=\"False\" vt_id=\"65\" " +
                    "imquantity=\"" + mtable.Rows[0]["iQuantity"] + "\" cpspcode=\"" + mtable.Rows[0]["cInvCode"] + "\" cinvname=\"\" cmpocode=\"" + mtable2.Rows[0]["cCode"] + "\" iproorderid=\"" + mtable.Rows[0]["MoId"] + "\" biscomplement=\"0\" iswfcontrolled=\"0\" " +
                    "ufts=\"\" dnmaketime=\"" + DateTime.Now + "\" bomfirst=\"0\" bmotran=\"0\" chinvsn=\"\" isourcerowno=\"\" cvenabbname=\"" + vtable.Rows[0]["cVenAbbName"] + "\" crcode=\"203\" cvencode=\"" + vtable.Rows[0]["cVenCode"] + "\" " +
                    "cchecksignflag=\"\" editprop=\"\"/>" +
                    "</head>" +
                    "<body>" +
                    bxml +
                    "</body>" +
                    "</voucher><runafter succeed=\"1\" dsc=\"0412处理成功!查询成功！\"/></ufinterface>";
                //string xmlData = "<ufinterface efserverid=\"EF_002\" eftype=\"0411\" proc=\"Query\" efid1=\"1000004996\" efdebug=\"0\" refcardnumber=\" ? \" succeed=\"1\" dsc=\"0411处理成功!查询成功！\" runtimeb=\"2025 - 11 - 27 13:24:21\" runtimee=\"2025 - 11 - 27 13:24:22\"><voucher cardnumber=\"0411\" ccardname=\"产成品入库单\" xmlns:z=\"EF\"><head><row id=\"1000005045\" brdflag=\"1\" cvouchtype=\"10\" csysbarcode=\" || st10 | FGR25110020\" cwhcode=\"0201\" ddate=\"2025 - 11 - 29T00: 00:00\" ccode=\"FGR25110020\" crdcode=\"10202\" cdepcode=\"0502\" cmemo=\"李国红\" cmaker=\"ding\" cwhname=\"割料件仓\" cdepname=\"割料车间\" crdname=\"自制半成品入库\" csource=\"生产订单\" cbustype=\"成品入库\" vt_id=\"63\" bisstqc=\"False\" cmpocode=\"MO25110017\" iproorderid=\"1000000017\" iswfcontrolled=\"0\" ufts=\"                      594.5238\" dnmaketime=\"2025 - 11 - 29T09: 35:44.500000000\" bomfirst=\"0\" chinvsn=\"\" iPrintCount=\"0\" cchecksignflag=\"68D93FAA3B002559A27E4E2CB0B4069C\" editprop=\"\"/></head><body><row autoid=\"1000007097\" id=\"1000005045\" cinvcode=\"G / MT / K055 - 转角\" cinvname=\"割料\" cinvccode=\"0201\" cinvm_unit=\"只\" cfree1=\"40Cr\" cbatch=\"123456789\" inquantity=\"500.0000000000\" iquantity=\"10.0000000000\" impoids=\"1000000067\" brelated=\"False\" cmocode=\"MO25110017\" imoseq=\"3\" corufts=\"\" isodid=\"1000000321\" isotype=\"1\" csocode=\"SO25110125\" isoseq=\"1\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"1000000321\" iordercode=\"SO25110125\" iorderseq=\"1\" bcosting=\"True\" bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"1\" cbsysbarcode=\" || st10 | FGR25110020 | 1\" cplanlotcode=\"SASO251101251\" taskguid=\"\" editprop=\"\"/></body></voucher><runafter succeed=\"1\" dsc=\"0411处理成功!查询成功！\"/></ufinterface>";
                byte[] byteData = Encoding.UTF8.GetBytes(xmlData);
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
                    //XmlNode personNode = root.SelectSingleNode("runafter");
                    tt.state = "0";
                    if (root != null)
                    {
                        string tf = root.Attributes["succeed"].Value;
                        if (tf != "1")
                        {
                            tt.state = "1";
                            tt.ErrorMsg = root.Attributes["dsc"].Value;
                            string sql99 = "delete from T_Out where id ='" + sid + "'";
                            int ii2 = Updatebysqlgetcount2(sql99);
                        }
                        else
                        {
                            tt.ErrorMsg = "保存成功";
                            string sqlup2 = "update T_Out set uid = '" + (string.IsNullOrEmpty(root.Attributes["retid"].Value) ? "" : root.Attributes["retid"].Value) + "' where id = '" + sid + "'";
                            int up2 = Updatebysqlgetcount2(sqlup2);

                        }
                    }
                    //tt.ErrorMsg = responseBody;
                    return tt;
                    //// 设置API的URL
                    //string url = "http://192.168.0.41/wqjk/OutBound.asmx/AddOrderOut2?id=" + sid;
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
            catch (HttpRequestException ex)
            {
                tt.state = "1";
                tt.ErrorMsg = ex.ToString();
                return tt;
            }

        }
    }
    private async Task<rt> LoadDataFromApiAsync2(string sid)
    {
        rt tt = new rt();
        string sqlsss = "";
        using (HttpClient client = new HttpClient())
        {
            try
            {
                string sql0 = "select a.*,b.cPersonName from [DB_WanQing].[dbo].[T_Out] a left join Person b on a.worker = b.cPersonCode where a.id = '" + sid + "'";
                DataTable outtable = Gettablebysql(sql0);
                string sqlp = "select * from Position where cPosCode ='" + outtable.Rows[0]["lot"] + "'";
                DataTable ptable = Gettablebysql(sqlp);
                string sql = "SELECT * FROM [DB_WanQing].[dbo].[T_Schedule] where id ='" + outtable.Rows[0]["outid"] + "'";
                DataTable stable = Gettablebysql(sql);
                string sql1 = "select * from v_mom_orderdetail where MoDId = '" + stable.Rows[0]["productId"] + "'";//"select * from mom_orderdetail where MoId in (select MoId from mom_order where MoCode ='"+ cmpocode + "' ) and InvCode='"+ item.cinvcode + "' and SortSeq = '"+ item.imoseq + "'";
                DataTable mtable = Gettablebysql(sql1);
                string sql2 = "select a.*,b.cInvName,b.cInvStd,b.cInvCCode,b.cComUnitCode,b.cSTComUnitCode,isnull(c.iChangRate,1) as iChangRate from mom_moallocate a left join inventory b on a.InvCode = b.cinvcode left join ComputationUnit c on b.cSTComUnitCode = c.cComunitCode where a.MoDId='" + stable.Rows[0]["productId"] + "'";
                DataTable btable = Gettablebysql(sql2);
                string wcode = "0101", wname = "主料仓";
                if (outtable.Rows[0]["warehouse"].ToString() != "")
                {
                    string sqlWh = "SELECT * FROM Warehouse WHERE cWhCode = '" + outtable.Rows[0]["warehouse"] + "'";
                    DataTable whtb = Gettablebysql(sqlWh);
                    wcode = whtb.Rows[0]["cWhCode"].ToString();
                    wname = whtb.Rows[0]["cWhName"].ToString();
                }
                else
                {
                    string sqlWh = "SELECT * FROM Warehouse WHERE cWhCode IN (SELECT cDefWareHouse FROM inventory WHERE cInvCode = '" + btable.Rows[0]["InvCode"] + "')";
                    DataTable whtb = Gettablebysql(sqlWh);
                    if (whtb.Rows.Count > 0) { wcode = whtb.Rows[0]["cWhCode"].ToString(); wname = whtb.Rows[0]["cWhName"].ToString(); }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("棒料")) { wcode = "0101"; wname = "主料仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("割料")) { wcode = "0201"; wname = "割料件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("锻造") || btable.Rows[0]["cInvName"].ToString().Contains("控温冷却")) { wcode = "0202"; wname = "锻造件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("热处理")) { wcode = "0203"; wname = "热处理件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("粗车")) { wcode = "0204"; wname = "粗车件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("精车")) { wcode = "0205"; wname = "精车件仓"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("磨加工")) { wcode = "0206"; wname = "磨加工仓库"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("激光打字") || btable.Rows[0]["cInvName"].ToString().Contains("全检")) { wcode = "0207"; wname = "成品检验区仓库"; }
                    else if (btable.Rows[0]["cInvName"].ToString().Contains("黑色电泳")) { wcode = "0208"; wname = "外协仓库"; }
                }
                // 仓库 & 部门判断



                string dcode = "", dname = "";
                string sqlDept = "SELECT a.DeptCode, b.cDepName FROM sfc_workcenter a LEFT JOIN Department b ON a.DeptCode = b.cDepCode WHERE a.Description IN (SELECT bomName FROM [DB_WanQing].[dbo].[T_Schedule] WHERE id ='" + outtable.Rows[0]["outid"] + "')";
                DataTable deptb = Gettablebysql(sqlDept);
                if (deptb.Rows.Count > 0) { dcode = deptb.Rows[0]["DeptCode"].ToString(); dname = deptb.Rows[0]["cDepName"].ToString(); }
                else if (stable.Rows[0]["inventoryName"].ToString().Contains("割料")) { dcode = "0502"; dname = "割料车间"; }
                else if (stable.Rows[0]["inventoryName"].ToString().Contains("锻造")) { dcode = "0503"; dname = "锻造车间"; }
                else if (stable.Rows[0]["inventoryName"].ToString().Contains("热处理")) { dcode = "0504"; dname = "热处理车间"; }
                else if (stable.Rows[0]["inventoryName"].ToString().Contains("粗车")) { dcode = "0505"; dname = "粗车车间"; }
                else if (stable.Rows[0]["inventoryName"].ToString().Contains("精车")) { dcode = "0506"; dname = "精车车间"; }
                else if (stable.Rows[0]["inventoryName"].ToString().Contains("磨加工")) { dcode = "0507"; dname = "磨加工车间"; }
                else if (stable.Rows[0]["inventoryName"].ToString().Contains("激光打字") || stable.Rows[0]["inventoryName"].ToString().Contains("全检")) { dcode = "0508"; dname = "成品检验区"; }
                else if (stable.Rows[0]["inventoryName"].ToString().Contains("黑色电泳")) { dcode = "0509"; dname = "外协"; }
                string cbatch = outtable.Rows[0]["batch"].ToString();
                string sql4 = "select * from InvPositionSum where cBatch = '" + cbatch + "' and cFree1 = '" + outtable.Rows[0]["cfree1"] + "' and cFree2 = '" + outtable.Rows[0]["cj"]
                    + "' and cWhCode ='" + outtable.Rows[0]["warehouse"] + "' and cPosCode = '" + outtable.Rows[0]["lot"]
                    + "' and  cInvCode in (select InvCode from mom_moallocate where MoDId='" + stable.Rows[0]["productId"] + "') ";
                DataTable ctable = Gettablebysql(sql4);
                decimal neednums = Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString());
                //decimal usenum = 0;
                string bxml = "";
                int ii = 0;
                // iNum iNNum cAssUnit cmworkcentercode G iinvexchrate iopseq copdesc isodid csocode isoseq cplanlotcode
                if (Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString()) < 0)
                {
                    if (btable.Rows[0]["cSTComUnitCode"] == null || btable.Rows[0]["cSTComUnitCode"].ToString() == "")
                    {
                        bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["InvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
                    "cfree1=\"" + btable.Rows[0]["Free1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + ctable.Rows[0]["cBatch"] + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["Qty"] + "\" impoids=\"" + btable.Rows[0]["AllocateId"] + "\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"" + stable.Rows[0]["productCode"] + "\" " +
                    "imoseq=\"" + mtable.Rows[0]["Moseq"] + "\" iopseq=\"" + btable.Rows[0]["OpSeq"] + "\" invcode=\"" + stable.Rows[0]["inventoryCode"] + "\" invname=\"" + stable.Rows[0]["inventoryName"] + "\" corufts=\"\" isotype=\"1\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"0\" bcosting=\"False\" " +
                    "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + ii + "\" ipesodid=\"\" ipesotype=\"\" cpesocode=\"\" ipesoseq=\"\" cbsysbarcode=\"\" " +
                    "iNum=\"\" iNNum=\"\" cAssUnit=\"\" cmworkcentercode=\"D\" iinvexchrate=\"\"  copdesc=\"\" isodid=\"" + mtable.Rows[0]["SoDId"] + "\" csocode=\"" + mtable.Rows[0]["SoCode"] + "\" isoseq=\"" + mtable.Rows[0]["SoSeq"] + "\" cplanlotcode=\"" + mtable.Rows[0]["LPlanCode"] + "\" " +
                    "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"\"/>";
                    }
                    else
                    {
                        bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["InvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
                    "cfree1=\"" + btable.Rows[0]["Free1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + ctable.Rows[0]["cBatch"] + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["Qty"] + "\" impoids=\"" + btable.Rows[0]["AllocateId"] + "\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"" + stable.Rows[0]["productCode"] + "\" " +
                    "imoseq=\"" + mtable.Rows[0]["Moseq"] + "\" iopseq=\"" + btable.Rows[0]["OpSeq"] + "\" invcode=\"" + stable.Rows[0]["inventoryCode"] + "\" invname=\"" + stable.Rows[0]["inventoryName"] + "\" corufts=\"\" isotype=\"1\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"0\" bcosting=\"False\" " +
                    "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + ii + "\" ipesodid=\"\" ipesotype=\"\" cpesocode=\"\" ipesoseq=\"\" cbsysbarcode=\"\" " +
                    "iNum=\"" + (Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" iNNum=\"" + (Convert.ToDecimal(btable.Rows[0]["Qty"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" cAssUnit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cmworkcentercode=\"G\" iinvexchrate=\"" + btable.Rows[0]["iChangRate"] + "\"  copdesc=\"\" isodid=\"" + mtable.Rows[0]["SoDId"] + "\" csocode=\"" + mtable.Rows[0]["SoCode"] + "\" isoseq=\"" + mtable.Rows[0]["SoSeq"] + "\" cplanlotcode=\"" + mtable.Rows[0]["LPlanCode"] + "\" " +
                    "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"\"/>";
                    }
                }
                else
                {
                    foreach (DataRow item in ctable.Rows)
                    {
                        neednums = neednums - Convert.ToDecimal(item["iQuantity"].ToString());
                        decimal usenum = Convert.ToDecimal(item["iQuantity"].ToString());
                        if (neednums <= 0)
                        {
                            usenum = neednums + Convert.ToDecimal(item["iQuantity"].ToString());
                        }
                        ii++;
                        if (btable.Rows[0]["cSTComUnitCode"] == null || btable.Rows[0]["cSTComUnitCode"].ToString() == "")
                        {
                            bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["InvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
                        "cfree1=\"" + btable.Rows[0]["Free1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + ctable.Rows[0]["cBatch"] + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["Qty"] + "\" impoids=\"" + btable.Rows[0]["AllocateId"] + "\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"" + stable.Rows[0]["productCode"] + "\" " +
                        "imoseq=\"" + mtable.Rows[0]["Moseq"] + "\" iopseq=\"" + btable.Rows[0]["OpSeq"] + "\" invcode=\"" + stable.Rows[0]["inventoryCode"] + "\" invname=\"" + stable.Rows[0]["inventoryName"] + "\" corufts=\"\" isotype=\"1\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"0\" bcosting=\"False\" " +
                        "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + ii + "\" ipesodid=\"" + btable.Rows[0]["AllocateId"] + "\" ipesotype=\"7\" cpesocode=\"" + stable.Rows[0]["productCode"] + "\" ipesoseq=\"" + mtable.Rows[0]["MoSeq"] + "\" cbsysbarcode=\"\" " +
                        "iNum=\"\" iNNum=\"\" cAssUnit=\"\" cmworkcentercode=\"D\" iinvexchrate=\"\"  copdesc=\"\" isodid=\"" + mtable.Rows[0]["SoDId"] + "\" csocode=\"" + mtable.Rows[0]["SoCode"] + "\" isoseq=\"" + mtable.Rows[0]["SoSeq"] + "\" cplanlotcode=\"" + mtable.Rows[0]["LPlanCode"] + "\" " +
                        "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"\"/>";
                        }
                        else
                        {
                            bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["InvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
                        "cfree1=\"" + btable.Rows[0]["Free1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + ctable.Rows[0]["cBatch"] + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["Qty"] + "\" impoids=\"" + btable.Rows[0]["AllocateId"] + "\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"" + stable.Rows[0]["productCode"] + "\" " +
                        "imoseq=\"" + mtable.Rows[0]["Moseq"] + "\" iopseq=\"" + btable.Rows[0]["OpSeq"] + "\" invcode=\"" + stable.Rows[0]["inventoryCode"] + "\" invname=\"" + stable.Rows[0]["inventoryName"] + "\" corufts=\"\" isotype=\"1\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"0\" bcosting=\"False\" " +
                        "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + ii + "\" ipesodid=\"" + btable.Rows[0]["AllocateId"] + "\" ipesotype=\"7\" cpesocode=\"" + stable.Rows[0]["productCode"] + "\" ipesoseq=\"" + mtable.Rows[0]["MoSeq"] + "\" cbsysbarcode=\"\" " +
                        "iNum=\"" + (Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" iNNum=\"" + (Convert.ToDecimal(btable.Rows[0]["Qty"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" cAssUnit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cmworkcentercode=\"G\" iinvexchrate=\"" + btable.Rows[0]["iChangRate"] + "\"  copdesc=\"\" isodid=\"" + mtable.Rows[0]["SoDId"] + "\" csocode=\"" + mtable.Rows[0]["SoCode"] + "\" isoseq=\"" + mtable.Rows[0]["SoSeq"] + "\" cplanlotcode=\"" + mtable.Rows[0]["LPlanCode"] + "\" " +
                        "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"\"/>";
                        }

                        if (neednums <= 0)
                        {
                            break;
                        }

                    }
                }

                if (bxml == "")
                {
                    tt.state = "1";
                    tt.ErrorMsg = "表体空";
                    return tt;
                }
                string crdcode = "20101";
                string crdname = "自购材料领用";
                if (wcode == "0401")
                {
                    crdcode = "20102";
                    crdname = "客供材料领用";
                }
                string url = "http://192.168.0.41/Efwebapi/api/EfWebXmlObj";
                string xmlData = "<ufinterface efserverid=\"EF_002\" eftype=\"0412\" proc=\"add\" efdebug=\"1\" refcardnumber=\"?\" succeed=\"1\" dsc=\"0412处理成功!查询成功！\">" +
                    "<voucher cardnumber=\"0412\" ccardname=\"材料出库单\" xmlns:z=\"EF\">" +
                    "<head>" +
                    "<row id=\"\" brdflag=\"0\" cvouchtype=\"11\" csysbarcode=\"\" cwhcode=\"" + wcode + "\" ddate=\"" + outtable.Rows[0]["outdate"] + "\" ccode=\"\" crdcode=\"" + crdcode + "\" cdepcode=\"" + dcode + "\" cpersoncode=\"" + outtable.Rows[0]["worker"] + "\" " +
                    "cmaker=\"ding\" cwhname=\"" + wname + "\" cdepname=\"" + dname + "\" cpersonname=\"" + outtable.Rows[0]["cPersonName"] + "\" crdname=\"" + crdname + "\" csource=\"生产订单\" cbustype=\"领料\" bisstqc=\"False\" vt_id=\"65\" " +
                    "imquantity=\"" + stable.Rows[0]["needNum"] + "\" cpspcode=\"" + mtable.Rows[0]["InvCode"] + "\" cinvname=\"" + stable.Rows[0]["inventoryName"] + "\" cmpocode=\"" + stable.Rows[0]["productCode"] + "\" iproorderid=\"" + mtable.Rows[0]["MoId"] + "\" biscomplement=\"0\" iswfcontrolled=\"0\" " +
                    "ufts=\"\" dnmaketime=\"" + DateTime.Now + "\" bomfirst=\"0\" bmotran=\"0\" chinvsn=\"\" isourcerowno=\"\" " +
                    "cchecksignflag=\"\" editprop=\"\"/>" +
                    "</head>" +
                    "<body>" +
                     bxml +
                    "</body>" +
                    "</voucher><runafter succeed=\"1\" dsc=\"0412处理成功!查询成功！\"/></ufinterface>";
                sqlsss = xmlData;
                byte[] byteData = Encoding.UTF8.GetBytes(xmlData);
                using (var content = new ByteArrayContent(byteData))
                {
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(responseBody);
                    tt.ErrorMsg = responseBody;
                    // 读取最外层元素
                    XmlNode root = doc.DocumentElement;
                    // 读取person节点下的name和address节点
                    //XmlNode personNode = root.SelectSingleNode("runafter");
                    tt.state = "0";
                    if (root != null)
                    {
                        string tf = root.Attributes["succeed"].Value;
                        if (tf != "1")
                        {
                            tt.state = "1";
                            tt.ErrorMsg = root.Attributes["dsc"].Value;
                            string sql99 = "delete from T_Out where id ='" + sid + "'";
                            int ii2 = Updatebysqlgetcount2(sql99);
                        }
                        else
                        {
                            tt.ErrorMsg = "保存成功";
                            string sqlup2 = "update T_Out set uid = '" + (string.IsNullOrEmpty(root.Attributes["retid"].Value) ? "" : root.Attributes["retid"].Value) + "' where id = '" + sid + "'";
                            int up2 = Updatebysqlgetcount2(sqlup2);

                        }
                    }
                    //tt.ErrorMsg = responseBody;
                    return tt;
                }
                //// 设置API的URL
                //string url = "http://192.168.0.41/wqjk/OutBound.asmx/AddOrderOut?id=" + sid;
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
    //private async Task<rt> LoadDataFromApiAsync(string sid)
    //{

    //    rt tt = new rt();


    //    using (HttpClient client = new HttpClient())
    //    {

    //        try
    //        {
    //            string sql0 = "select a.*,b.cPersonName from [DB_WanQing].[dbo].[T_Out] a left join Person b on a.worker = b.cPersonCode where a.id = '" + sid + "'";
    //            DataTable outtable = Gettablebysql(sql0);
    //            string sqlp = "select * from Position where cPosCode ='" + outtable.Rows[0]["lot"] + "'";
    //            DataTable ptable = Gettablebysql(sqlp);
    //            string sql1 = "select a.*,b.cInvName from OM_MODetails a left join inventory b on a.cInvCode = b.cInvCode  where a.MODetailsID = '" + outtable.Rows[0]["outid"] + "'";//"select * from mom_orderdetail where MoId in (select MoId from mom_order where MoCode ='"+ cmpocode + "' ) and InvCode='"+ item.cinvcode + "' and SortSeq = '"+ item.imoseq + "'";
    //            DataTable mtable = Gettablebysql(sql1);
    //            string sql = "select * from OM_MOMain where MOID = '" + mtable.Rows[0]["MOID"] + "'";
    //            DataTable mtable2 = Gettablebysql(sql);
    //            string sql2 = "select a.*,b.cInvName,b.cInvCCode,b.cInvStd,b.cComUnitCode,b.cSTComUnitCode,isnull(c.iChangRate,1) as iChangRate from OM_MOMaterials a left join inventory b on a.cInvCode = b.cInvCode left join ComputationUnit c on b.cSTComUnitCode = c.cComunitCode  where a.MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "'";
    //            DataTable btable = Gettablebysql(sql2);
    //            string sql6 = "select * from Vendor where cVenCode='" + mtable2.Rows[0]["cVenCode"] + "'";
    //            DataTable vtable = Gettablebysql(sql6);
    //            // 仓库 & 部门判断
    //            string wcode = "0101", wname = "主料仓";
    //            if (outtable.Rows[0]["warehouse"].ToString() != "")
    //            {
    //                string sqlWh = "SELECT * FROM Warehouse WHERE cWhCode = '" + outtable.Rows[0]["warehouse"] + "'";
    //                DataTable whtb = Gettablebysql(sqlWh);
    //                wcode = whtb.Rows[0]["cWhCode"].ToString();
    //                wname = whtb.Rows[0]["cWhName"].ToString();
    //            }
    //            else
    //            {
    //                string sqlWh = "select * from Warehouse where cWhCode in (select cDefWareHouse from inventory where cInvCode = '" + btable.Rows[0]["cInvCode"].ToString() + "')";
    //                DataTable whtb = Gettablebysql(sqlWh);
    //                if (whtb.Rows.Count > 0) { wcode = whtb.Rows[0]["cWhCode"].ToString(); wname = whtb.Rows[0]["cWhName"].ToString(); }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("棒料")) { wcode = "0101"; wname = "主料仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("割料")) { wcode = "0201"; wname = "割料件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("锻造") || btable.Rows[0]["cInvName"].ToString().Contains("控温冷却")) { wcode = "0202"; wname = "锻造件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("热处理")) { wcode = "0203"; wname = "热处理件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("粗车")) { wcode = "0204"; wname = "粗车件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("精车")) { wcode = "0205"; wname = "精车件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("磨加工")) { wcode = "0206"; wname = "磨加工仓库"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("激光打字") || btable.Rows[0]["cInvName"].ToString().Contains("全检")) { wcode = "0207"; wname = "成品检验区仓库"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("黑色电泳")) { wcode = "0208"; wname = "外协仓库"; }
    //            }
    //            //string wcode = "0101", wname = "主料仓";
    //            //string sqlw = "select * from Warehouse where cWhCode in (select cDefWareHouse from inventory where cInvCode = '" + btable.Rows[0]["cInvCode"].ToString() + "')";
    //            //DataTable whtb = Gettablebysql(sqlw);
    //            //if (whtb.Rows.Count > 0) { wcode = whtb.Rows[0]["cWhCode"].ToString(); wname = whtb.Rows[0]["cWhName"].ToString(); }
    //            //else if (btable.Rows[0]["cInvName"].ToString().Contains("棒料")) { wcode = "0101"; wname = "主料仓"; }
    //            //else if (btable.Rows[0]["cInvName"].ToString().Contains("割料")) { wcode = "0201"; wname = "割料件仓"; }
    //            //else if (btable.Rows[0]["cInvName"].ToString().Contains("锻造") || btable.Rows[0]["cInvName"].ToString().Contains("控温冷却")) { wcode = "0202"; wname = "锻造件仓"; }
    //            //else if (btable.Rows[0]["cInvName"].ToString().Contains("热处理")) { wcode = "0203"; wname = "热处理件仓"; }
    //            //else if (btable.Rows[0]["cInvName"].ToString().Contains("粗车")) { wcode = "0204"; wname = "粗车件仓"; }
    //            //else if (btable.Rows[0]["cInvName"].ToString().Contains("精车")) { wcode = "0205"; wname = "精车件仓"; }
    //            //else if (btable.Rows[0]["cInvName"].ToString().Contains("磨加工")) { wcode = "0206"; wname = "磨加工仓库"; }
    //            //else if (btable.Rows[0]["cInvName"].ToString().Contains("激光打字") || btable.Rows[0]["cInvName"].ToString().Contains("全检")) { wcode = "0207"; wname = "成品检验区仓库"; }
    //            //else if (btable.Rows[0]["cInvName"].ToString().Contains("黑色电泳")) { wcode = "0208"; wname = "外协仓库"; }
    //            string cbatch = outtable.Rows[0]["batch"].ToString();
    //            string sql4 = "select * from InvPositionSum where cBatch='" + cbatch + "' and cFree1 = '" + outtable.Rows[0]["cfree1"] + "' and cFree2 = '" + outtable.Rows[0]["cj"]
    //                + "' and cWhCode ='" + outtable.Rows[0]["warehouse"] + "' and cPosCode = '" + outtable.Rows[0]["lot"]
    //                + "' and  cInvCode in (select cInvCode from OM_MOMaterials where MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "') ";
    //            DataTable ctable = Gettablebysql(sql4);
    //            string bxml = "";
    //            if (ctable.Rows.Count < 1)
    //            {
    //                tt.state = "1";
    //                tt.ErrorMsg = btable.Rows[0]["cInvCode"] + "现存量不足";
    //                return tt;
    //            }
    //            else
    //            {
    //                int ii = 0;
    //                decimal neednums = Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString());// * Convert.ToDecimal(btable.Rows[0]["fBaseQtyN"].ToString());
    //                string sql5 = "select sum(iQuantity) as iQuantity from InvPositionSum where cBatch='" + cbatch + "' and cFree1 = '" + outtable.Rows[0]["cfree1"] + "' and cFree2 = '" + outtable.Rows[0]["cj"]
    //                + "' and cWhCode ='" + outtable.Rows[0]["warehouse"] + "' and cPosCode = '" + outtable.Rows[0]["lot"]
    //                + "' and  cInvCode in (select cInvCode from OM_MOMaterials where MoDetailsID='" + mtable.Rows[0]["MODetailsID"] + "') ";
    //                DataTable ctable2 = Gettablebysql(sql5);
    //                if (Convert.ToDecimal(ctable2.Rows[0]["iQuantity"].ToString()) < neednums)
    //                {
    //                    tt.state = "1";
    //                    tt.ErrorMsg = ctable.Rows[0]["cInvCode"] + "现存量不足";
    //                    return tt;
    //                }
    //                //iNum iNQuantity iNNum cAssUnit iinexchrate corufts isodid isotype csocode isoseq ipesoseq
    //                foreach (DataRow item in ctable.Rows)
    //                {
    //                    neednums = neednums - Convert.ToDecimal(item["iQuantity"].ToString());
    //                    decimal usenum = Convert.ToDecimal(item["iQuantity"].ToString());
    //                    if (neednums <= 0)
    //                    {
    //                        usenum = neednums + Convert.ToDecimal(item["iQuantity"].ToString());
    //                    }
    //                    ii++;
    //                    if (btable.Rows[0]["cSTComUnitCode"] == null || btable.Rows[0]["cSTComUnitCode"].ToString() == "")
    //                    {
    //                        bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["cInvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
    //                "cfree1=\"" + btable.Rows[0]["cFree1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + cbatch + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["iQuantity"] + "\" impoids=\"\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"\" " +
    //                "imoseq=\"\" iopseq=\"\" invcode=\"" + mtable.Rows[0]["cInvCode"] + "\" invname=\"" + mtable.Rows[0]["cInvName"] + "\" corufts=\"\" isotype=\"" + mtable.Rows[0]["SOType"] + "\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"" + mtable.Rows[0]["iorderdid"] + "\" bcosting=\"False\" iordercode=\"" + mtable.Rows[0]["csoordercode"] + "\" iorderseq=\"" + mtable.Rows[0]["iorderseq"] + "\" " +
    //                "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + (ii) + "\" ipesodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" ipesotype=\"8\" cpesocode=\"" + mtable2.Rows[0]["cCode"] + "\" ipesoseq=\"\" cbsysbarcode=\"\" cplanlotcode=\"" + mtable.Rows[0]["cPlanLotNumber"] + "\" iomomid=\"" + mtable.Rows[0]["MOID"] + "\" iomodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" comcode=\"" + mtable2.Rows[0]["cCode"] + "\" " +
    //                "iNum=\"\" iNNum=\"\" cAssUnit=\"\" iinvexchrate=\"\" isodid=\"" + mtable.Rows[0]["isosid"] + "\"  csocode=\"" + mtable.Rows[0]["csocode"] + "\" isoseq=\"" + mtable.Rows[0]["iorderseq"] + "\"  " +
    //                "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"A\"/>";
    //                    }
    //                    else
    //                    {
    //                        bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["cInvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
    //                "cfree1=\"" + btable.Rows[0]["cFree1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + cbatch + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["iQuantity"] + "\" impoids=\"\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"\" " +
    //                "imoseq=\"\" iopseq=\"\" invcode=\"" + mtable.Rows[0]["cInvCode"] + "\" invname=\"" + mtable.Rows[0]["cInvName"] + "\" corufts=\"\" isotype=\"" + mtable.Rows[0]["SOType"] + "\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"" + mtable.Rows[0]["iorderdid"] + "\" bcosting=\"False\" iordercode=\"" + mtable.Rows[0]["csoordercode"] + "\" iorderseq=\"" + mtable.Rows[0]["iorderseq"] + "\" " +
    //                "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + (ii) + "\" ipesodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" ipesotype=\"8\" cpesocode=\"" + mtable2.Rows[0]["cCode"] + "\" ipesoseq=\"\" cbsysbarcode=\"\" cplanlotcode=\"" + mtable.Rows[0]["cPlanLotNumber"] + "\" iomomid=\"" + mtable.Rows[0]["MOID"] + "\" iomodid=\"" + mtable.Rows[0]["MODetailsID"] + "\" comcode=\"" + mtable2.Rows[0]["cCode"] + "\" " +
    //                "iNum=\"" + (Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" iNNum=\"" + (Convert.ToDecimal(btable.Rows[0]["iQuantity"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" cAssUnit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" iinvexchrate=\"" + btable.Rows[0]["iChangRate"] + "\" isodid=\"" + mtable.Rows[0]["isosid"] + "\"  csocode=\"" + mtable.Rows[0]["csocode"] + "\" isoseq=\"" + mtable.Rows[0]["iorderseq"] + "\"  " +
    //                "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"A\"/>";
    //                    }

    //                    if (neednums <= 0)
    //                    {
    //                        break;
    //                    }
    //                }

    //            }
    //            string url = "http://192.168.0.41/Efwebapi/api/EfWebXmlObj";
    //            string xmlData = "<ufinterface efserverid=\"EF_002\" eftype=\"0412\" proc=\"add\" efdebug=\"1\" refcardnumber=\"?\" succeed=\"1\" dsc=\"0412处理成功!查询成功！\">" +
    //                "<voucher cardnumber=\"0412\" ccardname=\"材料出库单\" xmlns:z=\"EF\">" +
    //                "<head>" +
    //                "<row id=\"\" brdflag=\"0\" cvouchtype=\"11\" csysbarcode=\"\" cwhcode=\"" + wcode + "\" ddate=\"" + outtable.Rows[0]["outdate"] + "\" ccode=\"\" crdcode=\"203\" cdepcode=\"02\" cpersoncode=\"" + outtable.Rows[0]["worker"] + "\" " +
    //                "cmaker=\"ding\" cwhname=\"" + wname + "\" cdepname=\"总经办\" cpersonname=\"" + outtable.Rows[0]["cPersonName"] + "\" crdname=\"委外材料出库\" csource=\"委外订单\" cbustype=\"委外发料\" bisstqc=\"False\" vt_id=\"65\" " +
    //                "imquantity=\"" + mtable.Rows[0]["iQuantity"] + "\" cpspcode=\"" + mtable.Rows[0]["cInvCode"] + "\" cinvname=\"\" cmpocode=\"" + mtable2.Rows[0]["cCode"] + "\" iproorderid=\"" + mtable.Rows[0]["MoId"] + "\" biscomplement=\"0\" iswfcontrolled=\"0\" " +
    //                "ufts=\"\" dnmaketime=\"" + DateTime.Now + "\" bomfirst=\"0\" bmotran=\"0\" chinvsn=\"\" isourcerowno=\"\" cvenabbname=\"" + vtable.Rows[0]["cVenAbbName"] + "\" crcode=\"203\" cvencode=\"" + vtable.Rows[0]["cVenCode"] + "\" " +
    //                "cchecksignflag=\"\" editprop=\"\"/>" +
    //                "</head>" +
    //                "<body>" +
    //                bxml +
    //                "</body>" +
    //                "</voucher><runafter succeed=\"1\" dsc=\"0412处理成功!查询成功！\"/></ufinterface>";
    //            //string xmlData = "<ufinterface efserverid=\"EF_002\" eftype=\"0411\" proc=\"Query\" efid1=\"1000004996\" efdebug=\"0\" refcardnumber=\" ? \" succeed=\"1\" dsc=\"0411处理成功!查询成功！\" runtimeb=\"2025 - 11 - 27 13:24:21\" runtimee=\"2025 - 11 - 27 13:24:22\"><voucher cardnumber=\"0411\" ccardname=\"产成品入库单\" xmlns:z=\"EF\"><head><row id=\"1000005045\" brdflag=\"1\" cvouchtype=\"10\" csysbarcode=\" || st10 | FGR25110020\" cwhcode=\"0201\" ddate=\"2025 - 11 - 29T00: 00:00\" ccode=\"FGR25110020\" crdcode=\"10202\" cdepcode=\"0502\" cmemo=\"李国红\" cmaker=\"ding\" cwhname=\"割料件仓\" cdepname=\"割料车间\" crdname=\"自制半成品入库\" csource=\"生产订单\" cbustype=\"成品入库\" vt_id=\"63\" bisstqc=\"False\" cmpocode=\"MO25110017\" iproorderid=\"1000000017\" iswfcontrolled=\"0\" ufts=\"                      594.5238\" dnmaketime=\"2025 - 11 - 29T09: 35:44.500000000\" bomfirst=\"0\" chinvsn=\"\" iPrintCount=\"0\" cchecksignflag=\"68D93FAA3B002559A27E4E2CB0B4069C\" editprop=\"\"/></head><body><row autoid=\"1000007097\" id=\"1000005045\" cinvcode=\"G / MT / K055 - 转角\" cinvname=\"割料\" cinvccode=\"0201\" cinvm_unit=\"只\" cfree1=\"40Cr\" cbatch=\"123456789\" inquantity=\"500.0000000000\" iquantity=\"10.0000000000\" impoids=\"1000000067\" brelated=\"False\" cmocode=\"MO25110017\" imoseq=\"3\" corufts=\"\" isodid=\"1000000321\" isotype=\"1\" csocode=\"SO25110125\" isoseq=\"1\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"1000000321\" iordercode=\"SO25110125\" iorderseq=\"1\" bcosting=\"True\" bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"1\" cbsysbarcode=\" || st10 | FGR25110020 | 1\" cplanlotcode=\"SASO251101251\" taskguid=\"\" editprop=\"\"/></body></voucher><runafter succeed=\"1\" dsc=\"0411处理成功!查询成功！\"/></ufinterface>";
    //            byte[] byteData = Encoding.UTF8.GetBytes(xmlData);
    //            using (var content = new ByteArrayContent(byteData))
    //            {
    //                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
    //                HttpResponseMessage response = await client.PostAsync(url, content);
    //                response.EnsureSuccessStatusCode();
    //                string responseBody = await response.Content.ReadAsStringAsync();
    //                XmlDocument doc = new XmlDocument();
    //                doc.LoadXml(responseBody);

    //                // 读取最外层元素
    //                XmlNode root = doc.DocumentElement;
    //                // 读取person节点下的name和address节点
    //                //XmlNode personNode = root.SelectSingleNode("runafter");
    //                tt.state = "0";
    //                if (root != null)
    //                {
    //                    string tf = root.Attributes["succeed"].Value;
    //                    if (tf != "1")
    //                    {
    //                        tt.state = "1";
    //                        tt.ErrorMsg = root.Attributes["dsc"].Value;
    //                        string sql99 = "delete from T_Out where id ='" + sid + "'";
    //                        int ii2 = Updatebysqlgetcount2(sql99);
    //                    }
    //                    else
    //                    {
    //                        tt.ErrorMsg = "保存成功";
    //                        string sqlup2 = "update T_Out set uid = '" + (string.IsNullOrEmpty(root.Attributes["retid"].Value) ? "" : root.Attributes["retid"].Value) + "' where id = '" + sid + "'";
    //                        int up2 = Updatebysqlgetcount2(sqlup2);

    //                    }
    //                }
    //                //tt.ErrorMsg = responseBody;
    //                return tt;
    //                //// 设置API的URL
    //                //string url = "http://192.168.0.41/wqjk/OutBound.asmx/AddOrderOut2?id=" + sid;
    //                //HttpResponseMessage response = await client.GetAsync(url);
    //                //response.EnsureSuccessStatusCode(); // 确保响应状态码表示成功（200-299）
    //                //string responseBody = await response.Content.ReadAsStringAsync();
    //                //XmlDocument xmlDoc = new XmlDocument();
    //                //xmlDoc.LoadXml(responseBody);
    //                //XmlNode root = xmlDoc.DocumentElement; // 获取根节点
    //                //string cleanedXml = root.OuterXml;
    //                //string modifiedXmlString = root.InnerText;
    //                //rt dataItem = JsonConvert.DeserializeObject<rt>(modifiedXmlString);
    //                //tt.state = dataItem.state;
    //                //tt.ErrorMsg = dataItem.ErrorMsg;
    //                //return tt;
    //            }
    //        }
    //        catch (HttpRequestException ex)
    //        {
    //            tt.state = "1";
    //            tt.ErrorMsg = ex.ToString();
    //            return tt;
    //        }

    //    }
    //}
    //private async Task<rt> LoadDataFromApiAsync2(string sid)
    //{
    //    rt tt = new rt();
    //    string sqlsss = "";
    //    using (HttpClient client = new HttpClient())
    //    {
    //        try
    //        {
    //            string sql0 = "select a.*,b.cPersonName from [DB_WanQing].[dbo].[T_Out] a left join Person b on a.worker = b.cPersonCode where a.id = '" + sid + "'";
    //            DataTable outtable = Gettablebysql(sql0);
    //            string sqlp = "select * from Position where cPosCode ='" + outtable.Rows[0]["lot"] + "'";
    //            DataTable ptable = Gettablebysql(sqlp);
    //            string sql = "SELECT * FROM [DB_WanQing].[dbo].[T_Schedule] where id ='" + outtable.Rows[0]["outid"] + "'";
    //            DataTable stable = Gettablebysql(sql);
    //            string sql1 = "select * from v_mom_orderdetail where MoDId = '" + stable.Rows[0]["productId"] + "'";//"select * from mom_orderdetail where MoId in (select MoId from mom_order where MoCode ='"+ cmpocode + "' ) and InvCode='"+ item.cinvcode + "' and SortSeq = '"+ item.imoseq + "'";
    //            DataTable mtable = Gettablebysql(sql1);
    //            string sql2 = "select a.*,b.cInvName,b.cInvStd,b.cInvCCode,b.cComUnitCode,b.cSTComUnitCode,isnull(c.iChangRate,1) as iChangRate from mom_moallocate a left join inventory b on a.InvCode = b.cinvcode left join ComputationUnit c on b.cSTComUnitCode = c.cComunitCode where a.MoDId='" + stable.Rows[0]["productId"] + "'";
    //            DataTable btable = Gettablebysql(sql2);
    //            string wcode = "0101", wname = "主料仓";
    //            if (outtable.Rows[0]["warehouse"].ToString() != "")
    //            {
    //                string sqlWh = "SELECT * FROM Warehouse WHERE cWhCode = '" + outtable.Rows[0]["warehouse"] + "'";
    //                DataTable whtb = Gettablebysql(sqlWh);
    //                wcode = whtb.Rows[0]["cWhCode"].ToString();
    //                wname = whtb.Rows[0]["cWhName"].ToString();
    //            }
    //            else
    //            {
    //                string sqlWh = "SELECT * FROM Warehouse WHERE cWhCode IN (SELECT cDefWareHouse FROM inventory WHERE cInvCode = '" + btable.Rows[0]["InvCode"] + "')";
    //                DataTable whtb = Gettablebysql(sqlWh);
    //                if (whtb.Rows.Count > 0) { wcode = whtb.Rows[0]["cWhCode"].ToString(); wname = whtb.Rows[0]["cWhName"].ToString(); }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("棒料")) { wcode = "0101"; wname = "主料仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("割料")) { wcode = "0201"; wname = "割料件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("锻造") || btable.Rows[0]["cInvName"].ToString().Contains("控温冷却")) { wcode = "0202"; wname = "锻造件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("热处理")) { wcode = "0203"; wname = "热处理件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("粗车")) { wcode = "0204"; wname = "粗车件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("精车")) { wcode = "0205"; wname = "精车件仓"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("磨加工")) { wcode = "0206"; wname = "磨加工仓库"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("激光打字") || btable.Rows[0]["cInvName"].ToString().Contains("全检")) { wcode = "0207"; wname = "成品检验区仓库"; }
    //                else if (btable.Rows[0]["cInvName"].ToString().Contains("黑色电泳")) { wcode = "0208"; wname = "外协仓库"; }
    //            }
    //            // 仓库 & 部门判断



    //            string dcode = "", dname = "";
    //            string sqlDept = "SELECT a.DeptCode, b.cDepName FROM sfc_workcenter a LEFT JOIN Department b ON a.DeptCode = b.cDepCode WHERE a.Description IN (SELECT bomName FROM [DB_WanQing].[dbo].[T_Schedule] WHERE id ='" + outtable.Rows[0]["outid"] + "')";
    //            DataTable deptb = Gettablebysql(sqlDept);
    //            if (deptb.Rows.Count > 0) { dcode = deptb.Rows[0]["DeptCode"].ToString(); dname = deptb.Rows[0]["cDepName"].ToString(); }
    //            else if (stable.Rows[0]["inventoryName"].ToString().Contains("割料")) { dcode = "0502"; dname = "割料车间"; }
    //            else if (stable.Rows[0]["inventoryName"].ToString().Contains("锻造")) { dcode = "0503"; dname = "锻造车间"; }
    //            else if (stable.Rows[0]["inventoryName"].ToString().Contains("热处理")) { dcode = "0504"; dname = "热处理车间"; }
    //            else if (stable.Rows[0]["inventoryName"].ToString().Contains("粗车")) { dcode = "0505"; dname = "粗车车间"; }
    //            else if (stable.Rows[0]["inventoryName"].ToString().Contains("精车")) { dcode = "0506"; dname = "精车车间"; }
    //            else if (stable.Rows[0]["inventoryName"].ToString().Contains("磨加工")) { dcode = "0507"; dname = "磨加工车间"; }
    //            else if (stable.Rows[0]["inventoryName"].ToString().Contains("激光打字") || stable.Rows[0]["inventoryName"].ToString().Contains("全检")) { dcode = "0508"; dname = "成品检验区"; }
    //            else if (stable.Rows[0]["inventoryName"].ToString().Contains("黑色电泳")) { dcode = "0509"; dname = "外协"; }
    //            string cbatch = outtable.Rows[0]["batch"].ToString();
    //            string sql4 = "select * from InvPositionSum where cBatch = '" + cbatch + "' and cFree1 = '" + outtable.Rows[0]["cfree1"] + "' and cFree2 = '" + outtable.Rows[0]["cj"]
    //                + "' and cWhCode ='" + outtable.Rows[0]["warehouse"] + "' and cPosCode = '" + outtable.Rows[0]["lot"]
    //                + "' and  cInvCode in (select InvCode from mom_moallocate where MoDId='" + stable.Rows[0]["productId"] + "') ";
    //            DataTable ctable = Gettablebysql(sql4);
    //            decimal neednums = Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString());
    //            //decimal usenum = 0;
    //            string bxml = "";
    //            int ii = 0;
    //            // iNum iNNum cAssUnit cmworkcentercode G iinvexchrate iopseq copdesc isodid csocode isoseq cplanlotcode
    //            foreach (DataRow item in ctable.Rows)
    //            {
    //                neednums = neednums - Convert.ToDecimal(item["iQuantity"].ToString());
    //                decimal usenum = Convert.ToDecimal(item["iQuantity"].ToString());
    //                if (neednums <= 0)
    //                {
    //                    usenum = neednums + Convert.ToDecimal(item["iQuantity"].ToString());
    //                }
    //                ii++;
    //                if (btable.Rows[0]["cSTComUnitCode"] == null || btable.Rows[0]["cSTComUnitCode"].ToString() == "")
    //                {
    //                    bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["InvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
    //                "cfree1=\"" + btable.Rows[0]["Free1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + ctable.Rows[0]["cBatch"] + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["Qty"] + "\" impoids=\"" + btable.Rows[0]["AllocateId"] + "\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"" + stable.Rows[0]["productCode"] + "\" " +
    //                "imoseq=\"" + mtable.Rows[0]["Moseq"] + "\" iopseq=\"" + btable.Rows[0]["OpSeq"] + "\" invcode=\"" + stable.Rows[0]["inventoryCode"] + "\" invname=\"" + stable.Rows[0]["inventoryName"] + "\" corufts=\"\" isotype=\"1\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"0\" bcosting=\"False\" " +
    //                "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + ii + "\" ipesodid=\"" + btable.Rows[0]["AllocateId"] + "\" ipesotype=\"7\" cpesocode=\"" + stable.Rows[0]["productCode"] + "\" ipesoseq=\"" + mtable.Rows[0]["MoSeq"] + "\" cbsysbarcode=\"\" " +
    //                "iNum=\"\" iNNum=\"\" cAssUnit=\"\" cmworkcentercode=\"D\" iinvexchrate=\"\"  copdesc=\"\" isodid=\"" + mtable.Rows[0]["SoDId"] + "\" csocode=\"" + mtable.Rows[0]["SoCode"] + "\" isoseq=\"" + mtable.Rows[0]["SoSeq"] + "\" cplanlotcode=\"" + mtable.Rows[0]["LPlanCode"] + "\" " +
    //                "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"\"/>";
    //                }
    //                else
    //                {
    //                    bxml += "<row autoid=\"\" id=\"\" cinvcode=\"" + btable.Rows[0]["InvCode"] + "\" cinvname=\"" + btable.Rows[0]["cInvName"] + "\" cinvstd=\"" + btable.Rows[0]["cInvStd"] + "\" cinvccode=\"" + btable.Rows[0]["cInvCCode"] + "\" cinvm_unit=\"" + btable.Rows[0]["cComUnitCode"] + "\" cinva_unit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cposition=\"" + ptable.Rows[0]["cPosCode"] + "\" " +
    //                "cfree1=\"" + btable.Rows[0]["Free1"] + "\" cfree2=\"" + outtable.Rows[0]["cj"] + "\" cbatch=\"" + ctable.Rows[0]["cBatch"] + "\" iquantity=\"" + outtable.Rows[0]["quantity"].ToString() + "\" inquantity=\"" + btable.Rows[0]["Qty"] + "\" impoids=\"" + btable.Rows[0]["AllocateId"] + "\" cposname=\"" + ptable.Rows[0]["cPosName"] + "\" cmocode=\"" + stable.Rows[0]["productCode"] + "\" " +
    //                "imoseq=\"" + mtable.Rows[0]["Moseq"] + "\" iopseq=\"" + btable.Rows[0]["OpSeq"] + "\" invcode=\"" + stable.Rows[0]["inventoryCode"] + "\" invname=\"" + stable.Rows[0]["inventoryName"] + "\" corufts=\"\" isotype=\"1\" cdemandmemo=\"\" iordertype=\"1\" iorderdid=\"0\" bcosting=\"False\" " +
    //                "bvmiused=\"False\" iexpiratdatecalcu=\"0\" cbinvsn=\"\" irowno=\"" + ii + "\" ipesodid=\"" + btable.Rows[0]["AllocateId"] + "\" ipesotype=\"7\" cpesocode=\"" + stable.Rows[0]["productCode"] + "\" ipesoseq=\"" + mtable.Rows[0]["MoSeq"] + "\" cbsysbarcode=\"\" " +
    //                "iNum=\"" + (Convert.ToDecimal(outtable.Rows[0]["quantity"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" iNNum=\"" + (Convert.ToDecimal(btable.Rows[0]["Qty"].ToString()) / Convert.ToDecimal(btable.Rows[0]["iChangRate"])) + "\" cAssUnit=\"" + btable.Rows[0]["cSTComUnitCode"] + "\" cmworkcentercode=\"G\" iinvexchrate=\"" + btable.Rows[0]["iChangRate"] + "\"  copdesc=\"\" isodid=\"" + mtable.Rows[0]["SoDId"] + "\" csocode=\"" + mtable.Rows[0]["SoCode"] + "\" isoseq=\"" + mtable.Rows[0]["SoSeq"] + "\" cplanlotcode=\"" + mtable.Rows[0]["LPlanCode"] + "\" " +
    //                "bcanreplace=\"0\" iposflag=\"1\" boutmaterials=\"0\" taskguid=\"\" editprop=\"\"/>";
    //                }

    //                if (neednums <= 0)
    //                {
    //                    break;
    //                }

    //            }
    //            if (bxml == "")
    //            {
    //                tt.state = "1";
    //                tt.ErrorMsg = "表体空";
    //                return tt;
    //            }
    //            string crdcode = "20101";
    //            string crdname = "自购材料领用";
    //            if (wcode == "0401")
    //            {
    //                crdcode = "20102";
    //                crdname = "客供材料领用";
    //            }
    //            string url = "http://192.168.0.41/Efwebapi/api/EfWebXmlObj";
    //            string xmlData = "<ufinterface efserverid=\"EF_002\" eftype=\"0412\" proc=\"add\" efdebug=\"1\" refcardnumber=\"?\" succeed=\"1\" dsc=\"0412处理成功!查询成功！\">" +
    //                "<voucher cardnumber=\"0412\" ccardname=\"材料出库单\" xmlns:z=\"EF\">" +
    //                "<head>" +
    //                "<row id=\"\" brdflag=\"0\" cvouchtype=\"11\" csysbarcode=\"\" cwhcode=\"" + wcode + "\" ddate=\"" + outtable.Rows[0]["outdate"] + "\" ccode=\"\" crdcode=\"" + crdcode + "\" cdepcode=\"" + dcode + "\" cpersoncode=\"" + outtable.Rows[0]["worker"] + "\" " +
    //                "cmaker=\"ding\" cwhname=\"" + wname + "\" cdepname=\"" + dname + "\" cpersonname=\"" + outtable.Rows[0]["cPersonName"] + "\" crdname=\"" + crdname + "\" csource=\"生产订单\" cbustype=\"领料\" bisstqc=\"False\" vt_id=\"65\" " +
    //                "imquantity=\"" + stable.Rows[0]["needNum"] + "\" cpspcode=\"" + mtable.Rows[0]["InvCode"] + "\" cinvname=\"" + stable.Rows[0]["inventoryName"] + "\" cmpocode=\"" + stable.Rows[0]["productCode"] + "\" iproorderid=\"" + mtable.Rows[0]["MoId"] + "\" biscomplement=\"0\" iswfcontrolled=\"0\" " +
    //                "ufts=\"\" dnmaketime=\"" + DateTime.Now + "\" bomfirst=\"0\" bmotran=\"0\" chinvsn=\"\" isourcerowno=\"\" " +
    //                "cchecksignflag=\"\" editprop=\"\"/>" +
    //                "</head>" +
    //                "<body>" +
    //                 bxml +
    //                "</body>" +
    //                "</voucher><runafter succeed=\"1\" dsc=\"0412处理成功!查询成功！\"/></ufinterface>";
    //            sqlsss = xmlData;
    //            byte[] byteData = Encoding.UTF8.GetBytes(xmlData);
    //            using (var content = new ByteArrayContent(byteData))
    //            {
    //                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
    //                HttpResponseMessage response = await client.PostAsync(url, content);
    //                response.EnsureSuccessStatusCode();
    //                string responseBody = await response.Content.ReadAsStringAsync();
    //                XmlDocument doc = new XmlDocument();
    //                doc.LoadXml(responseBody);
    //                tt.ErrorMsg = responseBody;
    //                // 读取最外层元素
    //                XmlNode root = doc.DocumentElement;
    //                // 读取person节点下的name和address节点
    //                //XmlNode personNode = root.SelectSingleNode("runafter");
    //                tt.state = "0";
    //                if (root != null)
    //                {
    //                    string tf = root.Attributes["succeed"].Value;
    //                    if (tf != "1")
    //                    {
    //                        tt.state = "1";
    //                        tt.ErrorMsg = root.Attributes["dsc"].Value;
    //                        string sql99 = "delete from T_Out where id ='" + sid + "'";
    //                        int ii2 = Updatebysqlgetcount2(sql99);
    //                    }
    //                    else
    //                    {
    //                        tt.ErrorMsg = "保存成功";
    //                        string sqlup2 = "update T_Out set uid = '" + (string.IsNullOrEmpty(root.Attributes["retid"].Value) ? "" : root.Attributes["retid"].Value) + "' where id = '" + sid + "'";
    //                        int up2 = Updatebysqlgetcount2(sqlup2);

    //                    }
    //                }
    //                //tt.ErrorMsg = responseBody;
    //                return tt;
    //            }
    //            //// 设置API的URL
    //            //string url = "http://192.168.0.41/wqjk/OutBound.asmx/AddOrderOut?id=" + sid;
    //            //HttpResponseMessage response = await client.GetAsync(url);
    //            //response.EnsureSuccessStatusCode(); // 确保响应状态码表示成功（200-299）
    //            //string responseBody = await response.Content.ReadAsStringAsync();
    //            //XmlDocument xmlDoc = new XmlDocument();
    //            //xmlDoc.LoadXml(responseBody);
    //            //XmlNode root = xmlDoc.DocumentElement; // 获取根节点
    //            //string cleanedXml = root.OuterXml;
    //            //string modifiedXmlString = root.InnerText;
    //            //rt dataItem = JsonConvert.DeserializeObject<rt>(modifiedXmlString);
    //            //tt.state = dataItem.state;
    //            //tt.ErrorMsg = dataItem.ErrorMsg;
    //            //return tt;
    //        }
    //        catch (HttpRequestException ex)
    //        {
    //            tt.state = "1";
    //            tt.ErrorMsg = ex.ToString();
    //            return tt;
    //        }

    //    }
    //}
    public class rt
    {
        public string state { get; set; }
        public string ErrorMsg { get; set; }
    }
}
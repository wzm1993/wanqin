using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_GetReport : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            //配货单 181未审 189已审 231中止
            string sql0 = "SELECT a.id,convert(varchar(10),b.voucherdate,121) as voucherdate,b.code,c.code as inventorycode,c.name as inventoryname,c.id as inventoryid,isnull(a.quantity,0) as quantity,isnull(d.quantity,0) as outquantity,0.00 as currentquantity,0.00 as productquantioty,0.00 as getquantity,0.00 as inquantity,0.00 as needquantity,0.00 as makestatus,0.00 as getrate,(case isnull(a.quantity,0) when 0 then 0 else isnull(d.quantity,0)*100/isnull(a.quantity,1) end) as outrate  FROM DI_Distribution_b a " +
                "left join DI_Distribution b on a.idDistributionDTO = b.id " +
                "left join AA_Inventory c on a.idinventory = c.id " +
                "left join (select RDRecordDetailDTO.SourceVoucherDetailId,sum([RDRecordDetailDTO].quantity) AS quantity " +
                "from[ST_RDRecord_b][RDRecordDetailDTO] " +
                "LEFT OUTER JOIN[AA_Unit][Unit] on[RDRecordDetailDTO].idunit =[Unit].id " +
                "LEFT OUTER JOIN[ST_RDRecord][RDRecord] on[RDRecordDetailDTO].idRDRecordDTO =[RDRecord].id " +
                "LEFT OUTER JOIN[SM_VoucherType][RDRecord.VoucherType] on[RDRecord].idvouchertype =[RDRecord.VoucherType].id " +
                "LEFT OUTER JOIN[AA_BusiType][RDRecord.BusiType] on[RDRecord].idbusitype =[RDRecord.BusiType].id " +
                "LEFT OUTER JOIN[V_AA_Inventory][Inventory] on[RDRecordDetailDTO].idinventory =[Inventory].id " +
                "LEFT OUTER JOIN[AA_Warehouse][Warehouse] on[RDRecordDetailDTO].idwarehouse =[Warehouse].id " +
                "LEFT OUTER JOIN  DI_Distribution_b ddb on[RDRecordDetailDTO].SourceVoucherDetailId = ddb.ID " +
                "where[RDRecord].idvouchertype in (N'19', N'65') and  RDRecordDetailDTO.idsourcevouchertype = N'75' group by RDRecordDetailDTO.SourceVoucherDetailId) d on a.id = d.SourceVoucherDetailId " +
                //"left join ( select sum(a.quantity) as quantity,b.idDistributionDetailDTO from SA_SaleOrder_b a left join DI_DistributionSourceRelation b on a.id = b.SourceVoucherDetailId where b.idsourcevouchertype = (select ID from SM_VoucherType where code = N'SA03') group by b.idDistributionDetailDTO) d on a.id = d.idDistributionDetailDTO " +
                "where b.completestatus = 1672 and voucherstate in (189) and (case isnull(a.quantity,0) when 0 then 0 else isnull(d.quantity,0)/isnull(a.quantity,0) end) < 1 order by b.code";
            DataTable Dt0 = Gettablebysql4(sql0);
            string ddbstring = "";
            string instring = "";
            foreach (DataRow item in Dt0.Rows) {
                ddbstring += item["id"] + ",";
                instring += item["inventoryid"] + ",";
            }
            if (ddbstring == "")
            {
                ddbstring = "0";
            }
            else {
                ddbstring = ddbstring.Substring(0, ddbstring.Length - 1);
                instring = instring.Substring(0, instring.Length - 1);
            }
            //配货单找销售单获取出库数量
            //string sql1 = "select sum(a.quantity) as quantity,b.idDistributionDetailDTO from SA_SaleOrder_b a left join DI_DistributionSourceRelation b on a.id = b.SourceVoucherDetailId where b.idsourcevouchertype = (select ID from SM_VoucherType where code = N'SA03') group by b.idDistributionDetailDTO ";
            //DataTable Dt1 = Gettablebysql(sql1);
            //Dictionary<string, decimal> saledic = new Dictionary<string, decimal>();
            //foreach (DataRow item in Dt1.Rows) {
            //    saledic[item["idDistributionDetailDTO"].ToString()] = Convert.ToDecimal(item["quantity"].ToString());
            //}
            //获取现存量
            string sql21 = "";
            if (instring != "")
            {
                sql21 = " and CurrentStock.idinventory in (" + instring + ") ";
            }
            string sql2 = "select " +
                //"Warehouse.ID as IDWarehouse," +
                //"Warehouse.name as Warehouse," +
                "Inventory.ID as IDInventory," +
                //"Inventory.code as InventoryCode," +
                //"Inventory.name as Inventory," +
                //"Inventory.specification as Specification," +
                //"Inventory.shorthand as inventoryShorthand," +
                //"BaseUnit.name as BaseUnit," +
                //"sum(CurrentStock.purchaseorderonwayBaseQuantity) as purchaseorderonwayBaseQuantity," +
                //"min(N'') as CurrentStockID," +
                //"sum(CurrentStock.purchaseArrivalBaseQuantity) as purchaseArrivalBaseQuantity," +
                //"sum(CurrentStock.purchaseforReceiveBaseQuantity) as purchaseforReceiveBaseQuantity," +
                //"sum((isNull(CurrentStock.QualityArrivalBaseQuantity, 0) + isNull(CurrentStock.purchaseforReceivebasequantity, 0))) as purchaseonwayBaseQuantity," +
                //"sum(CurrentStock.onproducingbasequantity) as onproducingbasequantity," +
                //"sum(CurrentStock.productForReceiveBaseQuantity) as productForReceiveBaseQuantity," +
                //"sum(CurrentStock.transonwayBaseQuantity) as transonwayBaseQuantity," +
                //"sum(CurrentStock.transforReceiveBaseQuantity) as transforReceiveBaseQuantity," +
                //"sum(CurrentStock.otheronwayBaseQuantity) as otheronwayBaseQuantity," +
                //"sum(CurrentStock.StockRequestForReceiveBaseQuantity) as StockRequestForReceiveBaseQuantity," +
                //"sum(CurrentStock.DistributionForReceiveBaseQuantity) as DistributionForReceiveBaseQuantity," +
                //"sum(CurrentStock.forsaleorderBaseQuantity) as forsaleorderBaseQuantity," +
                //"sum(CurrentStock.saleDeliveryBaseQuantity) as saleDeliveryBaseQuantity," +
                //"sum(CurrentStock.forsaledispatchBaseQuantity) as forsaledispatchBaseQuantity," +
                //"sum((isNull(CurrentStock.forsaledispatchbasequantity, 0))) as ForSaleBaseQuantity," +
                //"sum(CurrentStock.stockRequestBaseQuantity) as stockRequestBaseQuantity," +
                //"sum(CurrentStock.DistributionForDispatchBaseQuantity) as DistributionForDispatchBaseQuantity," +
                //"sum(CurrentStock.producefordispatchbasequantity) as producefordispatchbasequantity," +
                //"sum(CurrentStock.materialForSendBaseQuantity) as materialForSendBaseQuantity," +
                //"sum(CurrentStock.transfordispatchBaseQuantity) as transfordispatchBaseQuantity," +
                //"sum(CurrentStock.otherfordispatchBaseQuantity) as otherfordispatchBaseQuantity," +
                "sum(isNull(CurrentStock.canuseBaseQuantity, 0)) as canuseBaseQuantity " +
                //"max(case SubUnit.Changetype1 when  N'152' then SubUnit.code else CurST.Unit1code end) as Unit1Code," +
                //"max(case SubUnit.Changetype1 when  N'152' then SubUnit.Name else CurST.Unit1name end) as Unit1," +
                //"sum(isnull(CurrentStock.BaseQuantity, 0)) as BaseQuantity," +
                //"sum(isNull(CurrentStock.onwayBaseQuantity, 0)) as onwayBaseQuantity," +
                //"sum(isNull(CurrentStock.fordispatchBaseQuantity, 0)) as fordispatchBaseQuantity  " +
                "from V_ST_CurrentStock_IncludeVoucherQuantity as CurrentStock" +
                " left join  AA_Warehouse as Warehouse on CurrentStock.idwarehouse = Warehouse.id" +
                " left join  V_AA_Inventory as Inventory on CurrentStock.idinventory = Inventory.id" +
                " left join  AA_Unit as BaseUnit on Inventory.idUnit = BaseUnit.id" +
                " left join AA_Unit as SubUnit on Inventory.idSubUnitByReport = SubUnit.id  left join AA_Inventory_MultiUnit as CurST on CurST.IDInventory = CurrentStock.IDInventory  Left Join(select ID, Code, Name from" +
                " eap_EnumItem where idEnum= N'32') as Brand on Inventory.productInfo = Brand.id   where  1 = 1  " +
                //"And((Inventory.Code  between  N'K010010321733' and  N'K010010321733')) " +
                " and 1 = 1 and(Warehouse.involveatp = 1  or Warehouse.ID is null) and(1 = 1) " + sql21+
                " group by Inventory.ID,Inventory.code,Inventory.name,Inventory.specification,Inventory.shorthand,BaseUnit.name having( 1 = 0  or Abs(sum(Isnull(basequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(subquantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(purchaseorderonwaybasequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(purchaseorderonwaysubquantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(purchaseArrivalbasequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(purchaseArrivalsubquantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(purchaseforReceivebasequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(purchaseforReceivesubquantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(productForReceivebasequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(productForReceivesubquantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(transonwaybasequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(transonwaysubquantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(otheronwaybasequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(otheronwaysubquantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(forsaleorderbasequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(forsaleordersubquantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(saleDeliverybasequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(saleDeliverysubquantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(forsaledispatchbasequantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(forsaledispatchsubquantity,0) else 0 end))> 0.00000001  or" +
                //Warehouse.ID,Warehouse.name,
                " Abs(sum(Isnull(materialForSendbasequantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(materialForSendsubquantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(transfordispatchbasequantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(transfordispatchsubquantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(otherfordispatchbasequantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(otherfordispatchsubquantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(onproducingbasequantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(onproducingsubquantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(stockrequestbasequantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(stockrequestsubquantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(producefordispatchbasequantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(producefordispatchsubquantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(DelegateOrderForProductBaseQuantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(DelegateOrderForProductSubQuantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(DelegateForReceiveBaseQuantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(DelegateForReceiveSubQuantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(DelegateOrderForMaterialBaseQuantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(DelegateOrderForMaterialSubQuantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(DelegateForDispatchBaseQuantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(DelegateForDispatchSubQuantity,0) else 0 end))> 0.00000001  or" +
                " Abs(sum(Isnull(StockRequestForReceiveBaseQuantity, 0))) > 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(StockRequestForReceiveSubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(DistributionForDispatchBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(DistributionForDispatchSubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(transForReceiveBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(transForReceiveSubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(DistributionForReceiveBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(DistributionForReceiveSubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(RetailForDispatchBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(RetailForDispatchSubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(ForRetailBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(ForRetailSubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(QualityArrivalBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(QualityArrivalSubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(ProductQualityBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(ProductQualitySubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(InspectionBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(InspectionSubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(ProcessDispatchBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(ProcessDispatchSubQuantity,0) else 0 end))> 0.00000001  or Abs(sum(Isnull(MShopBaseQuantity,0)))> 0.00000001  or Abs(sum(case SubUnit.Changetype1 when  N'152' then isnull(MShopSubQuantity,0) else 0 end))> 0.00000001  )" +
                " ";
            
            DataTable Dt2 = Gettablebysql4(sql2);
            Dictionary<string, decimal> currentdic = new Dictionary<string, decimal>();
            foreach (DataRow item in Dt2.Rows)
            {
                currentdic[item["IDInventory"].ToString()] = Convert.ToDecimal(item["canuseBaseQuantity"].ToString());
            }
            //配货单找销售单再找生产加工单获取计划生产量
            string sql3 = " select dd.idDistributionDetailDTO,sum(isnull(mms.quantity,0)) as quantity from DI_DistributionSourceRelation  dd " +
                "left join( select sourceVoucherDetailId, sum(quantity) as quantity from MP_ManufactureOrder_SourceRelation " +
                "where idsourcevouchertype = N'43' group by sourceVoucherDetailId " +
                ") mms on dd.SourceVoucherDetailId = mms.sourceVoucherDetailId " +
                "where dd.idsourcevouchertype = (select ID from SM_VoucherType where code = N'SA03')and idDistributionDetailDTO in (" + ddbstring + ") group by dd.idDistributionDetailDTO";
            DataTable Dt3 = Gettablebysql4(sql3);
            Dictionary<string, decimal> productdic = new Dictionary<string, decimal>();
            foreach (DataRow item in Dt3.Rows)
            {
                productdic[item["idDistributionDetailDTO"].ToString()] = Convert.ToDecimal(item["quantity"].ToString());
            }
            //配货单找销售单再找生产加工单再找材料出库单获取材料领用进度
            string sql4 = " select dd.idDistributionDetailDTO,sum(isnull(mms.quantity,0)) as quantity,sum(isnull(mms.quantity2,0)) as quantity2 from DI_DistributionSourceRelation  dd " +
                "left join( select a.sourceVoucherDetailId, sum(rd.quantity) as quantity, sum(rd.quantity2) as quantity2 from MP_ManufactureOrder_SourceRelation a left join ( " +
                "select idManufactureOrderDetailDTO,sum(quantity) as quantity,sum(totalRequisitionedQuantity) as quantity2 from MP_ManufactureOrder_Material group by idManufactureOrderDetailDTO) " +
                "rd on a.idManufactureOrderDetailDTO = rd.idManufactureOrderDetailDTO " +
                "where idsourcevouchertype = N'43' group by sourceVoucherDetailId " +
                ") mms on dd.SourceVoucherDetailId = mms.sourceVoucherDetailId " +
                "where dd.idsourcevouchertype = (select ID from SM_VoucherType where code = N'SA03')and idDistributionDetailDTO in (" + ddbstring + ") group by dd.idDistributionDetailDTO";
            DataTable Dt4 = Gettablebysql4(sql4);
            Dictionary<string, decimal> mdic = new Dictionary<string, decimal>();
            Dictionary<string, decimal> mdic2 = new Dictionary<string, decimal>();
            foreach (DataRow item in Dt4.Rows)
            {
                mdic[item["idDistributionDetailDTO"].ToString()] = Convert.ToDecimal(item["quantity"].ToString());
                mdic2[item["idDistributionDetailDTO"].ToString()] = Convert.ToDecimal(item["quantity"].ToString())==0?0 : Math.Round(Convert.ToDecimal(item["quantity2"].ToString())*100/ Convert.ToDecimal(item["quantity"].ToString()),2);
            }
            //配货单找销售单再找生产加工单再找产成品入库单获取入库数量
            string sql5 = " select dd.idDistributionDetailDTO,sum(isnull(mms.quantity,0)) as quantity from DI_DistributionSourceRelation  dd " +
                "left join( select a.sourceVoucherDetailId, sum(rd.quantity) as quantity from MP_ManufactureOrder_SourceRelation a left join ( " +
                "select sum(baseQuantity) as quantity,SourceVoucherDetailId from ( " +
                "Select sum(RDSR.quantity) as quantity,sum(RDSR.basequantity) as baseQuantity,  " +
                "sum((case ReportSubunitName.changetype1 when  N'24' then(case ReportSubunitName.id when RDSR.idbaseunit then RDSR.baseQuantity else round(RDSR.baseQuantity / ReportSubunitName.rateofexchange, 4) end) " +
                "when  N'152' then(case ReportSubunitName.id when RDSR.idbaseunit then RDSR.baseQuantity else RDSR.subQuantity end) else RDSR.subQuantity end)) as subQuantity, RDSR.SourceVoucherDetailId " +
                "From ST_RDRecordSourceRelation RDSR left join ST_RDRecord_b B on B.id = RDSR.idRDRecordDetailDTO " +
                "left join AA_Inventory as Inventory on Inventory.id = B.idinventory " +
                "left join(select a.id, a.code, a.name, a.ismainunit, a.changetype1, a.changetype, a.issingleunit, a.disabled, b.rateOfExchange, b.idinventory from AA_Unit a " +
                "left join AA_InventoryUnitPrice b on a.id= b.idunit where a.issingleunit<>1) as ReportSubunitName on Inventory.idunitbymanufacture = ReportSubunitName.id and Inventory.id = ReportSubunitName.idinventory " +
                "Where RDSR.idsourcevouchertype = N'69' AND exists(Select 1 from ST_RDRecord Where ST_RDRecord.idvouchertype = N'15' And RDSR.VoucherID = ST_RDRecord.id ) Group by RDSR.SourceVoucherDetailId) rdrpeort group by SourceVoucherDetailId ) " +
                "rd on a.idManufactureOrderDetailDTO = rd.sourceVoucherDetailId " +
                "where idsourcevouchertype = N'43' group by a.sourceVoucherDetailId " +
                ") mms on dd.SourceVoucherDetailId = mms.sourceVoucherDetailId " +
                "where dd.idsourcevouchertype = (select ID from SM_VoucherType where code = N'SA03')and idDistributionDetailDTO in (" + ddbstring + ") group by dd.idDistributionDetailDTO";
            DataTable Dt5 = Gettablebysql4(sql5);
            Dictionary<string, decimal> indic = new Dictionary<string, decimal>();
            foreach (DataRow item in Dt5.Rows)
            {
                indic[item["idDistributionDetailDTO"].ToString()] = Convert.ToDecimal(item["quantity"].ToString());
            }
            //配货单找销售单获取出库状态
            //出库状态为100%不显示
            //currentdic   productdic   mdic   indic
            Dt0.Columns["currentquantity"].ReadOnly = false;
            Dt0.Columns["productquantioty"].ReadOnly = false;
            Dt0.Columns["getquantity"].ReadOnly = false;
            Dt0.Columns["inquantity"].ReadOnly = false;
            Dt0.Columns["getrate"].ReadOnly = false;
            Dt0.Columns["makestatus"].ReadOnly = false;
            Dt0.Columns["needquantity"].ReadOnly = false;
            foreach (DataRow item in Dt0.Rows) {
                decimal cquantity = 0;
                decimal pquantity = 0;
                decimal gquantity = 0;
                decimal iquantity = 0;
                decimal grate = 0;

                if (currentdic.TryGetValue(item["inventoryid"].ToString(), out cquantity))
                {
                    item["needquantity"] = Convert.ToDecimal(item["quantity"].ToString()) - cquantity;
                    item["currentquantity"] = cquantity;
                    item["makestatus"] = Convert.ToDecimal(item["quantity"].ToString()) == 0 ? 0 : Math.Round((100*cquantity / Convert.ToDecimal(item["quantity"].ToString())),2);
                }
                else {
                    item["needquantity"] = Convert.ToDecimal(item["quantity"].ToString()) ;
                    item["currentquantity"] = 0;
                    item["makestatus"] =0;
                }
                if (productdic.TryGetValue(item["id"].ToString(), out pquantity))
                {
                    item["productquantioty"] = pquantity;
                }
                if (mdic.TryGetValue(item["id"].ToString(), out gquantity))
                {
                    item["getquantity"] = gquantity;
                }
                if (mdic2.TryGetValue(item["id"].ToString(), out grate))
                {
                    item["getrate"] = grate;
                }
                if (indic.TryGetValue(item["id"].ToString(), out iquantity))
                {
                    item["inquantity"] = iquantity;
                }
            }
            response.totalRow = Dt0.Rows.Count;
            JsonSerializerSettings jsSettings = new JsonSerializerSettings();
            jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            response.data = JsonConvert.SerializeObject(Dt0, jsSettings);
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
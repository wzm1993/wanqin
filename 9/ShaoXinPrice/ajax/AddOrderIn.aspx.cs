using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;


public partial class ajax_AddOrderIn : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string batch = Request["batch"] == null ? "" : Request["batch"];
            string inventory = Request["inventory"] == null ? "" : Request["inventory"];
            string ids = Request["ids"] == null ? "" : Request["ids"];
            string inventoryLocation = Request["inventoryLocation"] == null ? "" : Request["inventoryLocation"];
            string warehouse = Request["warehouse"] == null ? "" : Request["warehouse"];
            if ((!string.IsNullOrEmpty(batch)))
            {
                //判断是否已出库
                //string sql0 = "select count(*) from ( SELECT batch, idinventory, SUM(BaseQuantity) as BaseQuantity FROM V_ST_CurrentStock_IncludeVoucherQuantity group by batch,idinventory) a where BaseQuantity > 0 and batch = '" + batch + "'";
                //int ifck = Convert.ToInt32(Getobjectbysql2(sql0));
                //if (ifck > 0)
                if(1==1)
                {
                    //生成单号
                    string sql00 = "SELECT count(*) from SM_DocSerialNumber where SerialNumberPrefixion = 'MC-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-'";
                    int counts = Convert.ToInt32(Getobjectbysql2(sql00));

                    string code = "";
                    if (counts > 0)
                    {
                        string sql01 = "SELECT SerialNumberPrefixion+RIGHT('0000' + CAST(MaxSerialNumber + 1 AS nvarchar(50)), 4) from SM_DocSerialNumber where SerialNumberPrefixion = 'MC-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-'";
                        string sql012 = " update SM_DocSerialNumber set MaxSerialNumber = MaxSerialNumber + 1 where SerialNumberPrefixion = 'MC-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-'";
                        int up = Updatebysqlgetcount2(sql012);
                        code = Getobjectbysql2(sql01).ToString();
                    }
                    else
                    {
                        string sql000 = "insert into SM_UsedRule (prefixion1,prefixion2,prefixion3,separator,codelen,serialnolength,allprefixion,startcode,endcode,idvouchertype) values ('MC','" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "','','-','15','4','MC-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-','MC-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-0001','MC-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-9999','21'); select @@identity; ";
                        int addid = Addbysqlgetid3(sql000);
                        string sql001 = "insert into SM_DocSerialNumber (idvouchertype,idusedrule,SerialNumberPrefixion,MaxSerialNumber) values (21," + addid + ",'MC-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-',1); select @@identity;";
                        object adds = Addbysqlgetid2(sql001);
                        code = "MC-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-0001";
                    }
                    //查询出库相关的入库信息
                    //string sql02 = "  SELECT * FROM V_ST_CurrentStock_IncludeVoucherQuantity where batch = '" + batch + "' ";
                    string sql02 = "select * from V_Inventory where batch='"+ batch + "' and inventoryID = '"+ inventory + "' and status = 0 and id in (select id from T_Inventory where id in ("+ids+") and (inCode is null or inCode =''))";
                    DataTable dt02 = Gettablebysql(sql02);
                    
                    string sql = "insert into ST_RDRecord (code,printTime,amount,rdDirectionFlag,isCostAccount," +
    "isMergedFlow,isAutoGenerate,memo,isNoModify,maker,auditor,reviser,iscarriedforwardout,iscarriedforwardin,ismodifiedcode,accountingperiod " +
    ",accountingyear,updatedBy,VoucherYear,VoucherPeriod,ManufactureOrderCode,PrintCount,ExternalCode,idbusitype,IdMarketingOrgan,idrdstyle,idwarehouse,accountState,voucherState,makerid " +
    ",idvouchertype,voucherdate,madedate,createdtime,updated,DataSource,IsCostAccounted,PurchaseOrderCode,backFlushSourceVoucherCode,isAutoGenerateFromLMDeliver,LogisticsStatus,isAutoGenerateByMR " +
    ",IsDeliverySource,IsReadOnly,agency,SelfDistributionVoucherDisabled) values('" + code + "',0,0,1,0,0,0,'','','lumz','','',0,0,0,'" + DateTime.Now.Month + "','" + DateTime.Now.Year + "','15988243035','" + DateTime.Now.Year + "','" + DateTime.Now.Month + "','',0," +
    "'',3,1,21,1,338,181,18,15,'" + DateTime.Now.ToShortDateString() + "','" + DateTime.Now.ToShortDateString() + "','" + DateTime.Now + "','" + DateTime.Now + "',56133,0,'','',0,56134,0,0,0,'',0); select @@identity; ";
                    int Dt = Addbysqlgetid3(sql);
                    int countss = 0;
                    foreach (DataRow item in dt02.Rows) {
                       
                        string codes = countss.ToString().PadLeft(4, '0');
                        object zl = (item["other6"] == "NULL" || item["other6"] == "") ? "0" : item["other6"];
                        string erweima = "ph" + (batch + item["other9"]).PadLeft(20, '0')+ item["code"];
                        string sql2 = "insert into ST_RDRecord_b (code,quantity,compositionQuantity,baseQuantity,price,basePrice,amount,sourceVoucherCode,batch,isManualCost,isCostAccounted,inventoryLocation,taxFlag,updatedBy" +
    ", freeItem0, freeItem1, freeItem2, freeItem3, freeItem4, freeItem5, priuserdefdecm1, SourceVoucherCodeByMergedFlow, IsPresent, IsPromotionPresent, idbusiTypeByMergedFlow, idinventory, idbaseunit, idunit, idwarehouse" +
    ", idRDRecordDTO, expiryDate, createdtime, updated, ProductionDate, DataSource, IsModifiedPrice, CostAccountStatus, isNewMaterialFeed, isAdjustQuantityFeed, TeamPerson,InvBarCode,pubuserdefnvc1) values('"+ codes + "',"+ zl + ",'"+ zl + "KG',"+ zl + ",0,0,0,'','" + batch+item["other9"] + "',0,0,'"+ inventoryLocation + "',0,'15988243035'," +
    "'" + item["other1"] + "','" + item["other2"] + "','" + item["other3"] + "','" + item["other4"] + "','" + item["other7"] + "','" + item["other8"] + "','" + item["other5"] + "','',0,0,3,'" + item["inventoryID"] + "',1,1,"+ warehouse + "," + Dt + ",'" + DateTime.Now.ToShortDateString() + "','" + DateTime.Now + "','" + DateTime.Now + "','" + DateTime.Now.ToShortDateString() + "',56133,0,51022,0,0,'','"+erweima+"','"+ item["other11"] + "'); select @@identity; ";
                        int Dt2 = Addbysqlgetid3(sql2);
                        countss += 1;
                    }
                    string sql03 = "update T_Inventory set inCode ='" + code + "' where batch='" + batch + "' and inventoryID = '" + inventory + "' and status = 0 and id in (select id from T_Inventory where id in (" + ids + ") and (inCode is null or inCode =''))";
                    int up03 = Updatebysqlgetcount(sql03);
                    response.code = 0;
                    response.msg = "编辑成功";
                }
                else
                {
                    response.code = 1;
                    response.msg = "已出库";
                }
            }
            else
            {
                response.code = 1;
                response.msg = "编辑失败";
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
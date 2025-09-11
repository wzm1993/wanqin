using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;

public partial class ajax_AddOrderOut : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            string batch = Request["batch"] == null ? "" : Request["batch"];
            batch = batch.TrimStart('0');
            string inventory = Request["inventory"] == null ? "" : Request["inventory"];
            if ((!string.IsNullOrEmpty(batch)))
            {
                //判断是否已出库
                string sql0 = "select count(*) from ( SELECT batch, idinventory, SUM(BaseQuantity) as BaseQuantity FROM V_ST_CurrentStock_IncludeVoucherQuantity group by batch,idinventory) a where BaseQuantity > 0 and batch = '"+ batch + "'";
                int ifck = Convert.ToInt32(Getobjectbysql2(sql0));
                if (ifck > 0)
                {
                    //生成单号
                    string sql00 = "SELECT count(*) from SM_DocSerialNumber where SerialNumberPrefixion = 'MD-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-'";
                    int counts = Convert.ToInt32(Getobjectbysql2(sql00));

                    string code = "";
                    if (counts > 0)
                    {
                        string sql01 = "SELECT SerialNumberPrefixion+RIGHT('0000' + CAST(MaxSerialNumber + 1 AS nvarchar(50)), 4) from SM_DocSerialNumber where SerialNumberPrefixion = 'MD-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-'";
                        string sql012 = " update SM_DocSerialNumber set MaxSerialNumber = MaxSerialNumber + 1 where SerialNumberPrefixion = 'MD-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-'";
                        int up = Updatebysqlgetcount2(sql012);
                        code = Getobjectbysql2(sql01).ToString();
                    }
                    else {
                        string sql000 = "insert into SM_UsedRule (prefixion1,prefixion2,prefixion3,separator,codelen,serialnolength,allprefixion,startcode,endcode,idvouchertype) values ('MD','"+ DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "','','-','15','4','MD-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-','MD-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-0001','MD-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-9999','21'); select @@identity; ";
                        int addid = Addbysqlgetid3(sql000);
                        string sql001 = "insert into SM_DocSerialNumber (idvouchertype,idusedrule,SerialNumberPrefixion,MaxSerialNumber) values (21," + addid + ",'MD-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-',1); select @@identity;";
                        object adds = Addbysqlgetid2(sql001);
                        code = "MD-" + DateTime.Now.Year + "-" + DateTime.Now.Month.ToString().PadLeft(2, '0') + "-0001";
                    }
                    //查询出库相关的入库信息

                    string sql02 = "select * from V_Inventory where batch+other9='" + batch + "' and code = '" + inventory + "' and status = 0 ";
                    DataTable dt02 = Gettablebysql(sql02);

                    string sql = "insert into ST_RDRecord (code,productReceiveId,printTime,amount,rdDirectionFlag,isCostAccount," +
    "isMergedFlow,isAutoGenerate,memo,isNoModify,maker,auditor,reviser,iscarriedforwardout,iscarriedforwardin,ismodifiedcode,accountingperiod " +
    ",accountingyear,updatedBy,VoucherYear,VoucherPeriod,ManufactureOrderCode,PrintCount,ExternalCode,idbusitype,IdMarketingOrgan,idrdstyle,idwarehouse,accountState,voucherState,makerid " +
    ",idvouchertype,voucherdate,madedate,createdtime,updated,DataSource,IsCostAccounted,PurchaseOrderCode,backFlushSourceVoucherCode,isAutoGenerateFromLMDeliver,LogisticsStatus,isAutoGenerateByMR " +
    ",IsDeliverySource,IsReadOnly,agency,SelfDistributionVoucherDisabled) values('" + code + "','',0,0,0,0,0,0,'','','lumz','','',0,0,0,'"+ DateTime.Now.Month + "','" + DateTime.Now.Year + "','15988243035','" + DateTime.Now.Year + "','" + DateTime.Now.Month + "','',0," +
    "'',53,1,1,1,338,181,18,21,'" + DateTime.Now.ToShortDateString() + "','" + DateTime.Now.ToShortDateString() + "','" + DateTime.Now + "','" + DateTime.Now + "',56133,0,'','',0,56134,0,0,0,'',0); select @@identity; ";
                    int Dt = Addbysqlgetid(sql);

                    string erweima = "ph" + (batch + dt02.Rows[0]["other9"]).PadLeft(20, '0') + dt02.Rows[0]["code"];
                    string sql2 = "insert into ST_RDRecord_b (code,quantity,compositionQuantity,baseQuantity,price,basePrice,amount,sourceVoucherCode,batch,isManualCost,isCostAccounted,taxFlag,updatedBy" +
    ", freeItem0, freeItem1, freeItem2, freeItem3, freeItem4, freeItem5, priuserdefdecm1, SourceVoucherCodeByMergedFlow, IsPresent, IsPromotionPresent, idbusiTypeByMergedFlow, idinventory, idbaseunit, idunit, idwarehouse" +
    ", idRDRecordDTO, expiryDate, createdtime, updated, ProductionDate, DataSource, IsModifiedPrice, CostAccountStatus, isNewMaterialFeed, isAdjustQuantityFeed, TeamPerson,InvBarCode,pubuserdefnvc1) values('0000',1,1KG,1,0,0,0,'','" + batch + dt02.Rows[0]["other9"] + "',0,0,0,'15988243035'," +
    "'"+ dt02.Rows[0]["other1"] + "','" + dt02.Rows[0]["other2"] + "','" + dt02.Rows[0]["other3"] + "','" + dt02.Rows[0]["other4"] + "','" + dt02.Rows[0]["other7"] + "','" + dt02.Rows[0]["other8"] + "','" + dt02.Rows[0]["other5"] + "','',0,0,53,'" + dt02.Rows[0]["inventoryID"] + "',1,1,1," + Dt + ",'" + DateTime.Now.ToShortDateString() + "','" + DateTime.Now + "','" + DateTime.Now + "','" + DateTime.Now.ToShortDateString() + "',56133,0,51022,0,0,'','" + erweima + "','" + dt02.Rows[0]["other11"] + "'); select @@identity; ";
                    int Dt2 = Addbysqlgetid(sql2);
                    response.code = 0;
                    response.msg = "编辑成功";
                }
                else {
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
$T.Bap.Declare("Ufida.T.SA.Client");
Ufida.T.SA.Client.SaleOrderEditController = Ufida.T.SA.Client.AbstractVoucherController.extend({
    init: function (opt) {
        window.onkeydown = function (e) { if (e.ctrlKey && e.keyCode == 190) window["$T.Instance"].ViewChangeLog() }; this.base(opt); this.logindate = opt.logindate; this.ValidInventory = sdContext.ValidInventoryForSA03; this.CanModifyFromQuotation = sdContext.CanModifyFromQuotation; this.FloatUnitByHand = sdContext.FloatUnitByHand; this.grid = $T.Get("SaleOrderDetails_div"); this.sumGrid = $T.Get("SaleOrderDetails_Sum_div");
        voucherController = this; if (this.ValidInventory) this.grid.onRowDataCheck = function (ref, ev) { voucherController.OnRowDetailLeave.call(voucherController, ref, ev) }; this.sdContext = sdContext; this.voucherName = "SaleOrder"; this.toolbar = window["$T.Toolbar"]; this.HasInventoryClassified = sdContext.HasInventoryClassified; this.SettlementsGrid = $T.Get("Subscriptions_Grid_div"); this.SalePromotionService = new Ufida.T.UA.Client.SalePromotionService(this.grid); this.AllowLimitSaleService = new Ufida.T.UA.Client.AllowLimitSaleService(this.grid);
        this.canClose = false; this.IsQuantityControlBySave = opt.IsQuantityControlBySave == "0" ? true : false; this.LastestTerminalProcessedEndDate = new Date(opt.LastestTerminalProcessedEndDate); this.MakerId = 0; this.IsHaveFuncAuthForOpen = !!(opt.IsHaveFuncAuthForOpen.toLowerCase() == "true"); this.IsHaveFuncAuthForClose = !!(opt.IsHaveFuncAuthForClose.toLowerCase() == "true"); this.IsLMEnable = opt.IsLMEnable && !!(opt.IsLMEnable.toLowerCase() == "true"); this.LMDeliverFromSaleOrder = opt.LMDeliverFromSaleOrder && !!(opt.LMDeliverFromSaleOrder.toLowerCase() ==
            "true"); this.DeliveryByCurrentVoucher = false
    }, OrderTrace: function () {
        var voucherCode = this.Voucher.getFieldValue("Code"); var voucherID = SCMGetControlValue(this.Voucher, "DtoID"); var idbusinessType = 65; var businessTypeCtl = this.Voucher.getFieldValue("BusinessType"); if (businessTypeCtl && businessTypeCtl.Code === "16") idbusinessType = 66; top.UpdateTab("Webapi/SaleOrderIndex.html?VoucherTypeCode=SA03&VoucherID=" + voucherID + "&VoucherCode=" + escape(voucherCode) + "&idbusinessType=" + idbusinessType + "&rand=" + Math.random(),
            "销售订单执行图", 1, "SA03_ordertrace")
    }, InstallmentPlan: function () {
        var dtoID = this.GetDtoID(); var url = "SA/SaleOrder/InstallmentPlan.aspx"; var amountInfo = TAjax.GetOrderTaxAmountForInstallmentPlan(dtoID).value; var taxAmount, origTaxAmount; if (amountInfo) { taxAmount = JSON.parse(amountInfo).TaxAmount; origTaxAmount = JSON.parse(amountInfo).OrigTaxAmount } url = url.toURL({ voucherDate: this.Voucher.getFieldValue("VoucherDate"), origTaxAmount: origTaxAmount, taxAmount: taxAmount, voucherID: dtoID }); var obj = new Object; obj.voucherDate =
            this.Voucher.getFieldValue("VoucherDate"); obj.origTaxAmount = this.grid.sum("OrigTaxAmount"); obj.taxAmount = this.grid.sum("TaxAmount"); obj.voucherID = dtoID; var url = url + "&mId=SA0301&sysId=SA&pId=InstallmentPlan&cId=SA0301_InstallmentPlan&SourceType=FromMenu"; var args = "dialogHeight:563px;dialogWidth:900px;help:no;status=no;scroll=no"; var sourceVoucherTypeCode = this.Code; var idSaleOrder = SCMGetControlValue(this.voucher, "DtoID"); var idCustomer = this.GetFieldID("Customer"); window.showModalDialog(url, obj, args,
                function (val) { if (val && val.event && val.event == "ToReceiveVoucher") { var openUrl = "BAPView/Voucher.aspx"; openUrl = openUrl.toURL({ sysId: "ARAP", mId: "ARAP01", pId: "voucherView", SourceType: "FromGeneration", SourceVoucherType: "SA03", SourceVoucherID: idSaleOrder, IdCustomer: idCustomer, Amount: val.ReceiveBalance }); $T.OpenTab(openUrl, $T.Locale.Get("SA", "ClientTip_Common_ReceiveVoucher"), sourceVoucherTypeCode) } })
    }, SaleOrderTraceTool: function () {
        var voucherID = SCMGetControlValue(this.Voucher, "DtoID"); var url = "SA/Report/SaleOrderTraceTool/SaleOrderTrace.aspx?voucherID=" +
            voucherID + "&FinishSearch=true"; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_SaleOrderTool"), "SA03")
    }, GetLogisticsStatusCode: function () { var logisticsStatusCtl = $T.Get("LogisticsStatus"); var logisticsStatusCode; if (logisticsStatusCtl) { var logisticsStatusValue = SCMGetControlValue(logisticsStatusCtl, "Value"); if (logisticsStatusValue && logisticsStatusValue.split(",") && logisticsStatusValue.split(",").length > 1) logisticsStatusCode = logisticsStatusValue.split(",")[1] } return logisticsStatusCode }, IsDeliveryRelatedField: function (field) {
        if (field.indexOf("DeliveryDate") >=
            0 || field.indexOf("LogisticsNetwork") >= 0 || field.indexOf("TransDocNo") >= 0 || field.indexOf("TransDriverName") >= 0 || field.indexOf("TransDriverPhone") >= 0 || field.indexOf("TransVehicleInfo") >= 0 || field.indexOf("LogisticsStatus") >= 0) return true; return false
    }, Pre_Change: function (fieldsDic) {
        var logisticsStatusCode = this.GetLogisticsStatusCode(); for (var i = 0; i < fieldsDic.keys.length; i++) {
            var key = fieldsDic.keys[i]; var fields = fieldsDic.getValue(key); if (!fields) continue; for (var j = 0; j < fields.length; j++) {
                if (this.GetIsMonthClose(this.GetFieldValue("VoucherDate"))) if (fields[j] ==
                    "OrigEarnestMoney") { delete fields[j]; continue } if (this.GetIsMonthClose(this.GetFieldValue("VoucherDate")) && this.GetFieldValue("OrigEarnestMoney") != "0") {
                        if (fields[j].indexOf("priuserdefdecm") >= 0 || fields[j].indexOf("pubuserdefdecm") >= 0) { delete fields[j]; continue } if (key == "SaleOrderDetails") {
                            var diff = ["InventoryBarCode", "PartnerInventoryName", "PartnerInventoryCode", "Inventory", "Inventory_Code", "Unit", "Quantity", "Quantity2", "UnitExchangeRate", "Unit2", "OrigPrice", "DiscountRate", "OrigDiscountPrice", "TaxRate",
                                "OrigTaxPrice", "OrigDiscountAmount", "OrigTax", "OrigTaxAmount", "OrigDiscount", "IsPresent"]; for (var i = 0; i < diff.length; i++)if (diff[i] == fields[j]) delete fields[j]
                        }
                    } if (logisticsStatusCode == "01" || logisticsStatusCode == "02" || logisticsStatusCode == "04") if (this.IsLMEnable && (this.DeliveryByCurrentVoucher || logisticsStatusCode == "04")) if (fields[j] && fields[j].length > 0 && (fields[j].indexOf("priuserdefnvc") >= 0 || fields[j].indexOf("priuserdefdecm") >= 0 || fields[j].indexOf("pubuserdefnvc") >= 0 || fields[j].indexOf("pubuserdefdecm") >=
                        0)) continue; else { delete fields[j]; continue } if (this.IsLMEnable) if (this.IsDeliveryRelatedField(fields[j])) delete fields[j]
            }
        } return fieldsDic
    }, Change: function (fromextend) {
        if (this.voucher.getFieldValue("DirectCallSource") == "51798,04") { this.ChangeForB2B(null, null); return } this.base(null, null); SCMSetControlValue($T.Get("WebVoucher1"), "EditState", "Edit"); var isHaveOrigEarnestMoney = false; if (this.GetFieldValue("OrigEarnestMoney") != null && this.GetFieldValue("OrigEarnestMoney") != "" && this.GetFieldValue("OrigEarnestMoney") !=
            "0") isHaveOrigEarnestMoney = true; var monthClose = this.GetIsMonthClose(this.GetFieldValue("VoucherDate")) && isHaveOrigEarnestMoney; if (monthClose == false && sdContext.IsHaveEditFieldAuthForAmount) this.Toolbar.SetItemState("Discount", "Enable"); else this.Toolbar.SetItemState("Discount", "Disable"); this.Toolbar.SetItemState("RatioDispatch", "Enable"); if (monthClose) SCMSetControlValue($T.Get("DiscountRate"), "ReadOnly", true); var id = SCMGetControlValue($T.Get("Currency"), "IdHidValue"); if (getHeadCacheValue(this.voucher,
                "CurrencyIsNative", id) == true) SCMSetControlValue($T.Get("ExchangeRate"), "ReadOnly", true); var reciveTypeCtlValue = this.GetFieldValue("ReciveType"); if (reciveTypeCtlValue != null && reciveTypeCtlValue.length > 0 && reciveTypeCtlValue.split(",").length > 1 && reciveTypeCtlValue.split(",")[1] == "04") SCMSetControlValue($T.Get("OrigEarnestMoney"), "ReadOnly", true); var logisticsStatusCode = this.GetLogisticsStatusCode(); if ((logisticsStatusCode == "01" || logisticsStatusCode == "02") && this.IsLMEnable && this.DeliveryByCurrentVoucher) {
                    this.grid.AllowAdd =
                        false; this.grid.AllowDelete = false; this.grid.AllowCopyNew = false; this.grid.AllowInsert = false
                } else { this.grid.AllowAdd = true; this.grid.AllowDelete = true; this.grid.AllowCopyNew = true; this.grid.AllowInsert = true; this.ShowIcons() }
    }, EditInWFing: function (fields, cols) {
        if (this.voucher.getFieldValue("DirectCallSource") == "51798,04") {
            this.ChangeForB2B(null, null); this.IsChanged = false; this.ClientValidate = true; this.Toolbar.ShowItem("SaveDefault"); this.Toolbar.SetItemState("SaveDefault", "Enable"); this.Toolbar.SetItemState("Save",
                "Enable"); this.Toolbar.SetItemState("EditInWFing", "Unvisible"); return
        } this.base(fields, cols); if (this.voucher.getFieldValue("ReciveType") == "51325,04") SCMSetControlValue(this.voucher.getControl("OrigEarnestMoney"), "ReadOnly", true)
    }, SetGridStateForLineCloseOrOpenCommon: function () {
        if (this.voucher.getFieldValue("DirectCallSource") == "51798,04") return; for (var i = 0; i < this.grid.getRowCount(); i++)if (this.DeliveryByCurrentVoucher) this.grid.enableCell(i, "IsClose", false, true, false); else if (this.canClose == true &&
            sdContext.IsHasVoucherByMaker == false && this.MakerId != sdContext.UserID) this.grid.enableCell(i, "IsClose", false, true, true); else if (this.grid.getCellValue(i, "IsClose") == "true") this.grid.enableCell(i, "IsClose", this.IsHaveFuncAuthForOpen && this.canClose, true, true); else this.grid.enableCell(i, "IsClose", this.IsHaveFuncAuthForClose && this.canClose, true, true)
    }, HiddenIcons: function () { $("#SaleOrderDetails_ToolBar_Paste").parent().hide(); $("#SaleOrderDetails_ToolBar_ExistedQuantityReference").parent().hide() }, ShowIcons: function () {
        $("#SaleOrderDetails_ToolBar_Paste").parent().show();
        $("#SaleOrderDetails_ToolBar_ExistedQuantityReference").parent().show()
    }, SetDto: function (data) {
        if (data.Data.VoucherState) {
            if (data.Data.VoucherState.Code == VoucherStateEnum.Close || this.HasAuditProcess.toLowerCase() == "true" && data.Data.VoucherState.Code == VoucherStateEnum.Audit) { this.grid.AllowAdd = false; this.grid.AllowDelete = false; this.grid.AllowCopyNew = false; this.grid.AllowInsert = false; this.HiddenIcons() } else {
                this.grid.AllowAdd = true; this.grid.AllowDelete = true; this.grid.AllowCopyNew = true; this.grid.AllowInsert =
                    true; this.ShowIcons()
            } if (data.Data.VoucherState.Code == VoucherStateEnum.Audit || data.Data.VoucherState.Code == VoucherStateEnum.Close) this.canClose = true; else this.canClose = false
        } if (data.Data.MakerId) this.MakerId = data.Data.MakerId; this.base(data); this.SetGridStateForLineCloseOrOpenCommon()
    }, Open: function () {
        var data = this.DtoData(false); data.Get("dto").setFieldValue("Status", DTOStatusEnum.Update); var idData = this.IdData(); data.Add("ID", idData.Get("ID")); data.Add("Ts", idData.Get("Ts")); return this.CommonAction({
            Action: "Open",
            Data: data, PreAction: this.Pre_Open
        })
    }, Pre_Open: function () {
        var tasks = []; var businessType = this.GetFieldValue("BusinessType"); if (businessType.Code == "15") { tasks.push(this.GetCustomerCreditControlTask()); tasks.push(this.GetSalesmanCreditControlTask()); tasks.push(Ufida.T.UA.Client.Tasks.StockControlTask) } this.TaskManager.Init({
            Initialize: function () {
                this.postData.Add("isAuditProcess", sdContext.IsNeedAudit); this.postData.Add("operation", "Open"); this.postData.Add("editState", SCMGetControlValue($T.Get("WebVoucher1"),
                    "EditState"))
            }, Tasks: tasks
        }); return true
    }, RealSave: function (check, dic) { if (this.canClose) { dic.Get("dto").setFieldValue("Status", DTOStatusEnum.Update); dic.Get("dto").setFieldValue("IsChanged", true) } this.base(check, dic) }, SetSNObjectForSn: function (data, voucherTypeCode, gridName, detaiFieldName) { this.base(data, "SA03", this.grid.name, "SaleOrderDetails") }, SaveLocalExt: function (dto) { this.SetSessionStorageToSNObjectForSn(dto, "SA03", this.grid.name, "SaleOrderDetails") }, LoadLocalExt: function (dto) {
        this.SetSNObjectToSessionStorageForSn(dto,
            "SA03", this.grid.name, "SaleOrderDetails")
    }, DraftTemplateForSn: function (act, data) { this.base(act, data); this.ClearVoucherDetailSnInfo(data.Get("dto").SaleOrderDetails) }, SetDtoForSnDraft: function (data, voucherTypeCode, gridName, detaiFieldName) { var voucherTypeCode = "SA03"; this.base(data, voucherTypeCode, this.grid.name, "SaleOrderDetails") }, OnEnterRowHandler: function (param) {
        var ri = param.rowIndex; var rowIsClose = this.grid.getCellValue(ri, "IsClose") == "true"; var isHaveOrigEarnestMoney = false; if (this.GetFieldValue("OrigEarnestMoney") !=
            null && this.GetFieldValue("OrigEarnestMoney") != "" && this.GetFieldValue("OrigEarnestMoney") != "0") isHaveOrigEarnestMoney = true; var monthClose = this.GetIsMonthClose(this.GetFieldValue("VoucherDate")) && isHaveOrigEarnestMoney; var executed = this.OnEnterRowHandler_GetExecute(param); if (this.DeliveryByCurrentVoucher) {
                var gcs = this.grid.Columns; for (var i = 0; i < gcs.length; i++) {
                    var gc = gcs[i]; if (gc && gc.fieldName) if (gc.fieldName.toLowerCase().indexOf("priuserdefdecm") >= 0 || gc.fieldName.toLowerCase().indexOf("pubuserdefdecm") >=
                        0) if (rowIsClose) this.setCellEnable(this.grid, ri, gc.fieldName, false); else if (this.VoucherState == "Edit" && this.IsChanged && monthClose) this.setCellEnable(this.grid, ri, gc.fieldName, false); else this.setCellEnable(this.grid, ri, gc.fieldName, true); else if (gc.fieldName.toLowerCase().indexOf("priuserdefnvc") >= 0 || gc.fieldName.toLowerCase().indexOf("pubuserdefnvc") >= 0) if (rowIsClose) this.setCellEnable(this.grid, ri, gc.fieldName, false); else this.setCellEnable(this.grid, ri, gc.fieldName, true); else this.grid.enableCell(ri,
                            gc.fieldName, false, true, true)
                } return
            } if (this.voucher.getFieldValue("DirectCallSource") == "51798,04") return; var detailFields = "InventoryBarCode,Project,PartnerInventoryName,PartnerInventoryCode,Warehouse,Inventory,Inventory_Code,Unit,UnitExchangeRate,Unit2,DeliveryDate,Bom,Quantity,Quantity2,DetailMemo,Retailprice"; if (!(this.Action && this.Action == "Change")) if (this.Voucher.prop("iseditinwfing") != "1") if (this.grid.getColReadOnly("IsPresent") != true) detailFields += ",IsPresent";
        var priceFields = "OrigPrice,DiscountRate,OrigDiscountPrice,TaxRate,OrigTaxPrice,OrigDiscountAmount,OrigTax,OrigTaxAmount,OrigDiscount";
        var userdefnvcFields = "priuserdefnvc,pubuserdefnvc"; var userdefdecmFields = "priuserdefdecm,pubuserdefdecm"; var freeItem = "freeitem0,freeitem1,freeitem2,freeitem3,freeitem4,freeitem5,freeitem6,freeitem7,freeitem8,freeitem9"; if (rowIsClose) { this.setCellEnable(this.grid, ri, detailFields + "," + priceFields + "," + userdefnvcFields + "," + userdefdecmFields, false); this.setCellEnable(this.grid, ri, freeItem, false); this.SetGridStateForLineCloseOrOpenCommon(); return } if (this.VoucherState == "Edit" && this.IsChanged) if (executed ||
            monthClose) {
            this.base(param); this.setCellEnable(this.grid, ri, detailFields, false); this.setCellEnable(this.grid, ri, freeItem, false); this.setCellEnable(this.grid, ri, userdefnvcFields, true); if (monthClose) this.setCellEnable(this.grid, ri, priceFields + "," + userdefdecmFields, false); else this.setCellEnable(this.grid, ri, priceFields + "," + userdefdecmFields, true); this.setCellEnable(this.grid, ri, "DeliveryDate", true); this.setCellEnable(this.grid, ri, "DetailMemo", true); if (monthClose) {
                if (!executed) {
                    this.setCellEnable(this.grid,
                        ri, "Project,Warehouse,Bom", true); this.SetGridStateForLineCloseOrOpenCommon()
                } return
            } var isPromotionPresent = this.IsPromotionPresent(param); if (!isPromotionPresent) this.setCellEnable(this.grid, ri, "Quantity", true); if (!this.Issingleunit(ri) && !isPromotionPresent) this.setCellEnable(this.grid, ri, "Quantity2", true); this.SetGridStateForLineCloseOrOpenCommon(); return
        } else this.setCellEnable(this.grid, ri, detailFields + "," + priceFields + "," + userdefnvcFields + "," + userdefdecmFields, true, true); if (this.VoucherState == "Edit" &&
            !this.canClose) this.setCellEnable(this.grid, ri, detailFields + "," + priceFields + "," + userdefnvcFields + "," + userdefdecmFields, true, true); if (this.HasAuditProcess.toLowerCase() != "true" && !this.IsChanged) if (!executed) this.setCellEnable(this.grid, ri, detailFields + "," + priceFields + "," + "," + userdefnvcFields + "," + userdefdecmFields, true, true); else this.setCellEnable(this.grid, ri, detailFields + "," + priceFields + "," + "," + userdefnvcFields + "," + userdefdecmFields, false, true); this.base(param); this.SetGridStateForLineCloseOrOpenCommon();
        var busiTypeCode = this.GetBusiTypeCode(); this.SetFieldsStateForSn(this.grid, param.rowIndex, busiTypeCode == "15", null)
    }, OnEnterRowHandler_GetExecute: function (param) {
        var grid = this.grid; var rowIndex = param.rowIndex;
        var ExchangeRate = this.GetFieldValue("ExchangeRate");

        var w5 = grid.getCellValue(rowIndex, "OrigPrice");//报价
        var w6 = grid.getCellValue(rowIndex, "DiscountRate");//折扣
        if (w5 != "" && w5 != null && w5 != "undefined") {
            var w1 = grid.getCellValue(rowIndex, "TaxRate");//税率
            //var hs = grid.getCellValue(rowIndex, "OrigTaxPrice");
            var w3 = grid.getCellValue(rowIndex, "freeitem0");
            var w4 = grid.getCellValue(rowIndex, "Quantity");//数量
            var hs = (w5 * w6).toFixed(2);
            var whs = (hs / (1 + w1 * 1)).toFixed(5);
            var whs2 = hs / (1 + w1 * 1);
            grid.setCellValue(rowIndex, "OrigDiscountPrice", whs);//单价
            grid.setCellValue(rowIndex, "OrigTaxPrice", hs);//含税单价
            grid.setCellValue(rowIndex, "OrigDiscountAmount", (whs2 * w4).toFixed(5));
            grid.setCellValue(rowIndex, "OrigTaxAmount", (hs * w4).toFixed(5));
            grid.setCellValue(rowIndex, "OrigTax", (((hs * w4).toFixed(5)) - (whs2 * w4).toFixed(5)).toFixed(5));
            grid.setCellValue(rowIndex, "TaxPrice", (hs * ExchangeRate).toFixed(5));//本币含税单价
            grid.setCellValue(rowIndex, "DiscountPrice", (whs2 * ExchangeRate).toFixed(5));//本币单价
            grid.setCellValue(rowIndex, "DiscountAmount", (whs2 * w4 * ExchangeRate).toFixed(5));//本币含税金额
            grid.setCellValue(rowIndex, "TaxAmount", (hs * w4 * ExchangeRate).toFixed(5));//本币金额
            grid.setCellValue(rowIndex, "Tax", (((hs * w4 * ExchangeRate).toFixed(5)) - ((whs2 * w4 * ExchangeRate).toFixed(5))).toFixed(5));//本币税额

            DeliveryDate
            DiscountPrice
            OrigDiscountPrice
            OrigTax
            OrigTaxPrice
            Tax
            TaxPrice
            TaxRate
        } else {
            if (this.GetFieldID("Customer") != null) {
                //Inventory_priuserdefnvc6 型号 Inventory_priuserdefnvc7 价格类型 Inventory_priuserdefdecm1 齿数 Inventory_priuserdefdecm2 型号单价
                if ("column" in param && param.column.columnName == "Inventory") {
                    if ((this.GetCellID(rowIndex, "Inventory") != null) && (this.GetFieldID("Customer") != null) && (grid.getCellValue(rowIndex, "Inventory_priuserdefnvc6") != null) && (grid.getCellValue(rowIndex, "Inventory_priuserdefnvc7") != null)) {
                        //获取型号单价
                        $.ajax({
                            url: "/sx/ajax/GetPrice.aspx",
                            dataType: "json",
                            data: { customerID: this.GetFieldID("Customer"), inventoryID: this.GetCellID(rowIndex, "Inventory"), spec: grid.getCellValue(rowIndex, "Inventory_priuserdefnvc6"), pricetype:grid.getCellValue(rowIndex, "Inventory_priuserdefnvc7")},
                            contentType: "application/jsonp;charset=utf-8",
                            type: "get",
                            success: function (data) {
                                if (data.code == "0") {
                                    var xhprice = data.data;
                                    if (xhprice != null) {
                                        console.log("Inventory");
                                        var w1 = grid.getCellValue(rowIndex, "TaxRate");//税率
                                        var w2 = grid.getCellValue(rowIndex, "Inventory_priuserdefdecm1");//齿数
                                        var w3 = grid.getCellValue(rowIndex, "freeitem0");//宽度
                                        var w4 = grid.getCellValue(rowIndex, "Quantity");//数量
                                        //型号单价*齿数*实际宽度*数量/1000=该销售订单单行含税价格
                                        console.log("xhprice", xhprice);
                                        //var hs = (xhprice * w2 * w3 / 1000).toFixed(2);
                                        //grid.setCellValue(rowIndex, "pubuserdefdecm1", xhprice);//型号单价
                                        //grid.setCellValue(rowIndex, "OrigDiscountPrice", (hs / (1 + w1 * 1)).toFixed(5));//单价
                                        //grid.setCellValue(rowIndex, "OrigTaxPrice", hs);//含税单价
                                        //grid.setCellValue(rowIndex, "OrigDiscountAmount", (hs * w4 / (1 + w1 * 1)).toFixed(5));
                                        //grid.setCellValue(rowIndex, "OrigTaxAmount", (hs * w4).toFixed(5));
                                        //grid.setCellValue(rowIndex, "OrigTax", ((hs * w4) - (hs * w4 / (1 + w1 * 1))).toFixed(5));

                                        //grid.setCellValue(rowIndex, "TaxPrice", (hs * ExchangeRate).toFixed(5));//本币含税单价
                                        //grid.setCellValue(rowIndex, "DiscountPrice", (hs * ExchangeRate / (1 + w1 * 1)).toFixed(5));//本币单价
                                        //grid.setCellValue(rowIndex, "DiscountAmount", (hs * w4 * ExchangeRate / (1 + w1 * 1)).toFixed(5));//本币含税金额
                                        //grid.setCellValue(rowIndex, "TaxAmount", (hs * w4 * ExchangeRate).toFixed(5));//本币金额
                                        //grid.setCellValue(rowIndex, "Tax", ((hs * w4 * ExchangeRate) - (hs * w4 * ExchangeRate / (1 + w1 * 1))).toFixed(5));//本币税额

                                        var hs = (xhprice * w2 * w3 / 1000).toFixed(2);
                                        var whs = (hs / (1 + w1 * 1)).toFixed(5);
                                        var whs2 = hs / (1 + w1 * 1);
                                        grid.setCellValue(rowIndex, "pubuserdefdecm1", xhprice);//型号单价
                                        grid.setCellValue(rowIndex, "OrigDiscountPrice", whs);//单价
                                        grid.setCellValue(rowIndex, "OrigTaxPrice", hs);//含税单价
                                        grid.setCellValue(rowIndex, "OrigDiscountAmount", (whs2 * w4).toFixed(5));
                                        grid.setCellValue(rowIndex, "OrigTaxAmount", (hs * w4).toFixed(5));
                                        grid.setCellValue(rowIndex, "OrigTax", (((hs * w4).toFixed(5)) - ((whs2 * w4).toFixed(5))).toFixed(5));

                                        grid.setCellValue(rowIndex, "TaxPrice", (hs * ExchangeRate).toFixed(5));//本币含税单价
                                        grid.setCellValue(rowIndex, "DiscountPrice", (whs2 * ExchangeRate).toFixed(5));//本币单价
                                        grid.setCellValue(rowIndex, "DiscountAmount", (whs2 * w4 * ExchangeRate).toFixed(5));//本币含税金额
                                        grid.setCellValue(rowIndex, "TaxAmount", (hs * w4 * ExchangeRate).toFixed(5));//本币金额
                                        grid.setCellValue(rowIndex, "Tax", (((hs * w4 * ExchangeRate).toFixed(5)) - ((whs2 * w4 * ExchangeRate).toFixed(5))).toFixed(5));//本币税额

                                    }
                                } else {
                                    alert("型号单价获取失败");
                                }
                            }
                        });
                    }
                }
                else if ("column" in param && param.column.columnName == "freeitem0") {
                    if (this.GetCellID(rowIndex, "Inventory") == null || this.GetCellID(rowIndex, "Inventory") == "") {
                        alert("请先选择存货");
                    } else {
                        var value = grid.getCellValue(rowIndex, "freeitem0");
                        var isnumber = false;
                        if (value === undefined || value === null || value === '') {
                            isnumber = false
                        } else {
                            if (typeof (value) === 'string') {
                                //正整数
                                var reNumber = /^\d+$/
                                //负整数
                                var reNeNumber = /^-\d+$/
                                //正实数
                                var reRealNumber1 = /^[1-9]\d*[.]\d+$/  //非零开头
                                var reRealNumber2 = /^0[.]\d+$/ //零开头
                                //负实数
                                var reNeRealNumber1 = /^-[1-9]\d*[.]\d+$/  //非零开头
                                var reNeRealNumber2 = /^-0[.]\d+$/ //零开头

                                if (reNumber.test(value) || reNeNumber.test(value)
                                    || reRealNumber1.test(value) || reRealNumber2.test(value)
                                    || reNeRealNumber1.test(value) || reNeRealNumber2.test(value)) {
                                    isnumber = true
                                }
                                else {
                                    isnumber = false
                                }
                            }
                            else if (typeof (value) === 'number') {
                                isnumber = true
                            }
                            else {
                                isnumber = false
                            }
                        }


                        if (isnumber) {
                            //填写实际宽度的时候在计算一遍价格 freeitem0
                            if ((this.GetCellID(rowIndex, "Inventory") != null) && (this.GetFieldID("Customer") != null) && (grid.getCellValue(rowIndex, "Inventory_priuserdefnvc6") != null) && (grid.getCellValue(rowIndex, "Inventory_priuserdefnvc7") != null)) {
                                //获取型号单价
                                $.ajax({
                                    url: "/sx/ajax/GetPrice.aspx",
                                    dataType: "json",
                                    data: { customerID: this.GetFieldID("Customer"), inventoryID: this.GetCellID(rowIndex, "Inventory"), spec: grid.getCellValue(rowIndex, "Inventory_priuserdefnvc6"), pricetype: grid.getCellValue(rowIndex, "Inventory_priuserdefnvc7") },
                                    contentType: "application/jsonp;charset=utf-8",
                                    type: "get",
                                    success: function (data) {
                                        if (data.code == "0") {
                                            var xhprice = data.data;
                                            if (xhprice != null) {
                                                console.log("freeitem0");
                                                var w1 = grid.getCellValue(rowIndex, "TaxRate");//税率
                                                var w2 = grid.getCellValue(rowIndex, "Inventory_priuserdefdecm1");//齿数
                                                var w3 = grid.getCellValue(rowIndex, "freeitem0");//宽度
                                                var w4 = grid.getCellValue(rowIndex, "Quantity");//数量
                                                //型号单价*齿数*实际宽度*数量/1000=该销售订单单行含税价格
                                                var hs = (xhprice * w2 * w3 / 1000).toFixed(2);
                                                var whs = (hs / (1 + w1 * 1)).toFixed(5);
                                                var whs2 = hs / (1 + w1 * 1);
                                                grid.setCellValue(rowIndex, "pubuserdefdecm1", xhprice);//型号单价
                                                grid.setCellValue(rowIndex, "OrigDiscountPrice", whs);//单价
                                                grid.setCellValue(rowIndex, "OrigTaxPrice", hs);//含税单价
                                                grid.setCellValue(rowIndex, "OrigDiscountAmount", (whs2 * w4).toFixed(5));
                                                grid.setCellValue(rowIndex, "OrigTaxAmount", (hs * w4).toFixed(5));
                                                grid.setCellValue(rowIndex, "OrigTax", (((hs * w4).toFixed(5)) - ((whs2 * w4).toFixed(5))).toFixed(5));

                                                grid.setCellValue(rowIndex, "TaxPrice", (hs * ExchangeRate).toFixed(5));//本币含税单价
                                                grid.setCellValue(rowIndex, "DiscountPrice", (whs2 * ExchangeRate).toFixed(5));//本币单价
                                                grid.setCellValue(rowIndex, "DiscountAmount", (whs2 * w4 * ExchangeRate).toFixed(5));//本币含税金额
                                                grid.setCellValue(rowIndex, "TaxAmount", (hs * w4 * ExchangeRate).toFixed(5));//本币金额
                                                grid.setCellValue(rowIndex, "Tax", (((hs * w4 * ExchangeRate).toFixed(5)) - ((whs2 * w4 * ExchangeRate).toFixed(5))).toFixed(5));//本币税额


                                            }
                                        } else {
                                            alert("型号单价获取失败");
                                        }
                                    }
                                });
                            }
                        } else {
                            grid.setCellValue(rowIndex, "freeitem0", "");
                            alert("宽度需要为数字类型，请重新填写");
                        }
                    }
                }
                else if ("column" in param && param.column.columnName == "Quantity") {
                    //var w3 = grid.getCellValue(rowIndex, "freeitem0");//宽度
                    //var w4 = grid.getCellValue(rowIndex, "Quantity");//数量
                    //grid.setCellValue(rowIndex, "priuserdefdecm1", w3 * w4);//实际总宽度
                    if (this.GetCellID(rowIndex, "Inventory") != null && this.GetCellID(rowIndex, "Inventory") != "") {
                        $.ajax({
                            url: "/sx/ajax/GetPrice.aspx",
                            dataType: "json",
                            data: { customerID: this.GetFieldID("Customer"), inventoryID: this.GetCellID(rowIndex, "Inventory"), spec: grid.getCellValue(rowIndex, "Inventory_priuserdefnvc6"), pricetype: grid.getCellValue(rowIndex, "Inventory_priuserdefnvc7") },
                            contentType: "application/jsonp;charset=utf-8",
                            type: "get",
                            success: function (data) {
                                if (data.code == "0") {
                                    var xhprice = data.data;
                                    if (xhprice != null) {
                                        console.log("Quantity");
                                        var w1 = grid.getCellValue(rowIndex, "TaxRate");//税率
                                        var w2 = grid.getCellValue(rowIndex, "Inventory_priuserdefdecm1");//齿数
                                        var w3 = grid.getCellValue(rowIndex, "freeitem0");//宽度
                                        var w4 = grid.getCellValue(rowIndex, "Quantity");//数量
                                        //型号单价*齿数*实际宽度*数量/1000=该销售订单单行含税价格
                                        var hs = (xhprice * w2 * w3 / 1000).toFixed(2);
                                        var whs = (hs / (1 + w1 * 1)).toFixed(5);
                                        var whs2 = hs / (1 + w1 * 1);
                                        grid.setCellValue(rowIndex, "pubuserdefdecm1", xhprice);//型号单价
                                        grid.setCellValue(rowIndex, "OrigDiscountPrice", whs);//单价
                                        grid.setCellValue(rowIndex, "OrigTaxPrice", hs);//含税单价
                                        grid.setCellValue(rowIndex, "OrigDiscountAmount", (whs2 * w4).toFixed(5));
                                        grid.setCellValue(rowIndex, "OrigTaxAmount", (hs * w4).toFixed(5));
                                        grid.setCellValue(rowIndex, "OrigTax", (((hs * w4).toFixed(5)) - ((whs2 * w4).toFixed(5))).toFixed(5));

                                        grid.setCellValue(rowIndex, "TaxPrice", (hs * ExchangeRate).toFixed(5));//本币含税单价
                                        grid.setCellValue(rowIndex, "DiscountPrice", (whs2 * ExchangeRate).toFixed(5));//本币单价
                                        grid.setCellValue(rowIndex, "DiscountAmount", (whs2 * w4 * ExchangeRate).toFixed(5));//本币含税金额
                                        grid.setCellValue(rowIndex, "TaxAmount", (hs * w4 * ExchangeRate).toFixed(5));//本币金额
                                        grid.setCellValue(rowIndex, "Tax", (((hs * w4 * ExchangeRate).toFixed(5)) - ((whs2 * w4 * ExchangeRate).toFixed(5))).toFixed(5));//本币税额


                                    }
                                } else {
                                    alert("型号单价获取失败");
                                }


                            }
                        });

                    }
                }
                else {
                    if (param.State == "EMPTY") {
                        if (this.GetCellID(rowIndex, "Inventory") != null && this.GetCellID(rowIndex, "Inventory") != "") {
                            $.ajax({
                                url: "/sx/ajax/GetPrice.aspx",
                                dataType: "json",
                                data: { customerID: this.GetFieldID("Customer"), inventoryID: this.GetCellID(rowIndex, "Inventory"), spec: grid.getCellValue(rowIndex, "Inventory_priuserdefnvc6"), pricetype: grid.getCellValue(rowIndex, "Inventory_priuserdefnvc7") },
                                contentType: "application/jsonp;charset=utf-8",
                                type: "get",
                                success: function (data) {
                                    if (data.code == "0") {
                                        var xhprice = data.data;
                                        if (xhprice != null) {
                                            console.log("Quantity");
                                            var w1 = grid.getCellValue(rowIndex, "TaxRate");//税率
                                            var w2 = grid.getCellValue(rowIndex, "Inventory_priuserdefdecm1");//齿数
                                            var w3 = grid.getCellValue(rowIndex, "freeitem0");//宽度
                                            var w4 = grid.getCellValue(rowIndex, "Quantity");//数量
                                            ////型号单价*齿数*实际宽度*数量/1000=该销售订单单行含税价格
                                            //grid.setCellValue(rowIndex, "priuserdefdecm1", w3 * w4);//实际总宽度
                                            var hs = (xhprice * w2 * w3 / 1000).toFixed(2);
                                            var whs = (hs / (1 + w1 * 1)).toFixed(5);
                                            var whs2 = hs / (1 + w1 * 1);
                                            grid.setCellValue(rowIndex, "pubuserdefdecm1", xhprice);//型号单价
                                            grid.setCellValue(rowIndex, "OrigDiscountPrice", whs);//单价
                                            grid.setCellValue(rowIndex, "OrigTaxPrice", hs);//含税单价
                                            grid.setCellValue(rowIndex, "OrigDiscountAmount", (whs2 * w4).toFixed(5));
                                            grid.setCellValue(rowIndex, "OrigTaxAmount", (hs * w4).toFixed(5));
                                            grid.setCellValue(rowIndex, "OrigTax", (((hs * w4).toFixed(5)) - ((whs2 * w4).toFixed(5))).toFixed(5));

                                            grid.setCellValue(rowIndex, "TaxPrice", (hs * ExchangeRate).toFixed(5));//本币含税单价
                                            grid.setCellValue(rowIndex, "DiscountPrice", (whs2 * ExchangeRate).toFixed(5));//本币单价
                                            grid.setCellValue(rowIndex, "DiscountAmount", (whs2 * w4 * ExchangeRate).toFixed(5));//本币含税金额
                                            grid.setCellValue(rowIndex, "TaxAmount", (hs * w4 * ExchangeRate).toFixed(5));//本币金额
                                            grid.setCellValue(rowIndex, "Tax", (((hs * w4 * ExchangeRate).toFixed(5)) - ((whs2 * w4 * ExchangeRate).toFixed(5))).toFixed(5));//本币税额
                                        }
                                    }
                                    else {
                                        alert("型号单价获取失败");
                                    }
                                }
                            });

                        }
                    }
                    else {

                        var w1 = grid.getCellValue(rowIndex, "TaxRate");//税率
                        var hs = grid.getCellValue(rowIndex, "OrigTaxPrice");
                        var w3 = grid.getCellValue(rowIndex, "freeitem0");
                        var w4 = grid.getCellValue(rowIndex, "Quantity");//数量
                        var whs = (hs / (1 + w1 * 1)).toFixed(5);
                        var whs2 = hs / (1 + w1 * 1);
                        grid.setCellValue(rowIndex, "OrigDiscountPrice", whs);//单价
                        //grid.setCellValue(rowIndex, "OrigTaxPrice", hs);//含税单价
                        grid.setCellValue(rowIndex, "OrigDiscountAmount", (whs2 * w4).toFixed(5));
                        grid.setCellValue(rowIndex, "OrigTaxAmount", (hs * w4).toFixed(5));
                        grid.setCellValue(rowIndex, "OrigTax", (((hs * w4).toFixed(5)) - (whs2 * w4).toFixed(5)).toFixed(5));
                        grid.setCellValue(rowIndex, "TaxPrice", (hs * ExchangeRate).toFixed(5));//本币含税单价
                        grid.setCellValue(rowIndex, "DiscountPrice", (whs2 * ExchangeRate).toFixed(5));//本币单价
                        grid.setCellValue(rowIndex, "DiscountAmount", (whs2 * w4 * ExchangeRate).toFixed(5));//本币含税金额
                        grid.setCellValue(rowIndex, "TaxAmount", (hs * w4 * ExchangeRate).toFixed(5));//本币金额
                        grid.setCellValue(rowIndex, "Tax", (((hs * w4 * ExchangeRate).toFixed(5)) - ((whs2 * w4 * ExchangeRate).toFixed(5))).toFixed(5));//本币税额
                    }
                }

            } else {
                alert("请先选择客户，否则将无法带出型号价格");
            }
        }
        




        if (rowIndex < 0) return false;
        var rowDto = this.grid.getDTOByRowIndex(rowIndex);
        var hasPRA = false; var hasMRP = false;
        var manufactureQuantity = grid.getCellValue(rowIndex, "ManufactureQuantity") == "" ? 0 : grid.getCellValue(rowIndex, "ManufactureQuantity");
        var manufactureQuantity2 = grid.getCellValue(rowIndex, "ManufactureQuantity2") == "" ? 0 : grid.getCellValue(rowIndex, "ManufactureQuantity2");
        var distributionQuantity = grid.getCellValue(rowIndex, "DistributionQuantity") == "" ? 0 : grid.getCellValue(rowIndex, "DistributionQuantity");
        var distributionQuantity2 = grid.getCellValue(rowIndex, "DistributionQuantity2") == "" ? 0 : grid.getCellValue(rowIndex, "DistributionQuantity2");
        hasPRA = this.GetCellValue(rowIndex, "HasPRA") == "true" ? true : false; hasMRP = this.GetCellValue(rowIndex, "HasMRP") == "true" ? true : false;
        if (hasPRA || hasMRP || parseFloat(manufactureQuantity) + parseFloat(distributionQuantity) + parseFloat(manufactureQuantity2) + parseFloat(distributionQuantity2) > 0) executed = true;
        else if (rowDto == null || rowDto != null && (rowDto.ID == null || rowDto.ID == "")) executed = false; else executed = TAjax.GetExecutedQuantityBysource(rowDto.ID).value;
        return executed
    }, OnRowDeletingHandler: function (param) {
        var grid = this.grid; var rowIndex = param.rowIndex; var executed = false; var hasPRA = false; var hasMRP = false; var rowDto = this.grid.getDTOByRowIndex(param.rowIndex); hasPRA = this.GetCellValue(rowIndex,
            "HasPRA") == "true" ? true : false; hasMRP = this.GetCellValue(rowIndex, "HasMRP") == "true" ? true : false; if (hasPRA || hasMRP) executed = true; else executed = TAjax.GetExecutedQuantityBysource(rowDto.ID).value; if (executed) { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_SaleOrderEdit_009"), null, null); param.ev.cancel = true } else this.base(param)
    }, GetCustomerInventoryCode: function (pram) {
        this.base(pram); this.setCustomerInventoryCodeCellState(pram.grid, pram.rowIndex); this.setCustomerInventoryNameCellState(pram.grid,
            pram.rowIndex)
    }, setCustomerInventoryCodeCellState: function (grid, rowIndex) { var fieldName = "PartnerInventoryCode"; if (!this.setGridCelState(grid, rowIndex, fieldName)) return; var customer = this.voucher.getFieldValue("Customer"); if (customer == null || customer == "") { SCMSetControlValue(this.grid, "Row", rowIndex); grid.enableCell(fieldName, false) } }, GetBusiTypeCode: function () { return this.GetFieldValue("BusinessType").Code }, setCustomerInventoryNameCellState: function (grid, rowIndex) {
        var fieldName = "PartnerInventoryName";
        if (!this.setGridCelState(grid, rowIndex, fieldName)) return; var customer = this.voucher.getFieldValue("Customer"); if (customer == null || customer == "") SCMSetControlValue(this.grid, "Row", rowIndex)
    }, setGridCelState: function (grid, rowIndex, fieldName) {
        var isNoModify = this.GetCellValue(rowIndex, "IsNoModify", grid); if (typeof isNoModify != "undefined" && isNoModify != null) {
            var isNoModifyItem = isNoModify.split(","); for (var i = 0; i < isNoModifyItem.length; i++)if (isNoModifyItem[i] == fieldName) {
                SCMSetControlValue(grid, "Row", rowIndex);
                grid.enableCell(fieldName, false); return false
            }
        } return true
    }, SaleDeliveryExecuting: function (opt) { var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({ RelationName: "SA04_associate", SourceVoucherType: "SA03", SourceVoucherID: SCMGetControlValue(this.voucher, "DtoID"), RelationPosition: 1, sysId: "SA", mId: "SA04", cId: "SA04_associate" }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationSaleDelivery"), "SA03") }, SaleOutboundOrderExecuting: function (opt) {
        var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({
            RelationName: "ST1021_associate",
            SourceVoucherType: "SA03", SourceVoucherID: SCMGetControlValue(this.voucher, "DtoID"), RelationPosition: 1, sysId: "ST", mId: "ST1021"
        }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationSaleDispatch"), "SA03")
    }, ReceiveOrderAssociation: function (opt) {
        var voucherDate = this.GetFieldValue("VoucherDate"); if (this.StringToDate(voucherDate) < this.StringToDate(sdContext.StartDate)) {
            var canAssociation = TAjax.GetCanAssociation(SCMGetControlValue(this.voucher, "DtoID").toString()).value; if (!canAssociation) {
                $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP",
                    "Warning"), $T.Locale.Get("SCM", "ClientTip_carryAssociationError_Common", "预收款单"), null, null); return
            }
        } var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({ sysId: "ARAP", mId: "ARAP00", pId: "voucherTrackingView", RelationName: "ARAP00_associate", relationPosition: 2, SourceVoucherType: this.Code, SourceVoucherID: SCMGetControlValue(this.voucher, "DtoID") }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationARAP01"), "ARAP01")
    }, PurchaseExecuting: function (opt) {
        var url = "BAPView/VoucherTracking.aspx"; url =
            url.toURL({ RelationName: "PU02_associate", SourceVoucherType: "SA03", SourceVoucherID: SCMGetControlValue(this.voucher, "DtoID"), RelationPosition: 1, sysId: "PU", mId: "PU02", cId: "PU02_associate" }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationPurchaseOrder"), "SA03")
    }, TransAssociation: function () {
        var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({
            RelationName: "RelationName", SourceVoucherType: "SA03", SourceVoucherID: SCMGetControlValue(this.voucher, "DtoID"), RelationPosition: 1, sysId: "ST", mId: "ST1031",
            cId: "ST1031_associate"
        }); $T.OpenTab(url, "调拨情况", "SA03")
    }, SaleQuotationExecuting: function (opt) { var sourceVoucherID = SCMGetControlValue(this.voucher, "DtoID"); var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({ SourceVoucherType: "SA03", RelationName: "SA01_associate", SourceVoucherID: sourceVoucherID, RelationPosition: 3, sysId: "SA", mId: "SA01", cId: "SA01_associate" }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationSaleQuotation"), "SA03") }, PurchaseRequisitionAssociation: function (opt) {
        var sourceVoucherID =
            SCMGetControlValue(this.voucher, "DtoID"); var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({ SourceVoucherType: "SA03", RelationName: "PU01_associate", SourceVoucherID: sourceVoucherID, RelationPosition: 1, sysId: "PU", mId: "PU01", cId: "PU01_associate" }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationPurchaseRequisition"), "SA03")
    }, PraVoucherAssociation: function (opt) {
        var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({
            RelationName: "mp2810_associate1", SourceVoucherType: "SA03", SourceVoucherID: SCMGetControlValue(this.voucher,
                "DtoID"), RelationPosition: 1, sysId: "mp", mId: "mp2810", cId: "mp2810_associate1"
        }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationPraVoucher"), "SA03")
    }, AssociationMRP: function (opt) {
        var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({ RelationName: "MRP05_associate1", SourceVoucherType: "SA03", SourceVoucherID: SCMGetControlValue(this.voucher, "DtoID"), RelationPosition: 1, sysId: "MRP", mId: "MRP05", cId: "MRP05_associate1" }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationMRPVoucher"),
            "SA03"); return false
    }, ManufactureOrderAssociation: function (opt) { var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({ RelationName: "mp05_associate1", SourceVoucherType: "SA03", SourceVoucherID: SCMGetControlValue(this.voucher, "DtoID"), RelationPosition: 1, sysId: "mp", mId: "mp05" }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationManufactureOrder"), "SA03") }, OutSourceAssociation: function (opt) {
        var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({
            RelationName: "OM05_associate1", cId: "OM05_associate1",
            SourceVoucherType: "SA03", SourceVoucherID: SCMGetControlValue(this.voucher, "DtoID"), RelationPosition: 1, sysId: "OM", mId: "OM05"
        }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationOutSourceOrder"), "SA03")
    }, DistributionAssociation: function (opt) {
        var url = "BAPView/VoucherTracking.aspx"; url = url.toURL({ cId: "DI20_associate_5", SourceVoucherType: "SA03", SourceVoucherID: SCMGetControlValue(this.voucher, "DtoID"), RelationPosition: 1, sysId: "DI", mId: "DI20" }); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_AssociationDistribution"),
            "SA03")
    }, LMTraceAssociation: function () {
        var logisticsStatusCode = this.GetLogisticsStatusCode(); var transDocNoVal = this.GetFieldValue("TransDocNo"); if (transDocNoVal && transDocNoVal.length > 0 && (logisticsStatusCode == "01" || logisticsStatusCode == "02")) { var url = "LM/LMTrace/LMTrace.aspx?islink=1&idvouchertype=43&id=" + SCMGetControlValue(this.voucher, "DtoID"); window.showModalDialog(url, self, "dialogWidth:900px;dialogHeight:520px;center:yes;resizable:yes;help:yes", function (ret) { }) } else {
            $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP",
                "Warning"), "您好，仅物流状态为已发货和已签收的单据且有运单号，才可联查物流跟踪", null, null); return false
        }
    }, Pre_Close: function (exec) {
        var tasks = []; var businessType = this.GetFieldValue("BusinessType"); if (businessType.Code == "16") { tasks.push(this.GetCustomerCreditControlTask()); tasks.push(this.GetSalesmanCreditControlTask()); tasks.push(Ufida.T.UA.Client.Tasks.StockControlTask) } this.TaskManager.Init({
            Initialize: function () {
                this.postData.Add("isAuditProcess", sdContext.IsNeedAudit); this.postData.Add("operation", "Close"); this.postData.Add("editState",
                    SCMGetControlValue($T.Get("WebVoucher1"), "EditState"))
            }, Tasks: tasks
        }); return true
    }, Close: function () { var data = this.DtoData(false); data.Get("dto").setFieldValue("Status", DTOStatusEnum.Update); var idData = this.IdData(); data.Add("ID", idData.Get("ID")); data.Add("Ts", idData.Get("Ts")); return this.CommonAction({ Action: "Close", Data: data, PreAction: this.Pre_Close }) }, Pre_Delete: function (exec) {
        var mustCheck = false; if (this.toolbar.FindItemByValue("Collaborate") && this.HasAuditProcess.toLowerCase() == "false") mustCheck =
            true; var tasks = []; if (!this.CheckCollaborateData(tasks, mustCheck, false)) return false; var businessType = this.GetFieldValue("BusinessType"); if (!sdContext.IsBeforeSystemInuse && businessType.Code == "16") tasks.push(Ufida.T.UA.Client.Tasks.StockControlTask); tasks.push(this.SaleOrderInstallmentPlanDeleteTask()); this.TaskManager.Init({
                Initialize: function () {
                    this.postData.Add("isAuditProcess", sdContext.IsNeedAudit); this.postData.Add("operation", "Delete"); this.postData.Add("editState", SCMGetControlValue($T.Get("WebVoucher1"),
                        "EditState"))
                }, Tasks: tasks
            }); return true
    }, ControlCloseDetail: function (tasks) {
        window["$T.Instance"].grid.delAllEmptyRow(false); var hasCloseDetail = false; var length = this.grid.getDtoList().length; if (length > 0) for (var index = 0; index < length; index++)if (this.grid.getDTOByRowIndex(index) != null) if (this.grid.getCellValue(index, "IsClose") == "true") { hasCloseDetail = true; break } if (hasCloseDetail) {
            tasks.push(this.GetCloseDetailControlTask($T.Locale.Get("SA", "UnAudit_HasCloseDetail"))); this.TaskManager.Init({
                Initialize: function () { },
                Tasks: tasks
            })
        }
    }, GetCloseDetailControlTask: function (message) { return { Name: "CloseDetailControl", TaskType: Ufida.T.BAP.Client.TaskType.ClientConfirm, Confirm: { Message: message, Condition: function () { return true } } } }, Pre_Audit: function () {
        var tasks = []; this.ControlMoneyValdite(tasks, "Audit"); if (!sdContext.IsBeforeSystemInuse) { if (!this.IsLowestSalePriceControlBySave) tasks.push(this.GetLowPriceControlTask()); if (!this.IsQuantityControlBySave) tasks.push(Ufida.T.UA.Client.Tasks.StockControlTask) } var businessType = this.GetFieldValue("BusinessType");
        if (!this.IsCreditControlBySave && businessType.Code == "15") { tasks.push(this.GetCustomerCreditControlTask()); tasks.push(this.GetSalesmanCreditControlTask()) } this.TaskManager.Init({ Initialize: function () { this.postData.Add("isAuditProcess", sdContext.IsNeedAudit); this.postData.Add("operation", "Audit"); this.postData.Add("editState", SCMGetControlValue($T.Get("WebVoucher1"), "EditState")) }, Tasks: tasks }); return true
    }, Pre_Save: function (orperatType) {
        var mustCheck = false; if (this.toolbar.FindItemByValue("Collaborate") &&
            this.HasAuditProcess.toLowerCase() == "false" && !this.IsChanged) mustCheck = true; var tasks = []; tasks.push(this.SaleOrderCheckOtherExceptionTask()); tasks.push(this.SaleOrderPMProjectValidateTask()); if (!this.CheckCollaborateData(tasks, mustCheck, false)) return false; this.ControlMoneyValdite(tasks, "Save"); var voucherDate = this.GetFieldValue("VoucherDate"); if (this.StringToDate(voucherDate) >= this.StringToDate(sdContext.StartDate)) tasks.push(this.GetTotalTaxAmountValidateTask()); if (this.IsLowestSalePriceControlBySave ||
                !sdContext.IsNeedAudit || this.canClose) tasks.push(this.GetLowPriceControlTask()); var businessType = this.GetFieldValue("BusinessType"); if ((this.IsCreditControlBySave || !sdContext.IsNeedAudit || this.canClose) && businessType.Code == "15") { tasks.push(this.GetCustomerCreditControlTask()); tasks.push(this.GetSalesmanCreditControlTask()) } else tasks.push(this.SaleReturnAmountControlTask()); tasks.push(Ufida.T.UA.Client.Tasks.ConfirmPromotionPriceTask); tasks.push(Ufida.T.UA.Client.Tasks.ConfirmPromotionPresentTask);
        if (this.IsQuantityControlBySave || !sdContext.IsNeedAudit || this.canClose) tasks.push(Ufida.T.UA.Client.Tasks.StockControlTask); if (!sdContext.IsBeforeSystemInuse) { var IsSettleAmountDetailEqual = this.IsSettleAmountDetailEqual(); if (!IsSettleAmountDetailEqual) return false } var reciveTypeCtlValue = this.GetFieldValue("ReciveType"); if (!(reciveTypeCtlValue && reciveTypeCtlValue.split(",").length > 0 && reciveTypeCtlValue.split(",")[1] == "04")) tasks.push(this.SaleOrderInstallmentPlanDeleteTask()); this.TaskManager.Init({
            Initialize: function () {
                var thisObj =
                    this.Context(); this.postData.Add("isAuditProcess", sdContext.IsNeedAudit); this.postData.Add("operation", "Save"); this.postData.Add("editState", SCMGetControlValue($T.Get("WebVoucher1"), "EditState"))
            }, Tasks: tasks
        }); return true
    }, Pre_Unaudit: function (exec) {
        var mustCheck = false; if (this.toolbar.FindItemByValue("Collaborate")) mustCheck = true; var tasks = []; if (!this.CheckCollaborateData(tasks, mustCheck, false)) return false; var businessType = this.GetFieldValue("BusinessType"); if (!sdContext.IsBeforeSystemInuse && businessType.Code ==
            "16") tasks.push(Ufida.T.UA.Client.Tasks.StockControlTask); tasks.push(this.SaleOrderInstallmentPlanDeleteTask()); this.ControlCloseDetail(tasks); this.TaskManager.Init({ Initialize: function () { this.postData.Add("isAuditProcess", sdContext.IsNeedAudit); this.postData.Add("operation", "Unaudit"); this.postData.Add("editState", SCMGetControlValue($T.Get("WebVoucher1"), "EditState")) }, Tasks: tasks }); return true
    }, TotalTaxAmountValidate: function (pram) {
        if (sdContext.IsHaveEditFieldAuthForAmount && this.GetEnumCode("ReciveType") ==
            "01") { var grid = this.grid; var detailTotalAmount = grid.sum("OrigTaxAmount") * 1; var headTotalAmount = Math.abs(this.GetFieldValue("OrigEarnestMoney") * 1); if (detailTotalAmount > headTotalAmount) { pram.clientTip = $T.Locale.Get("SA", "ClientTip_Common_SATotalTaxAmount2"); pram.TotalTaxAmountValidate = false; return pram } } pram.TotalTaxAmountValidate = true; return pram
    }, TotalTaxAmountValidate1: function (pram) {
        if (sdContext.IsHaveEditFieldAuthForAmount && this.GetEnumCode("ReciveType") == "01") {
            var grid = this.grid; var detailTotalAmount =
                grid.sum("OrigTaxAmount") * 1; var headTotalAmount = Math.abs(this.GetFieldValue("OrigEarnestMoney") * 1); if (detailTotalAmount > headTotalAmount) return true
        } return false
    }, GetTotalTaxAmountValidateTask: function () { return { Name: "TotalTaxAmountValidate", TaskType: Ufida.T.BAP.Client.TaskType.ClientConfirm, Confirm: { Message: { res: "SA.ClientTip_Common_SATotalTaxAmount2" }, Condition: function () { return this.TotalTaxAmountValidate1() } } } }, ToSaleDelivery: function () { this.ToVoucher("ToSaleDeliveryCallBack"); return false }, ToSaleDeliveryCallBack: function () {
        var sourceVoucherID =
            SCMGetControlValue(voucherController.voucher, "DtoID"); var canGenerate = TAjax.SaleOrderAllowGenerateSaleDeliveryVoucher(sourceVoucherID, SaleBusinessTypeCode.Common).value; if (canGenerate) { var url = RootPath + "BAPView/Voucher.aspx?SourceType=FromGeneration&SourceVoucherType=SA03&sysId=SA&mId=SA04&SourceVoucherID=" + sourceVoucherID + "&BusiTypeCode=" + SaleBusinessTypeCode.Common + "&pId=voucherView"; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_SaleDeliveryEdit"), "SA04") } else {
                $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP",
                    "Warning"), $T.Locale.Get("SA", "ClientTip_Common_NoAllowGenerateVoucher"), null, null); return false
            }
    }, ToSaleOutboundOrder: function () { this.ToVoucher("ToSaleOutboundOrderCallBack"); return false }, ToSaleOutboundOrderCallBack: function () {
        var sourceVoucherID = SCMGetControlValue(voucherController.voucher, "DtoID"); var canGenerate = TAjax.SaleOrderAllowGenerateSaleOutVoucher(sourceVoucherID, SaleBusinessTypeCode.Common).value; if (canGenerate) {
            var SourceType = "FromGeneration"; if (this.GetFieldValue("IsSeparateByWareHouse")) SourceType =
                "FromSpreate "; var url = "BAPView/Voucher.aspx?SourceType=" + SourceType + "&SourceVoucherType=SA03&sysId=ST&mId=ST1021&SourceVoucherID=" + sourceVoucherID + "&BusiTypeCode=" + SaleBusinessTypeCode.Common + "&pId=voucherView"; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_SaleDispatchVoucherEdit"), "ST1021")
        } else { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_Common_NoAllowGenerateVoucher"), null, null); return false }
    }, ToSaleOutboundReturnOrder: function () {
        this.ToVoucher("ToSaleOutboundReturnOrderCallBack");
        return false
    }, ToSaleOutboundReturnOrderCallBack: function () {
        var sourceVoucherID = SCMGetControlValue(voucherController.voucher, "DtoID"); if (this.IsLMEnable) { var logisticsStatusCode = this.GetLogisticsStatusCode(); if (logisticsStatusCode == "01") { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_Common_LMHasShipped"), null, null); return false } } if (TAjax.SaleOrderAllowGenerateVoucher(sourceVoucherID, "ST1021", SaleBusinessTypeCode.Return).value) {
            var SourceType = "FromGeneration";
            if (this.GetFieldValue("IsSeparateByWareHouse")) SourceType = "FromSpreate "; var url = "BAPView/Voucher.aspx?SourceType=" + SourceType + "&SourceVoucherType=SA03&sysId=ST&mId=ST1021&SourceVoucherID=" + sourceVoucherID + "&BusiTypeCode=" + SaleBusinessTypeCode.Return + "&pId=voucherView"; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_SaleDispatchVoucherEdit"), "ST1021")
        } else { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_Common_NoAllowGenerateVoucher"), null, null); return false }
    },
    ToPurchaseOrder: function () { this.ToVoucher("ToPurchaseOrderCallBack"); return false }, ToPurchaseOrderCallBack: function () {
        var sourceVoucherID = SCMGetControlValue(voucherController.voucher, "DtoID"); if (TAjax.SaleOrderAllowToPurchaseOrder(sourceVoucherID).value) { var url = "BAPView/Voucher.aspx?mId=PU02&pId=voucherView&sysId=PU&SourceType=FromGeneration&SourceVoucherType=SA03&SourceVoucherID=" + sourceVoucherID; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_PurchaseOrderEdit"), "PU02") } else {
            $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP",
                "Warning"), $T.Locale.Get("SA", "ClientTip_Common_NoAllowGenerateVoucher"), null, null); return false
        }
    }, ToPurchaseRequisition: function () { this.ToVoucher("ToPurchaseRequisitionCallBack"); return false }, ToPurchaseRequisitionCallBack: function () {
        var sourceVoucherID = SCMGetControlValue(voucherController.voucher, "DtoID"); if (TAjax.SaleOrderAllowToPurchaseRequisition(sourceVoucherID).value) {
            var url = "BAPView/Voucher.aspx?mId=PU01&pId=voucherView&sysId=PU&SourceType=FromGeneration&SourceVoucherType=SA03&SourceVoucherID=" +
                sourceVoucherID; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_PurchaseRequisitionEdit"), "PU01")
        } else { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_Common_NoAllowGenerateVoucher"), null, null); return false }
    }, ToManufactureOrder: function () { this.ToVoucher("ToManufactureOrderCallBack"); return false }, ToManufactureOrderCallBack: function () {
        var sourceVoucherID = SCMGetControlValue(voucherController.voucher, "DtoID"); if (TAjax.SaleOrderAllowToManufactureOrder(sourceVoucherID).value) {
            var url =
                "BAPView/Voucher.aspx?mId=mp05&pId=voucherView&sysId=mp&SourceType=FromGeneration&SourceVoucherType=SA03&SourceVoucherID=" + sourceVoucherID; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_ManufactureOrderEdit"), "mp05")
        } else { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_Common_NoAllowGenerateVoucher"), null, null); return false }
    }, ToOutSourceOrder: function () { this.ToVoucher("ToOutSourceOrderCallBack"); return false }, ToOutSourceOrderCallBack: function () {
        var sourceVoucherID =
            SCMGetControlValue(voucherController.voucher, "DtoID"); if (TAjax.SaleOrderAllowToOutSourceOrder(sourceVoucherID).value) { var url = "BAPView/Voucher.aspx?mId=OM05&pId=voucherView&sysId=OM&SourceType=FromGeneration&SourceVoucherType=SA03&SourceVoucherID=" + sourceVoucherID; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_OutSourceOrderEdit"), "OM05") } else { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_Common_NoAllowGenerateVoucher"), null, null); return false }
    }, ToDistribution: function () {
        this.ToVoucher("SaleOrderToToDistribution");
        return false
    }, SaleOrderToToDistribution: function () { var sourceVoucherID = this.GetDtoID(); if (TAjax.SaleOrderAllowGenerateVoucher(sourceVoucherID, "DI20", "").value) return this.GeneraVoucher("DI20", "DI", this.Code, $T.Locale.Get("SA", "ClientTip_Common_DistributionEdit")); else { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_Common_NoAllowGenerateVoucher"), null, null); return false } }, SelectSaleQuotation: function () {
        var businessType = this.voucher.getFieldValue("BusinessType");
        if (businessType == null || businessType == "") { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_Common_NoBusinessType"), null, null); return false } this.grid.blur(); var isHaveDetail = "false"; for (var i = 0; i < SCMGetControlValue(this.grid, "RowCount"); i++)if (!this.grid.isEmptyRow(i)) { isHaveDetail = "true"; break } var url = "SelectVoucher.aspx"; url = {
            pId: "voucherSelectView", sysId: "SA", mId: "SA01", cId: "SA01_select1", SourceVoucherType: "SA03", SourceBusiType: businessType.Code, CustomerID: this.GetFieldID("Customer"),
            DepartmentID: this.GetFieldID("Department"), ClerkID: this.GetFieldID("Clerk"), CurrencyID: this.GetFieldID("Currency"), IsHaveDetail: isHaveDetail
        }; return window["$T.Instance"].SelectVoucher(url, "SelectSaleQuotation", "SA01")
    }, PraVoucher: function () { this.ToVoucher("PraVoucherCallBack"); return false }, PraVoucherCallBack: function () {
        var sourceVoucherID = SCMGetControlValue(this.voucher, "DtoID"); var isCanToPra = TAjax.IsCanToPRA(sourceVoucherID).value; if (isCanToPra == "1") {
            var url = "BAPView/Voucher.aspx?sysId=mp&mId=mp2810&pId=voucherView&SourceType=MrpPraFromSource&SourceVoucherID=" +
                sourceVoucherID + "&SourceVoucherType=SA03"; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_PRAVoucherEdit"), "mp2810")
        } else { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_SaleOrder_NotToPra"), null, null); return false }
    }, ToMRP: function () { this.ToVoucher("MRPCallBack"); return false }, MRPCallBack: function () {
        var sourceVoucherID = SCMGetControlValue(this.voucher, "DtoID"); var isCanToMrp = TAjax.IsCanToMRP(sourceVoucherID).value; if (isCanToMrp == "1") {
            var url = "MP/MrpPra/Wizard/MRP/SelectVoucher.aspx?SourceType=FromGeneration&SourceVoucherID=" +
                sourceVoucherID + "&SourceVoucherType=" + this.Code; $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_Common_MRPVoucherEdit"), "MRP05"); return false
        } else { $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), $T.Locale.Get("SA", "ClientTip_SaleOrder_NotToMRP"), null, null); return false }
    }, SaleDateChange: function (pram) {
        var newDate = SCMGetControlValue(pram.ctl, "Value"); if (this.GetVoucherState() != "Read" && this.SettlementsGrid != null) {
            var origEarnestMoney = $T.Get("OrigEarnestMoney"); if (this.StringToDate(newDate) < this.StringToDate(sdContext.StartDate)) {
                if (this.IsGridHasData(this.SettlementsGrid,
                    false) == false) { SCMSetControlValue(origEarnestMoney, "ReadOnly", true); return } pram.SettlementsGrid = this.SettlementsGrid; this.ClearEarnestMoneyAndSA03(pram); return
            } if (this.IsGridHasData(this.SettlementsGrid, false) == true && pram.parameterDTO.IsMonthClose) { pram.SettlementsGrid = this.SettlementsGrid; this.ClearEarnestMoneyAndSA03(pram); return } else if (pram.parameterDTO.IsMonthClose) { SCMSetControlValue(origEarnestMoney, "ReadOnly", true); return } else if (sdContext.SaleOrderEarnestMoneyCanEdit || sdContext.CurrentUserIsAdminGroup ||
                !sdContext.SaleOrderEarnestMoneyCanEdit && sdContext.IsHaveEditFieldAuthForAmount) { SCMSetControlValue(origEarnestMoney, "ReadOnly", false); SCMSetControlValue(origEarnestMoney, "AllowEdit", true) } else SCMSetControlValue(origEarnestMoney, "ReadOnly", true)
        }
    }, QuantityValueChanged: function (pram) { }, Quantity2ValueChanged: function (pram) { }, SetWarehouseState: function (pram) { }, OnRowCopiedHandler: function (pram) {
        this.base(pram); var rowIndex = pram.rowIndex; var grid = pram.grid; grid.setCellValue(rowIndex, "EditState", "NEW");
        this.SetAvailableExistingCell(); grid.setCellValue(rowIndex, "ExecutedQuantity", null); grid.setCellValue(rowIndex, "ExecutedQuantity2", null); grid.setCellValue(rowIndex, "PurchaseQuantity", null); grid.setCellValue(rowIndex, "PurchaseQuantity2", null); grid.setCellValue(rowIndex, "ManufactureQuantity", null); grid.setCellValue(rowIndex, "ManufactureQuantity2", null); grid.setCellValue(rowIndex, "DeliveryQuantity", null); grid.setCellValue(rowIndex, "DeliveryQuantity2", null); grid.setCellValue(rowIndex, "DistributionQuantity",
            null); grid.setCellValue(rowIndex, "DistributionQuantity2", null); grid.setCellValue(rowIndex, "HasPRA", null); grid.setCellValue(rowIndex, "HasMRP", null); grid.setCellValue(rowIndex, "IsClose", null); grid.setCellValue(rowIndex, "Closer", null); grid.setCellValue(rowIndex, "CloseDate", null); grid.setCellValue(rowIndex, "DataSource", null); grid.setCellValue(rowIndex, "IDDataSource", 1531); var IDSourceVoucherType = grid.getCellValue(pram.rowIndex, "IDSourceVoucherType"); var sourceVoucherDetailID = grid.getCellValue(pram.rowIndex,
                "SourceVoucherDetailId"); var isNomodify = grid.getCellValue(rowIndex, "IsNoModify"); if (!this.CanModifyFromQuotation) if (IDSourceVoucherType == "103" && sourceVoucherDetailID) if (isNomodify.indexOf("Inventory") == -1) { isNomodify += "Inventory,Inventory_Code,PartnerInventoryCode,PartnerInventoryName,InventoryBarCode,"; grid.setCellValue(rowIndex, "IsNoModify", isNomodify) } if (this.Isserialnumber_dy(rowIndex)) {
                    grid.setCellValue(rowIndex, "SNGuid", null); grid.setCellValue(rowIndex, "SNCount", null); grid.setCellValue(rowIndex,
                        "SerialNumbers", null); grid.setCellValue(rowIndex, "SnSeqUpdateToken", null); var busiTypeCode = this.GetBusiTypeCode(); this.SetFieldsStateForSn(grid, rowIndex, busiTypeCode == "15", null, true)
                } var detailFields = "InventoryBarCode,Project,PartnerInventoryName,PartnerInventoryCode,Inventory,Inventory_Code,freeitem0,freeitem1,freeitem2,freeitem3,freeitem4,freeitem5,freeitem6,freeitem7,freeitem8,freeitem9,Unit,UnitExchangeRate,Unit2,DiscountRate,OrigDiscountPrice,TaxRate,OrigTaxPrice,OrigDiscountAmount,OrigTax,OrigTaxAmount,OrigDiscount,DeliveryDate,IsPresent,Bom";
        if (grid.getCellIsEnable(this.GetCurrentRowIndex(grid), "OrigPrice") === true) detailFields += ",OrigPrice"; grid.enableCell(detailFields, true); this.OnEnterRowHandler({ grid: this.grid, rowIndex: this.GetCurrentRowIndex() })
    }, checkRequiredField: function () {
        var marketingOrgan = SCMGetValue("MarketingOrgan"); var rowIndex = this.GetCurrentRowIndex(); var queryParam = {
            Idwarehouse: this.GetCellID(rowIndex, "Warehouse"), Idinventory: this.GetCellID(rowIndex, "Inventory"), Validator: false, freeItems: [], VoucherType: { Code: this.Code },
            BusiType: this.GetFieldValue("BusinessType"), SourceVoucherType: this.GetFieldValue("SourceVoucherType"), sourceVocherDetailId: this.GetCellValue(rowIndex, "SourceVoucherDetailId"), IdmarketingOrgan: marketingOrgan.ID
        }; queryParam.IsNoModify = this.grid.getCellValue(rowIndex, "IsNoModify"); var inventoryid = queryParam.Idinventory; if (this.isEmptyOrNull(inventoryid)) { queryParam.Validator = false; return queryParam } queryParam.freeItems = this.hasEmptyFreeItems(rowIndex); if (queryParam.freeItems == true) {
            queryParam.Validator =
                false; return queryParam
        } queryParam.Validator = true; queryParam.freeItems = this.getFreeItemValues(); return queryParam
    }, SetBOMRefWhere: function (pram) {
        var rowIndex = pram.rowIndex; var column = pram.column; var grid = pram.grid; var currentInventoryID = grid.getCellID(rowIndex, "Inventory"); var initDropDownWhere = this.GetControlProp(column, "InitDropDownWhere"); var initRefWhere = this.GetControlProp(column, "InitRefWhere"); if (currentInventoryID != "") {
            var appendWhere = " and BOMDTO.idinventory='" + currentInventoryID + "'"; this.SetControlProp(column,
                "DropDownWhere", initDropDownWhere + appendWhere); this.SetControlProp(column, "RefWhere", initRefWhere + appendWhere)
        } else { this.SetControlProp(column, "DropDownWhere", initDropDownWhere); this.SetControlProp(column, "RefWhere", initRefWhere) }
    }, OnBodyBomCboClick: function (pram) { this.SetBOMRefWhere(pram) }, OnBodyBomRefClick: function (pram) { this.SetBOMRefWhere(pram) }, OnToolbarShowHandler: function (grid, ev) { if (grid.getCellID(ev.row, "CloseState") == this.CloseState_YesID) ev.cancel = false }, OnBodyBomRefChanged: function (pram) {
        var oldRowNum =
            this.GetCurrentRowIndex(this.grid); var bomDTO; if (pram.ev.value == null) return; else bomDTO = pram.ev.value; sendDTO = {}; sendDTO.IdCustomer = this.GetFieldID("Customer"); sendDTO.IdDepartment = this.GetFieldID("Department"); sendDTO.BusiType = this.GetFieldValue("BusinessType"); sendDTO.VoucherTypeCode = this.Code; sendDTO.IsNeedSaleOut = sdContext.IsNeedSaleOut; sendDTO.Voucherdate = this.GetFieldValue("VoucherDate"); sendDTO.WithTax = sdContext.IsPriceWithTax; sendDTO.InvoiceType = this.GetEnumCode("InvoiceType"); sendDTO.IdCurrency =
                this.GetFieldID("Currency"); sendDTO.ExchangeRate = this.GetFieldValue("ExchangeRate"); sendDTO.IsHaveEditFieldAuthForAmount = sdContext.IsHaveEditFieldAuthForAmount; sendDTO.DiscountRate = this.GetFieldValue("DiscountRate"); sendDTO.SourceVoucherType = this.GetFieldValue("SourceVoucherType"); sendDTO.IdmarketingOrgan = this.GetMarketingOrganID(); sendDTO.Details = []; var quantity = this.GetCellValue(oldRowNum, "Quantity"); var quantity2 = this.GetCellValue(oldRowNum, "Quantity2"); var detail = {}; detail.Status = 1; var rowDto =
                    this.grid.getDTOByRowIndex(oldRowNum); if (quantity != "") { detail.Quantity = quantity; detail.SourceVoucherDetailId = this.GetCellValue(oldRowNum, "SourceVoucherDetailId"); if (this.Code == "SA03" && detail.SourceVoucherDetailId != "" && sendDTO.SourceVoucherType != null && sendDTO.SourceVoucherType.Code == "SA01") this.GetPriceForRow(detail, oldRowNum) } detail.IdWarehouse = this.GetCellID(oldRowNum, "Warehouse"); detail.Idinventory = this.GetCellID(oldRowNum, "Inventory"); detail.Idunit = this.GetCellID(oldRowNum, "Unit"); detail.UnitExchangeRate =
                        this.grid.getCellValue(oldRowNum, "UnitExchangeRate"); detail.IdWarehouse = this.GetCellID(oldRowNum, "Warehouse"); detail.Code = this.GetCellValue(oldRowNum, "Code"); detail.Status = this.GetRowState(oldRowNum); detail.DiscountRate = this.GetCellValue(oldRowNum, "DiscountRate"); if (detail.DiscountRate == "") detail.DiscountRate = null; detail.DeliveryDate = this.GetCellValue("DeliveryDate"); detail.IdProject = this.GetCellID(oldRowNum, "Project"); detail.Bom = bomDTO; detail.Idbom = bomDTO.ID; sendDTO.Details.push(detail); var returnDTOs =
                            TAjax.GetBomChangeData((new $T.DTO).Typify(sendDTO)).value; if (returnDTOs != null && !returnDTOs[1]) { this.grid.setCellValue(oldRowNum, "Bom", null); return } pram.returnDTOs = returnDTOs; pram.oldRowNum = oldRowNum; pram.sendDTO = sendDTO; this.VoucherInventoryValueChanged(pram); pram.ev.cancel = false
    }, GetIsMonthClose: function (voucherDate) { voucherDate = new Date(voucherDate); return voucherDate <= this.LastestTerminalProcessedEndDate }, GetPropBalanceGrid: function () { return document.getElementById("Subscriptions_Grid_div") },
    ViewChangeLog: function () { var url = "BAPView/VoucherList.aspx?pId=voucherListView&sysId=SA&mId=SA03_SaleOrderChangeLogList&ids=" + SCMGetControlValue(this.voucher, "DtoID"); $T.OpenTab(url, $T.Locale.Get("SA", "ClientTip_SA_SaleOrderChangeLogRpt"), "SA15"); return false }, ClearChangeLog: function () { var voucherID = SCMGetControlValue(voucherController.voucher, "DtoID"); $T.Bap.UI.MessageBox.Alert($T.Locale.Get("BAP", "Warning"), TAjax.ClearChangeLog(voucherID).value, null, null) }, CalcSettleAmount: function () {
        var voucherDate =
            this.voucher.getFieldValue("VoucherDate"); if (voucherDate < sdContext.StartDate) return; var enumCode = this.GetEnumCode("ReciveType"); if (this.Code == "SA03" && enumCode == "01" && this.IsChanged != true) {
                var grid = this.grid; var detailTotalAmount = 0; detailTotalAmount = grid.sum("OrigTaxAmount"); var origSettleAmount = 0; origSettleAmount = this.GetFieldValue("OrigEarnestMoney"); if (origSettleAmount != detailTotalAmount) {
                    this.voucher.setFieldValue("OrigEarnestMoney", detailTotalAmount.Round()); this.SetSettlementsGridValue(this.SettlementsGrid,
                        detailTotalAmount)
                }
            }
    }, OnCallBackCustomerRefChanged: function (pram, ismember) { this.base(pram, ismember); if (this.CompareAddress) { var partner = this.voucher.setFieldValue("Customer"); partner.Address = pram.partnerDTO.Address; this.voucher.setFieldValue() } }, SaleReturnAmountControlTask: function () { return { Name: "SaleReturnAmountControlTask", TaskType: Ufida.T.BAP.Client.TaskType.ServerConfirm, Confirm: { Yes: function () { this.TaskManager.Continue() }, No: function () { this.TaskManager.Abort() } } } }, SaleOrderCheckOtherExceptionTask: function () {
        return {
            Name: "SaleOrderCheckOtherExceptionTask",
            TaskType: Ufida.T.BAP.Client.TaskType.ServerConfirm, Confirm: { Yes: function () { this.TaskManager.Continue() }, No: function () { this.TaskManager.Abort() } }
        }
    }, SaleOrderPMProjectValidateTask: function () { return { Name: "SaleOrderPMProjectValidateTask", TaskType: Ufida.T.BAP.Client.TaskType.ServerAlert } }, SaleOrderInstallmentPlanDeleteTask: function () { return { Name: "SaleOrderInstallmentPlanDeleteTask", TaskType: Ufida.T.BAP.Client.TaskType.ServerConfirm, Confirm: { Yes: function () { this.TaskManager.Continue() }, No: function () { this.TaskManager.Abort() } } } },
    ImportUserDefImport: function () { var url = "view/ua/voucherimport.html?voucherName=SaleOrderList"; var screenWidth = 530; var screenHeight = 285; window.showModalDialog(url, self, "dialogWidth:" + screenWidth + "px;dialogHeight:" + screenHeight + "px", function (ret) { window.focus(); return 1 }, this); return false }, ImportUserDefExport: function () { window.open("../UA/ImportExport/DownloadTemplate.aspx?voucherName=SaleOrderList") }, SetReturnOrderControls: function (pram) {
        var editState = SCMGetControlValue($T.Get("WebVoucher1"), "EditState");
        var busCode = pram.busCode; if (busCode == "15") { this.Voucher.setEnable("ReturnOrderType", false); this.Voucher.setEnable("ReturnReason", false); this.Voucher.setEnable("ReturnOrderReason", false); this.Voucher.setFieldValue("ReturnOrderType", null); this.Voucher.setFieldValue("ReturnReason", null); this.Voucher.setFieldValue("ReturnOrderReason", "") } else if (editState == "Add" || editState == "Edit") {
            this.Voucher.setEnable("ReturnOrderType", true); var orderType = new Object; orderType.Code = "01"; orderType.Name = "退货退款"; orderType.ID =
                "56211"; this.Voucher.setFieldValue("ReturnOrderType", orderType); this.Voucher.setEnable("ReturnReason", true); this.Voucher.setEnable("ReturnOrderReason", true)
        }
    }, OnReturnOrderTypeRefChanged: function (pram) { var value = true; if (pram.ev.value.Code == "00") value = false; var gridCount = this.grid.getRowCount(); for (var i = 0; i < gridCount; i++) { if (!value) this.grid.setCellValue(i, "IsPresent", value); this.grid.enableCell(i, "IsPresent", value) } }, VoucherBusiTypeChangeEvent: function (pram) {
        var businessType = pram.ev.value; pram.busCode =
            businessType.Code; this.SetToolbarItemState(pram); this.SetReturnOrderControls(pram)
    }, SetToolbarItemState: function (pram) { var toolbarItem = this.toolbar.FindItemByValue("SelectSaleQuotation"); this.setToolbarState(toolbarItem, this.GetSelectFromSaleQuotationState(pram)) }, GetSelectFromSaleQuotationState: function (pram) { var busCode = pram.busCode; if (sdContext.IsNeedAudit && sdContext.EditState == "Read") return "UnEnable"; if (busCode == "16") return "UnEnable"; return "Empty" }, OnBusinessTypeRefChanged: function (pram) {
        var logisticsStatusCtl =
            this.GetControl("LogisticsStatus"); if (logisticsStatusCtl) { var logisticsStatusEmptyInfo = null; if (this.GetFieldID("BusinessType") && this.GetFieldID("BusinessType") === 66) logisticsStatusEmptyInfo = { Id: "56208", Name: "空", Code: "03" }; else logisticsStatusEmptyInfo = { Id: "56134", Name: "未发货", Code: "00" }; SCMSetControlValue(logisticsStatusCtl, "Value", logisticsStatusEmptyInfo) } this.base(pram)
    }
});
function getGridDetail() { var gridDetail = {}; gridDetail.VoucherCode = "SA03"; gridDetail.Modle = "SA"; gridDetail.Details = "SaleOrderDetails_div"; return gridDetail }
function OnRefClickHandler(ref, ev) {
    if (SCMGetControlValue(ref, "Id") == "Clerk") { var department = SCMGetValue("Department"); if (department == "" || department == null) { var clerk = $T.Get("Clerk"); var replaceWhere = " "; var replacestring = " and PersonDTO.IdDepartment="; SCMSetControlValue(clerk, "RefWhere", getReforDownWhere(SCMGetControlValue(clerk, "RefWhere"), replaceWhere, replacestring)); SCMSetControlValue(clerk, "DropDownWhere", getReforDownWhere(SCMGetControlValue(clerk, "DropDownWhere"), replaceWhere, replacestring)) } } if (SCMGetControlValue(ref,
        "Id") == "Member" || SCMGetControlValue(ref, "Id") == "Member_CardCode") SetMemberFilter()
}
function OnRefCboClickHandler(ref, ev) {
    if (SCMGetControlValue(ref, "Id") == "Clerk") { var department = SCMGetValue("Department"); if (department == "" || department == null) { var clerk = $T.Get("Clerk"); var replaceWhere = " "; var replacestring = " and PersonDTO.IdDepartment="; SCMSetControlValue(clerk, "RefWhere", getReforDownWhere(SCMGetControlValue(clerk, "RefWhere"), replaceWhere, replacestring)); SCMSetControlValue(clerk, "DropDownWhere", getReforDownWhere(SCMGetControlValue(clerk, "DropDownWhere"), replaceWhere, replacestring)) } } if (SCMGetControlValue(ref,
        "Id") == "Member" || SCMGetControlValue(ref, "Id") == "Member_CardCode") SetMemberFilter()
}
function SetMemberFilter() {
    var MemberObj = $T.Get("Member"); var MemberCardCodeObj = $T.Get("Member_CardCode"); MemberObj.prop("DropDownWhere", ""); MemberObj.prop("RefWhere", ""); MemberCardCodeObj.prop("DropDownWhere", ""); MemberCardCodeObj.prop("RefWhere", ""); var sqlWhere = MemberObj.InitDropDownWhere; var customer = SCMGetControlValue($T.Get("customer"), "Value") && SCMGetControlValue($T.Get("customer"), "Value").ID; if (customer) {
        var memberCount = TAjax.GetMemberDTOByPartner(customer); if (memberCount.value.Count > 0) sqlWhere +=
            " and idpartner= '" + customer + "'"
    } MemberObj.prop("DropDownWhere", sqlWhere); MemberObj.prop("RefWhere", " 1=1 and MemberTypeDTO.issystem=0:" + sqlWhere); MemberCardCodeObj.prop("DropDownWhere", sqlWhere); MemberCardCodeObj.prop("RefWhere", " 1=1 and MemberTypeDTO.issystem=0:" + sqlWhere)
} function callback_NeedCalculateUserDefField(grid, rowIndex) { var needCalc = true; if (grid.getCellValue(rowIndex, "IsClose") == "true") needCalc = false; return needCalc };

<%@ Page Language="C#" AutoEventWireup="true" CodeFile="wqpersonreport.aspx.cs" Inherits="wqpersonreport" %>

<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <title>万青ERP</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <meta name="apple-mobile-web-app-status-bar-style" content="black">
    <meta name="apple-mobile-web-app-capable" content="yes">
    <meta name="format-detection" content="telephone=no">

    <link rel="stylesheet" href="js/css/layui.css" media="all">
    <style>
        /* 移动端 */
        @media screen and (max-width: 768px) {
            .layui-layout-admin .layui-layout-left,
            .layui-layout-admin .layui-body,
            .layui-layout-admin .layui-footer {
                left: 0;
            }

            .layui-layout-admin .layui-side {
                left: -300px;
            }
        }

        .layui-table, .layui-table-view {
            margin: 0px 20px;
        }
    </style>
</head>
<body>

    <div class="layui-layout layui-layout-admin">
        

        <div class="layui-body" style="top:0px;left:10px;">
            <form class="layui-form" action="">
                <input type="text" name="sid" hidden="hidden" value="<%=getid() %>"/>
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">工票号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="processCode" lay-verify="" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["processCode"] %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">生产订单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="productCode" lay-verify="" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["productCode"] %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">接单人员</label>
                            <div class="layui-input-inline">
                                <%--<input type="text" name="worker" lay-verify="" autocomplete="off" class="layui-input" value="">--%>
                                <select class="layui-input" name="worker" id="worker" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">班次</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="classer" id="classer" style="-webkit-appearance: auto;" lay-filter="IFilter2" lay-verify="" lay-ver="" lay-search>
                                    <option value="" >------请选择------</option>
                                    <option value="白班" >白班</option>
                                    <option value="中班" >中班</option>
                                    <option value="晚班" >晚班</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">工时</label>
                            <div class="layui-input-inline">
                                <input type="number" name="workTime" lay-verify="" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">合格数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum1" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">责废数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum2" lay-verify="" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">责废原因</label>
                            <div class="layui-input-inline">
                                <input type="text" name="reason1" lay-verify="" autocomplete="off" class="layui-input" value="">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">料废数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum3" lay-verify="" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">料废原因</label>
                            <div class="layui-input-inline">
                                <input type="text" name="reason2" lay-verify="" autocomplete="off" class="layui-input" value="">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">报工日期</label>
                            <div class="layui-input-inline">
                                <input type="text" name="reportDate" id="reportDate" lay-verify="" autocomplete="off" class="layui-input" value="">
                            </div>
                        </div>
                        <%--<div class="layui-inline">
                            <label class="layui-form-label">派工对象</label>
                            <div class="layui-input-inline">
                                <input type="text" name="" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">派工日期</label>
                            <div class="layui-input-inline">
                                <input type="text" class="layui-input" id="test1" placeholder="">
                            </div>
                        </div>--%>
                         <div class="layui-inline">
                             <label class="layui-form-label"></label>
                             <button type="submit" class="layui-btn" lay-submit="" lay-filter="demo1">添加</button>
                        </div>
                    </div>
                </div>
            </form>
            <table class="layui-table" id="titles" lay-filter="titles" style="padding: 15px;"></table>
        </div>
    </div>
    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除</button>
        </div>
    </script>

    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getCustomer();
        
        layui.use(['form', 'table', 'laypage', 'layedit', 'element', 'layer', 'util', 'laydate'], function () {
            var laydate = layui.laydate;

            laydate.render({
                elem: '#reportDate',
                value: new Date(), 
                format: 'yyyy-MM-dd'
            });
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function (data) {
                data.field.username = "<%=GetUsername()%>";
                console.log(data.field);
                $.post("ajax/WQAddreportwork.aspx", data.field, function (data) {
                    if (data.code == "0") {
                        layer.msg(data.msg);
                        var table = layui.table;
                        table.reload('titles', {
                            url: 'ajax/WQGetworkreportList.aspx',
                            page: {
                                curr: 1
                            }, where: { id: "<%=getid() %>" }
                        });
                        //$("#processCode").val(data.data);
                        //var index = parent.layer.getFrameIndex(window.name); //获取当前窗口的name
                        //parent.layer.close(index);//关闭窗口
                    } else {
                        layer.msg(data.msg);
                    }
                });
                //var index = parent.layer.getFrameIndex(window.name); //获取当前窗口的name
                //parent.layer.close(index);//
                return false;
            });
            var table = layui.table;

            table.render({
                elem: "#titles",
                //data: eval(data.data),
                url: 'ajax/WQGetworkreportList.aspx',
                where: { mid: "<%=getid() %>" },
                page: true,
                title: '工票',
                toolbar: '#toolbars',
                totalRow: true,
                loading: true,
                fiexdRowHeight: false,
                numbers: true,
                //autoColumnWidth: {init:true},
                cols: [[
                    { type: "checkbox", fixed: 'left', width: 40 },
                    { type: 'numbers', title: '序号', width: 40, fixed: 'left' },
                    { field: "worker", title: "报工人员", align: "center" },
                    { field: "classer", title: "班次", align: "center" },
                    { field: "workTime", title: "工时", align: "center" },
                    { field: "reportNum1", title: "合格数量", align: "center" },
                    { field: "reportNum2", title: "责废数量", align: "center" },
                    { field: "reason1", title: "责废原因", align: "center" },
                    { field: "reportNum3", title: "料废数量", align: "center" },
                    { field: "reason2", title: "料废原因", align: "center" },
                    { field: "reportDate", title: "报工日期", align: "center" },
                    { title: "操作", align: "center",width: 100, toolbar: '#toolbar' },
                ]],
                parseData: function (res) {
                    return {

                        "code": res.code,
                        "msg": res.msg,
                        "data": eval(res.data),
                        "count": res.totalRow
                    }
                },
                done: function (res, curr, count) {

                }

            });
            table.on('checkbox(titles)', function (obj) {
                var checkStatus = table.checkStatus('titles');
                checkdata = checkStatus.data;
                console.log(checkStatus.data);
            })
            //监听单元格编辑
            //table.on('edit(titles)', function (obj) {
            //    console.log("obj", obj);
            //    var value = obj.value;//修改后的数据
            //    var field = obj.field;//修改的字段名
            //    var data = obj.data;//修改的当行数据
            //    //获取修改行的ID值
            //    var ID = data.id;
            //    var price = data.price;
            //    $.post("ajax/UpdatePrice.aspx", { id: ID, price: price, userName: "" }, function (data) {
            //        if (data.code == "0") {
            //            layer.msg(data.msg);
            //        } else {
            //            layer.msg(data.msg);
            //        }
            //    });
            //});
            //工具条事件
            table.on('tool(titles)', function (obj) { //注：tool 是工具条事件名，test 是 table 原始容器的属性 lay-filter="对应的值"
                var data = obj.data; //获得当前行数据
                var layEvent = obj.event; //获得 lay-event 对应的值（也可以是表头的 event 参数对应的值）
                var tr = obj.tr; //获得当前行 tr 的 DOM 对象（如果有的话）

                if (layEvent === 'del') { //删除

                    layer.confirm('真的删除行么', function (index) {
                        obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                        layer.close(index);
                        $.post("ajax/WQDelReportWoek.aspx", { id: data.id }, function (data) {
                            if (data.code == "0") {
                                layer.msg(data.msg);
                            } else {
                                layer.msg(data.msg);
                            }
                        });
                    });

                }
                if (layEvent == 'update') {
                    window.open("ProductionUpdate.aspx?id=" + data.id);
                }
                if (layEvent === 'print') {

                    console.log("begin");
                    $.ajax({
                        type: "post",
                        url: "ajax/GetOrderProduct.aspx",
                        data: { plist: data.id },
                        dataType: "json",
                        success: function (data) {

                            var datas = eval(data.data);
                            console.log(datas);
                            //for (var i = 0; i < datas.length; i++) {
                            LODOP.PRINT_INITA(1, 0, '210mm', '297mm', "合同审批流转单");
                            LODOP.SET_PRINT_PAGESIZE(1, 0, 0, "A4");
                            //LODOP.ADD_PRINT_TEXT("5mm", "10mm", "20mm", "10mm", "附表1");
                            //LODOP.ADD_PRINT_IMAGE("5mm", "10mm", "20mm", "10mm", "<img border='0' src='images/kd.png' style='width:20mm;height:10mm;'/>");
                            //LODOP.ADD_PRINT_TEXT("5mm", "70mm", "60mm", "10mm", "浙江凯德化工有限公司");
                            //LODOP.SET_PRINT_STYLEA(0, "FontSize", 15);
                            //LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            //LODOP.SET_PRINT_STYLEA(0, "Bold", 1);
                            LODOP.ADD_PRINT_TEXT("5mm", "70mm", "60mm", "10mm", "生产确认单（指导书）");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 15);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.SET_PRINT_STYLEA(0, "Bold", 1);
                            LODOP.ADD_PRINT_TEXT("15mm", "10mm", "20mm", "7mm", "工艺单");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 10);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("15mm", "30mm", "160mm", "7mm", datas[0]["pRemark2"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 10);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("5mm", "140mm", "50mm", "7mm", "KD-R-SC-001");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 10);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 3);
                            //LODOP.ADD_PRINT_TEXT("35mm", "10mm", "180mm", "10mm", "注：参照《KD-C-JS-1308-2022 聚醚LF系列生产工艺单》，执行");
                            //LODOP.SET_PRINT_STYLEA(0, "FontSize", 12);
                            //LODOP.SET_PRINT_STYLEA(0, "Alignment", 1);
                            //竖
                            var col1 = "35mm";
                            var col2 = "60mm";
                            LODOP.ADD_PRINT_LINE("20mm", "10mm", "279mm", "10mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("20mm", "190mm", "279mm", "190mm", 0, 1);

                            LODOP.ADD_PRINT_LINE("20mm", col1, "27mm", col1, 0, 1);
                            LODOP.ADD_PRINT_LINE("20mm", col2, "27mm", col2, 0, 1);
                            LODOP.ADD_PRINT_LINE("20mm", "75mm", "27mm", "75mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("20mm", "115mm", "27mm", "115mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("20mm", "135mm", "27mm", "135mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("20mm", "155mm", "27mm", "155mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("20mm", "170mm", "27mm", "170mm", 0, 1);

                            LODOP.ADD_PRINT_LINE("34mm", col1, "48mm", col1, 0, 1);
                            LODOP.ADD_PRINT_LINE("34mm", col2, "48mm", col2, 0, 1);
                            LODOP.ADD_PRINT_LINE("34mm", "90mm", "48mm", "90mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("34mm", "110mm", "48mm", "110mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("34mm", "135mm", "48mm", "135mm", 0, 1);
                            //LODOP.ADD_PRINT_LINE("41mm", "170mm", "48mm", "170mm", 0, 1);

                            LODOP.ADD_PRINT_LINE("55mm", col1, "132mm", col1, 0, 1);
                            LODOP.ADD_PRINT_LINE("55mm", "55mm", "132mm", "55mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("48mm", "75mm", "139mm", "75mm", 0, 1);

                            LODOP.ADD_PRINT_LINE("139mm", col1, "279mm", col1, 0, 1);
                            LODOP.ADD_PRINT_LINE("139mm", "55mm", "181mm", "55mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("139mm", "75mm", "181mm", "75mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("181mm", "73.75mm", "265mm", "73.75mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("174mm", "95mm", "181mm", "95mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("181mm", "112.5mm", "265mm", "112.5mm", 0, 1);
                            LODOP.ADD_PRINT_LINE("181mm", "151.25mm", "265mm", "151.25mm", 0, 1);
                            //横
                            var height = 7;
                            for (var h = 0; h < 36; h++) {
                                if (h > 6 && h < 15) {
                                    LODOP.ADD_PRINT_LINE(h * height + 20 + "mm", "10mm", h * height + 20 + "mm", "75mm", 0, 1);
                                } else if (h > 17 && h < 21) {
                                    LODOP.ADD_PRINT_LINE(h * height + 20 + "mm", "10mm", h * height + 20 + "mm", "75mm", 0, 1);
                                } else {
                                    if (h == 6 || h == 15 || h == 16 || h == 17 || h == 21) {
                                        LODOP.ADD_PRINT_LINE(h * height + 20 + "mm", "10mm", h * height + 20 + "mm", "75mm", 0, 1);
                                    } else {
                                        LODOP.ADD_PRINT_LINE(h * height + 20 + "mm", "10mm", h * height + 20 + "mm", "190mm", 0, 1);
                                    }

                                }

                            }
                            LODOP.ADD_PRINT_LINE("279mm", "10mm", "279mm", "190mm", 0, 1);
                            //LODOP.ADD_PRINT_LINE("13mm", "35mm", "13mm", "190mm", 0, 1);
                            //标题
                            LODOP.ADD_PRINT_TEXT("22mm", "10mm", "25mm", "7mm", "产品名称");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("22mm", col1, "25mm", "7mm", datas[0]["inventoryName2"]);//名称
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("22mm", col2, "15mm", "7mm", "批号");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("22mm", "75mm", "40mm", "7mm", datas[0]["batch"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("22mm", "115mm", "20mm", "7mm", "反应釜号");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("22mm", "135mm", "20mm", "7mm", datas[0]["fname"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("22mm", "155mm", "15mm", "7mm", "下单人");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("22mm", "170mm", "20mm", "7mm", "");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("29mm", "10mm", "180mm", "7mm", "操作参数");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            LODOP.ADD_PRINT_TEXT("36mm", "10mm", "25mm", "7mm", "脱水温度");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("36mm", "35mm", "25mm", "7mm", datas[0]["wetTemp"]);//名称
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("36mm", "60mm", "30mm", "7mm", "鼓泡脱水时间");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("36mm", "90mm", "20mm", "7mm", datas[0]["wetTime"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("36mm", "110mm", "25mm", "7mm", "初始进料压力");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("36mm", "135mm", "55mm", "7mm", datas[0]["stress"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            LODOP.ADD_PRINT_TEXT("43mm", "10mm", "25mm", "7mm", "脱气温度");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("43mm", "35mm", "25mm", "7mm", datas[0]["gasTemp"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("43mm", "60mm", "30mm", "7mm", "鼓泡脱气时间");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("43mm", "90mm", "20mm", "7mm", datas[0]["gasTime"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("43mm", "110mm", "25mm", "7mm", "放料温度");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("43mm", "135mm", "55mm", "7mm", datas[0]["pTime"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            LODOP.ADD_PRINT_TEXT("50mm", "10mm", "65mm", "7mm", "一、投配料");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            LODOP.ADD_PRINT_TEXT("57mm", "10mm", "25mm", "7mm", "原料名称");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("57mm", "35mm", "20mm", "7mm", "数量（kg）");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("57mm", "55mm", "20mm", "7mm", "实投（kg）");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("50mm", "75mm", "115mm", "7mm", "注意事项");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            LODOP.ADD_PRINT_TEXT("127mm", "10mm", "25mm", "7mm", "投料合计");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("127mm", "35mm", "20mm", "7mm", datas[0]["sum1"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            LODOP.ADD_PRINT_TEXT("134mm", "10mm", "65mm", "7mm", "二、产出");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            LODOP.ADD_PRINT_TEXT("169mm", "10mm", "25mm", "7mm", "废弃物合计");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("169mm", "35mm", "20mm", "7mm", datas[0]["sum4"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            LODOP.ADD_PRINT_TEXT("176mm", "10mm", "25mm", "7mm", "成品理论产出");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("176mm", "35mm", "20mm", "7mm", datas[0]["sum6"]);
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("176mm", "75mm", "20mm", "7mm", "实际出料量");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            LODOP.ADD_PRINT_TEXT("183mm", "10mm", "25mm", "7mm", "操作过程");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("183mm", "35mm", "38.75mm", "7mm", "时间①");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("183mm", "73.75mm", "38.75mm", "7mm", "时间②");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("183mm", "112.5mm", "38.75mm", "7mm", "操作人");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("183mm", "151.25mm", "38.75mm", "7mm", "确认人");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);

                            var j = 0;
                            for (var i = 0; i < datas.length; i++) {
                                if (datas[i]["sort"] < 10) {
                                    LODOP.ADD_PRINT_TEXT((64 + 7 * i) + "mm", "10mm", "25mm", "7mm", datas[i]["inventoryName"]);
                                    LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                                    LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                                    LODOP.ADD_PRINT_TEXT((64 + 7 * i) + "mm", "35mm", "20mm", "7mm", datas[i]["pNum"]);
                                    LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                                    LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                                    if (datas[i]["sort"] == 1) {
                                        //LODOP.ADD_PRINT_TEXT("64mm", "92mm", "98mm", "59mm", datas[i]["pRemark"]); document.getElementById("pp").innerHTML
                                        LODOP.ADD_PRINT_HTM("57mm", "77.5mm", "113mm", "119mm", '<div style="font-size: 11px;">' + datas[i]["pRemark"] + '</div>');
                                        //LODOP.SET_PRINT_STYLEA(0, "FontSize", 1);
                                        //LODOP.SET_PRINT_STYLEA(0, "Alignment", 1);
                                        LODOP.SET_PRINT_MODE("PRINT_PAGE_PERCENT", "Full-Page");
                                    }

                                }
                                else if (datas[i]["sort"] > 9 && datas[i]["sort"] < 14) {
                                    LODOP.ADD_PRINT_TEXT((141 + 7 * j) + "mm", "10mm", "25mm", "7mm", datas[i]["inventoryName"]);
                                    LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                                    LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                                    LODOP.ADD_PRINT_TEXT((141 + 7 * j) + "mm", "35mm", "20mm", "7mm", datas[i]["pNum"]);
                                    LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                                    LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                                    //if (datas[i]["sort"] == 10) {
                                    //    LODOP.ADD_PRINT_TEXT("141mm", "92mm", "98mm", "24mm", datas[i]["pRemark"]);
                                    //    LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                                    //    LODOP.SET_PRINT_STYLEA(0, "Alignment", 1);
                                    //}

                                    j++;
                                }
                            }






                            LODOP.ADD_PRINT_TEXT("190mm", "10mm", "25mm", "7mm", "原料确认");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("197mm", "10mm", "25mm", "7mm", "催化剂确认");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("204mm", "10mm", "25mm", "7mm", "氮气置换");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("211mm", "10mm", "25mm", "7mm", "脱水");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("218mm", "10mm", "25mm", "7mm", "开始加料");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("225mm", "10mm", "25mm", "7mm", "加料结束");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("232mm", "10mm", "25mm", "7mm", "熟化结束");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("239mm", "10mm", "25mm", "7mm", "冷却脱气结束");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("246mm", "10mm", "25mm", "7mm", "中和/漂色");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("253mm", "10mm", "25mm", "7mm", "放料/入罐");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("270mm", "10mm", "25mm", "7mm", "备注");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.ADD_PRINT_TEXT("270mm", "40mm", "150mm", "7mm", "");
                            LODOP.SET_PRINT_STYLEA(0, "FontSize", 9);
                            LODOP.SET_PRINT_STYLEA(0, "Alignment", 2);
                            LODOP.NewPage();

                            //}

                            //LODOP.PREVIEW();
                            LODOP.PRINT_DESIGN();
                            window.blur();
                        }
                    });
                }

            });
            table.on('toolbar(titles)', function (obj) {
                var data = obj.data;
                var layEvent = obj.event;
                var tr = obj.tr;
                var tableId = "titles";
                if (layEvent === 'download') {
                    window.open("./images/价格表导入模板.xlsx");
                }
                if (layEvent === 'upload') {

                }
                if (layEvent === 'delete') {
                    if (checkdata.length == 0) {
                        alert("请勾选数据");
                    } else {
                        var idlist = "";
                        for (var i = 0; i < checkdata.length; i++) {
                            idlist += checkdata[i]["id"] + ",";
                        }
                        $.post("ajax/DeleteSale.aspx", { id: idlist }, function (data) {
                            if (data.code == "0") {
                                layer.msg(data.msg);
                            } else {
                                layer.msg(data.msg);
                            }
                        });
                    }
                }
                //if (layEvent === 'print') {
                //    console.log("begin");
                //    //if (checkdata.length == 0) {
                //    //    alert("请勾选数据");
                //    //} else {
                //    //    var idlist = "";
                //    //    for (var i = 0; i < checkdata.length; i++) {
                //    //        idlist += checkdata[i]["id"] + ",";
                //    //    }
                //    //    $.post("ajax/PrintDocx.aspx", { id: idlist }, function (data) {
                //    //        if (data.code == "0") {
                //    //            layer.msg(data.msg);
                //    //        } else {
                //    //            layer.msg(data.msg);
                //    //        }
                //    //    });
                //    //}

                //}
                //if (layEvent === 'download') {
                //    alert("del");
                //}
                //if (layEvent === 'del') {
                //    console.log("del");
                //}
                //if (layEvent === 'add') {
                //    var index = layer.open({
                //        area: ['500px', '300px'],
                //        title: '新增',
                //        type: 2,
                //        content: './AddMaterial.aspx',
                //        end: function () {
                //            table.reload('titles', {
                //                url: 'ajax/GetMaterialList.aspx',
                //                page: {
                //                    curr: 1
                //                }, where: {}
                //            })
                //        }
                //    });

                //    //layer.full(index);
                //}
            });
        })
        function getCustomer() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetPerson.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#worker").empty();//清空下拉框的值
                    $('#worker').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#worker').append(new Option(item.cPersonCode+item.cPersonName, item.cPersonCode));// 下拉菜单里添加元素
                    });
                    $("#worker").val("<%=gett().Rows[0]["workerID"]%>");
                    layui.form.render("select");//重新渲染 固定写法
                    
                }
            });
        };
    </script>
</body>
</html>




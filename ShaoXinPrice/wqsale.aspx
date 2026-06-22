<%@ Page Language="C#" AutoEventWireup="true" CodeFile="wqsale.aspx.cs" Inherits="wqsale" %>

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
        <div class="layui-header" lay-allowclose="true">
            <div class="layui-logo layui-hide-xs layui-bg-black">万青ERP</div>
            <ul class="layui-nav layui-layout-left">
                <li class="layui-nav-item layui-show-xs-inline-block layui-hide-sm" lay-header-event="menuLeft">
                    <i class="layui-icon layui-icon-spread-left"></i>
                </li>
            </ul>
            <ul class="layui-nav layui-layout-right">
                <li class="layui-nav-item layui-hide layui-show-md-inline-block"><%=GetUsername() %>
                <dl class="layui-nav-child">
                        <dd><a href="">刷新</a></dd>
                        <dd><a href="#" onclick="changepsd()">修改密码</a></dd>
                    </dl>
                </li>
                <li class="layui-nav-item" lay-header-event="menuRight" lay-unselect>
                    <a href="login.aspx">
                        <i class="layui-icon layui-icon-logout"></i>
                    </a>
                </li>
            </ul>
        </div>

        <div class="layui-side layui-bg-black">
            <div class="layui-side-scroll">
                <!-- 左侧导航区域（可配合layui已有的垂直导航） -->
                <ul class="layui-nav layui-nav-tree" lay-filter="test">
                    <li class="layui-nav-item"><a href="wqindex.aspx">主页</a></li>
                    <li class="layui-nav-item"><a href="wqpersons.aspx" target="_blank">人员管理</a></li>
                    <li class="layui-nav-item"><a href="login2.aspx" target="_blank">报工台</a></li>
                    <li class="layui-nav-item"><a href="wqsale.aspx">销售管理</a></li>
                    <li class="layui-nav-item">
                        <a class="" href="javascript:;">生产管理</a>
                        <dl class="layui-nav-child">
                            <dd><a href="wqproduct.aspx">生产计划</a></dd>
                            <dd><a href="wqdispatch.aspx">派工管理</a></dd>
                            <dd><a href="wqreportwork.aspx">报工管理</a></dd>
                            <dd><a href="wqprice.aspx">工序价格</a></dd>
                            <dd><a href="report8.aspx">生产日报表</a></dd>
                            <dd><a href="report9.aspx">不良件登记表</a></dd>
                        </dl>
                    </li>
                    <li class="layui-nav-item">
                        <a href="javascript:;">看板管理</a>
                        <dl class="layui-nav-child">
                            <dd><a href="report.aspx" target="_blank">生产车间智慧大屏总表</a></dd>
                            <dd><a href="report2.aspx" target="_blank">割料车间智慧大屏</a></dd>
                            <dd><a href="report3.aspx" target="_blank">锻造车间智慧大屏</a></dd>
                            <dd><a href="report4.aspx" target="_blank">热处理车间智慧大屏</a></dd>
                            <dd><a href="report5.aspx" target="_blank">粗车车间智慧大屏</a></dd>
                            <dd><a href="report6.aspx" target="_blank">精车车间智慧大屏</a></dd>
                            <dd><a href="report7.aspx" target="_blank">质检包装车间智慧大屏</a></dd>
                        </dl>
                    </li>
                </ul>
            </div>
        </div>
        <div class="layui-body">
            <form class="layui-form" action="">
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">销售订单哈</label>
                            <div class="layui-input-inline">
                                <input type="text" name="salecode" id="salecode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">订单日期</label>
                            <div class="layui-inline" id="test-range">
                                <div class="layui-input-inline">
                                    <input type="text" id="startDate" class="layui-input" autocomplete="off" placeholder="开始日期">
                                </div>
                                <div class="layui-input-inline">
                                    <input type="text" id="endDate" class="layui-input" autocomplete="off" placeholder="结束日期">
                                </div>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">客户名称</label>
                            <div class="layui-input-inline">
                                <input type="text" name="customer" id="customer" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">备注</label>
                            <div class="layui-input-inline">
                                <input type="text" name="remark" id="remark" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                    </div>
                </div>
            </form>

            <table class="layui-table" id="titles" lay-filter="titles" style="padding: 15px;"></table>

        </div>
    </div>
    <script type="text/html" id="toolbars">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs" lay-event="download">导出模板</button>
            <input type="file" class="layui-btn layui-btn-primary" style="display: none;" id="file" accept=".xlsx">
            <button class="layui-btn layui-btn-xs" onclick="upload()">数据导入</button>
            <%--<button class="layui-btn  layui-btn-xs" lay-event="delete">批量删除</button>--%>
        </div>
    </script>
    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs " lay-event="upload">同步上传</button>
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del">删除</button>
        </div>
    </script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>


        layui.use(['element', 'table', 'laypage', 'jquery', 'laydate', 'util', 'layer', 'form'], function ($, laydate, util, layer, table, form) {
            var table = layui.table;
            var element = layui.element
                , layer = layui.layer
                , util = layui.util
                , $ = layui.$;
            var laydate = layui.laydate;
            var form = layui.form;
            laydate.render({
                elem: '#test-range' //开始时间和结束时间所在 input 框的父选择器
                //设置开始日期、日期日期的 input 选择器
                , range: ['#startDate', '#endDate'],
                change: function (value, date) {
                    var salecode = $('#salecode').val();
                    var startDate = value.substring(0, 10);
                    var endDate = value.substring(value.length - 10, value.length);
                    var customer = $('#customer').val();
                    var remark = $('#remark').val();
                    var table = layui.table;
                    //var customerID = $('#customerID').val();
                    table.reload('titles', {
                        url: 'ajax/WQGetSaleList.aspx',
                        page: {
                            curr: 1
                        }, where: { salecode: salecode, customer: customer, startDate: startDate, endDate: endDate, remark: remark }
                    })
                },
                done: function () {
                }
            });
            $('#salecode').on("input", function (e) {
                //var salecode = $('#salecode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var salecode = e.delegateTarget.value;
                var remark = $('#remark').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetSaleList.aspx',
                    page: {
                        curr: 1
                    }, where: { salecode: salecode, customer: customer, startDate: startDate, endDate: endDate, remark: remark }
                })

            })
            $('#customer').on("input", function (e) {
                //var salecode = $('#salecode').val();
                var salecode = $('#salecode').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var customer = e.delegateTarget.value;
                var remark = $('#remark').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetSaleList.aspx',
                    page: {
                        curr: 1
                    }, where: { salecode: salecode, customer: customer, startDate: startDate, endDate: endDate, remark: remark }
                })

            })
            $('#remark').on("input", function (e) {
                //var salecode = $('#salecode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var remark = e.delegateTarget.value;
                var salecode = $('#salecode').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetSaleList.aspx',
                    page: {
                        curr: 1
                    }, where: { salecode: salecode, customer: customer, startDate: startDate, endDate: endDate, remark: remark }
                })

            })
            //头部事件
            util.event('lay-header-event', {
                //左侧菜单事件
                menuLeft: function (othis) {
                    //layer.msg('展开左侧菜单的操作', { icon: 0 });
                }
                , menuRight: function () {
                    layer.open({
                        type: 1
                        , title: '更多'
                        , content: '<div style="padding: 15px;">处理右侧面板的操作</div>'
                        , area: ['260px', '100%']
                        , offset: 'rt' //右上角
                        , anim: 5
                        , shadeClose: true
                        , scrollbar: false
                    });
                }
            });
            table.render({
                elem: "#titles",
                //data: eval(data.data),
                url: 'ajax/WQGetSaleList.aspx',
                where: { weight: "", userName: "" },
                page: true,
                title: '已选择的生产确认单',
                toolbar: '#toolbars',
                totalRow: true,
                loading: true,
                fiexdRowHeight: false,
                numbers: true,
                //autoColumnWidth: {init:true},
                cols: [[
                    //{ type: "checkbox", fixed: 'left', width: 40 },

                    { type: 'numbers', title: '序号', width: 40, fixed: 'left' },
                    {
                        field: 'btn',
                        width: 50,
                        align: 'center',
                        templet: function (d) {
                            return '<a style="width: 100%; height: 100%;cursor: pointer;" lay-event="addRowTable">+</a>'
                        }
                    },
                    { field: "saleCode", title: "销售订单号", width: 220, align: "center" },
                    { field: "saleDate", title: "订单日期", width: 220, align: "center" },
                    { field: "customer", title: "客户", width: 220, align: "center" },
                    { field: "business", title: "业务类型", width: 220, align: "center" },
                    { field: "saleType", title: "销售类型", width: 220, align: "center" },
                    { field: "payType", title: "支付方式", width: 220, align: "center" },
                    { field: "department", title: "销售部门", width: 220, align: "center" },
                    { field: "uid", title: "U8销售订单号", width: 220, align: "center" },
                    { field: "remark", title: "备注", width: 120, align: "center" },
                    //{ field: "status2", title: "状态", align: "center" },
                    { title: "操作", align: "center", width: 120, toolbar: '#toolbar' },
                    //{ field: "printnum", title: "打印份数", align: "center", edit: true },
                    //{ fixed: 'right', title: "打印", width: 150, align: 'center', toolbar: '#toolbar2' }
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
                //var tr = obj.tr; //获得当前行 tr 的 DOM 对象（如果有的话）
                var $this = $(this);
                var tr = $this.parents('tr');
                var trIndex = tr.data('index');
                if (layEvent === 'del') { //删除
                    layer.confirm('真的删除行么', function (index) {
                        layer.close(index);
                        $.post("ajax/WQDeleteSale.aspx", { id: data.id }, function (data) {
                            if (data.code == "0") {
                                layer.msg(data.msg);
                                 obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                            } else {
                                layer.msg(data.msg);
                            }
                        });
                    });

                }
                if (layEvent == 'upload') {
                    $.post("ajax/WQAddSaleOrder.aspx", { id: data.id }, function (data) {
                        if (data.code == "0") {
                            layer.msg(data.msg);
                        } else {
                            layer.msg(data.msg);
                        }
                    });
                    //$.post("ajax/WQAddSaleOrder.aspx", { id: data.id}, function (data) {
                    //        if (data.state == "0") {
                    //            layer.msg(data.ErrorMsg);
                    //        } else {
                    //            layer.msg(data.ErrorMsg);
                    //        }
                    //    });
                    //var data = obj.data; // 获得当前行数据
                    //if (obj.event === 'expand') {
                    //    // 展开逻辑
                    //    expandRow(obj.tr); // 假设expandRow是展开行的函数
                    //}// 外围的table的id + tableIn_ + 当前的tr的data-index

                    //window.open("ProductionUpdate.aspx?id=" + data.id);
                    //$.post("ajax/DeleteQuote.aspx", { id: data.id, userName: "" }, function (data) {
                    //        if (data.code == "0") {
                    //            layer.msg(data.msg);
                    //        } else {
                    //            layer.msg(data.msg);
                    //        }
                    //    });
                }
                if (layEvent === 'addRowTable') {
                    console.log(data.saleCode);
                    // 外围的table的id + tableIn_ + 当前的tr的data-index
                    $(this).attr('lay-event', 'fold').html('-');
                    var tableId = 'tableOut_tableIn_' + trIndex;
                    var _html = [
                        '<tr class="table-item">',
                        '<td colspan="' + tr.find('td').length + '" style="padding: 6px 12px;">',
                        '<table id="' + tableId + '"></table>',
                        '</td>',
                        '</tr>'
                    ];
                    tr.after(_html.join('\n'));
                    // 渲染table
                    $.ajax({
                        type: "post",
                        url: "ajax/WQGetSaleDetail.aspx",
                        data: { salecode: data.saleCode },
                        dataType: "json",
                        success: function (data) {
                            table.render({
                                elem: '#' + tableId,
                                data: eval(data.data),
                                //url: 'ajax/WQGetSaleDetail.aspx',
                                //where: { salecode: data.saleCode},
                                cols: [[
                                    { field: "inventoryCode", title: "存货编号", width: 120, align: "center" },
                                    { field: "inventoryName", title: "存货名称", width: 120, align: "center" },
                                    { field: "spec", title: "牌号", width: 120, align: "center" },
                                    { field: "quantity", title: "数量", width: 120, align: "center" },
                                    { field: "unit", title: "计量单位", width: 120, align: "center" },
                                    { field: "price", title: "不含税单价", width: 120, align: "center" },
                                    { field: "taxprice", title: "含税单价", width: 120, align: "center" },
                                    { field: "tax", title: "税率", width: 120, align: "center" },
                                    { field: "amount", title: "不含税金额", width: 120, align: "center" },
                                    { field: "taxamount", title: "含税金额", width: 120, align: "center" },
                                    { field: "taxamounts", title: "税额", width: 120, align: "center" },
                                    { field: "completeDate", title: "预完工日期", width: 150, align: "center" },
                                    { field: "sendDate", title: "预发货日期", width: 150, align: "center" },
                                ]],

                            });
                        }
                    });

                    // $(window).resize();

                }
                if (layEvent === 'fold') {
                    $(this).attr('lay-event', 'addRowTable').html('+');
                    tr.next().remove();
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
                    window.open("./images/万青销售导入模板.xlsx");
                    //window.open("./images/app-debug.apk");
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

        function upload() {
            $("#file").click();
            $('#file').change(function (e) {
                var fileName = e.target.files[0];//js 获取文件对象
                if (fileName !== undefined) {
                    var file_typename = fileName.name.substring(fileName.name.lastIndexOf('.'));
                    if (file_typename === '.xlsx') {
                        $("#filename").css("display", "block");
                        $("#filename").val(fileName.name);
                        UpladFile(fileName);
                    } else {
                        layer.msg("请选择正确的文件类型！")
                    }
                } else {
                    layer.msg("请选择正确的文件！")
                }
            });
        }
        function UpladFile(fileObj) {
            var form = new FormData();
            form.append("file", fileObj);
            form.append("username", "<%=GetUsername()%>");
            $.ajax({
                beforeSend: function () {
                    layui.layer.load();
                },
                url: 'ajax/UploadSale.aspx',
                type: 'POST',
                data: form,
                dataType: 'JSON',
                cache: false,
                processData: false,
                contentType: false,
                success: function (data) {
                    layui.layer.closeAll();
                    if (data.code == "0") {
                        layer.msg(data.msg);
                        var table = layui.table;
                        table.reload('titles', {
                            url: 'ajax/WQGetSaleList.aspx',
                            page: {
                                curr: 1
                            }, where: { salecode: "", customer: "", startDate: "", endDate: "", remark: "" }
                        })
                    } else {
                        var r = confirm(data.msg);
                        if (r == true) {
                            window.location.reload();
                        }
                        else {
                            window.location.reload();
                        }
                        //alert(data.msg);
                        //location.reload();
                    }

                },
                error: function (data) {
                    alert(data.msg);
                }
            });
        }
        function changepsd() {
            layer.open({
                type: 2
                , title: '编辑'
                , content: './wqpersons3.aspx?id=' + "<%=GetUsername()%>"
                , area: ['25%', '100%']
                , offset: 'rt' //右上角
                , anim: 5
                , shadeClose: true
                , scrollbar: false
            });
        }
    </script>
</body>
</html>


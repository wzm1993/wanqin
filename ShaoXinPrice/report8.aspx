<%@ Page Language="C#" AutoEventWireup="true" CodeFile="report8.aspx.cs" Inherits="report8" %>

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
        <div class="layui-body" id="test">
            <form class="layui-form" action="">
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">存货编码</label>
                            <div class="layui-input-inline">
                                <input type="text" name="inventoryCode" id="inventoryCode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">日期区间</label>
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
                            <label class="layui-form-label">销售订单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="saleCode" id="saleCode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">生产单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="productCode" id="productCode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">详细工序</label>
                            <div class="layui-input-inline">
                                <input type="text" name="bomName" id="bomName" lay-verify="" autocomplete="off" class="layui-input">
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
            <button class="layui-btn  layui-btn-xs" lay-event="download">导出</button>
        </div>
    </script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        layui.use(['element', 'table', 'laypage', 'jquery', 'laydate', 'util', 'layer', 'form'], function () {
            var laydate = layui.laydate;

            laydate.render({
                elem: '#test-range' //开始时间和结束时间所在 input 框的父选择器
                //设置开始日期、日期日期的 input 选择器
                , range: ['#startDate', '#endDate'],
                //value:[getRecentDay(-1)+' - '+getRecentDay(-0)],//[getRecentDay(-1),getRecentDay(-0)],
                change: function (value, date) {
                    var inventoryCode = $('#inventoryCode').val();
                    var saleCode = $('#saleCode').val();
                    var productCode = $('#productCode').val();
                    var bomName = $('#bomName').val();
                    var startDate = value.substring(0, 10);
                    var endDate = value.substring(value.length - 10, value.length);
                    var table = layui.table;
                    var titlelist = [
                        { field: "cInvCode", title: "存货编码", width: 180, align: "center" },
                        { field: "SoCode", title: "销售订单号", width: 150, align: "center" },
                        { field: "MoCode", title: "生产单号", width: 180, align: "center" },
                        { field: "orderType", title: "生产类型", width: 100, align: "center" },
                        { field: "SONum", title: "订单数量", width: 100, align: "center" },
                        { field: "Qty", title: "生产数量", width: 150, align: "center" },
                        { field: "cInvName", title: "生产工序", width: 100, align: "center" },
                        { field: "Description", title: "详细工序", width: 100, align: "center" },
                        { field: "QuantitySum", title: "合计", width: 100, align: "center" },
                    ];
                    $.ajax({
                        url: "ajax/WQGetReport8Date.aspx?startDate=" + startDate + "&endDate=" + endDate + "&inventoryCode=" + inventoryCode + "&saleCode=" + saleCode + "&productCode=" + productCode + "&bomName=" + bomName,
                        dataType: 'json',
                        contentType: "application/json",
                        type: 'post',
                        async: false,
                        success: function (data) {
                            var datas = eval(data.data);

                            if (data.totalRow > 0) {
                                for (var i = 0; i < data.totalRow; i++) {
                                    today = new Date(datas[i].dDate);
                                    var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                                    titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                                }
                            }
                        }
                    });
                    //var today = new Date();
                    //if (startDate == "" && endDate == "") {

                    //    today.setDate(today.getDate() - 15);
                    //    for (var i = 0; i < 30; i++) {
                    //        var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                    //        titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                    //        today.setDate(today.getDate() + (1));
                    //    }
                    //}
                    //if (startDate != "" && endDate == "") {
                    //    today = new Date(startDate);
                    //    for (var i = 0; i < 30; i++) {
                    //        console.log(2);
                    //        var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                    //        titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                    //        today.setDate(today.getDate() + (1));
                    //    }
                    //}
                    //if (startDate == "" && endDate != "") {
                    //    console.log(3);
                    //    today = new Date(endDate);
                    //    today.setDate(today.getDate() - 30);
                    //    for (var i = 0; i < 30; i++) {
                    //        var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                    //        titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                    //        today.setDate(today.getDate() + (1));
                    //    }
                    //}
                    //if (startDate != "" && endDate != "") {
                    //    console.log(4);
                    //    var bdate = daysBetween(startDate, endDate);
                    //    console.log(bdate);
                    //    today = new Date(startDate);
                    //    //today.setDate(today.getDate() - bdate);
                    //    for (var i = 0; i < bdate + 1; i++) {
                    //        var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                    //        titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                    //        today.setDate(today.getDate() + (1));
                    //    }
                    //}
                    //var customerID = $('#customerID').val();
                    table.reload('titles', {
                        url: 'ajax/WQGetReport8.aspx',
                        cols: [titlelist],
                        page: {
                            curr: 1
                        }, where: { inventoryCode: inventoryCode, startDate: startDate, endDate: endDate }
                    })
                },
                done: function () {

                }
            });
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            $('#inventoryCode').on("input", function (e) {
                var inventoryCode = e.delegateTarget.value;
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var saleCode = $('#saleCode').val();
                var productCode = $('#productCode').val();
                var bomName = $('#bomName').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                var titlelist = [
                    { field: "cInvCode", title: "存货编码", width: 180, align: "center" },
                    { field: "SoCode", title: "销售订单号", width: 150, align: "center" },
                    { field: "MoCode", title: "生产单号", width: 180, align: "center" },
                    { field: "orderType", title: "生产类型", width: 100, align: "center" },
                    { field: "SONum", title: "订单数量", width: 100, align: "center" },
                    { field: "Qty", title: "生产数量", width: 150, align: "center" },
                    { field: "cInvName", title: "生产工序", width: 100, align: "center" },
                    { field: "Description", title: "详细工序", width: 100, align: "center" },
                    { field: "QuantitySum", title: "合计", width: 100, align: "center" },
                ];
                $.ajax({
                    url: "ajax/WQGetReport8Date.aspx?startDate=" + startDate + "&endDate=" + endDate + "&inventoryCode=" + inventoryCode + "&saleCode=" + saleCode + "&productCode=" + productCode + "&bomName=" + bomName,
                    dataType: 'json',
                    contentType: "application/json",
                    type: 'post',
                    async: false,
                    success: function (data) {
                        var datas = eval(data.data);

                        if (data.totalRow > 0) {
                            for (var i = 0; i < data.totalRow; i++) {
                                today = new Date(datas[i].dDate);
                                var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                                titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                            }
                        }
                    }
                });
                table.reload('titles', {
                    url: 'ajax/WQGetReport8.aspx',
                    cols: [titlelist],
                    page: {
                        curr: 1
                    }, where: { inventoryCode: inventoryCode, startDate: startDate, endDate: endDate,saleCode:saleCode,productCode:productCode,bomName:bomName }
                })
            })
            $('#saleCode').on("input", function (e) {
                var inventoryCode = $('#inventoryCode').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var saleCode = e.delegateTarget.value;
                var productCode = $('#productCode').val();
                var bomName = $('#bomName').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                var titlelist = [
                    { field: "cInvCode", title: "存货编码", width: 180, align: "center" },
                    { field: "SoCode", title: "销售订单号", width: 150, align: "center" },
                    { field: "MoCode", title: "生产单号", width: 180, align: "center" },
                    { field: "orderType", title: "生产类型", width: 100, align: "center" },
                    { field: "SONum", title: "订单数量", width: 100, align: "center" },
                    { field: "Qty", title: "生产数量", width: 150, align: "center" },
                    { field: "cInvName", title: "生产工序", width: 100, align: "center" },
                    { field: "Description", title: "详细工序", width: 100, align: "center" },
                    { field: "QuantitySum", title: "合计", width: 100, align: "center" },
                ];
                $.ajax({
                    url: "ajax/WQGetReport8Date.aspx?startDate=" + startDate + "&endDate=" + endDate + "&inventoryCode=" + inventoryCode + "&saleCode=" + saleCode + "&productCode=" + productCode + "&bomName=" + bomName,
                    dataType: 'json',
                    contentType: "application/json",
                    type: 'post',
                    async: false,
                    success: function (data) {
                        var datas = eval(data.data);

                        if (data.totalRow > 0) {
                            for (var i = 0; i < data.totalRow; i++) {
                                today = new Date(datas[i].dDate);
                                var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                                titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                            }
                        }
                    }
                });
                table.reload('titles', {
                    url: 'ajax/WQGetReport8.aspx',
                    cols: [titlelist],
                    page: {
                        curr: 1
                    }, where: { inventoryCode: inventoryCode, startDate: startDate, endDate: endDate,saleCode:saleCode,productCode:productCode,bomName:bomName }
                })
            })
            $('#productCode').on("input", function (e) {
                var inventoryCode = $('#inventoryCode').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var saleCode = $('#saleCode').val();
                var productCode = e.delegateTarget.value;
                var bomName = $('#bomName').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                var titlelist = [
                    { field: "cInvCode", title: "存货编码", width: 180, align: "center" },
                    { field: "SoCode", title: "销售订单号", width: 150, align: "center" },
                    { field: "MoCode", title: "生产单号", width: 180, align: "center" },
                    { field: "orderType", title: "生产类型", width: 100, align: "center" },
                    { field: "SONum", title: "订单数量", width: 100, align: "center" },
                    { field: "Qty", title: "生产数量", width: 150, align: "center" },
                    { field: "cInvName", title: "生产工序", width: 100, align: "center" },
                    { field: "Description", title: "详细工序", width: 100, align: "center" },
                    { field: "QuantitySum", title: "合计", width: 100, align: "center" },
                ];
                $.ajax({
                    url: "ajax/WQGetReport8Date.aspx?startDate=" + startDate + "&endDate=" + endDate + "&inventoryCode=" + inventoryCode + "&saleCode=" + saleCode + "&productCode=" + productCode + "&bomName=" + bomName,
                    dataType: 'json',
                    contentType: "application/json",
                    type: 'post',
                    async: false,
                    success: function (data) {
                        var datas = eval(data.data);

                        if (data.totalRow > 0) {
                            for (var i = 0; i < data.totalRow; i++) {
                                today = new Date(datas[i].dDate);
                                var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                                titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                            }
                        }
                    }
                });
                table.reload('titles', {
                    url: 'ajax/WQGetReport8.aspx',
                    cols: [titlelist],
                    page: {
                        curr: 1
                    }, where: { inventoryCode: inventoryCode, startDate: startDate, endDate: endDate,saleCode:saleCode,productCode:productCode,bomName:bomName }
                })
            })
            $('#bomName').on("input", function (e) {
                var inventoryCode = $('#inventoryCode').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var saleCode = $('#saleCode').val();
                var productCode = $('#productCode').val();
                var bomName = e.delegateTarget.value;
                var table = layui.table;
                //var customerID = $('#customerID').val();
                var titlelist = [
                    { field: "cInvCode", title: "存货编码", width: 180, align: "center" },
                    { field: "SoCode", title: "销售订单号", width: 150, align: "center" },
                    { field: "MoCode", title: "生产单号", width: 180, align: "center" },
                    { field: "orderType", title: "生产类型", width: 100, align: "center" },
                    { field: "SONum", title: "订单数量", width: 100, align: "center" },
                    { field: "Qty", title: "生产数量", width: 150, align: "center" },
                    { field: "cInvName", title: "生产工序", width: 100, align: "center" },
                    { field: "Description", title: "详细工序", width: 100, align: "center" },
                    { field: "QuantitySum", title: "合计", width: 100, align: "center" },
                ];
                $.ajax({
                    url: "ajax/WQGetReport8Date.aspx?startDate=" + startDate + "&endDate=" + endDate + "&inventoryCode=" + inventoryCode + "&saleCode=" + saleCode + "&productCode=" + productCode + "&bomName=" + bomName,
                    dataType: 'json',
                    contentType: "application/json",
                    type: 'post',
                    async: false,
                    success: function (data) {
                        var datas = eval(data.data);

                        if (data.totalRow > 0) {
                            for (var i = 0; i < data.totalRow; i++) {
                                today = new Date(datas[i].dDate);
                                var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                                titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                            }
                        }
                    }
                });
                table.reload('titles', {
                    url: 'ajax/WQGetReport8.aspx',
                    cols: [titlelist],
                    page: {
                        curr: 1
                    }, where: { inventoryCode: inventoryCode, startDate: startDate, endDate: endDate,saleCode:saleCode,productCode:productCode,bomName:bomName }
                })
            })
            var titlelist = [
                { field: "cInvCode", title: "存货编码", width: 180, align: "center" },
                { field: "SoCode", title: "销售订单号", width: 150, align: "center" },
                { field: "MoCode", title: "生产单号", width: 180, align: "center" },
                { field: "orderType", title: "生产类型", width: 100, align: "center" },
                { field: "SONum", title: "订单数量", width: 100, align: "center" },
                { field: "Qty", title: "生产数量", width: 150, align: "center" },
                { field: "cInvName", title: "生产工序", width: 100, align: "center" },
                { field: "Description", title: "详细工序", width: 100, align: "center" },
                { field: "QuantitySum", title: "合计", width: 100, align: "center" },
            ];
            $.ajax({
                url: "ajax/WQGetReport8Date.aspx?startDate=" + $('#startDate').val() + "&endDate=" + $('#endDate').val() + "&inventoryCode=" + $('#inventoryCode').val()+ "&saleCode=" + $('#saleCode').val() + "&productCode=" + $('#productCode').val() + "&bomName=" + $('#bomName').val(),
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                async: false,
                success: function (data) {
                    var datas = eval(data.data);

                    if (data.totalRow > 0) {
                        for (var i = 0; i < data.totalRow; i++) {
                            today = new Date(datas[i].dDate);
                            var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
                            titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
                        }
                    }
                }
            });
            //var today = new Date();
            //if ($('#startDate').val() == "" && $('#endDate').val() == "") {
            //    today.setDate(today.getDate() - 15);
            //    for (var i = 0; i < 30; i++) {
            //        var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
            //        titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
            //        today.setDate(today.getDate() + (1));
            //    }
            //}
            //if ($('#startDate').val() != "" && $('#endDate').val() == "") {
            //    today = new Date($('#startDate').val());
            //    for (var i = 0; i < 30; i++) {
            //        var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
            //        titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
            //        today.setDate(today.getDate() + (1));
            //    }
            //}
            //if ($('#startDate').val() == "" && $('#endDate').val() != "") {
            //    today = new Date($('#endDate').val());
            //    today.setDate(today.getDate() - 30);
            //    for (var i = 0; i < 30; i++) {
            //        var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
            //        titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
            //        today.setDate(today.getDate() + (1));
            //    }
            //}
            //if ($('#startDate').val() != "" && $('#endDate').val() != "") {
            //    var bdate = daysBetween($('#startDate').val(), $('#endDate').val());
            //    today = new Date($('#startDate').val());
            //    //today.setDate(today.getDate() - bdate);
            //    for (var i = 0; i < bdate + 1; i++) {
            //        var fdate = today.getFullYear() + "-" + (today.getMonth() + 1) + "-" + today.getDate();
            //        titlelist.push({ field: fdate, title: fdate, width: 120, align: "center" });
            //        today.setDate(today.getDate() + (1));
            //    }
            //}
            var table = layui.table;
            var inventoryCode = $('#inventoryCode').val();
            var startDate = $('#startDate').val();
            var endDate = $('#endDate').val();
            var saleCode = $('#saleCode').val();
                var productCode = $('#productCode').val();
                var bomName = $('#bomName').val();
            table.render({
                elem: "#titles",
                //data: eval(data.data),
                url: 'ajax/WQGetReport8.aspx',
                where: { inventoryCode: inventoryCode, startDate: startDate, endDate: endDate,saleCode:saleCode,productCode:productCode,bomName:bomName },
                page: true,
                title: '工票',
                toolbar: '#toolbars',
                totalRow: true,
                loading: true,
                fiexdRowHeight: false,
                numbers: true,
                //autoColumnWidth: {init:true},
                cols: [titlelist],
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
            });
            table.on('toolbar(titles)', function (obj) {
                var data = obj.data;
                var layEvent = obj.event;
                var tr = obj.tr;
                var inventoryCode = $('#inventoryCode').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var saleCode = $('#saleCode').val();
                var productCode = $('#productCode').val();
                var bomName = $('#bomName').val();
                var tableId = "titles";
                if (layEvent === 'download') {
                    $.post("ajax/WQDownLoadWork.aspx", { inventoryCode: inventoryCode, startDate: startDate, endDate: endDate,saleCode:saleCode,productCode:productCode,bomName:bomName }, function (data) {
                        if (data.code == "0") {
                            window.open("./images/" + data.msg);
                            layer.msg(data.msg);
                        } else {
                            layer.msg(data.msg);
                        }
                    });
                }
            })
        });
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
        function getRecentDay(day) {
            var today = new Date();
            var targetday_milliseconds = today.getTime() + 1000 * 60 * 60 * 24 * day;
            today.setTime(targetday_milliseconds);
            var tYear = today.getFullYear();
            var tMonth = today.getMonth();
            var tDate = today.getDate();
            tMonth = doHandleMonth(tMonth + 1);
            tDate = doHandleMonth(tDate);
            return tYear + "-" + tMonth + "-" + tDate;
        }
        function doHandleMonth(month) {
            var m = month;
            if (month.toString().length == 1) {
                m = "0" + month;
            }
            return m;
        }
        function daysBetween(date1, date2) {
            var oneDay = 24 * 60 * 60 * 1000; // 一天的毫秒数
            var firstDate = new Date(date1);
            var secondDate = new Date(date2);
            var diffDays = Math.round(Math.abs((firstDate - secondDate) / oneDay));
            return diffDays;
        }
    </script>
</body>
</html>


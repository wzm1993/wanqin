<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SearchSchedule.aspx.cs" Inherits="SearchSchedule" %>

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
            <form class="layui-form" action="" id="searchForm" runat="server">
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">工票号</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="gpnum" id="gpnum" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">批号</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="batch" id="batch" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">厂家</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="cj" id="cj" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">工序</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="bomName" id="bomName" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">接单人</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="worker" id="worker" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">班组人员</label>
                            <div class="layui-input-inline">
                                <input type="text" name="bz" id="bz" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">派工时间</label>
                            <div class="layui-input-inline">
                                <input type="text" name="workdate" id="workdate" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                         <div class="layui-inline">
                             <label class="layui-form-label"></label>
                             <button type="submit" class="layui-btn" lay-submit="" lay-filter="demo1">查询</button>
                        </div>
                    </div>
                </div>
            </form>
            <table class="layui-table" id="titles" lay-filter="titles" style="padding: 15px;"></table>
        </div>
    </div>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getgpnum();
        getbatch();
        getcj();
        getbomName();
        getworker();
        layui.use(['form', 'table', 'laypage', 'layedit', 'laydate'], function () {
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            var laydate = layui.laydate;
            laydate.render({
                elem: '#workdate',
                format: 'yyyy-MM-dd'
            });
            form.on('submit(demo1)', function (data) {
                parent.receiveData(data);
                parent.layer.closeAll();
                return false;
            });
           
        })
        //获取工票号 批次号 厂家 接单人 工序
        function getgpnum() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetSearch1.aspx?id="+<%=getid()%>,
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#gpnum").empty();//清空下拉框的值
                    $('#gpnum').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#gpnum').append(new Option(item.processCode, item.processCode));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getbatch() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetSearch2.aspx?id="+<%=getid()%>,
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#batch").empty();//清空下拉框的值
                    $('#batch').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#batch').append(new Option(item.heatNum, item.heatNum));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getcj() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetSearch3.aspx?id="+<%=getid()%>,
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#cj").empty();//清空下拉框的值
                    $('#cj').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#cj').append(new Option(item.cj , item.cj));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getbomName() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetSearch4.aspx?id="+<%=getid()%>,
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#bomName").empty();//清空下拉框的值
                    $('#bomName').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#bomName').append(new Option(item.bomName, item.bomName));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getworker() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetSearch5.aspx?id="+<%=getid()%>,
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#worker").empty();//清空下拉框的值
                    $('#worker').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#worker').append(new Option(item.workerID + item.worker, item.workerID));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
    </script>
</body>
</html>




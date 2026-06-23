<%@ Page Language="C#" AutoEventWireup="true" CodeFile="wqproduct.aspx.cs" Inherits="wqproduct" %>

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
        .layui-form-item .layui-inline {
        margin-right:0px;
        }
        .layui-form-item .layui-input-inline {
        width:160px;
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
                <li class="layui-nav-item" lay-unselect>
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
            <div class="layui-btn-container" style="margin: 15px;">
                <button class="layui-btn">待开工 未派单未完工<span class="layui-badge layui-bg-gray" id="span1">0</span></button>
                <button class="layui-btn">待完工 派单未完工<span class="layui-badge layui-bg-gray" id="span2">0</span></button>
                <button class="layui-btn">已完工 派单已完工<span class="layui-badge layui-bg-gray" id="span3">0</span></button>
            </div>
            <form class="layui-form" action="">
                <div>
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">生产订单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="MoCode" id="MoCode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">销售订单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="SoCode" id="SoCode" lay-verify="" autocomplete="off" class="layui-input">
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
                            <label class="layui-form-label">状态</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="status" id="status" style="-webkit-appearance: auto;" lay-filter="IFilter2" lay-verify="" lay-ver="" lay-search>
                                    <option value="0" >未完工</option>
                                    <option value="1" >已完工</option>
                                </select>
                            </div>
                            <%--<div class="layui-input-inline">
                                <input type="text" name="cInvName" id="cInvName" lay-verify="" autocomplete="off" class="layui-input">
                            </div>--%>
                            <input type="hidden" id="cInvName" value="">
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">上道报工量</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="status2" id="status2" style="-webkit-appearance: auto;" lay-filter="IFilter3" lay-verify="" lay-ver="" lay-search>
                                    <option value="0" >>0</option>
                                    <option value="1" >=0</option>
                                    <option value="2" >所有</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">客户名称</label>
                            <div class="layui-input-inline">
                                <input type="text" name="customer" id="customer" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">存货编码</label>
                            <div class="layui-input-inline">
                                <input type="text" name="cInvCode" id="cInvCode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        
                        <div class="layui-inline">
                            <label class="layui-form-label">车间</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="dep" id="dep" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-ver="" lay-search>
                                    <option value="" >--------</option>
                                    <option value="委外" >委外</option>
                                    <option value="割料" >割料</option>
                                    <option value="锻造" >锻造</option>
                                    <option value="热处理" >热处理</option>
                                    <option value="粗车" >粗车</option>
                                    <option value="精车" >精车</option>
                                    <option value="磨加工" >磨加工</option>
                                    <option value="外协" >外协</option>
                                    <option value="成品检验区" >成品检验区</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">工序</label>
                            <div class="layui-input-inline">
                                <input type="text" name="bomname" id="bomname" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">完工数量</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="status3" id="status3" style="-webkit-appearance: auto;" lay-filter="IFilter4" lay-verify="" lay-ver="" lay-search>
                                    <option value="0" ></option>
                                    <option value="1" >完工数量＜排产数量</option>
                                    <option value="2" >完工数量=排产数量</option>
                                    <option value="3" >完工数量＞排产数量</option>
<option value="4" >完工数量＜上工序报工量</option>
                                </select>
                            </div>
                        </div>
                    </div>
                </div>
            </form>

            <table class="layui-table" id="titles" lay-filter="titles" style="padding: 15px;"></table>

        </div>
    </div>
    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <%--<button class="layui-btn  layui-btn-xs " lay-event="update">同步上传</button>
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" style="display: none;">删除</button>--%>
            <button class="layui-btn  layui-btn-xs " lay-event="out1">委外领料</button>
            <button class="layui-btn  layui-btn-xs " lay-event="in1">采购入库</button>
        </div>
    </script>
    <script type="text/html" id="toolbars">
        <div class="layui-btn-container">
            <%--<button class="layui-btn  layui-btn-xs" lay-event="del">领料</button>--%>
            <%--<button class="layui-btn  layui-btn-xs" lay-event="outsource">委外领料</button>--%>
            <%--<button class="layui-btn  layui-btn-xs" lay-event="product">排产</button>--%>
            <%--<button class="layui-btn  layui-btn-xs" lay-event="print">打印流转卡</button>--%>
            <%--<button class="layui-btn  layui-btn-xs" lay-event="export">导出excel</button>
            <button class="layui-btn  layui-btn-xs" lay-event="store">完工入库</button>--%>
        </div>
    </script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        var aaa = 123;
        //割料 锻造 热处理 粗车 精车
        var spanElement = document.getElementById("span1");
        spanElement.textContent = "<%=GetNum1()%>";
        var spanElement = document.getElementById("span2");
        spanElement.textContent = "<%=GetNum2()%>";
        var spanElement = document.getElementById("span3");
        spanElement.textContent = "<%=GetNum3()%>";
        //layui.use(['element', 'layer', 'util'], function () {
        //    var element = layui.element
        //        , layer = layui.layer
        //        , util = layui.util
        //        , $ = layui.$;

        //    //头部事件
        //    util.event('lay-header-event', {
        //        //左侧菜单事件
        //        menuLeft: function (othis) {
        //            //layer.msg('展开左侧菜单的操作', { icon: 0 });
        //        }
        //        , menuRight: function () {
        //        }
        //    });

        //});
        layui.use(['element', 'table', 'laypage', 'jquery', 'laydate', 'util', 'layer', 'form'], function () {
            var laydate = layui.laydate;
            laydate.render({
                elem: '#test-range' //开始时间和结束时间所在 input 框的父选择器
                //设置开始日期、日期日期的 input 选择器
                , range: ['#startDate', '#endDate'],
                change: function (value, date) {
                    var MoCode = $('#MoCode').val();
                    var SoCode = $('#SoCode').val();
                    var cInvName = $('#cInvName').val();
                    var cInvCode = $('#cInvCode').val();
                    var customer = $('#customer').val();
                    var startDate = value.substring(0, 10);
                    var endDate = value.substring(value.length - 10, value.length);
                    var dep = $('#dep').val();
                    var bomname = $('#bomname').val();
                    var status = $('#status').val();
                    var status2 = $('#status2').val();
                    var status3 = $('#status3').val();
                    var table = layui.table;
                    //var customerID = $('#customerID').val();
                    table.reload('titles', {
                        url: 'ajax/WQGetOrderList.aspx',
                        page: {
                            curr: 1
                        }, where: { MoCode: MoCode,SoCode:SoCode, cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:status2,status3:status3,bomname:bomname }
                    })
                },
                done: function () {
                }
            });
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('select(IFilter)', function(data){
                var value = data.value; // 获取选中的值
                var SoCode = $('#SoCode').val();
                var cInvName = $('#cInvName').val();
                var cInvCode = $('#cInvCode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var MoCode = $('#MoCode').val();
                var status = $('#status').val();
                var status2 = $('#status2').val();
                var status3 = $('#status3').val();
                var bomname = $('#bomname').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: { MoCode: MoCode,SoCode:SoCode, cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:value,status:status,status2:status2,status3:status3,bomname:bomname }
                })
            });
            form.on('select(IFilter2)', function(data){
                var value = data.value; // 获取选中的值
                var SoCode = $('#SoCode').val();
                var cInvName = $('#cInvName').val();
                var cInvCode = $('#cInvCode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var MoCode = $('#MoCode').val();
                var status2 = $('#status2').val();
                var status3 = $('#status3').val();
                var dep = $('#dep').val();
                var bomname = $('#bomname').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: { MoCode: MoCode,SoCode:SoCode, cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:value,status2:status2,status3:status3,bomname:bomname }
                })
            });
            form.on('select(IFilter3)', function(data){
                var value = data.value; // 获取选中的值
                var SoCode = $('#SoCode').val();
                var cInvName = $('#cInvName').val();
                var cInvCode = $('#cInvCode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var MoCode = $('#MoCode').val();
                var status = $('#status').val();
                var status3 = $('#status3').val();
                var dep = $('#dep').val();
                var bomname = $('#bomname').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: { MoCode: MoCode,SoCode:SoCode, cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:value,status3:status3,bomname:bomname }
                })
            });
            form.on('select(IFilter4)', function(data){
                var value = data.value; // 获取选中的值
                var SoCode = $('#SoCode').val();
                var cInvName = $('#cInvName').val();
                var cInvCode = $('#cInvCode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var MoCode = $('#MoCode').val();
                var status = $('#status').val();
                var status2 = $('#status2').val();
                var dep = $('#dep').val();
                var bomname = $('#bomname').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: { MoCode: MoCode,SoCode:SoCode, cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:status2,status3:value,bomname:bomname }
                })
            });
            $('#MoCode').on("input", function (e) {
                var SoCode = $('#SoCode').val();
                var cInvName = $('#cInvName').val();
                var cInvCode = $('#cInvCode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var MoCode = e.delegateTarget.value;
                var dep = $('#dep').val();
                var bomname = $('#bomname').val();
                var status = $('#status').val();
                var status2 = $('#status2').val();
                var status3 = $('#status3').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: { MoCode: MoCode,SoCode:SoCode, cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:status2,status3:status3,bomname:bomname }
                })
            })
            $('#SoCode').on("input", function (e) {
                var MoCode = $('#MoCode').val();
                var cInvName = $('#cInvName').val();
                var cInvCode = $('#cInvCode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var SoCode = e.delegateTarget.value;
                var dep = $('#dep').val();
                var bomname = $('#bomname').val();
                var status = $('#status').val();
                var status2 = $('#status2').val();
                var status3 = $('#status3').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: { MoCode: MoCode,SoCode:SoCode, cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:status2,status3:status3,bomname:bomname }
                })
            })
            $('#cInvName').on("input", function (e) {
                var MoCode = $('#MoCode').val();
                var SoCode = $('#SoCode').val();
                //var cInvName = $('#cInvName').val();
                var cInvCode = $('#cInvCode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var cInvName = e.delegateTarget.value;
                var dep = $('#dep').val();
                var bomname = $('#bomname').val();
                var status = $('#status').val();
                var status2 = $('#status2').val();
                var status3 = $('#status3').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: {MoCode: MoCode,SoCode:SoCode,  cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:status2,status3:status3,bomname:bomname}
                })

            })
            $('#cInvCode').on("input", function (e) {
                var MoCode = $('#MoCode').val();
                var SoCode = $('#SoCode').val();
                var cInvName = $('#cInvName').val();
                //var cInvCode = $('#cInvCode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var cInvCode = e.delegateTarget.value;
                var dep = $('#dep').val();
                var bomname = $('#bomname').val();
                var status = $('#status').val();
                var status2 = $('#status2').val();
                var status3 = $('#status3').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: { MoCode: MoCode,SoCode:SoCode,  cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:status2,status3:status3,bomname:bomname }
                })

            })
            $('#bomname').on("input", function (e) {
                var MoCode = $('#MoCode').val();
                var SoCode = $('#SoCode').val();
                var cInvName = $('#cInvName').val();
                var cInvCode = $('#cInvCode').val();
                var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var bomname = e.delegateTarget.value;
                var dep = $('#dep').val();
                var status = $('#status').val();
                var status2 = $('#status2').val();
                var status3 = $('#status3').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: { MoCode: MoCode,SoCode:SoCode,  cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:status2,status3:status3,bomname:bomname }
                })

            })
            $('#customer').on("input", function (e) {
                var MoCode = $('#MoCode').val();
                var SoCode = $('#SoCode').val();
                var cInvName = $('#cInvName').val();
                var cInvCode = $('#cInvCode').val();
                //var customer = $('#customer').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var customer = e.delegateTarget.value;
                var dep = $('#dep').val();
                var bomname = $('#bomname').val();
                var status = $('#status').val();
                var status2 = $('#status2').val();
                var status3 = $('#status3').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetOrderList.aspx',
                    page: {
                        curr: 1
                    }, where: { MoCode: MoCode, SoCode:SoCode, cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:status2,status3:status3,bomname:bomname}
                })

            })
            var table = layui.table;
            var MoCode = $('#MoCode').val();
            var SoCode = $('#SoCode').val();
            var cInvName = $('#cInvName').val();
            var cInvCode = $('#cInvCode').val();
            var customer = $('#customer').val();
            var startDate = $('#startDate').val();
            var endDate = $('#endDate').val();
            var dep = $('#dep').val();
            var bomname = $('#bomname').val();
            var status = $('#status').val();
            var status2 = $('#status2').val();
            var status3 = $('#status3').val();
            table.render({
                elem: "#titles",
                //data: eval(data.data),
                url: 'ajax/WQGetOrderList.aspx',
                where: { MoCode: MoCode,SoCode:SoCode,  cInvName: cInvName, cInvCode: cInvCode, customer: customer, startDate: startDate, endDate: endDate,dep:dep,status:status,status2:status2,status3:status3,bomname:bomname },
                page: true,
                title: '已选择的生产确认单',
                toolbar: '#toolbars',
                totalRow: true,
                loading: true,
                fiexdRowHeight: false,
                numbers: true,
                //autoColumnWidth: {init:true},
                cols: [[
                    { type: "checkbox", fixed: 'left', width: 40 },
                    { type: 'numbers', title: '序号', width: 40, fixed: 'left' },
                    //{ title: "操作", width: 80, align: "center", toolbar: '#toolbar' }, 
                    {
                        title: "操作", width: 170, align: "center", templet: function (data) {
                            if (data.orderType == "委外订单" ) {
                                return '<button class="layui-btn  layui-btn-xs " lay-event="out1">领料</button>  <button class="layui-btn  layui-btn-xs " lay-event="in1">入库</button><button class="layui-btn  layui-btn-xs " lay-event="print">打印</button>';
                            }
                            else {
                                return '<button class="layui-btn  layui-btn-xs " lay-event="product">排产</button>';
                            }
                        }
                    }, 
                    { field: "orderType", title: "订单类型",width: 90, align: "center" },
                    { field: "state", title: "状态", width: 90, align: "center" },
                    { field: "cInvCode", title: "存货编码",width: 200, align: "center" },
                    { field: "cInvName", title: "存货名称", width: 100, align: "center" }, 
                    { field: "bomdetail", title: "工序", width: 200, align: "center" },
                    { field: "Free1", title: "牌号",width: 110, align: "center" },
                   
                    { field: "Qty3", title: "上道工序报工量",width: 130, align: "center" },
                    { field: "Qty", title: "排产数量", width: 90,align: "center" },
                    { field: "Qty2", title: "完工数量", width: 90, align: "center" },
 
{ field: "modate", title: "生产日期",width: 120, align: "center" },
{ field: "cInvName2", title: "上道工序",width: 200, align: "center" },
                    { field: "SoCode", title: "销售订单号", width: 125, align: "center" },
                    { field: "SONum", title: "销售数量",width: 120, align: "center" },
                    { field: "MoCode", title: "生产订单号",width: 120, align: "center" },
                    
                    { field: "cInvName", title: "本道工序",width: 100, align: "center" },
                    { field: "cCusName", title: "客户名称",width: 180, align: "center" },
                    { field: "cCusName2", title: "委外商",width: 180, align: "center" },
                    { field: "StartDate", title: "排产时间", width: 150, align: "center" },
                    { field: "DueDate", title: "完工时间",width: 150, align: "center" },
                    { field: "remark", title: "备注",width: 120, align: "center" },
                    //{ field: "status2", title: "状态", align: "center" },
                    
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
                var tr = obj.tr; //获得当前行 tr 的 DOM 对象（如果有的话）
                //if (data.orderType == "生产订单") {
                //    $(obj.tr).find('.layui-btn').hide();
                //    console.log("生产订单");
                //    } else {
                        
                //    }
                if (layEvent === 'del') { //删除

                    layer.confirm('真的删除行么', function (index) {
                        
                        layer.close(index);
                        $.post("ajax/DeleteQuote.aspx", { id: data.id, userName: "" }, function (data) {
                            if (data.code == "0") {
                                obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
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
                if (layEvent === 'out1') {
                    layer.open({
                        type: 2
                        , title: '委外领料'
                        , content: './WQoutsourcematerial.aspx?id='+data.MoDId
                        , area: ['60%', '100%']
                        , offset: 'rt' //右上角
                        , anim: 5
                        , shadeClose: true
                        , scrollbar: false
                    });
                    //layer.confirm('确认材料领用吗', function (index) {
                    //    obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                    //    layer.close(index);
                    //    $.post("ajax/WQAddMaterialOut2.aspx", { id: data.id }, function (data) {
                    //        if (data.code == "0") {
                    //            layer.msg(data.msg);
                    //        } else {
                    //            layer.msg(data.msg);
                    //        }
                    //    });
                    //});
                }
                if (layEvent === 'in1') {
                    layer.open({
                        type: 2
                        , title: '采购入库'
                        , content: './WQBuyIn.aspx?id='+data.MoDId
                        , area: ['60%', '100%']
                        , offset: 'rt' //右上角
                        , anim: 5
                        , shadeClose: true
                        , scrollbar: false
                    });
                    //layer.confirm('确认采购入库吗', function (index) {
                    //    obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                    //    layer.close(index);
                    //    $.post("ajax/WQAddRecordIn.aspx", { id: data.id }, function (data) {
                    //        if (data.code == "0") {
                    //            layer.msg(data.msg);
                    //        } else {
                    //            layer.msg(data.msg);
                    //        }
                    //    });
                    //});
                }
                if (layEvent === 'product') {
                    layer.open({
                            type: 2
                            , title: '排产'
                            , content: './WQSchedule.aspx?id=' + data.MoDId
                            , area: ['80%', '100%']
                            , offset: 'rt' //右上角
                            , anim: 5
                            , shadeClose: true
                            , scrollbar: false
                        });

                }
                if (layEvent === "print") {
                    layer.open({
                        type: 2
                        , title: '票据打印'
                        , content: './WQPrint2.aspx?id='+ data.MoDId
                        , area: ['100%', '100%']
                    });
                }
            });
            table.on('toolbar(titles)', function (obj) {
                var data = obj.data;
                var layEvent = obj.event;
                var tr = obj.tr;
                var tableId = "titles";
                if (layEvent === 'print') {
                    console.log("print");
                    //if (checkdata.length == 0) {
                    //    alert("请勾选数据");
                    //} else {
                    //    var idlist = "";
                    //    for (var i = 0; i < checkdata.length; i++) {
                    //        idlist += checkdata[i]["id"] + ",";
                    //    }
                    //    $.post("ajax/PrintDocx.aspx", { id: idlist }, function (data) {
                    //        if (data.code == "0") {
                    //            layer.msg(data.msg);
                    //        } else {
                    //            layer.msg(data.msg);
                    //        }
                    //    });
                    //}

                }
                if (layEvent === 'outsource') {
                    console.log("outsource");
                    layer.open({
                        type: 2
                        , title: '委外领料'
                        , content: './WQoutsourcematerial.aspx'
                        , area: ['60%', '100%']
                        , offset: 'rt' //右上角
                        , anim: 5
                        , shadeClose: true
                        , scrollbar: false
                    });
                }
                if (layEvent === 'product') {
                    console.log("product");
                    var checklist = table.checkStatus('titles');
                    console.log(checklist.data.length);
                    if (checklist.data.length < 1) {
                        layer.msg("请选择排产订单");
                    } else if (checklist.data.length > 1) {
                        layer.msg("选择数量为0");
                    } else {
                        layer.open({
                            type: 2
                            , title: '排产'
                            , content: './WQSchedule.aspx?id=' + checklist.data[0]["MoDId"]
                            , area: ['50%', '100%']
                            , offset: 'rt' //右上角
                            , anim: 5
                            , shadeClose: true
                            , scrollbar: false
                        });
                    }

                }
                if (layEvent === 'export') {
                    console.log("export");
                }
                if (layEvent === 'store') {
                    console.log("store");
                }
                if (layEvent === 'add') {
                    var index = layer.open({
                        area: ['500px', '300px'],
                        title: '新增',
                        type: 2,
                        content: './AddMaterial.aspx',
                        end: function () {
                            table.reload('titles', {
                                url: 'ajax/GetMaterialList.aspx',
                                page: {
                                    curr: 1
                                }, where: {}
                            })
                        }
                    });
                    //layer.full(index);
                }
            });
        })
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


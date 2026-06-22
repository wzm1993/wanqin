<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WQSchedule.aspx.cs" Inherits="WQSchedule" %>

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


        <div class="layui-body" style="top: 0px; left: 10px;">
            <form class="layui-form" action="">
                <input type="text" name="mid" hidden="hidden" value="<%=getid() %>" />
                <div style="padding: 15px;">
                    <div class="layui-form-item">

                        <div class="layui-inline">
                            <label class="layui-form-label">产品编号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="InventoryName" lay-verify="" autocomplete="off" class="layui-input" value="<%=GetOrderValue("InvCode") %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">材料编码</label>
                            <div class="layui-input-inline">
                                <input type="text" name="MaterialCode" lay-verify="" autocomplete="off" class="layui-input" value="<%=GetMaterialCode() %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">牌号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="Free1" lay-verify="" autocomplete="off" class="layui-input" value="<%=GetOrderValue("Free1") %>" readonly="readonly">
                            </div>
                        </div>
                        <%--<div class="layui-inline">
                            <label class="layui-form-label">生产订单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="productCode" lay-verify="" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["MoCode"] %>" readonly="readonly">
                            </div>
                        </div>--%>
                        <div class="layui-inline">
                            <label class="layui-form-label">订单总数</label>
                            <div class="layui-input-inline">
                                <input type="text" name="productNum" id="productNum" lay-verify="" autocomplete="off" class="layui-input" value="<%=GetOrderValue("Qty") %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">大工序</label>
                            <div class="layui-input-inline">
                                <input type="text" name="" lay-verify="" autocomplete="off" class="layui-input" value="<%=getgx() %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">小工序</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="bomName" id="bomName" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>


                        <div class="layui-inline">
                            <label class="layui-form-label">工票号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="processCode" id="processCode" lay-verify="required" autocomplete="off" class="layui-input" value="<%=getgpnum() %>">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">厂家</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="cj" id="cj" style="-webkit-appearance: auto;" lay-filter="IFilter4" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">批号</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="heatNum" id="heatNum" style="-webkit-appearance: auto;" lay-filter="IFilter2" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                                <%--<input type="text" name="heatNum" lay-verify="" autocomplete="off" class="layui-input" value="">--%>
                            </div>
                        </div>

                        <div class="layui-inline">
                            <label class="layui-form-label">接单人员</label>
                            <div class="layui-input-inline">
                                <%--<input type="text" name="worker" lay-verify="" autocomplete="off" class="layui-input" value="">--%>
                                <select class="layui-input" name="worker" id="worker" style="-webkit-appearance: auto;" lay-filter="IFilter3" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">产线</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="cx" id="cx" style="-webkit-appearance: auto;" lay-filter="IFilter5" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">班组人员</label>
                            <div class="layui-input-inline">
                                <input type="text" name="bz" id="bz" lay-verify="" autocomplete="off" class="layui-input" value="">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">接单数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="needNum" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">接单日期</label>
                            <div class="layui-input-inline">
                                <input type="text" name="processDate" id="processDate" lay-verify="required" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">预完工日期</label>
                            <div class="layui-input-inline">
                                <input type="text" name="endDate" id="endDate" lay-verify="required" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">总批次剩余数量</label>
                            <div class="layui-input-inline">
                                <input type="text" name="pc1" id="pc1" lay-verify="" autocomplete="off" class="layui-input" value="">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">本批号剩余数量</label>
                            <div class="layui-input-inline">
                                <input type="text" name="pc2" id="pc2" lay-verify="" autocomplete="off" class="layui-input" value="">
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
            <button class="layui-btn  layui-btn-xs " lay-event="print">打印工票</button>
            <button class="layui-btn  layui-btn-xs " lay-event="update">领料</button>
            <button class="layui-btn  layui-btn-xs " lay-event="report">报工</button>
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del">删除</button>
        </div>
    </script>
    <script type="text/html" id="toolbars">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs" lay-event="download">筛选</button>
        </div>
    </script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getCustomer();
        getbatch();
        getbom();
        getcj();
        getcx();
        $("#productNum").val(parseFloat("<%=GetOrderValue("Qty") %>" || 0));
        layui.use(['element', 'layer', 'util', 'laydate'], function () {
            var element = layui.element
                , layer = layui.layer
                , util = layui.util
                , $ = layui.$;

            //头部事件
            util.event('lay-header-event', {
                //左侧菜单事件
                menuLeft: function (othis) {
                }
                , menuRight: function () {
                }
            });
            var laydate = layui.laydate;

            laydate.render({
                elem: '#processDate',
                value: new Date(),
                format: 'yyyy-MM-dd'
            });
            laydate.render({
                elem: '#endDate',
                value: new Date(),
                format: 'yyyy-MM-dd'
            });

        });
        layui.use(['form', 'table', 'laypage', 'layedit'], function () {
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('select(IFilter4)', function (data) {
                var value = data.value; // 获取选中的值
                $.ajax({
                    url: "ajax/WQGetbatch3.aspx?id=" + encodeURIComponent("<%=getid()%>") + "&cj=" + encodeURIComponent(value),
                    dataType: 'json',
                    contentType: "application/json",
                    type: 'post',
                    success: function (data) {
                        var datas = eval(data.data);
                        $("#heatNum").empty();//清空下拉框的值
                        $('#heatNum').append(new Option("", ""));
                        $.each(datas, function (index, item) {
                            $('#heatNum').append(new Option(item.cBatch, item.cBatch));// 下拉菜单里添加元素
                        });
                        var ph = "<%=getph()%>";
                        if (ph != "") {
                            $('#heatNum').val(ph);
                        }
                        layui.form.render("select");//重新渲染 固定写法

                    }
                });
            });
            form.on('select(IFilter)', function (data) {
                var value = data.value; // 获取选中的值
                $.ajax({
                    url: "ajax/WQGetPc1.aspx?sid=" + encodeURIComponent("<%=getid()%>") + "&bomname=" + encodeURIComponent(value),
                    dataType: 'json',
                    contentType: "application/json",
                    type: 'post',
                    success: function (data) {
                        //var datas = eval(data.data);
                        $("#pc1").val(data.data);
                        if ($("#heatNum").val() != "") {
                            $.ajax({
                                url: "ajax/WQGetPc2.aspx?sid=" + encodeURIComponent("<%=getid()%>") + "&bomname=" + encodeURIComponent($("#bomName").val()) + "&batch=" + encodeURIComponent($("#heatNum").val()),
                                dataType: 'json',
                                contentType: "application/json",
                                type: 'post',
                                success: function (data) {
                                    //var datas = eval(data.data);
                                    $("#pc2").val(data.data);
                                }
                            });
                        }
                    }
                });
            });
            form.on('select(IFilter2)', function (data) {
                var value = data.value; // 获取选中的值
                $.ajax({
                    url: "ajax/WQGetPc2.aspx?sid=" + encodeURIComponent("<%=getid()%>") + "&bomname=" + encodeURIComponent($("#bomName").val()) + "&batch=" + encodeURIComponent(value),
                    dataType: 'json',
                    contentType: "application/json",
                    type: 'post',
                    success: function (data) {
                        //var datas = eval(data.data);
                        $("#pc2").val(data.data);
                    }
                });
            });
            form.on('submit(demo1)', function (data) {
                data.field.username = "<%=GetUsername()%>";
                console.log(data.field);
                $.post("ajax/WQAddSchedule.aspx", data.field, function (data) {
                    if (data.code == "0") {
                        layer.msg(data.msg);
                        var table = layui.table;
                        table.reload('titles', {
                            url: 'ajax/WQGetScheduleList.aspx',
                            page: {
                                curr: 1
                            }, where: { mid: "<%=getid() %>" }
                        });
                        $("#processCode").val(data.data);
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
                url: 'ajax/WQGetScheduleList.aspx',
                where: { mid: "<%=getid() %>", isall: "1" },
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
                    { field: "processCode", title: "工票号", width: 150, align: "center", totalRowText: '合计:' },
                    { field: "heatNum", title: "批号", width: 120, align: "center" },
                    { field: "cj", title: "厂家", width: 120, align: "center" },
                    { field: "bomName", title: "工序", width: 120, align: "center" },
                    { field: "worker", title: "接单人员", width: 120, align: "center" },
                    { field: "bz", title: "班组人员", width: 120, align: "center" },
                    { field: "needNum", title: "接单数量", width: 120, align: "center", totalRow: true },
                    { field: "reportNum1", title: "合格数", width: 120, align: "center", totalRow: true },
                    { field: "reportNum4", title: "责废数量", width: 120, align: "center" },
                    { field: "reportNum5", title: "锻废数量", width: 120, align: "center" },
                    { field: "reportNum6", title: "上工序废数量", width: 120, align: "center" },
                    { field: "reportNum7", title: "调试废数量", width: 120, align: "center" },
                    { field: "reportNum8", title: "其它数量", width: 120, align: "center" },
                    { field: "reportNum9", title: "返工数量", width: 120, align: "center" },
                    //{ field: "reportNum2", title: "料废数", align: "center", totalRow: true },
                    //{ field: "reportNum3", title: "责废数", align: "center", totalRow: true },
                    { field: "processDate", title: "接单日期", width: 120, align: "center" },
                    { field: "endDate", title: "预完工日期", width: 120, align: "center" },
                    //{ title: "操作", align: "center", width: 200, toolbar: '#toolbar' },
                    {
                        title: "操作", align: "center", width: 200, templet: function (data) {
                            if (data.firstp == "1") {
                                return '<button class="layui-btn  layui-btn-xs " lay-event="print">打印工票</button><button class="layui-btn  layui-btn-xs " lay-event="update">领料</button><button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除</button>';
                            } else {
                                return '<button class="layui-btn  layui-btn-xs " lay-event="print">打印工票</button><button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除</button>';
                            }
                        }
                    }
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

            // 提供给弹窗调用的查询方法
            window.receiveData = function (data) {
                console.log(data.field);
                var table = layui.table;
                table.reload('titles', {
                    url: 'ajax/WQGetScheduleList.aspx',
                    page: {
                        curr: 1
                    }, where: { mid: "<%=getid() %>", isall: "1", bomName: data.field.bomName, processCode: data.field.gpnum, workerid: data.field.worker, batch: data.field.batch, bz: data.field.bz, cj: data.field.cj, workdate: data.field.workdate }
                })
                //table.reload('userTable', {
                //  where: data,
                //  page: { curr: 1 }
                //});
            };
            //工具条事件
            table.on('tool(titles)', function (obj) { //注：tool 是工具条事件名，test 是 table 原始容器的属性 lay-filter="对应的值"
                var data = obj.data; //获得当前行数据
                var layEvent = obj.event; //获得 lay-event 对应的值（也可以是表头的 event 参数对应的值）
                var tr = obj.tr; //获得当前行 tr 的 DOM 对象（如果有的话）

                if (layEvent === 'del') { //删除

                    layer.confirm('真的删除行么', function (index) {

                        layer.close(index);
                        $.post("ajax/WQDelSchedule.aspx", { id: data.id }, function (data) {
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
                    //window.open("ProductionUpdate.aspx?id=" + data.id);
                    //$.post("ajax/WQAddMaterialOut.aspx", { scode: data.processCode }, function (data) {
                    //        if (data.code == "0") {
                    //            layer.msg(data.msg);
                    //        } else {
                    //            layer.msg(data.msg);
                    //        }
                    //    });
                    layer.open({
                        type: 2
                        , title: '材料出库'
                        , content: './WQoutsourcematerial2.aspx?id=' + data.id
                        , area: ['80%', '100%']
                        , offset: 'rt' //右上角
                        , anim: 5
                        , shadeClose: true
                        , scrollbar: false
                    });
                }
                if (layEvent == 'report') {
                    layer.open({
                        type: 2
                        , title: '员工报工'
                        , content: './wqpersonreport.aspx?id=' + data.id
                        , area: ['60%', '100%']
                        , offset: 'rt' //右上角
                        , anim: 5
                        , shadeClose: true
                        , scrollbar: false
                    });
                }
                if (layEvent === 'print') {

                    layer.open({
                        type: 2
                        , title: '工票打印'
                        , content: './WQPrint.aspx?id=' + data.id
                        , area: ['100%', '100%']
                    });
                }

            });
            table.on('toolbar(titles)', function (obj) {
                var data = obj.data;
                var layEvent = obj.event;
                var tr = obj.tr;
                var tableId = "titles";
                if (layEvent === 'download') {
                    var index = layer.open({
                        area: ['500px', '500px'],
                        title: '筛选',
                        type: 2,
                        content: './SearchSchedule.aspx?id=' + encodeURIComponent("<%=getid()%>"),
                        end: function () {
                            //table.reload('titles', {
                            //    url: 'ajax/GetMaterialList.aspx',
                            //    page: {
                            //        curr: 1
                            //    }, where: {}
                            //})
                        }
                    });
                }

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
                        $('#worker').append(new Option(item.cPersonCode + item.cPersonName, item.cPersonCode));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getbatch() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetbatch3.aspx?id=" + encodeURIComponent("<%=getid()%>") + "&cj=",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#heatNum").empty();//清空下拉框的值
                    $('#heatNum').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#heatNum').append(new Option(item.cBatch, item.cBatch));// 下拉菜单里添加元素
                    });
                    var ph = "<%=getph()%>";
                    if (ph != "") {
                        $('#heatNum').val(ph);
                    }
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getbom() {
            console.log("<%=GetOrderValue("Free1")%>");
            $.ajax({
                url: "ajax/WQGetBomDetail.aspx?inventoryCode=" + encodeURIComponent("<%=GetOrderValue("InvCode")%>") + "&free1=" + encodeURIComponent("<%=GetOrderValue("Free1")%>"),
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#bomName").empty();//清空下拉框的值
                    $('#bomName').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#bomName').append(new Option(item.Description, item.Description));// 下拉菜单里添加元素
                    });

                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        }
        function getcj() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetCJ3.aspx?type=sc&id=" + encodeURIComponent("<%=getgpnum() %>"),
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#cj").empty();//清空下拉框的值
                    $('#cj').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#cj').append(new Option(item.cValue, item.cValue));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getcx() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetCx.aspx?type1=cx&type2=" + encodeURIComponent("<%=GetOrderValue("DeptName")%>"),
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#cx").empty();//清空下拉框的值
                    $('#cx').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#cx').append(new Option(item.typeName, item.typeName));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
    </script>
</body>
</html>



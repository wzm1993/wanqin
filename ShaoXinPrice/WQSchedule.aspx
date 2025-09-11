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
        

        <div class="layui-body" style="top:0px;left:10px;">
            <form class="layui-form" action="">
                <input type="text" name="mid" hidden="hidden" value="<%=getid() %>"/>
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">工序</label>
                            <div class="layui-input-inline">
                                <input type="text" name="" lay-verify="" autocomplete="off" class="layui-input" value="<%=getgx() %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">生产订单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="productCode" lay-verify="" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["MoCode"] %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">工票号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="processCode" id="processCode" lay-verify="" autocomplete="off" class="layui-input" value="<%=getgpnum() %>">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">炉号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="heatNum" lay-verify="" autocomplete="off" class="layui-input" value="">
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
                            <label class="layui-form-label">接单数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="needNum" lay-verify="" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">接单日期</label>
                            <div class="layui-input-inline">
                                <input type="text" name="processDate" id="processDate" lay-verify="" autocomplete="off" class="layui-input" >
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">预完工日期</label>
                            <div class="layui-input-inline">
                                <input type="text" name="endDate" id="endDate" lay-verify="" autocomplete="off" class="layui-input" >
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
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除</button>
        </div>
    </script>

    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getCustomer();
        layui.use(['element', 'layer', 'util','laydate'], function () {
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
                    { field: "processCode", title: "工票号", align: "center" },
                    { field: "heatNum", title: "炉号", align: "center" },
                    { field: "worker", title: "接单人员", align: "center" },
                    { field: "needNum", title: "接单数量", align: "center" },
                    { field: "processDate", title: "接单日期", align: "center" },
                    { field: "endDate", title: "预完工日期", align: "center" },
                    //{ field: "status2", title: "状态", align: "center" },
                    { title: "操作", align: "center", width: 200, toolbar: '#toolbar' },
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

                if (layEvent === 'del') { //删除

                    layer.confirm('真的删除行么', function (index) {
                        obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                        layer.close(index);
                        $.post("ajax/WQDelSchedule.aspx", { id: data.id }, function (data) {
                            if (data.code == "0") {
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
                        , content: './WQoutsourcematerial2.aspx?id='+data.id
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
                        , content: './WQPrint.aspx?id='+ data.id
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
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
    </script>
</body>
</html>



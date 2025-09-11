<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrderList.aspx.cs" Inherits="OrderList" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <title>产品批次列表</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <link rel="stylesheet" href="js/css/layui.css" media="all">
</head>
<body>
    <div class="layui-inline layui-form" style="margin-top: 20px;">
        <div class="layui-inline" id="test-range">
            <div class="layui-input-inline">
                <input type="text" id="startDate" class="layui-input" autocomplete="off" placeholder="开始日期">
            </div>
            <div class="layui-input-inline">
                <input type="text" id="endDate" class="layui-input" autocomplete="off" placeholder="结束日期">
            </div>
        </div>
        <div class="layui-inline">
            <label class="layui-form-label">存货</label>
            <div class="layui-input-inline">
                <input type="text" name="inventoryID" id="inventoryID" autocomplete="off" class="layui-input">
            </div>
        </div>
        <div class="layui-inline">
            <label class="layui-form-label">批号</label>
            <div class="layui-input-inline">
                <input type="text" name="batch" id="batch" autocomplete="off" class="layui-input">
            </div>
        </div>
        <div class="layui-inline">
            <label class="layui-form-label">状态</label>
            <div class="layui-input-inline">
                <select class="layui-input" name="status" id="status" style="-webkit-appearance: auto;" lay-filter="status" lay-verify="" lay-search>
                     <option value="0" selected="true">未完成</option>
                    <option value="1" >已完成</option>
                    <option value="2" >全部</option>
                 </select>
            </div>
        </div>
    </div>

    <table class="layui-table" id="titles" lay-filter="titles"></table>

    <span class="layui-layer-shad"></span>

    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <button class="layui-btn layui-btn-normal layui-btn-xs editbtn" lay-event="edit">编辑</button>
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del">删除</button>
        </div>
    </script>
    <script type="text/html" id="toolbars">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs" lay-event="add">新增</button>
        </div>
    </script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        var username = $("#username", parent.document).val();
        console.log(username);
        var role = "";
        $.ajax({
            type: "get",
            url: "ajax/GetPower.aspx",
            data: { user: username},
            dataType: "json",
            success: function (data) {
                //var datas = eval(data.data);
                if (data != null) {
                    role = data.data;
                }
            }
        });
        var todays = new Date();
        layui.use(['laydate','form'], function () {
            var laydate = layui.laydate;
            var form = layui.form;
            form.on('select(status)', function (data) {
                var inventoryID = $('#inventoryID').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var batch = $('#batch').val();
                var status = data.value;
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/GetBatch.aspx',
                            page: {
                                curr:1
                            }, where: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch,status:status }
                        })
                //$.ajax({
                //    type: "post",
                //    url: "ajax/GetBatch.aspx",
                //    data: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch,status:status },
                //    dataType: "json",
                //    success: function (data) {
                //        table.reload('titles', {
                //            url: ''
                //            , data: eval(data.data),
                //            page: {
                //                curr:1
                //            },
                //        });
                //    }
                //});
            })
            laydate.render({
                elem: '#test-range' //开始时间和结束时间所在 input 框的父选择器
                //设置开始日期、日期日期的 input 选择器
                , range: ['#startDate', '#endDate'],
                change: function (value, date) {
                    var inventoryID = $('#inventoryID').val();
                    var startDate = value.substring(0, 10);
                    var endDate = value.substring(value.length - 10, value.length);
                    var batch = $('#batch').val();
                    var status = $('#status').val();
                    var table = layui.table;
                    //var customerID = $('#customerID').val();
                    table.reload('titles', {
                    url: 'ajax/GetBatch.aspx',
                            page: {
                                curr:1
                            }, where: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch,status:status }
                        })
                    //$.ajax({
                    //    type: "post",
                    //    url: "ajax/GetBatch.aspx",
                    //    data: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch ,status:status},
                    //    dataType: "json",
                    //    success: function (data) {
                    //        table.reload('titles', {
                    //            url: ''
                    //            , data: eval(data.data),
                    //            page: {
                    //            curr:1
                    //        },
                    //        });
                    //    }
                    //});
                },
                done: function () {
                    //var inventoryID = $('#inventoryID').val();
                    //var startDate = $('#startDate').val();
                    //var endDate = $('#endDate').val();
                    //var batch = $('#batch').val();

                    //var table = layui.table;
                    ////var customerID = $('#customerID').val();
                    //$.ajax({
                    //        type: "post",
                    //        url: "ajax/GetOrderList.aspx",
                    //        data: { startDate: startDate, endDate: endDate, inventory: inventoryID,batch:batch },
                    //        dataType: "json",
                    //        success: function (data) {
                    //            table.reload('titles', {
                    //                url: ''
                    //                , data: eval(data.data),
                    //                limit: data.totalRow,
                    //            });
                    //        }
                    //    });

                }
            });
        });
        $('#inventoryID').on("input", function (e) {
            var inventoryID = e.delegateTarget.value;
            var startDate = $('#startDate').val();
            var endDate = $('#endDate').val();
            var batch = $('#batch').val();
            var status = $('#status').val();
            var table = layui.table;
            //var customerID = $('#customerID').val();
            table.reload('titles', {
                    url: 'ajax/GetBatch.aspx',
                            page: {
                                curr:1
                            }, where: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch,status:status }
                        })
            //$.ajax({
            //    type: "post",
            //    url: "ajax/GetBatch.aspx",
            //    data: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch,status:status },
            //    dataType: "json",
            //    success: function (data) {
            //        table.reload('titles', {
            //            url: ''
            //            , data: eval(data.data),
            //            page: {
            //                    curr:1
            //                },
            //        });
            //    }
            //});
        })
        $('#batch').on("input", function (e) {
            var inventoryID = $('#inventoryID').val();
            var startDate = $('#startDate').val();
            var endDate = $('#endDate').val();
            var batch = e.delegateTarget.value;
            var status = $('#status').val();
            var table = layui.table;
            //var customerID = $('#customerID').val();
            table.reload('titles', {
                    url: 'ajax/GetBatch.aspx',
                            page: {
                                curr:1
                            }, where: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch,status:status }
                        })
            //$.ajax({
            //    type: "post",
            //    url: "ajax/GetBatch.aspx",
            //    data: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch,status:status },
            //    dataType: "json",
            //    success: function (data) {
            //        table.reload('titles', {
            //            url: ''
            //            ,
            //            data: eval(data.data),
            //            page: {
            //                    curr:1
            //                },
            //        });
            //    }
            //});
        })
        
        var inventoryID = $('#inventoryID').val();
        var startDate = $('#startDate').val();
        var endDate = $('#endDate').val();
        var batch = $('#batch').val();
        var status = $('#status').val();
        //$.ajax({
        //    type: "post",
        //    url: "ajax/GetBatch.aspx",
        //    data: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch,status:status },
        //    dataType: "json",
        //    success: function (data) {
                layui.use(['table', 'laypage'], function () {
                    var table = layui.table;

                    table.render({
                        elem: "#titles",
                        //data: eval(data.data),
                        url: 'ajax/GetBatch.aspx',
                        where: { startDate: startDate, endDate: endDate, inventory: inventoryID, batch: batch,status:status },
                        page: true,
                        title: '产品批次列表',
                        toolbar: '#toolbars',
                        totalRow: true,
                        loading: true,
                        fiexdRowHeight: false,
                        //autoColumnWidth: {init:true},
                        cols: [[
                            { type: "checkbox", fixed: 'left', width: 40 },
                            { field: "inventory", title: "存货", align: "center" },
                            { field: "batch", title: "批次号", align: "center" },
                            //{ field: "testDate", title: "检测日期",   align: "center" },
                            { fixed: 'right', width: 100, align: 'center', toolbar: '#toolbar' }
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
                            if (role == "1") {

                            } else if (role == "2"){
                                $(".deletebtn").hide();
                            }else if (role == "3"){
                                $(".deletebtn").hide();
                            }else if (role == "4"){
                                //$(".deletebtn").hide();
                            }else {
                                //$(".editbtn").hide();
                                //$(".deletebtn").hide();
                            }
                            
                            //$('th').hide()
                            //merge(res);
                            //table.reload("titles", {
                            //    data: eval(res.data),
                            //    limit: res.totalRow,
                            //    page: {
                            //        curr: 1 //重新从第 1 页开始
                            //      }
                            //})
                        }

                    });
                    ////监听单元格编辑
                    //                table.on('edit(titles)', function (obj) {
                    //                    console.log("obj", obj);
                    //                    var value = obj.value;//修改后的数据
                    //                    var field = obj.field;//修改的字段名
                    //                    var data = obj.data;//修改的当行数据
                    //                    //获取修改行的ID值
                    //                    var ID = data.id;
                    //                    $.post("ajax/AddTitle.aspx", { id: ID, typeID: field, datas: value}, function (data) {
                    //                        if (data.code == "0") {

                    //                            layer.msg(data.msg);
                    //                        } else {
                    //                            layer.msg(data.msg);
                    //                        }
                    //                    });
                    //});
                    //工具条事件
                    table.on('tool(titles)', function (obj) { //注：tool 是工具条事件名，test 是 table 原始容器的属性 lay-filter="对应的值"
                        var data = obj.data; //获得当前行数据
                        var layEvent = obj.event; //获得 lay-event 对应的值（也可以是表头的 event 参数对应的值）
                        var tr = obj.tr; //获得当前行 tr 的 DOM 对象（如果有的话）

                        if (layEvent === 'del') { //删除
                            if (role == "1" || role == "4") {
                                layer.confirm('真的删除行么', function (index) {
                                    obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                                    layer.close(index);
                                    $.post("ajax/DeleteBatch.aspx", { id: data.id }, function (data) {
                                        if (data.code == "0") {
                                            layer.msg(data.msg);
                                        } else {
                                            layer.msg(data.msg);
                                        }
                                    });
                                });
                            }
                            else {
                                alert("对不起，您无权限");
                            }
                        }
                        if (layEvent === 'edit') {
                            console.log(username);
                            var index = layer.open({
                                area: ['500px', '300px'],
                                title: '编辑',
                                type: 2,
                                content: './orderList2.aspx?id=' + data.id + '&user=' + username,
                                end: function () {
                                    //$.ajax({
                                    //    type: "post",
                                    //    url: "ajax/GetOrderList.aspx" ,
                                    //    data: {  },
                                    //    dataType: "json",
                                    //    success: function (data) {
                                    //        var length = eval(data.data).length;
                                    //        table.reload("titles", {
                                    //            data: eval(data.data),
                                    //            limit: length
                                    //        })
                                    //    }
                                    //});
                                    table.reload('titles', {
                    url: 'ajax/GetBatch.aspx',
                            page: {
                                curr:1
                            }, where: { }
                        })
                                }
                            });
                            layer.full(index);
                        }
                    });
                    table.on('toolbar(titles)', function (obj) {
                        var data = obj.data;
                        var layEvent = obj.event;
                        var tr = obj.tr;
                        var tableId = "titles";
                        if (layEvent === 'add') {
                            var index = layer.open({
                                area: ['500px', '300px'],
                                title: '新增',
                                type: 2,
                                content: './index3.aspx?user=' + username,
                                end: function () {
                                    table.reload('titles', {
                    url: 'ajax/GetBatch.aspx',
                            page: {
                                curr:1
                            }, where: {  }
                        })
                                    //$.ajax({
                                    //    type: "post",
                                    //    url: "ajax/GetOrderList.aspx",
                                    //    data: {  },
                                    //    dataType: "json",
                                    //    success: function (data) {
                                    //        var length = eval(data.data).length;
                                    //        console.log(length);
                                    //        console.log(data.count);
                                    //        table.reload("titles", {
                                    //            data: eval(data.data),
                                    //            count:data.totalRow,
                                    //            limit: 10,
                                    //            curr:1
                                    //        })
                                    //    }
                                    //});
                                }
                            });
                            //layer.full(index);
                        }
                    });
                })
        //    }
        //});
    </script>
</body>
</html>

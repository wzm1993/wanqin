<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Standard2.aspx.cs" Inherits="Standard2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <title>编辑质检标准</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <link rel="stylesheet" href="js/css/layui.css" media="all">
</head>

<body>
    <form class="layui-form" action="">
        <input name ="id" id="id" value="" hidden="hidden"/>
        <div class="layui-form-item" style="margin-top: 20px;">
            <label class="layui-form-label">客户</label>
            <div class="layui-input-block" style="width:300px;">
                <select class="layui-input" name="customer" id="customer" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-search>
                    <option value="" selected="">------请选择------</option>
                </select>
            </div>
        </div>
        <div class="layui-form-item">
            <label class="layui-form-label">产品</label>
            <div class="layui-input-block" style="width:300px;">
                <select class="layui-input" name="inventory" id="inventory" style="-webkit-appearance: auto;" lay-filter="CFilter" lay-verify="" lay-search>
                    <option value="" selected="">------请选择------</option>
                </select>
            </div>
        </div>
        <div class="layui-form-item">
            <div class="layui-input-block">
                <button type="submit" class="layui-btn" lay-submit="" lay-filter="demo1">立即提交</button>
            </div>
        </div>
        <table class="layui-table" id="titles" lay-filter="titles"></table>
    </form>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getInventory();
        getCustomer();
        var cols = [];
        var colsnum = 0;
        
        $.ajax({
            type: "post",
            url: "ajax/GetTitle.aspx",
            dataType: "json",
            success: function (data) {
                var tlist = eval(data.data);
                if (data.code == "0") {
                    cols[0] = { type: "checkbox", fixed: 'left', width: 40, rowspan: 2 };
                    for (var i = 0; i < tlist.length; i++) {
                        if (i < 2) {
                            cols[i] = { field: tlist[i].id, title: tlist[i].name, width: 150, align: "center", edit: 'text', rowspan: 2, fixed: 'left' };
                        } else {
                            cols[i] = { field: tlist[i].id, title: tlist[i].name, width: 150, align: "center", edit: 'text', rowspan: 2 };
                        }
                    }
                    $.ajax({
                        type: "post",
                        url: "ajax/GetStandard.aspx",
                        data: { inventory: "<%=gett().Rows[0]["inventoryID"] %>", customer: "<%=gett().Rows[0]["customerID"] %>"},
                        dataType: "json",
                        success: function (data) {
                            layui.use('table', function () {
                                var table = layui.table;
                                table.render({
                                    elem: "#titles",
                                    data: eval(data.data),
                                    url: '',
                                    page: false,
                                    title: '质检标准',
                                    totalRow: false,
                                    loading: true,
                                    fiexdRowHeight: false,
                                    limit: data.totalRow,
                                    cols: [[
                                        { field: "", title: "型号", colspan: 29, align: "center" }
                                    ],
                                        cols
                                    ],
                                    parseData: function (res) {
                                        return {
                                            "code": res.code,
                                            "mag": res.mag,
                                            "data": eval(res.data),
                                            "count": res.totalRow
                                        }
                                    },
                                    done: function (res, curr, count) {
                                        //merge(res);
                                    }

                                });
                                //监听单元格编辑
                                table.on('edit(titles)', function (obj) {
                                    console.log("obj", obj);
                                    var rowIndex = $(obj.tr).attr("data-index");
                                    console.log("rowIndex", rowIndex);
                                    var value = obj.value;//修改后的数据
                                    var field = obj.field;//修改的字段名
                                    var data = obj.data;//修改的当行数据
                                    //获取修改行的ID值
                                    var ID = "<%=gett().Rows[0]["id"] %>";//data.id;
                                    var sort = "0";
                                    if (rowIndex < 4) {
                                        var sort = data.sort;
                                    }
                                    if ($('#customer').val() == "" || $('#inventory').val() == "") {
                                        layer.msg("客户和存货不能为空");
                                    } else {
                                        $.post("ajax/AddStandard.aspx", { id: ID, typeID: field, datas: value, customer: $('#customer').val(), inventory: $('#inventory').val(), sort: sort }, function (data) {
                                            if (data.code == "0") {
                                                layer.msg(data.msg);
                                            } else {
                                                layer.msg(data.msg);
                                            }
                                        });
                                    }

                                });
                            })
                        }
                    });
                }
            }
        });
        
        layui.use(['form', 'layedit'], function () {
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function (data) {
                $.post("ajax/SubmitStandard.aspx", data.field, function (data) {
                    if (data.code == "0") {
                        layer.msg(data.msg);
                        var index = parent.layer.getFrameIndex(window.name); //获取当前窗口的name
                        parent.layer.close(index);//关闭窗口
                    } else {
                        layer.msg(data.msg);
                    }
                });
                var index = parent.layer.getFrameIndex(window.name); //获取当前窗口的name
                parent.layer.close(index);//关闭窗口
            });
            form.on('select(IFilter)', function (data) {
                var inventory = $('#inventory').val();
                var customer = $('#customer').val();
                var table = layui.table;
                $.ajax({
                    type: "post",
                    url: "ajax/GetStandard.aspx",
                    data: { inventory: inventory, customer: customer },
                    dataType: "json",
                    success: function (data) {
                        table.reload('titles', {
                            url: ''
                            , data: eval(data.data),
                            limit: data.totalRow,
                        });
                    }
                });
            });
            form.on('select(CFilter)', function (data) {
                var inventory = $('#inventory').val();
                var customer = $('#customer').val();
                var table = layui.table;
                $.ajax({
                    type: "post",
                    url: "ajax/GetStandard.aspx",
                    data: { inventory: inventory, customer: customer },
                    dataType: "json",
                    success: function (data) {
                        table.reload('titles', {
                            url: ''
                            , data: eval(data.data),
                            limit: data.totalRow,
                        });
                    }
                });
            });
        });
        function getInventory() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/GetInventory.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#inventory").empty();//清空下拉框的值
                    $('#inventory').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#inventory').append(new Option(item.name, item.id));// 下拉菜单里添加元素
                    });
                    $("#inventory").val("<%=gett().Rows[0]["inventoryID"] %>");
                    layui.form.render("select");
                    
                    
                    
                }
            });
            
        };
        function getCustomer() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/GetCustomer.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#customer").empty();//清空下拉框的值
                    $('#customer').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#customer').append(new Option(item.name, item.id));// 下拉菜单里添加元素
                    });
                    
                    $("#customer").val("<%=gett().Rows[0]["customerID"] %>");
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
            
        };
        //$(function(){ 
	        
        //});
        
    </script>
</body>
</html>



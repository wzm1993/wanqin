<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MakeIn.aspx.cs" Inherits="MakeIn" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta charset="utf-8">
    <title>新增表头</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <link rel="stylesheet" href="js/css/layui.css" media="all">
</head>
    
<body>
    <form class="layui-form" action="">
        <div class="layui-form-item" style="margin-top:20px;">
            <input name="inventory" id="inventory" value="<%=GetinventoryID() %>" hidden="hidden"/>
            <input name="batch" id="batch" value="<%=Getbatch() %>" hidden="hidden"/>
            <input name="ids" id="ids" value="<%=Getids() %>" hidden="hidden"/>
            <label class="layui-form-label">仓库</label>
            <div class="layui-input-block" style="width:50%">
                <select class="layui-input" name="warehouse" id="warehouse" style="-webkit-appearance: auto;" lay-filter="buildingFilter" lay-verify="" lay-search>
                     <option value="" selected="">------请选择------</option>
                 </select>
            </div>
          </div>
        <div class="layui-form-item">
            <label class="layui-form-label">库位</label>
            <div class="layui-input-block" style="width:50%">
                <select class="layui-input" name="inventoryLocation" id="inventoryLocation" style="-webkit-appearance: auto;" lay-filter="buildingFilter2" lay-verify="" lay-search>
                     <option value="" selected="">------请选择------</option>
                 </select>
            </div>
          </div>
        <div class="layui-form-item">
            <div class="layui-input-block">
              <button type="submit" class="layui-btn" lay-submit="" lay-filter="demo1">立即提交</button>
            </div>
          </div>
    </form>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getWarehouse(0);
        GetLocation(0);
        layui.use(['form', 'layedit'], function () {
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function(data){
            //    layer.alert(JSON.stringify(data.field), {
            //        title: '最终的提交信息' 
            //})
            //return false;
                $.post("ajax/AddOrderIn.aspx", data.field, function (data) {
                    console.log(data);
                                                    if (data.code == "0") {
                                                        layer.msg(data.msg);
                                                    } else {
                                                        layer.msg(data.msg);
                                                    }
                });
                var index = parent.layer.getFrameIndex(window.name); //获取当前窗口的name
                parent.layer.close(index);//关闭窗口
          });
        });
        function getWarehouse(data) {
            var sstatus = data;
            $.ajax({
                url: "ajax/GetWarehouse.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#warehouse").empty();//清空下拉框的值
                    $('#warehouse').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#warehouse').append(new Option(item.name, item.id));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                    
                }
            });
        };
        function GetLocation(data) {
            var sstatus = data;
            $.ajax({
                url: "ajax/GetLoaction.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#inventoryLocation").empty();//清空下拉框的值
                    $('#inventoryLocation').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#inventoryLocation').append(new Option(item.name, item.name));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                    
                }
            });
        };
    </script>
</body>
</html>


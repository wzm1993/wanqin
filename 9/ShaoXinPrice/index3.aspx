<%@ Page Language="C#" AutoEventWireup="true" CodeFile="index3.aspx.cs" Inherits="index3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta charset="utf-8">
    <title>新增产品及批次</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <link rel="stylesheet" href="js/css/layui.css" media="all">
</head>
    
<body>
    <form class="layui-form" action="">
        <div class="layui-form-item" style="margin-top:20px;">
            <label class="layui-form-label">产品</label>
            <div class="layui-input-block" style="width:300px;">
              <select class="layui-input" name="inventoryID" id="inventoryID" style="-webkit-appearance: auto;" lay-filter="buildingFilter" lay-verify="" lay-search>
                     <option value="" selected="">------请选择------</option>
                 </select>
            </div>
          </div>
        <div class="layui-form-item">
            <label class="layui-form-label">批次号</label>
            <div class="layui-input-block">
              <input type="text" name="batch" id="batch" style="width:300px;"  autocomplete="off" placeholder="" class="layui-input">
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
        getHousing(0);
        layui.use(['form', 'layedit'], function () {
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function(data){
            //    layer.alert(JSON.stringify(data.field), {
            //        title: '最终的提交信息' 
            //})
            //return false;
                $.post("ajax/NewBatch.aspx", data.field, function (data) {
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
        // 得到产品
        function getHousing(datas) {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/GetInventory.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#inventoryID").empty();//清空下拉框的值
                    $('#inventoryID').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#inventoryID').append(new Option(item.name, item.id));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                    if (datas.length > 0) {
                        var table = layui.table;
                        //var customerID = $('#customerID').val();
                        var inventoryID = datas[0].id;
                        var startDate = $('#startDate').val();
                        var endDate = $('#endDate').val();
                        $.ajax({
                            type: "post",
                            url: "ajax/GetData2.aspx",
                            data: { inventory: "",batch:""},
                            dataType: "json",
                            success: function (data) {
                                table.reload('titles', {
                                    url: ''
                                    , data: eval(data.data),
                                    limit:data.totalRow,
                                });
                            }
                        });
                    }
                }
            });
        };
    </script>
</body>
</html>


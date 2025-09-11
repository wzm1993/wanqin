<%@ Page Language="C#" AutoEventWireup="true" CodeFile="User.aspx.cs" Inherits="User" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>新增用户权限</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <link rel="stylesheet" href="js/css/layui.css" media="all">
</head>
<body>
    <form class="layui-form" action="">
        <div class="layui-form-item" style="margin-top:20px;">
            <label class="layui-form-label">用户</label>
            <div class="layui-input-block" style="margin-right:10%;">
              <select class="layui-input" name="userID" id="userID" style="-webkit-appearance: auto;width:300px;" lay-filter="buildingFilter" lay-verify="" lay-search>
                     <option value="" selected="">------请选择------</option>
                 </select>
            </div>
          </div>
        <div class="layui-form-item">
            <label class="layui-form-label">权限</label>
            <div class="layui-input-block" style="margin-right:10%;">
              <select class="layui-input" name="roleID" id="roleID" style="-webkit-appearance: auto;width:300px;" lay-filter="buildingFilter" lay-verify="" lay-search>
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
        getUser(0);
        getRole(0);
        layui.use(['form', 'layedit'], function () {
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function(data){
            //    layer.alert(JSON.stringify(data.field), {
            //        title: '最终的提交信息' 
            //})
            //return false;
                $.post("ajax/NewUser.aspx", data.field, function (data) {
                    console.log(data);
                    var datas = eval(data);
                    console.log(datas.code);
                                                    if (datas.code == 0) {
                                                        layer.msg(datas.msg);
                                                        var index = parent.layer.getFrameIndex(window.name); //获取当前窗口的name
                                                        parent.layer.close(index);//关闭窗口
                                                    } else {
                                                        alert(datas.msg);
                                                    }
                });
                
          });
        });
        // 得到用户
        function getUser(data) {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/GetUserList.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#userID").empty();//清空下拉框的值
                    $.each(datas, function (index, item) {
                        $('#userID').append(new Option(item.name, item.id));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        // 得到权限
        function getRole(data) {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/GetRoleList.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#roleID").empty();//清空下拉框的值
                    $.each(datas, function (index, item) {
                        $('#roleID').append(new Option(item.role, item.id));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
    </script>
</body>
</html>

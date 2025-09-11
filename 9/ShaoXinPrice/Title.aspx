<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Title.aspx.cs" Inherits="Title" %>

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
            <label class="layui-form-label">显示名称</label>
            <div class="layui-input-block">
              <input type="text" name="name" id="name" style="width:300px;" autocomplete="off" placeholder="" class="layui-input">
            </div>
          </div>
        <div class="layui-form-item">
            <label class="layui-form-label">顺序号</label>
            <div class="layui-input-block">
              <input type="text" name="sort" id="sort" style="width:300px;"  autocomplete="off" placeholder="" class="layui-input">
            </div>
          </div>
        <div class="layui-form-item">
            <label class="layui-form-label">字段名</label>
            <div class="layui-input-block">
              <input type="text" name="field" id="field"  style="width:300px;" autocomplete="off" placeholder="" class="layui-input">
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
        layui.use(['form', 'layedit'], function () {
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function(data){
            //    layer.alert(JSON.stringify(data.field), {
            //        title: '最终的提交信息' 
            //})
            //return false;
                $.post("ajax/NewTitle.aspx", data.field, function (data) {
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
        
    </script>
</body>
</html>

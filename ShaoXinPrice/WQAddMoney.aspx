<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WQAddMoney.aspx.cs" Inherits="WQAddMoney" %>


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
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">人员</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="worker" id="worker" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">日期</label>
                            <div class="layui-input-inline">
                                <input type="text" name="createDate" id="createDate" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">数量</label>
                            <div class="layui-input-inline">
                                <input type="text" name="quantity" id="quantity" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">计件单价</label>
                            <div class="layui-input-inline">
                                <input type="text" name="price1" id="price1" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">计时单价</label>
                            <div class="layui-input-inline">
                                <input type="text" name="price2" id="price2" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">计件金额</label>
                            <div class="layui-input-inline">
                                <input type="text" name="amount1" id="amount1" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">计时金额</label>
                            <div class="layui-input-inline">
                                <input type="text" name="amount2" id="amount2" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">备注</label>
                            <div class="layui-input-inline">
                                <input type="text" name="remark" id="remark" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                         <div class="layui-inline">
                             <label class="layui-form-label"></label>
                             <button type="submit" class="layui-btn" lay-submit="" lay-filter="demo1">保存</button>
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
        getCustomer();
        layui.use(['form', 'table', 'laypage', 'layedit', 'laydate'], function () {
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function (data) {
                $.post("ajax/WQAddMoney.aspx", data.field, function (data) {
                    if (data.code == "0") {
                        layer.msg(data.msg);
                    } else {
                        layer.msg(data.msg);
                    }
                });
                return false;
            });

        });
        function getCustomer() {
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



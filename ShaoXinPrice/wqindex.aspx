<%@ Page Language="C#" AutoEventWireup="true" CodeFile="wqindex.aspx.cs" Inherits="wqindex" %>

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
                <li class="layui-nav-item" lay-header-event="menuRight" lay-unselect>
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
        </div>
    </div>
    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs " lay-event="update">同步上传</button>
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" style="display: none;">删除</button>
        </div>
    </script>
    
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        layui.use(['element', 'layer', 'util'], function () {
            var element = layui.element
                , layer = layui.layer
                , util = layui.util
                , $ = layui.$;

            //头部事件
            util.event('lay-header-event', {
                //左侧菜单事件
                menuLeft: function (othis) {
                    //layer.msg('展开左侧菜单的操作', { icon: 0 });
                }
                , menuRight: function () {
                    //layer.open({
                    //    type: 1
                    //    , title: '更多'
                    //    , content: '<div style="padding: 15px;">处理右侧面板的操作</div>'
                    //    , area: ['260px', '100%']
                    //    , offset: 'rt' //右上角
                    //    , anim: 5
                    //    , shadeClose: true
                    //    , scrollbar: false
                    //});
                }
            });

        });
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

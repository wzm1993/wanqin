<%@ Page Language="c#" AutoEventWireup="true" CodeFile="wqreportwork.aspx.cs" Inherits="wqreportwork" %>

<!doctype html>
<html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <title>万青ERP</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="x-ua-compatible" content="ie=edge,chrome=1">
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
        <div class="layui-header" lay-allowclose="true">
            <div class="layui-logo layui-hide-xs layui-bg-black">万青erp</div>
            <ul class="layui-nav layui-layout-left">
                <li class="layui-nav-item layui-show-xs-inline-block layui-hide-sm" lay-header-event="menuleft">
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
                <li class="layui-nav-item" lay-header-event="menuright" lay-unselect>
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
            <form class="layui-form" action="">
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">工序</label>
                            <div class="layui-input-inline">
                                <input type="text" name="inventoryname" id="inventoryname" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">生产订单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="productcode" id="productcode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">工票号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="processcode" id="processcode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">存货</label>
                            <div class="layui-input-inline">
                                <input type="text" name="inventoryCode" id="inventoryCode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">操作人</label>
                            <div class="layui-input-inline">
                                <input type="text" name="worker" id="worker" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">报工日期</label>
                            <div class="layui-inline" id="test-range">
                                <div class="layui-input-inline">
                                    <input type="text" id="startdate" class="layui-input" autocomplete="off" placeholder="开始日期">
                                </div>
                                <div class="layui-input-inline">
                                    <input type="text" id="enddate" class="layui-input" autocomplete="off" placeholder="结束日期">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </form>

            <table class="layui-table" id="titles" lay-filter="titles" style="padding: 15px;"></table>
        </div>
        <script type="text/html" id="toolbar">
            <div class="layui-btn-container">
                
                <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除</button>
            </div>
        </script>
        <script type="text/html" id="toolbars">
            <div class="layui-btn-container">
                <%--<button class="layui-btn  layui-btn-xs" lay-event="outsource">新增</button>
                <button class="layui-btn  layui-btn-xs" lay-event="product">删除</button>--%>
            </div>
        </script>
        <script src="js/layui.js" charset="utf-8"></script>
        <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
        <script src="js/excel.js" charset="utf-8"></script>
        <script>
            layui.use(['element', 'table', 'laypage', 'jquery', 'laydate', 'util', 'layer', 'form'], function () {
                var laydate = layui.laydate;
                laydate.render({
                    elem: '#test-range' //开始时间和结束时间所在 input 框的父选择器
                    //设置开始日期、日期日期的 input 选择器
                    , range: ['#startdate', '#enddate'],
                    change: function (value, date) {
                        var inventoryname = $('#inventoryname').val();
                        var productcode = $('#productcode').val();
                        var processcode = $('#processcode').val();
                        var worker = $('#worker').val();
                        var startdate = value.substring(0, 10);
                        var enddate = value.substring(value.length - 10, value.length);
                        var table = layui.table;
                        var customerid = $('#customerid').val();
                        table.reload('titles', {
                            url: 'ajax/wqgetworkreportlist.aspx',
                            page: {
                                curr: 1
                            }, where: { inventoryname: inventoryname,inventoryCode:inventoryCode, productcode: productcode, processcode: processcode, worker: worker, startdate: startdate, enddate: enddate }
                        })
                    },
                    done: function () {
                    }
                });
                $('#inventoryname').on("input", function (e) {
                    var inventoryname = e.delegateTarget.value;
                    var inventoryCode= $('#inventoryCode').val();
                    var productcode = $('#productcode').val();
                    var processCode = $('#processCode').val();
                    var worker = $('#worker').val();
                    var startDate = $('#startDate').val();
                    var endDate = $('#endDate').val();

                    var table = layui.table;
                    var customerID = $('#customerID').val();
                    table.reload('titles', {
                        url: 'ajax/wqgetworkreportlist.aspx',
                        page: {
                            curr: 1
                        }, where: { inventoryname: inventoryname,inventoryCode:inventoryCode, productcode: productcode, processCode: processCode, worker: worker, startDate: startDate, endDate: endDate }
                    })
                });
                $('#inventoryCode').on("input", function (e) {
                    var inventoryCode = e.delegateTarget.value;
                    var inventoryname = $('#inventoryname').val();
                    var productcode = $('#productcode').val();
                    var processCode = $('#processCode').val();
                    var worker = $('#worker').val();
                    var startDate = $('#startDate').val();
                    var endDate = $('#endDate').val();

                    var table = layui.table;
                    var customerID = $('#customerID').val();
                    table.reload('titles', {
                        url: 'ajax/wqgetworkreportlist.aspx',
                        page: {
                            curr: 1
                        }, where: { inventoryname: inventoryname,inventoryCode:inventoryCode, productcode: productcode, processCode: processCode, worker: worker, startDate: startDate, endDate: endDate }
                    })
                });
                $('#productcode').on("input", function (e) {
                    var inventoryname = $('#inventoryname').val();
                    var inventoryCode= $('#inventoryCode').val();
                    var productcode = e.delegateTarget.value;
                    var processCode = $('#processCode').val();
                    var worker = $('#worker').val();
                    var startDate = $('#startDate').val();
                    var endDate = $('#endDate').val();

                    var table = layui.table;
                    var customerID = $('#customerID').val();
                    table.reload('titles', {
                        url: 'ajax/wqgetworkreportlist.aspx',
                        page: {
                            curr: 1
                        }, where: { inventoryname: inventoryname,inventoryCode:inventoryCode, productcode: productcode, processCode: processCode, worker: worker, startDate: startDate, endDate: endDate }
                    })
                });
                $('#processCode').on("input", function (e) {
                    var inventoryname = $('#inventoryname').val();
                    var inventoryCode= $('#inventoryCode').val();
                    var productcode = $('#productcode').val();
                    var processCode = e.delegateTarget.value;
                    var worker = $('#worker').val();
                    var startDate = $('#startDate').val();
                    var endDate = $('#endDate').val();

                    var table = layui.table;
                    var customerID = $('#customerID').val();
                    table.reload('titles', {
                        url: 'ajax/wqgetworkreportlist.aspx',
                        page: {
                            curr: 1
                        }, where: { inventoryname: inventoryname,inventoryCode:inventoryCode, productcode: productcode, processCode: processCode, worker: worker, startDate: startDate, endDate: endDate }
                    })
                });
                $('#worker').on("input", function (e) {
                    var inventoryname = $('#inventoryname').val();
                    var inventoryCode= $('#inventoryCode').val();
                    var productcode = $('#productcode').val();
                    var processCode = $('#processCode').val();
                    var worker = e.delegateTarget.value;
                    var startDate = $('#startDate').val();
                    var endDate = $('#endDate').val();

                    var table = layui.table;
                    var customerID = $('#customerID').val();
                    table.reload('titles', {
                        url: 'ajax/wqgetworkreportlist.aspx',
                        page: {
                            curr: 1
                        }, where: { inventoryname: inventoryname,inventoryCode:inventoryCode, productcode: productcode, processCode: processCode, worker: worker, startDate: startDate, endDate: endDate }
                    })
                });
                var table = layui.table;
                var inventoryname = $('#inventoryname').val();
                var inventoryCode= $('#inventoryCode').val();
                var productcode = $('#productcode').val();
                var processcode = $('#processcode').val();
                var worker = $('#worker').val();
                var startdate = $('#startdate').val();
                var enddate = $('#enddate').val();
                table.render({
                    elem: "#titles",
                    //data: eval(data.data),
                    url: 'ajax/wqgetworkreportlist.aspx',
                    where: { inventoryname: inventoryname,inventoryCode:inventoryCode, productcode: productcode, processcode: processcode, worker: worker, startdate: startdate, enddate: enddate  },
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
                        { field: "productCode", title: "生产订单号", align: "center" },
                        { field: "inventoryCode", title: "产品编号", align: "center" },
                        { field: "inventoryName", title: "产品名称", align: "center" },
                        { field: "bomName", title: "小工序", align: "center" },
                        { field: "worker", title: "报工人", align: "center" },
                        { field: "reportNum1", title: "合格数量", align: "center" },
                        //{ field: "reportNum2", title: "责废数量", align: "center" },
                        //{ field: "reportNum3", title: "料废数量", align: "center" },
                        { field: "reportNum4", title: "责废数量", width: 120, align: "center" },
                    { field: "reportNum5", title: "锻废数量", width: 120, align: "center" },
                    { field: "reportNum6", title: "上工序废数量", width: 120, align: "center" },
                    { field: "reportNum7", title: "调试废数量", width: 120, align: "center" },
                    { field: "reportNum8", title: "其它数量", width: 120, align: "center" },
                    { field: "reportNum9", title: "返工数量",width: 120, align: "center" },
                        { field: "uid", title: "产成品入库单", align: "center" },
                        { field: "uid2", title: "责废入库单", align: "center" },
                        { field: "uid3", title: "料废入库单", align: "center" },
                        { title: "操作", align: "center", toolbar: '#toolbar' },
                        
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
                            
                            layer.close(index);
                            $.post("ajax/WQDelReportWoek.aspx", { id: data.id }, function (data) {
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
                        window.open("ProductionUpdate.aspx?id=" + data.id);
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


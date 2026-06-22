<%@ Page Language="C#" AutoEventWireup="true" CodeFile="wqdispatch.aspx.cs" Inherits="wqdispatch" %>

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
        <div class="layui-body" id="test">
            <form class="layui-form" action="">
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">工序</label>
                            <div class="layui-input-inline">
                                <input type="text" name="processname" id="processname" lay-verify="" autocomplete="off" class="layui-input">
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
                                <input type="text" name="processCode" id="processCode" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">接单员工</label>
                            <div class="layui-input-inline">
                                <input type="text" name="worker" lay-verify="" id="worker" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">状态</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="status" id="status" style="-webkit-appearance: auto;" lay-filter="IFilter2" lay-verify="" lay-ver="" lay-search>
                                    <option value="0" >未完工</option>
                                    <option value="1" >已完工</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">接单日期</label>
                            <div class="layui-inline" id="test-range">
                                <div class="layui-input-inline">
                                    <input type="text" id="startDate" class="layui-input" autocomplete="off" placeholder="开始日期">
                                </div>
                                <div class="layui-input-inline">
                                    <input type="text" id="endDate" class="layui-input" autocomplete="off" placeholder="结束日期">
                                </div>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">车间</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="dep" id="dep" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-ver="" lay-search>
                                    <option value="" >--------</option>
                                    <option value="割料" >割料</option>
                                    <option value="锻造" >锻造</option>
                                    <option value="热处理" >热处理</option>
                                    <option value="粗车" >粗车</option>
                                    <option value="精车" >精车</option>
                                    <option value="磨加工" >磨加工</option>
                                    <option value="外协" >外协</option>
                                    <option value="成品检验区" >成品检验区</option>
                                </select>
                            </div>
                        </div>
                    </div>
                </div>
            </form>

            <table class="layui-table" id="titles" lay-filter="titles" style="padding: 15px;"></table>
        </div>
    </div>
    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs " lay-event="update">领料</button>
            <button class="layui-btn  layui-btn-xs " lay-event="report">报工</button>
            <button class="layui-btn  layui-btn-xs " lay-event="print">打印工票</button>
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除</button>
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
                , range: ['#startDate', '#endDate'],
                //value:[getRecentDay(-1)+' - '+getRecentDay(-0)],//[getRecentDay(-1),getRecentDay(-0)],
                change: function (value, date) {
                    var processname = $('#processname').val();
                    var productcode = $('#productcode').val();
                    var processCode = $('#processCode').val();
                    var worker = $('#worker').val();
                    var startDate = value.substring(0, 10);
                    var endDate = value.substring(value.length - 10, value.length);
                    var status = $('#status').val();
                    var table = layui.table;
                    //var customerID = $('#customerID').val();
                    table.reload('titles', {
                        url: 'ajax/WQGetScheduleList.aspx',
                        page: {
                            curr: 1
                        }, where: { processname:processname,productcode:productcode,processCode:processCode,worker:worker,startDate:startDate,endDate:endDate,status:status }
                    })
                },
                done: function () {
                    
                }
            });
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('select(IFilter)', function(data){
                var value = data.value; // 获取选中的值
                var processname = $('#processname').val();
                var productcode = $('#productcode').val();
                var processCode = $('#processCode').val();
                var worker = $('#worker').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var status = $('#status').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetScheduleList.aspx',
                    page: {
                        curr: 1
                    }, where: { processname:processname,productcode:productcode,processCode:processCode,worker:worker,startDate:startDate,endDate:endDate,dep:value,status:status }
                })
            });
            form.on('select(IFilter2)', function(data){
                var value = data.value; // 获取选中的值
                var processname = $('#processname').val();
                var productcode = $('#productcode').val();
                var processCode = $('#processCode').val();
                var worker = $('#worker').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var dep = $('#dep').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetScheduleList.aspx',
                    page: {
                        curr: 1
                    }, where: { processname:processname,productcode:productcode,processCode:processCode,worker:worker,startDate:startDate,endDate:endDate,dep:dep,status:value }
                })
            });
            $('#processname').on("input", function (e) {
                var processname = e.delegateTarget.value;
                var productcode = $('#productcode').val();
                var processCode = $('#processCode').val();
                var worker = $('#worker').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var dep = $('#dep').val();
                var status = $('#status').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetScheduleList.aspx',
                    page: {
                        curr: 1
                    }, where: { processname:processname,productcode:productcode,processCode:processCode,worker:worker,startDate:startDate,endDate:endDate,dep:dep,status:status }
                })
            })
            $('#productcode').on("input", function (e) {
                var processname = $('#processname').val();
                var productcode = e.delegateTarget.value;
                var processCode = $('#processCode').val();
                var worker = $('#worker').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var dep = $('#dep').val();
                var status = $('#status').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetScheduleList.aspx',
                    page: {
                        curr: 1
                    }, where: { processname:processname,productcode:productcode,processCode:processCode,worker:worker,startDate:startDate,endDate:endDate,dep:dep,status:status }
                })
            })
            $('#processCode').on("input", function (e) {
                var processname = $('#processname').val();
                var productcode = $('#productcode').val();
                var processCode = e.delegateTarget.value;
                var worker = $('#worker').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var dep = $('#dep').val();
                var status = $('#status').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetScheduleList.aspx',
                    page: {
                        curr: 1
                    }, where: { processname:processname,productcode:productcode,processCode:processCode,worker:worker,startDate:startDate,endDate:endDate,dep:dep,status:status }
                })
            })
            $('#worker').on("input", function (e) {
                var processname = $('#processname').val();
                var productcode = $('#productcode').val();
                var processCode = $('#processCode').val();
                var worker = e.delegateTarget.value;
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                var dep = $('#dep').val();
                var status = $('#status').val();
                var table = layui.table;
                //var customerID = $('#customerID').val();
                table.reload('titles', {
                    url: 'ajax/WQGetScheduleList.aspx',
                    page: {
                        curr: 1
                    }, where: { processname:processname,productcode:productcode,processCode:processCode,worker:worker,startDate:startDate,endDate:endDate,dep:dep ,status:status}
                })
            })
            var table = layui.table;
            var processname = $('#processname').val();
            var productcode = $('#productcode').val();
            var processCode = $('#processCode').val();
            var worker = $('#worker').val();
            var startDate = $('#startDate').val();
            var endDate = $('#endDate').val();
            var dep = $('#dep').val();
            var status = $('#status').val();
            table.render({
                elem: "#titles",
                //data: eval(data.data),
                url: 'ajax/WQGetScheduleList.aspx',
                where: { processname:processname,productcode:productcode,processCode:processCode,worker:worker,startDate:startDate,endDate:endDate,dep:dep,status:status},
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
                    { field: "processCode", title: "工票号", width: 180, align: "center" },
                    { field: "productCode", title: "生产订单号", width: 150, align: "center" },
                    { field: "inventoryCode", title: "产品编号", width: 180, align: "center" },
                    { field: "inventoryName", title: "产品名称",width: 100, align: "center" },
                    { field: "bomName", title: "小工序",width: 100, align: "center" },
                    { field: "heatNum", title: "批号", width: 150, align: "center" },
                    { field: "needNum", title: "数量",width: 100, align: "center", edit: 'number' },
                    { field: "worker", title: "接单人",width: 100, align: "center" },
                    { field: "beginDate", title: "接单时间",width: 140, align: "center" },
                    //{ title: "操作", align: "center",width: 250, toolbar: '#toolbar' },
                    {
                        title: "操作", align: "center", width: 220, templet: function (data) {
                            //var bstring = '<button class="layui-btn  layui-btn-xs " lay-event="print">打印</button><button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除</button>';
                            //if (data.endp == "1") {
                            //    bstring =  '<button class="layui-btn  layui-btn-xs " lay-event="report">报工</button>' + bstring;
                            //}
                            var bstring = '<button class="layui-btn  layui-btn-xs " lay-event="report">报工</button><button class="layui-btn  layui-btn-xs " lay-event="print">打印</button><button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除</button>';
                            //if (data.endp == "1") {
                            //    bstring =  '<button class="layui-btn  layui-btn-xs " lay-event="report">报工</button>' + bstring;
                            //}
                            if (data.firstp == "1") {
                                bstring =  '<button class="layui-btn  layui-btn-xs " lay-event="update">领料</button>' + bstring;
                            } 
                             
                            return bstring;
                        }
                    }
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
            table.on('edit(titles)', function (obj) {
                console.log("obj", obj);
                var value = obj.value;//修改后的数据
                var field = obj.field;//修改的字段名
                var data = obj.data;//修改的当行数据
                //获取修改行的ID值
                var ID = data.id;
                var needNum = data.needNum;
                $.post("ajax/UpdateneedNum.aspx", { id: ID, needNum: needNum }, function (data) {
                    if (data.code == "0") {
                        layer.msg(data.msg);
                    } else {
                        layer.msg(data.msg);
                    }
                });
            });
            //工具条事件
            table.on('tool(titles)', function (obj) { //注：tool 是工具条事件名，test 是 table 原始容器的属性 lay-filter="对应的值"
                var data = obj.data; //获得当前行数据
                var layEvent = obj.event; //获得 lay-event 对应的值（也可以是表头的 event 参数对应的值）
                var tr = obj.tr; //获得当前行 tr 的 DOM 对象（如果有的话）

                if (layEvent === 'del') { //删除

                    layer.confirm('真的删除行么', function (index) {
                        
                        layer.close(index);
                        $.post("ajax/WQDelSchedule.aspx", { id: data.id }, function (data) {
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
                if (layEvent == 'report') {
                    layer.open({
                        type: 2
                        , title: '员工报工'
                        , content: './wqpersonreport.aspx?id='+ data.id
                        , area: ['60%', '100%']
                        , offset: 'rt' //右上角
                        , anim: 5
                        , shadeClose: true
                        , scrollbar: false
                    });
                }
                if (layEvent === 'print') {
                    //window.print();
                    layer.open({
                        type: 2
                        , title: '工票打印'
                        , content: './WQPrint.aspx?id='+ data.id
                        , area: ['100%', '100%']
                    });

                    console.log("begin");
                    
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
        function getRecentDay(day) {
            var today = new Date();
            var targetday_milliseconds = today.getTime() + 1000 * 60 * 60 * 24 * day;
            today.setTime(targetday_milliseconds);
            var tYear = today.getFullYear();
            var tMonth = today.getMonth();
            var tDate = today.getDate();
            tMonth = doHandleMonth(tMonth + 1);
            tDate = doHandleMonth(tDate);
            return tYear + "-" + tMonth + "-" + tDate;
        }
        function doHandleMonth(month) {
            var m = month;
            if (month.toString().length == 1) {
                m = "0" + month;
            }
            return m;
        }
    </script>
</body>
</html>


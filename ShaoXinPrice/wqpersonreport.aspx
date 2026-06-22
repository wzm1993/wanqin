<%@ Page Language="C#" AutoEventWireup="true" CodeFile="wqpersonreport.aspx.cs" Inherits="wqpersonreport" %>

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
                <input type="text" name="sid" hidden="hidden" value="<%=getid() %>"/>
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">工票号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="processCode" lay-verify="" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["processCode"] %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">生产订单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="productCode" lay-verify="" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["productCode"] %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">接单人员</label>
                            <div class="layui-input-inline">
                                <%--<input type="text" name="worker" lay-verify="" autocomplete="off" class="layui-input" value="">--%>
                                <select class="layui-input" name="worker" id="worker" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">班次</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="classer" id="classer" style="-webkit-appearance: auto;" lay-filter="IFilter2" lay-verify="required" lay-ver="" lay-search>
                                    <option value="" >------请选择------</option>
                                    <option value="白班" selected="selected">白班</option>
                                    <option value="中班" >中班</option>
                                    <option value="晚班" >晚班</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">货位</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="lot" id="lot" style="-webkit-appearance: auto;" lay-filter="IFilter3" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">工时</label>
                            <div class="layui-input-inline">
                                <input type="number" name="workTime" lay-verify="required" autocomplete="off" class="layui-input" value="8.5">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">合格数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum1" id="reportNum1" lay-verify="required" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["needNum"] %>"">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">批次号</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="batch" id="batch" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">责废数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum4" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">锻废数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum5" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">上工序废数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum6" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">调试废数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum7" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">其它数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum8" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">返工数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum9" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <%--<div class="layui-inline">
                            <label class="layui-form-label">责废数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum2" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">责废原因</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="reason1" id="reason1" style="-webkit-appearance: auto;" lay-filter="IFilter3" lay-verify="" lay-ver="" lay-search>
                                    <option value="" >------请选择------</option>
                                    <option value="上工序报废" >上工序报废</option>
                                    <option value="调试报废" >调试报废</option>
                                    <option value="机故报废" >机故报废</option>
                                    <option value="工废" >工废</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">料废数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="reportNum3" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">料废原因</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="reason2" id="reason2" style="-webkit-appearance: auto;" lay-filter="IFilter4" lay-verify="" lay-ver="" lay-search>
                                    <option value="" >------请选择------</option>
                                    <option value="锻件料废" >锻件料废</option>
                                    <option value="上工序料废" >上工序料废</option>
                                </select>
                            </div>
                        </div>--%>
                        <div class="layui-inline">
                            <label class="layui-form-label">报工日期</label>
                            <div class="layui-input-inline">
                                <input type="text" name="reportDate" id="reportDate" lay-verify="required" autocomplete="off" class="layui-input" value="">
                            </div>
                        </div>
                        <%--<div class="layui-inline">
                            <label class="layui-form-label">派工对象</label>
                            <div class="layui-input-inline">
                                <input type="text" name="" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">派工日期</label>
                            <div class="layui-input-inline">
                                <input type="text" class="layui-input" id="test1" placeholder="">
                            </div>
                        </div>--%>
                         <div class="layui-inline">
                             <label class="layui-form-label"></label>
                             <button type="submit" class="layui-btn" lay-submit="" lay-filter="demo1">添加</button>
                        </div>
                    </div>
                </div>
            </form>
            <table class="layui-table" id="titles" lay-filter="titles" style="padding: 15px;"></table>
        </div>
    </div>
    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs " lay-event="print">打印工票</button>
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除</button>
        </div>
    </script>

    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getCustomer();
        getlot();
        getbatch();
        $("#reportNum1").val(parseFloat("<%=gett().Rows[0]["needNum"] %>"));
        layui.use(['form', 'table', 'laypage', 'layedit', 'element', 'layer', 'util', 'laydate'], function () {
            var laydate = layui.laydate;

            laydate.render({
                elem: '#reportDate',
                value: new Date(), 
                format: 'yyyy-MM-dd'
            });
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function (data) {
                layer.load();
                data.field.username = "<%=GetUsername()%>";
                console.log(data.field);
                $.post("ajax/WQAddreportwork.aspx", data.field, function (data) {
                    layer.closeAll();
                    if (data.code == "0") {
                        layer.msg(data.msg);
                        var table = layui.table;
                        table.reload('titles', {
                            url: 'ajax/WQGetworkreportList.aspx',
                            page: {
                                curr: 1
                            }, where: { id: "<%=getid() %>" }
                        });
                        //$("#processCode").val(data.data);
                        //var index = parent.layer.getFrameIndex(window.name); //获取当前窗口的name
                        //parent.layer.close(index);//关闭窗口
                    } else {
                        layer.msg(data.msg);
                    }
                });
                //var index = parent.layer.getFrameIndex(window.name); //获取当前窗口的name
                //parent.layer.close(index);//
                return false;
            });
            var table = layui.table;

            table.render({
                elem: "#titles",
                //data: eval(data.data),
                url: 'ajax/WQGetworkreportList.aspx',
                where: { id: "<%=getid() %>" },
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
                { title: "操作", align: "center",width: 200, toolbar: '#toolbar' },
                    { type: 'numbers', title: '序号', width: 40, fixed: 'left' },
                    { field: "worker", title: "报工人员",width: 120, align: "center" },
                    { field: "classer", title: "班次",width: 120, align: "center" },
                    { field: "workTime", title: "工时",width: 120, align: "center" },
                    { field: "reportNum1", title: "合格数量", width: 120, align: "center" },
                    { field: "reportNum4", title: "责废数量", width: 120, align: "center" },
                    { field: "reportNum5", title: "锻废数量", width: 120, align: "center" },
                    { field: "reportNum6", title: "上工序废数量", width: 120, align: "center" },
                    { field: "reportNum7", title: "调试废数量", width: 120, align: "center" },
                    { field: "reportNum8", title: "其它数量", width: 120, align: "center" },
                    { field: "reportNum9", title: "返工数量",width: 120, align: "center" },
                    //{ field: "reportNum2", title: "责废数量",width: 120, align: "center" },
                    //{ field: "reason1", title: "责废原因",width: 120, align: "center" },
                    //{ field: "reportNum3", title: "料废数量",width: 120, align: "center" },
                    //{ field: "reason2", title: "料废原因",width: 120, align: "center" },
                    { field: "reportDate", title: "报工日期", width: 120, align: "center" },
                    { field: "uid", title: "产成品入库单（合格）", width: 120, align: "center" },
                    { field: "uid2", title: "产成品入库单（责废）", width: 120, align: "center" },
                    { field: "uid3", title: "产成品入库单（料废）",width: 120, align: "center" },
                    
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
                        $.post("ajax/WQDelReportWoek.aspx", { id: data.id, username:"<%=GetUsername()%>" }, function (data) {
                            if (data.code == "0") {
                                obj.del(); 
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
                if (layEvent === 'print') {
                    console.log(data.id);
                    layer.open({
                        type: 2
                        , title: '工票打印'
                        , content: './WQPrint4.aspx?id='+ data.id
                        , area: ['100%', '100%']
                    });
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
        function getCustomer() {
            //检查项目添加到下拉框中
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
                    $("#worker").val("<%=gett().Rows[0]["workerID"]%>");
                    layui.form.render("select");//重新渲染 固定写法
                    
                }
            });
        };
        function getlot() {
            var type = "";
            <%--debugger;
            if ("<% =gett().Rows[0]["inventoryName"]%>".indexOf("割料") > -1) {
                    type = "21";
                }
                if ("<% =gett().Rows[0]["inventoryName"]%>".indexOf("锻造") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("控温冷却") > -1) {
                    type = "22";
                }
                if ("<% =gett().Rows[0]["inventoryName"]%>".indexOf("热处理") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("正火") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("球化退火") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("调质") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("淬火") > -1) {
                    type = "23";
                }
                if ("<% =gett().Rows[0]["inventoryName"]%>".indexOf("粗车") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("粗抛") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("抛丸") > -1) {
                    type = "24";
                }
                if ("<% =gett().Rows[0]["inventoryName"]%>".indexOf("精车") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("钻孔") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("铣面") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("拉花键") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("硬车") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("成品车") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("铣槽") > -1 || "<% =gett().Rows[0]["inventoryName"]%>".indexOf("全周倒角") > -1) {
                    type = "25";
                }
                if ("<% =gett().Rows[0]["inventoryName"]%>".indexOf("磨加工") > -1) {
                    type = "26";
                }
                if ("<% =gett().Rows[0]["inventoryName"]%>".indexOf("激光打字") > -1) {
                    type = "27";
                }
                if ("<% =gett().Rows[0]["inventoryName"]%>".indexOf("黑色电泳") > -1) {
                type = "28";
            }--%>
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetlotall3.aspx?type=" + "<% =gett().Rows[0]["inventoryCode"]%>",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#lot").empty();//清空下拉框的值
                    $('#lot').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#lot').append(new Option(item.cPosName, item.cPosCode));// 下拉菜单里添加元素
                    });

                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getbatch() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetbatch6.aspx?id=" +<%=getid()%>,
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#batch").empty();//清空下拉框的值
                    $('#batch').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#batch').append(new Option(item.batch, item.batch));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
    </script>
</body>
</html>




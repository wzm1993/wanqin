<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WQBuyIn.aspx.cs" Inherits="WQBuyIn" %>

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


        <div class="layui-body" style="top: 0px; left: 10px;">
            <form class="layui-form" action="">
                <input type="text" name="mid" hidden="hidden" value="<%=getid() %>" />
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">工序</label>
                            <div class="layui-input-inline">
                                <input type="text" name="" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett().Rows[0]["cInvName"]%>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">委外订单号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett().Rows[0]["MoCode"]%>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">产品编号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="invcode" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett().Rows[0]["cInvCode"]%>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">产品名称</label>
                            <div class="layui-input-inline">
                                <input type="text" name="invname" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett().Rows[0]["cInvName"]%>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">牌号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="invname" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett().Rows[0]["cFree1"]%>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">应收</label>
                            <div class="layui-input-inline">
                                <input type="number" name="getquantity" id="getquantity" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett().Rows[0]["iQuantity"]%>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">接收人</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="worker" id="worker" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">实收</label>
                            <div class="layui-input-inline">
                                <input type="text" name="quantity" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">批次号</label>
                            <div class="layui-input-inline">
                                <%--<input type="text" name="batch" lay-verify="" autocomplete="off" class="layui-input" value="" >--%>
                                <select class="layui-input" name="batch" id="batch" style="-webkit-appearance: auto;" lay-filter="IFilter3" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">仓库</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="warehouse" id="warehouse" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">货位</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="lot" id="lot" style="-webkit-appearance: auto;" lay-filter="IFilter2" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">入库日期</label>
                            <div class="layui-input-inline">
                                <input type="text" name="inDate" id="inDate" lay-verify="required" autocomplete="off" class="layui-input">
                            </div>
                        </div>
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

            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del" >删除记录</button>
        </div>
    </script>

    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getwarehouse();
        getbatch();
        getlot();
        getCustomer();
        $("#getquantity").val(parseFloat("<% =gett().Rows[0]["iQuantity"]%>"));
        layui.use(['form', 'table', 'laypage', 'laydate'], function () {
            var laydate = layui.laydate;

            laydate.render({
                elem: '#inDate',
                value: new Date(),
                format: 'yyyy-MM-dd'
            });

            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function (data) {
                layer.load();
                data.field.username = "<%=GetUsername()%>";
                data.field.outtype = "委外";
                console.log(data.field);
                $.post("ajax/WQAddIn.aspx", data.field, function (data) {
                    layer.closeAll();
                    if (data.code == "0") {
                        layer.msg(data.msg);
                        var table = layui.table;
                        table.reload('titles', {
                            url: 'ajax/WQGetInList.aspx',
                            page: {
                                curr: 1
                            }, where: { id: "<%=getid() %>", type: "委外" }
                        });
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
                url: 'ajax/WQGetInList.aspx',
                where: { id: "<%=getid() %>", type: "委外" },
                page: true,
                title: '已选择的生产确认单',
                toolbar: '#toolbars',
                totalRow: true,
                loading: true,
                fiexdRowHeight: false,
                numbers: true,
                //autoColumnWidth: {init:true},
                cols: [[
                    { type: "checkbox", fixed: 'left', width: 40 },
                    { type: 'numbers', title: '序号', width: 40, fixed: 'left' },
                    { field: "invcode", title: "产品编号",width: 150, align: "center" },
                    { field: "invname", title: "产品名称",width: 120, align: "center" },
                    { field: "getquantity", title: "应收数量",width: 100, align: "center" },
                    { field: "quantity", title: "实收数量",width: 100, align: "center" },
                    { field: "batch", title: "批次", width: 150,align: "center" },
                    { field: "warehouse", title: "仓库",width: 120, align: "center" },
                    { field: "inDate", title: "入库日期",width: 120, align: "center" },
                    { field: "uid", title: "采购入库单", width: 150,align: "center" },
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
                        $.post("ajax/WQDeleteIn.aspx", { id: data.id }, function (data) {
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


        function getwarehouse() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetwarehuose.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#warehouse").empty();//清空下拉框的值
                    $('#warehouse').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#warehouse').append(new Option(item.cWhName, item.cWhCode));// 下拉菜单里添加元素
                    });
                    $('#warehouse').val("<% =gett().Rows[0]["cDefWareHouse"]%>");
                    <%--if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("割料") > -1) {
                        $('#warehouse').val("0201");
                    }
                    if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("锻造") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("控温冷却") > -1) {
                        $('#warehouse').val("0202");
                    }
                    if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("热处理") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("正火") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("球化退火") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("调质") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("淬火") > -1) {
                        $('#warehouse').val("0203");
                    }
                    if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("粗车") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("粗抛") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("抛丸") > -1) {
                        $('#warehouse').val("0204");
                    }
                    if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("精车") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("钻孔") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("铣面") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("拉花键") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("硬车") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("成品车") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("铣槽") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("全周倒角") > -1|| "<% =gett().Rows[0]["cInvName"]%>".indexOf("铣轮廓") > -1) {
                        $('#warehouse').val("0205");
                    }
                    if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("磨加工") > -1) {
                        $('#warehouse').val("0206");
                    }
                    if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("激光打字") > -1 ||"<% =gett().Rows[0]["cInvName"]%>".indexOf("全检") > -1||"<% =gett().Rows[0]["cInvName"]%>".indexOf("探伤") > -1||"<% =gett().Rows[0]["cInvName"]%>".indexOf("压螺栓") > -1) {
                        $('#warehouse').val("0207");
                    }
                    //'全检','探伤','压螺栓','激光打字'
                    if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("黑色电泳") > -1) {
                        $('#warehouse').val("0208");
                    }--%>
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        }
        function getlot() {
            var type = "";
            <%--if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("割料") > -1) {
                    type = "21";
                }
                if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("锻造") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("控温冷却") > -1) {
                    type = "22";
                }
                if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("热处理") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("正火") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("球化退火") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("调质") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("淬火") > -1) {
                    type = "23";
                }
                if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("粗车") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("粗抛") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("抛丸") > -1) {
                    $type = "24";
                }
                if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("精车") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("钻孔") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("铣面") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("拉花键") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("硬车") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("成品车") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("铣槽") > -1 || "<% =gett().Rows[0]["cInvName"]%>".indexOf("全周倒角") > -1|| "<% =gett().Rows[0]["cInvName"]%>".indexOf("铣轮廓") > -1) {
                    type = "25";
                }
                if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("磨加工") > -1) {
                    type = "26";
                }
                if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("激光打字") > -1 ||"<% =gett().Rows[0]["cInvName"]%>".indexOf("全检") > -1||"<% =gett().Rows[0]["cInvName"]%>".indexOf("探伤") > -1||"<% =gett().Rows[0]["cInvName"]%>".indexOf("压螺栓") > -1) {
                    type = "27";
                }
                if ("<% =gett().Rows[0]["cInvName"]%>".indexOf("黑色电泳") > -1) {
                type = "28";
            }--%>
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetlotall3.aspx?type=" + "<% =gett().Rows[0]["cInvCode"]%>",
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
                url: "ajax/WQGetbatch4.aspx?id=" +<%=getid()%>,
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#batch").empty();//清空下拉框的值
                    $('#batch').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#batch').append(new Option(item.cBatch, item.cBatch));// 下拉菜单里添加元素
                    });
                    $('#batch').val("<%=getbatch()%>");
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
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
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
    </script>
</body>
</html>


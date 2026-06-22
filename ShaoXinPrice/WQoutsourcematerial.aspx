<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WQoutsourcematerial.aspx.cs" Inherits="WQoutsourcematerial" %>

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
                            <label class="layui-form-label">材料编号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="invcode" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett2().Rows[0]["cInvCode"]%>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">材料名称</label>
                            <div class="layui-input-inline">
                                <input type="text" name="invname" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett2().Rows[0]["cInvName"]%>" readonly="readonly">
                            </div>
                        </div>
                        <%--<div class="layui-inline">
                            <label class="layui-form-label">预计领用</label>
                            <div class="layui-input-inline">
                                <input type="number" name="changenum" lay-verify="" autocomplete="off" class="layui-input" value="<% =Convert.ToDecimal(gett().Rows[0]["iQuantity"].ToString())*Convert.ToDecimal(gett2().Rows[0]["iUnitQuantity"].ToString())%>" readonly="readonly">
                            </div>
                        </div>--%>
                        <div class="layui-inline">
                            <label class="layui-form-label">转换比</label>
                            <div class="layui-input-inline">
                                <input type="number" name="changenum" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett2().Rows[0]["iUnitQuantity"]%>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">牌号</label>
                            <div class="layui-input-inline">
                                <input type="text" name="free1" lay-verify="" autocomplete="off" class="layui-input" value="<% =gett2().Rows[0]["cFree1"]%>" readonly="readonly">
                            </div>
                        </div>

                        <div class="layui-inline">
                            <label class="layui-form-label">厂家</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="cj" id="cj" style="-webkit-appearance: auto;" lay-filter="IFilter4" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">领用人</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="worker" id="worker" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">订单总量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="quantity2" id="quantity2" lay-verify="required" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["iQuantity"] %>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">应领总量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="quantity3" id="quantity3" lay-verify="required" autocomplete="off" class="layui-input" value="<% =Convert.ToDecimal(gett().Rows[0]["iQuantity"].ToString())*Convert.ToDecimal(gett2().Rows[0]["iUnitQuantity"].ToString())%>" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">实际生产</label>
                            <div class="layui-input-inline">
                                <input type="number" name="quantity4" id="quantity4" lay-verify="" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["iQuantity"] %>">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">实际领用</label>
                            <div class="layui-input-inline">
                                <input type="number" name="quantity" id="quantity" lay-verify="required" autocomplete="off" class="layui-input" value="<% =Convert.ToDecimal(gett().Rows[0]["iQuantity"].ToString())*Convert.ToDecimal(gett2().Rows[0]["iUnitQuantity"].ToString())%>">
                            </div>
                        </div>
                        <%--<div class="layui-inline">
                            <label class="layui-form-label">领用数量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="quantity" lay-verify="required" autocomplete="off" class="layui-input" value="0">
                            </div>
                        </div>--%>
                        <div class="layui-inline">
                            <label class="layui-form-label">仓库</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="warehouse" id="warehouse" style="-webkit-appearance: auto;" lay-filter="IFilter3" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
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
                            <label class="layui-form-label">货位</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="lot" id="lot" style="-webkit-appearance: auto;" lay-filter="IFilter2" lay-verify="required" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">现存量</label>
                            <div class="layui-input-inline">
                                <input type="number" name="quantity5" id="quantity5" lay-verify="" autocomplete="off" class="layui-input" value="" readonly="readonly">
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">领用日期</label>
                            <div class="layui-input-inline">
                                <input type="text" name="outDate" id="outDate" lay-verify="required" autocomplete="off" class="layui-input">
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

            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del">删除记录</button>
        </div>
    </script>

    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getwarehouse();
        getCustomer();
        getbatch();
        getcj();
        $("#quantity").val(parseFloat("<% =Convert.ToDecimal(gett().Rows[0]["iQuantity"].ToString())*Convert.ToDecimal(gett2().Rows[0]["iUnitQuantity"].ToString())%>"));
        $("#quantity2").val(parseFloat("<%=gett().Rows[0]["iQuantity"] %>"));
        $("#quantity3").val(parseFloat("<% =Convert.ToDecimal(gett().Rows[0]["iQuantity"].ToString())*Convert.ToDecimal(gett2().Rows[0]["iUnitQuantity"].ToString())%>"));
        $("#quantity4").val(parseFloat("<%=gett().Rows[0]["iQuantity"] %>"));
        layui.use(['form', 'table', 'laypage', 'laydate', 'jquery'], function () {
            var $ = layui.jquery;
            $('#quantity4').on('change', function () {
                $('#quantity').val(this.value * "<% =gett2().Rows[0]["iUnitQuantity"]%>");
            });
            var laydate = layui.laydate;

            laydate.render({
                elem: '#outDate',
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
                $.post("ajax/WQAddOut.aspx", data.field, function (data) {
                    layer.closeAll();
                    if (data.code == "0") {
                        layer.msg(data.msg);
                        var table = layui.table;
                        table.reload('titles', {
                            url: 'ajax/WQGetOutList.aspx',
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
            form.on('select(IFilter)', function (data) {
                var value = data.value; // 获取选中的值
                $.ajax({
                    url: "ajax/WQGetlot.aspx?batch=" + value + "&id=" +<%=getid()%>+"&cwh=" + $("#warehouse").val(),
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

            });
            form.on('select(IFilter2)', function (data) {
                var value = data.value; // 获取选中的值
                $.ajax({
                    url: "ajax/WQGetlotquantity.aspx?type=ww&cj=" + $("#cj").val() + "&batch=" + $("#batch").val() + "&id=" +<%=getid()%>+"&cwh=" + $("#warehouse").val() + "&lot=" + value,
                    dataType: 'json',
                    contentType: "application/json",
                    type: 'post',
                    success: function (data) {
                        var datas = eval(data.data);
                        $("#quantity5").val(datas[0]["iQuantity"]);
                    }
                });

            });
            form.on('select(IFilter4)', function (data) {
                var value = data.value; // 获取选中的值
                $.ajax({
                    url: "ajax/WQGetbatch.aspx?id=" +<%=getid()%>+"&cj="+value,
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
                        layui.form.render("select");//重新渲染 固定写法
                    }
                });

            });
            var table = layui.table;

            table.render({
                elem: "#titles",
                //data: eval(data.data),
                url: 'ajax/WQGetOutList.aspx',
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
                    { field: "invcode", title: "材料编号", width: 150, align: "center" },
                    { field: "invname", title: "材料名称", width: 100, align: "center" },
                    { field: "cfree1", title: "牌号", width: 150, align: "center" },
                    { field: "cj", title: "厂家", width: 150, align: "center" },
                    { field: "batch", title: "批号", width: 150, align: "center" },
                    { field: "quantity2", title: "实际生产", width: 100, align: "center" },
                    { field: "quantity", title: "实际领用", width: 100, align: "center" },
                    { field: "worker", title: "领用人", width: 100, align: "center" },
                    { field: "outdate", title: "领用日期", width: 120, align: "center" },
                    { field: "uid", title: "材料出库单", width: 120, align: "center" },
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
                        $.post("ajax/WQDeleteOut.aspx", { id: data.id }, function (data) {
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
                    $("#warehouse").val("<%=gett2().Rows[0]["cDefWareHouse"]%>");
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        }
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
                        $('#worker').append(new Option(item.cPersonCode + item.cPersonName, item.cPersonCode));// 下拉菜单里添加元素
                    });
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getbatch() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetbatch.aspx?id=" +<%=getid()%>,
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
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
        function getcj() {
            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/WQGetCJ.aspx?type=ww&id=" +"<%=getid()%>",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#cj").empty();//清空下拉框的值
                    $('#cj').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#cj').append(new Option(item.cValue, item.cValue));// 下拉菜单里添加元素
                    });
                    $("#cj").val("<%=gett().Rows[0]["cFree2"]%>");
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
    </script>
</body>
</html>



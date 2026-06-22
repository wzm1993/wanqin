<%@ Page Language="C#" AutoEventWireup="true" CodeFile="wqpersons.aspx.cs" Inherits="wqpersons" %>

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
        <div class="layui-body">
            <form class="layui-form" action="">
                <div style="padding: 15px;">
                    <div class="layui-form-item">
                        <div class="layui-inline">
                            <label class="layui-form-label">姓名</label>
                            <div class="layui-input-inline">
                                <input type="text" name="customer" id="customer" lay-verify="" autocomplete="off" class="layui-input">
                            </div>
                        </div>
                    </div>
                </div>
            </form>

            <table class="layui-table" id="titles" lay-filter="titles" style="padding: 15px;"></table>

        </div>
    </div>

    <script type="text/html" id="toolbars">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs" lay-event="download">打印</button>
            <%--<input type="file" class="layui-btn layui-btn-primary" style="display: none;" id="file" accept=".xlsx">
            <button class="layui-btn layui-btn-xs" onclick="upload()">数据导入</button>
            <button class="layui-btn  layui-btn-xs" lay-event="delete">批量删除</button>--%>
        </div>
    </script>
    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs " lay-event="upload">修改</button>
            <%-- <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del">删除</button>--%>
        </div>
    </script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>


        layui.use(['element', 'table', 'laypage', 'jquery', 'laydate', 'util', 'layer', 'form'], function ($, laydate, util, layer, table, form) {
            var table = layui.table;
            var element = layui.element
                , layer = layui.layer
                , util = layui.util
                , $ = layui.$;

            var form = layui.form;

            $('#customer').on("input", function (e) {
                var customer = e.delegateTarget.value;
                var table = layui.table;
                table.reload('titles', {
                    url: 'ajax/WQGetPerson.aspx',
                    page: {
                        curr: 1
                    }, where: { pName: customer }
                })

            })

            table.render({
                elem: "#titles",
                //data: eval(data.data),
                url: 'ajax/WQGetPerson.aspx',
                where: { pName: "" },
                page: true,
                title: '人员名单',
                toolbar: '#toolbars',
                totalRow: true,
                loading: true,
                fiexdRowHeight: false,
                numbers: true,
                //autoColumnWidth: {init:true},
                cols: [[
                    { type: "checkbox", fixed: 'left', width: 40 },
                    { type: 'numbers', title: '序号', width: 40, fixed: 'left' },
                    { field: "cPersonCode", title: "编号", width: 220, align: "center" },
                    { field: "cPersonName", title: "姓名", width: 220, align: "center" },
                    { field: "role", title: "角色", width: 220, align: "center" },
                    { title: "操作", align: "center", width: 220, toolbar: '#toolbar' },
                ]],
                limit:8,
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
                //var tr = obj.tr; //获得当前行 tr 的 DOM 对象（如果有的话）
                var $this = $(this);
                var tr = $this.parents('tr');
                var trIndex = tr.data('index');
                if (layEvent === 'del') { //删除

                    layer.confirm('真的删除行么', function (index) {
                        
                        layer.close(index);
                        $.post("ajax/WQDeleteSale.aspx", { id: data.id }, function (data) {
                            if (data.code == "0") {
                                obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                                layer.msg(data.msg);
                            } else {
                                layer.msg(data.msg);
                            }
                        });
                    });

                }
                if (layEvent == 'upload') {
                    layer.open({
                        type: 2
                        , title: '编辑'
                        , content: './wqpersons2.aspx?id=' + data.cPersonCode
                        , area: ['25%', '100%']
                        , offset: 'rt' //右上角
                        , anim: 5
                        , shadeClose: true
                        , scrollbar: false
                    });
                    //$.post("ajax/WQAddSaleOrder.aspx", { id: data.id}, function (data) {
                    //        if (data.state == "0") {
                    //            layer.msg(data.ErrorMsg);
                    //        } else {
                    //            layer.msg(data.ErrorMsg);
                    //        }
                    //    });
                    //var data = obj.data; // 获得当前行数据
                    //if (obj.event === 'expand') {
                    //    // 展开逻辑
                    //    expandRow(obj.tr); // 假设expandRow是展开行的函数
                    //}// 外围的table的id + tableIn_ + 当前的tr的data-index

                    //window.open("ProductionUpdate.aspx?id=" + data.id);
                    //$.post("ajax/DeleteQuote.aspx", { id: data.id, userName: "" }, function (data) {
                    //        if (data.code == "0") {
                    //            layer.msg(data.msg);
                    //        } else {
                    //            layer.msg(data.msg);
                    //        }
                    //    });
                }
                if (layEvent === 'addRowTable') {
                    console.log(data.saleCode);
                    // 外围的table的id + tableIn_ + 当前的tr的data-index
                    $(this).attr('lay-event', 'fold').html('-');
                    var tableId = 'tableOut_tableIn_' + trIndex;
                    var _html = [
                        '<tr class="table-item">',
                        '<td colspan="' + tr.find('td').length + '" style="padding: 6px 12px;">',
                        '<table id="' + tableId + '"></table>',
                        '</td>',
                        '</tr>'
                    ];
                    tr.after(_html.join('\n'));
                    // 渲染table
                    $.ajax({
                        type: "post",
                        url: "ajax/WQGetSaleDetail.aspx",
                        data: { salecode: data.saleCode },
                        dataType: "json",
                        success: function (data) {
                            table.render({
                                elem: '#' + tableId,
                                data: eval(data.data),
                                //url: 'ajax/WQGetSaleDetail.aspx',
                                //where: { salecode: data.saleCode},
                                cols: [[
                                    { field: "inventoryCode", title: "存货编号", width: 120, align: "center" },
                                    { field: "inventoryName", title: "存货名称", width: 120, align: "center" },
                                    { field: "spec", title: "牌号", width: 120, align: "center" },
                                    { field: "quantity", title: "数量", width: 120, align: "center" },
                                    { field: "unit", title: "计量单位", width: 120, align: "center" },
                                    { field: "price", title: "不含税单价", width: 120, align: "center" },
                                    { field: "taxprice", title: "含税单价", width: 120, align: "center" },
                                    { field: "tax", title: "税率", width: 120, align: "center" },
                                    { field: "amount", title: "不含税金额", width: 120, align: "center" },
                                    { field: "taxamount", title: "含税金额", width: 120, align: "center" },
                                    { field: "taxamounts", title: "税额", width: 120, align: "center" },
                                    { field: "completeDate", title: "预完工日期", width: 150, align: "center" },
                                    { field: "sendDate", title: "预发货日期", width: 150, align: "center" },
                                ]],

                            });
                        }
                    });

                    // $(window).resize();

                }
                if (layEvent === 'fold') {
                    $(this).attr('lay-event', 'addRowTable').html('+');
                    tr.next().remove();
                }


            });
            table.on('toolbar(titles)', function (obj) {
                var data = obj.data;
                var layEvent = obj.event;
                var tr = obj.tr;
                var tableId = "titles";
                if (layEvent === 'download') {
                    //window.open("./images/万青销售导入模板.xlsx");
                    var checkStatus = table.checkStatus('titles');
                    checkdata = checkStatus.data;
                    if (checkdata.length == 0) {
                        alert("请勾选数据");
                    } else {
                        if (checkdata.length > 8) {
                            alert("每次最多八条");
                        } else {
                            var idlist = "";
                            for (var i = 0; i < checkdata.length; i++) {
                                idlist += "'" + checkdata[i]["cPersonCode"] + "',";
                            }
                            layer.open({
                                type: 2
                                , title: '人员打印'
                                , content: './WQPrint3.aspx?id=' + idlist
                                , area: ['80%', '100%']
                            });
                        }

                    }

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

        function upload() {
            $("#file").click();
            $('#file').change(function (e) {
                var fileName = e.target.files[0];//js 获取文件对象
                if (fileName !== undefined) {
                    var file_typename = fileName.name.substring(fileName.name.lastIndexOf('.'));
                    if (file_typename === '.xlsx') {
                        $("#filename").css("display", "block");
                        $("#filename").val(fileName.name);
                        UpladFile(fileName);
                    } else {
                        layer.msg("请选择正确的文件类型！")
                    }
                } else {
                    layer.msg("请选择正确的文件！")
                }
            });
        }
        function UpladFile(fileObj) {
            var form = new FormData();
            form.append("file", fileObj);
            form.append("username", "<%=GetUsername()%>");
            $.ajax({
                beforeSend: function () {
                    layui.layer.load();
                },
                url: 'ajax/UploadSale.aspx',
                type: 'POST',
                data: form,
                dataType: 'JSON',
                cache: false,
                processData: false,
                contentType: false,
                success: function (data) {
                    layui.layer.closeAll();
                    if (data.code == "0") {
                        layer.msg(data.msg);
                        var table = layui.table;
                        table.reload('titles', {
                            url: 'ajax/WQGetSaleList.aspx',
                            page: {
                                curr: 1
                            }, where: { salecode: "", customer: "", startDate: "", endDate: "", remark: "" }
                        })
                    } else {
                        var r = confirm(data.msg);
                        if (r == true) {
                            window.location.reload();
                        }
                        else {
                            window.location.reload();
                        }
                        //alert(data.msg);
                        //location.reload();
                    }

                },
                error: function (data) {
                    alert(data.msg);
                }
            });
        }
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



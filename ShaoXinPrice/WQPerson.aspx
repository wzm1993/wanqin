<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WQPerson.aspx.cs" Inherits="WQPerson" %>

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
                            <label class="layui-form-label">查询日期</label>
                            <div class="layui-inline" id="test-range">
                                <div class="layui-input-inline">
                                    <input type="text" id="startDate" name="startDate" class="layui-input" autocomplete="off" placeholder="开始日期">
                                </div>
                                <div class="layui-input-inline">
                                    <input type="text" id="endDate" name="endDate" class="layui-input" autocomplete="off" placeholder="结束日期">
                                </div>
                            </div>
                        </div>
                        <div class="layui-inline">
                            <label class="layui-form-label">人员</label>
                            <div class="layui-input-inline">
                                <select class="layui-input" name="worker" id="worker" style="-webkit-appearance: auto;" lay-filter="IFilter" lay-verify="" lay-search>
                                    <option value="" selected="">------请选择------</option>
                                </select>
                            </div>
                        </div>
                         <div class="layui-inline">
                             <label class="layui-form-label"></label>
                             <button type="submit" class="layui-btn" lay-submit="" lay-filter="demo1">导出</button>
                        </div>
                    </div>
                </div>
            </form>
            <table class="layui-table" id="titles" lay-filter="titles" style="padding: 15px;"></table>
        </div>
    </div>
    <script type="text/html" id="toolbars">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs" lay-event="add">新增</button>
        </div>
    </script>
    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del">删除</button>
        </div>
    </script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        getCustomer();
        layui.use(['form', 'table', 'laypage', 'layedit', 'laydate'], function () {
            var laydate = layui.laydate;

            laydate.render({
                elem: '#test-range' //开始时间和结束时间所在 input 框的父选择器
                //设置开始日期、日期日期的 input 选择器
                , range: ['#startDate', '#endDate'],
                change: function (value, date) {
                    
                },
                done: function () {
                }
            });
            var form = layui.form
                , layer = layui.layer
                , layedit = layui.layedit;
            form.on('submit(demo1)', function (data) {
                data.field.username = "<%=GetUsername()%>";
                console.log(data.field);
                $.post("ajax/WQDownLoadPersonReport.aspx", data.field, function (data) {
                    if (data.code == "0") {
                        window.open("./images/"+data.msg);
                        layer.msg(data.msg);
                        
                    } else {
                        layer.msg(data.msg);
                    }
                });
                return false;
            });
            form.on('select(IFilter)', function(data){
                var value = data.value; // 获取选中的值
                var startDate = $("#startDate").val();
                var endDate = $("#endDate").val();
                
                var table = layui.table;
                table.reload('titles', {
                    url: 'ajax/WQGetPersonMoney.aspx',
                    page: {
                        curr: 1
                    }, where: { startDate: startDate,endDate:endDate,worker:value }
                })
            });
            var startDate = $("#startDate").val();
            var endDate = $("#endDate").val();
            var worker = $("#worker").val();
            var table = layui.table;

            table.render({
                elem: "#titles",
                //data: eval(data.data),
                url: 'ajax/WQGetPersonMoney.aspx',
                where: { startDate: startDate,endDate:endDate,worker:worker },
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
                    { field: "worker", title: "人员", width: 120,align: "center" , totalRowText: '合计:'},
                    { field: "inventoryCode", title: "存货编号",width: 200, align: "center" },
                    { field: "bomName", title: "工序名称",width: 120, align: "center" },
                    { field: "Free1", title: "牌号", width: 120,align: "center" },
                    { field: "heatNum", title: "批号",width: 120, align: "center" },
                    { field: "reportDate", title: "汇报日期",width: 150, align: "center" },
                    { field: "price1", title: "计件单价",width: 120, align: "center" },
                    { field: "price2", title: "计时单价",width: 120, align: "center" },
                    { field: "reportNum1", title: "数量",width: 120, align: "center" , totalRow: true},
                    { field: "amount1", title: "计件金额",width: 120, align: "center", totalRow: true},
                    { field: "amount2", title: "计时金额",width: 120, align: "center" , totalRow: true},
                    { field: "remark", title: "备注",width: 200, align: "center" },
                ]],
                parseData: function (res) {
                    return {

                        "code": res.code,
                        "msg": res.msg,
                        "data": eval(res.data),
                        "count": res.totalRow
                    }
                },
                done: function(res, curr, count) { // 表格渲染完毕的回调函数
                  
                }

            });
            table.on('tool(titles)', function (obj) {
                var data = obj.data; //获得当前行数据
                var layEvent = obj.event; 
                var $this = $(this);
                var tr = $this.parents('tr');
                var trIndex = tr.data('index');
                if (layEvent === 'del') {
                    layer.confirm('真的删除行么', function (index) {
                        layer.close(index);
                        $.post("ajax/WQDeleteMoney.aspx", { id: data.id }, function (data) {
                            if (data.code == "0") {
                                layer.msg(data.msg);
                                 obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                            } else {
                                layer.msg(data.msg);
                            }
                        });
                    });
                }
            });
            table.on('toolbar(titles)', function (obj) {
                var data = obj.data;
                var layEvent = obj.event;
                var tr = obj.tr;
                var tableId = "titles";
                if (layEvent === 'add') {
                    layer.open({
                        type: 2
                        , title: '员工工资'
                        , content: './WQPerson.aspx'
                        , area: ['60%', '100%']
                        , offset: 'rt' //右上角
                        , anim: 5
                        , shadeClose: true
                        , scrollbar: false
                    });
                } 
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
                    layui.form.render("select");//重新渲染 固定写法
                }
            });
        };
    </script>
</body>
</html>



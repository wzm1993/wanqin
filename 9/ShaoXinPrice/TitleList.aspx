<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TitleList.aspx.cs" Inherits="TitleList" %>

<!DOCTYPE html>
<html>
<head runat="server">
<meta charset="utf-8">
    <title>质检表头列表</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <link rel="stylesheet" href="js/css/layui.css" media="all">
</head>
<body>
    <table class="layui-table" id="titles" lay-filter="titles"></table>

        <span class="layui-layer-shad"></span>

   <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <a class="layui-btn layui-btn-danger layui-btn-xs" lay-event="del">删除</a>
        </div>
    </script>
      <script type="text/html" id="toolbars">
        <div class="layui-btn-container">
        <a class="layui-btn  layui-btn-xs" lay-event="add">新增行</a>
        </div>
    </script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
            $.ajax({
            type: "post",
            url: "ajax/GetTitle.aspx",
            data: {  },
            dataType: "json",
                success: function (data) {
                layui.use('table', function () {
                var table = layui.table;

                                table.render({
                                    elem: "#titles",
                                    data: eval(data.data),
                                    url: '',
                                    page: false,
                                    title: '质检表头表',
                                    toolbar: '#toolbars',
                                    totalRow: false,
                                    loading: true,
                                    fiexdRowHeight: false,
                                    limit:data.totalRow,
                                    //autoColumnWidth: {init:true},
                                    cols: [[
                                        {type: "checkbox",fixed: 'left', width: 40 },
                                        { field: "name", title: "显示名称",  edit: 'text', align: "center" },
                                        { field: "sort", title: "顺序号",  edit: 'text', align: "center" },
                                        { field: "field", title: "字段名", align: "center",  edit: 'text' },
                                        {fixed: 'right', width:60, align:'center', toolbar: '#toolbar'}
                                        ]],
                                parseData: function (res) {
                                    return {
                                        "code": res.code,
                                        "mag": res.mag,
                                        "data": eval(res.data),
                                        "count": res.totalRow
                                    }
                                    },
                                    done: function (res, curr, count) {
                                        //$('th').hide()
                                        //merge(res);
                                }
                        
            });
            //监听单元格编辑
                            table.on('edit(titles)', function (obj) {
                                console.log("obj", obj);
                                var value = obj.value;//修改后的数据
                                var field = obj.field;//修改的字段名
                                var data = obj.data;//修改的当行数据
                                //获取修改行的ID值
                                var ID = data.id;
                                $.post("ajax/AddTitle.aspx", { id: ID, typeID: field, datas: value}, function (data) {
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
                    if(layEvent === 'del'){ //删除
                    layer.confirm('真的删除行么', function(index){
                      obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                        layer.close(index);
                        $.post("ajax/DeleteTitle.aspx", { id: data.id }, function (data) {
                                                    if (data.code == "0") {
                                                        layer.msg(data.msg);
                                                    } else {
                                                        layer.msg(data.msg);
                                                    }
                                                });
                      //向服务端发送删除指令
                    });
                  } 
            });
            table.on('toolbar(titles)', function (obj) {
                debugger;
                var data = obj.data;
                var layEvent = obj.event;
                var tr = obj.tr; 
                var tableId = "titles";
                if (layEvent === 'add') {
                    layer.open({
                        area: ['500px', '300px'],
                        title:'新增',
                          type: 2, 
                            content: './Title.aspx',
                          end: function(){
                                $.ajax({
                                    type: "post",
                                    url: "ajax/GetTitle.aspx",
                                    data: { startDate: $('#startDate').val(), endDate: $('#endDate').val(), inventory: $('#inventoryID').val() },
                                    dataType: "json",
                                    success: function (data) {
                                        debugger;
                                        var length = eval(data.data).length;
                                        table.reload("titles", {
                                            data: eval(data.data),
                                            limit: length
                                        })
                                    }
                                });
                            }
                    }); 
                    
//                    var oldDatas = table.cache[tableId];
//                    var newData = {
//                        id :0,name:'', field : '', sort : '0'
//                    };//newData
//                    oldDatas.push(newData);
//                    var length = oldDatas.length;
//;                    table.reload("titles", {
//                        data: oldDatas,
//                        limit: length
//                    })
                }
            });
        })
            }
        });
        </script>
</body>
</html>

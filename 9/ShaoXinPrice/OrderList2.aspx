<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrderList2.aspx.cs" Inherits="OrderList2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <title>板号列表</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <link rel="stylesheet" href="js/css/layui.css" media="all">
    <style>
    /*使下拉列表框不被遮挡*/
    .layui-table-cell {
        overflow: visible !important;
    }
    /*使列表框与表格单元格重合*/
    td .layui-form-select {
        margin-top: -10px;
        margin-left: -15px;
        margin-right: -15px;
    }
</style>
</head>
<body>
    <div class="layui-inline layui-form" style="margin-top: 20px;">
        
        <%--<div class="layui-inline" id="test-range">
              <div class="layui-input-inline">
                <input type="text" id="startDate" class="layui-input" autocomplete="off" placeholder="开始日期">
              </div>
              <div class="layui-input-inline">
                <input type="text" id="endDate" class="layui-input" autocomplete="off" placeholder="结束日期">
              </div>
            </div>--%>
        <div class="layui-inline">
            <label class="layui-form-label">存货</label>
            <div class="layui-input-inline">
                <input type="text" name="inventoryID" id="inventoryID" autocomplete="off" class="layui-input" readonly="true" value="<%=gett().Rows[0]["inventory"] %>">
            </div>
        </div>
        <div class="layui-inline">
            <label class="layui-form-label">批号</label>
            <div class="layui-input-inline">
                <input type="text" name="batch" id="batch" autocomplete="off" class="layui-input" readonly="true" value="<%=gett().Rows[0]["batch"] %>">
            </div>
        </div>
    </div>

    <table class="layui-table" id="titles" lay-filter="titles"></table>

    <span class="layui-layer-shad"></span>

    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <button class="layui-btn layui-btn-normal layui-btn-xs editbtn" lay-event="edit">编辑</button>
            <button class="layui-btn layui-btn-danger layui-btn-xs deletebtn" lay-event="del">删除</button>
        </div>
    </script>
    <script type="text/html" id="toolbars">
        <div class="layui-btn-container">
            <button class="layui-btn  layui-btn-xs" id="addbtn" lay-event="add">新增</button>
            <button class="layui-btn  layui-btn-xs" id="mbbtn"lay-event="download">模板下载</button>
            <input type="file" class="layui-btn layui-btn-primary" style="display:none;" id="file" accept=".xlsx">
            <button class="layui-btn  layui-btn-xs" id="uploadbtn" lay-event="upload">导入数据</button>
            <button class="layui-btn  layui-btn-xs" id="inbtn" lay-event="makein">入库单生成</button>
        </div>
    </script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        var username = $("#username", parent.document).val();
        var role = "<%=GetroleID()%>";
        
        var todays = new Date();
        var selectstrDetail = "";
        setOption();
        layui.use('laydate', function () {
            var laydate = layui.laydate;
            //laydate.render({
            //    elem: '#test-range' //开始时间和结束时间所在 input 框的父选择器
            //    //设置开始日期、日期日期的 input 选择器
            //    , range: ['#startDate', '#endDate'],
            //    change: function (value, date) {
            //        console.log(value);

            //        console.log(value.substring(0, 10));
            //        console.log(value.substring(value.length - 10, value.length));

            //        var inventoryID = $('#inventoryID').val();
            //        var startDate = value.substring(0, 10);
            //        var endDate = value.substring(value.length - 10, value.length);
            //        var batch = $('#batch').val();

            //        var table = layui.table;
            //        //var customerID = $('#customerID').val();
            //        $.ajax({
            //                type: "post",
            //                url: "ajax/GetOrderList.aspx",
            //                data: { startDate: startDate, endDate: endDate, inventory: inventoryID,batch:batch },
            //                dataType: "json",
            //                success: function (data) {
            //                    table.reload('titles', {
            //                        url: ''
            //                        , data: eval(data.data),
            //                    });
            //                }
            //            });
            //    },
            //    done: function () {
            //        //var inventoryID = $('#inventoryID').val();
            //        //var startDate = $('#startDate').val();
            //        //var endDate = $('#endDate').val();
            //        //var batch = $('#batch').val();

            //        //var table = layui.table;
            //        ////var customerID = $('#customerID').val();
            //        //$.ajax({
            //        //        type: "post",
            //        //        url: "ajax/GetOrderList.aspx",
            //        //        data: { startDate: startDate, endDate: endDate, inventory: inventoryID,batch:batch },
            //        //        dataType: "json",
            //        //        success: function (data) {
            //        //            table.reload('titles', {
            //        //                url: ''
            //        //                , data: eval(data.data),
            //        //                limit: data.totalRow,
            //        //            });
            //        //        }
            //        //    });

            //    }
            //});
        });
        $('#inventoryID').on("input", function (e) {
            var inventoryID = e.delegateTarget.value;
            var startDate = $('#startDate').val();
            var endDate = $('#endDate').val();
            var batch = $('#batch').val();

            var table = layui.table;
            //var customerID = $('#customerID').val();
            $.ajax({
                type: "post",
                url: "ajax/GetOrderList.aspx",
                data: { inventory: inventoryID, batch: batch },
                dataType: "json",
                success: function (data) {
                    table.reload('titles', {
                        url: ''
                        , data: eval(data.data),
                        limit: data.totalRow,
                    });
                }
            });
        })
        $('#batch').on("input", function (e) {
            var inventoryID = $('#inventoryID').val();
            var startDate = $('#startDate').val();
            var endDate = $('#endDate').val();
            var batch = e.delegateTarget.value;

            var table = layui.table;
            //var customerID = $('#customerID').val();
            $.ajax({
                type: "post",
                url: "ajax/GetOrderList.aspx",
                data: {  inventory: inventoryID, batch: batch },
                dataType: "json",
                success: function (data) {
                    table.reload('titles', {
                        url: ''
                        , data: eval(data.data),
                    });
                }
            });
        })
        var inventoryID = "<%=gett().Rows[0]["inventoryID"] %>"
        //var startDate = $('#startDate').val();
        //var endDate = $('#endDate').val();
        var batch = "<%=gett().Rows[0]["batch"] %>"
        $.ajax({
            type: "post",
            url: "ajax/GetOrderList.aspx",
            data: { inventory: inventoryID, batch: batch },
            dataType: "json",
            success: function (data) {
                layui.use(['table', 'laypage','form'], function () {
                    var table = layui.table;
                    var form = layui.form;
                    table.render({
                        elem: "#titles",
                        //data: eval(data.data),
                        url: 'ajax/GetOrderList.aspx',
                        where: { inventory: inventoryID, batch: batch },
                        page: false,
                        title: '板块信息',
                        toolbar: '#toolbars',
                        totalRow: false,
                        loading: true,
                        fiexdRowHeight: false,
                        //autoColumnWidth: {init:true},
                        cols: [[
                            { type: "checkbox", fixed: 'left', width: 40 },
                            { field: "other9", title: "板号", align: "center", edit: 'text' },
                            { field: "other10", title: "订单号", width:150,align: "center", edit: 'text' },
                            { field: "other1", title: "有效-长", align: "center", edit: 'text' },
                            { field: "other2", title: "有效-宽", align: "center", edit: 'text' },
                            { field: "other3", title: "有效-高", align: "center", edit: 'text' },
                            { field: "other12", title: "毛坯-长", align: "center", edit: 'text' },
                            { field: "other13", title: "毛坯-宽", align: "center", edit: 'text' },
                            { field: "other14", title: "毛坯-高", align: "center", edit: 'text' },
                            { field: "other4", title: "有效-密度", align: "center", edit: 'text' },
                            { field: "other15", title: "毛坯-密度", align: "center", edit: 'text' },
                            { field: "other16", title: "备注", align: "center", edit: 'text' },
                            { field: "other5", title: "体积", align: "center", edit: 'text' },
                            { field: "other6", title: "质量", align: "center", edit: 'text' },
                            { field: "other7", title: "等级", align: "center", edit: 'text' },
                            { field: "other8", title: "质量描述", align: "center", edit: 'text' },
                            { field: "other11", title: "泡孔", align: "center", edit: 'text' },
                            { field: "status2", title: "是否质检", align: "center" },
                            { field: "inCode", title: "入库单号", align: "center", edit: 'text' },
                            {
                                field: "standard", title: "质检标准", align: "center", templet: function (d) {
                                    var index = d.LAY_TABLE_INDEX;
                                    var ids = "logss" + index;
                                    console.log(d);
                                    var selectstr = '<select name="logins" class="sel_xlk" lay-filter="stateSelect" lay-verify="required" data-state="' + d.standard + '" data-value="' + d.standard + '" > <option value="0"></option>';
                                    //var selectstr = '<input type="text" name="logss" id="'+ids+'" lay-filter="inputselect" class="layui-input" style="position:absolute;z-index:2;width:75%;left:0;" lay-verify="required" value="'+d.standard+'" autocomplete="off">';
                                    //selectstr += '<select name="logins" class="sel_xlk" lay-filter="stateSelect" lay-verify="required" data-state="' + d.standard + '" data-value="' + d.standard + '" > <option value="0"></option>';
                                    selectstr += selectstrDetail;
                                    selectstr += ' </select>';
                                    return selectstr;
                                }
                            },
                            { fixed: 'right', width: 100, align: 'center', toolbar: '#toolbar' }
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
                            //$('th').hide()
                            //merge(res);
                            //table.reload("titles", {
                            //    data: eval(res.data),
                            //    limit: res.totalRow,
                            //    page: {
                            //        curr: 1 //重新从第 1 页开始
                            //      }
                            //})
                            $("input[name=logss]").blur(function(data){
                                var thisid = $(this).attr("id");//获取原始DOM对象的ID
                                var rowid = $(this).parent();
                                console.log(data);
                                console.log(rowid);
			                //$.post("ajax/AddInventory.aspx", { id: lineDate.id, typeID: "", datas: $("#"+thisid).val()}, function (data) {
                   //                             if (data.code == "0") {
                   //                                 alert(data.msg);
                   //                             } else {
                   //                                 alert(data.msg);
                   //                             }
                   //                         });
		                    });
                            if (role == "1") {
                                $(".editbtn").hide();
                                $(".deletebtn").hide();
                                $("#addbtn").hide();
                                $("#mbbtn").hide();  
                                $("#uploadbtn").hide();
                                $("#inbtn").hide();
                            }else if (role == "2") {

                            }else if (role == "3") {

                            }else if (role == "4") {

                            } else {
                                //$(".editbtn").hide();
                                //$(".deletebtn").hide();
                                //$("#addbtn").hide();
                                //$("#mbbtn").hide();
                                //$("#uploadbtn").hide();
                                //$("#inbtn").hide();
                            }
                            $(".layui-table-body").css('overflow','visible');
        	                  $(".layui-table-box").css('overflow','visible');
        	                  $(".layui-table-view").css('overflow','visible');
        	  
                              var tableElem = this.elem.next('.layui-table-view');
                              count || tableElem.find('.layui-table-header').css('overflow', 'auto');
                            layui.each(tableElem.find('select[name="logins"]'), function (index, item) {
                                
                                  var elem = $(item);
                                elem.val(elem.data('state')).parents('div.layui-table-cell').css('overflow', 'visible');

                                
                              });
                              form.render();//刷新表单
                        }

                    });
                    
                    //form.on('blur(inputselect)', function (data) {
                    //    var id = data.elem.dataset.value; 
                    //    var logins = data.elem.value; 
                    //    console.log(id);
                    //    console.log(logins);
                    //})
                    


                    form.on('select(stateSelect)', function (data) {//修改类型
                       var id = data.elem.dataset.value; //当前数据的id
                        var logins = data.elem.value; //当前字段变化的值
                        
                        var tableCache = table.cache['titles'],  // 获得数据表格的缓存数据
                            value = data.value,  // 得到下拉列表改变后的value值
                            field = data.othis.parents('td').attr('data-field'),  // 获得下拉列表的父级td标签的字段名称
                            dataIndex = parseInt(data.othis.parents('tr').attr('data-index')),  // 获得变化的下拉列表所在的行index
                            lineDate = tableCache[dataIndex];  // 获得数据表格中该行的缓存数据
                        console.log("logss" + dataIndex);
                        $("#logss"+dataIndex).val(value);
                        if (tableCache[dataIndex][field] != value) {  // 判断数据是否发生了变化
                            // 这里可以写ajax实现与后台数据的交互
                            tableCache[dataIndex][field] = value;  // 将修改后的数据更新到数据表格的缓存数据中
                            $.post("ajax/AddInventory.aspx", { id: lineDate.id, typeID: field, datas: value,role:"<%=GetroleID()%>"}, function (data) {
                                            if (data.code == "0") {
                                                alert(data.msg);
                                            } else {
                                                alert(data.msg);
                                            }
                                        });
                        }
                       //修改状态
                       //....这里省略一个ajax请求...
                      // 传值：表单变化后的值传递到后台数据库进行实时修改，例如，根据id修改这条数据的状态。
                   });
                    //监听单元格编辑
                                    table.on('edit(titles)', function (obj) {
                                        var value = obj.value;//修改后的数据
                                        var field = obj.field;//修改的字段名
                                        var data = obj.data;//修改的当行数据
                                        //获取修改行的ID值
                                        var ID = data.id;
                                        debugger;
                                        $.post("ajax/AddInventory.aspx", { id: ID, typeID: field, datas: value,role:"<%=GetroleID()%>"}, function (data) {
                                            if (data.code == "0") {
                                                alert(data.msg);
                                            } else {
                                                alert(data.msg);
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
                                obj.del(); //删除对应行（tr）的DOM结构，并更新缓存
                                layer.close(index);
                                $.post("ajax/DeleteInventory.aspx", { id: data.id }, function (data) {
                                    if (data.code == "0") {
                                        layer.msg(data.msg);
                                    } else {
                                        layer.msg(data.msg);
                                    }
                                });
                            });
                        }
                        if (layEvent === 'edit') {
                            var index = layer.open({
                                area: ['500px', '300px'],
                                title: '编辑',
                                type: 2,
                                content: './index2.aspx?id=' + data.id + '&role=' + "<%=GetroleID()%>",
                                end: function () {
                                    //$.ajax({
                                    //    type: "post",
                                    //    url: "ajax/GetOrderList.aspx" ,
                                    //    data: {  },
                                    //    dataType: "json",
                                    //    success: function (data) {
                                    //        var length = eval(data.data).length;
                                    //        table.reload("titles", {
                                    //            data: eval(data.data),
                                    //            limit: length
                                    //        })
                                    //    }
                                    //});
                                    setOption();
                                    table.reload("titles", {
                                        url: 'ajax/GetOrderList.aspx',
                                        where: { inventory: inventoryID, batch: batch },
                                        curr: 1
                                    });
                                }
                            });
                            layer.full(index);
                        }
                    });
                    table.on('toolbar(titles)', function (obj) {
                        var data = obj.data;
                        var layEvent = obj.event;
                        var tr = obj.tr;
                        var tableId = "titles";
                        if (layEvent === 'add') {
                            var index = layer.open({
                                area: ['500px', '300px'],
                                title: '新增',
                                type: 2,
                                content: './index.aspx?role=' + "<%=GetroleID()%>"+'&id='+'<%=gett().Rows[0]["id"] %>',
                                end: function () {
                                    table.reload("titles", {
                                        url: 'ajax/GetOrderList.aspx',
                                        where: { inventory: inventoryID, batch: batch },
                                        curr: 1
                                    });
                                    //$.ajax({
                                    //    type: "post",
                                    //    url: "ajax/GetOrderList.aspx",
                                    //    data: {  },
                                    //    dataType: "json",
                                    //    success: function (data) {
                                    //        var length = eval(data.data).length;
                                    //        console.log(length);
                                    //        console.log(data.count);
                                    //        table.reload("titles", {
                                    //            data: eval(data.data),
                                    //            count:data.totalRow,
                                    //            limit: 10,
                                    //            curr:1
                                    //        })
                                    //    }
                                    //});
                                }
                            });
                            layer.full(index);
                        }
                        if (layEvent === 'download') {
                            window.open("./images/板号导入模板.xlsx");
                        }
                        if (layEvent === 'upload') {
                            upload();
                            
                        }
                        if (layEvent === 'makein') {
                            var file1 = table.checkStatus('titles');
                            var cdata = file1.data;
                            var cid = "";
                            for (var i = 0; i < cdata.length; i++) {
                                cid += cdata[i]["id"]+",";
                            }
                            if (cid != "") {
                                cid = cid.substr(0, cid.length - 1);
                                var index = layer.open({
                                area: ['500px', '300px'],
                                title: '编辑',
                                type: 2,
                                content: './MakeIn.aspx?inventoryID=' + "<%=gett().Rows[0]["inventoryID"] %>" + '&batch=' + "<%=gett().Rows[0]["batch"] %>"+"&ids="+cid,
                                    end: function () {
                                        var table = layui.table;
                                    table.reload("titles", {
                                        url: 'ajax/GetOrderList.aspx',
                                        where: { inventory: "<%=gett().Rows[0]["inventoryID"] %>", batch: "<%=gett().Rows[0]["batch"] %>" },
                                        curr: 1
                                    });
                                }
                            });
                            }
                            else {
                                alert("请选择数据");
                            }
                            v
                        }
                    });
                })
            }
        });
        function setOption() {
            selectstrDetail = "";
            $.ajax({
                type: "post",
                url: "ajax/GetBZ.aspx",
                data: { id: "<%=gett().Rows[0]["id"] %>"},
                dataType: "json",
                success: function (data) {
                    var datalists = eval(data.data);
                    if (data.code == 0 && datalists != null) {
                        for (var i = 0; i < datalists.length; i++) {
                            selectstrDetail += '<option value="' + datalists[i]["other9"] + '">' + datalists[i]["other9"] + '</option>';
                        }
                    }
                }
            });
        }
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
            form.append("inventoryID", "<%=gett().Rows[0]["inventory"] %>");
            form.append("batch","<%=gett().Rows[0]["batch"] %>");
            $.ajax({
                beforeSend: function () {
                    layui.layer.load();
                },
                url: 'ajax/UploadBanHao.aspx',
                type: 'POST',
                data: form,
                dataType: 'JSON',
                cache: false,
                processData: false,
                contentType: false,
                success: function (data) {
                    layui.layer.closeAll();
                    if (data.code == "0") {
                        alert(data.msg);
                        var table = layui.table;
                        table.reload("titles", {
                                        url: 'ajax/GetOrderList.aspx',
                                        where: { inventory: inventoryID, batch: batch },
                                        curr: 1
                                    });
                    } else {
                        //var r = confirm(data.msg);
                        //if (r == true) {
                        //    window.location.reload();
                        //}
                        //else {
                        //    window.location.reload();
                        //}
                        //alert(data.msg);
                        location.reload();
                    }

                },
                error: function (data) {
                    alert(data.msg);
                }
            });
        }
    </script>
</body>
</html>

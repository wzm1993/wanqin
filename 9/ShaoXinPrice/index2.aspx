<%@ Page Language="C#" AutoEventWireup="true" CodeFile="index2.aspx.cs" Inherits="index2" %>

<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <title>中科恒泰</title>
    <meta name="renderer" content="webkit">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <link rel="stylesheet" href="js/css/layui.css" media="all">
</head>
<body>
    <div style="margin: 20px;">
        <%--<div class="layui-inline layui-form" style="float:right;" >
            <div class="layui-inline" id="test-range">
              <div class="layui-input-inline">
                <input type="text" id="startDate" class="layui-input" placeholder="开始日期">
              </div>
              <div class="layui-input-inline">
                <input type="text" id="endDate" class="layui-input" placeholder="结束日期">
              </div>
            </div>
             <button class="layui-btn layui-btn-sm" onclick="download()">质检模板下载</button>
        <input type="file" class="layui-btn layui-btn-primary" style="display:none;" id="file" accept=".xlsx">
        <button class="layui-btn layui-btn-sm" onclick="upload()">质检数据上传</button>
        </div>--%>


        <div class="layui-inline layui-form">
            <div class="layui-form-item">
                <input id="id" name="id" hidden="hidden" value="<%=gett().Rows[0]["id"] %>" />
                <div class="layui-inline">
                    <label class="layui-form-label">存货</label>
                    <div class="layui-input-inline " style="margin-bottom: 0px;">
                        <%--layui-form-item--%>
                        <select class="layui-input" name="inventoryID" id="inventoryID" style="-webkit-appearance: auto;" lay-filter="buildingFilter" lay-verify="" lay-search>
                            <option value="" selected="">------请选择------</option>
                        </select>
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">批号</label>
                    <div class="layui-input-inline">
                        <input type="text" name="batch" id="batch" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["batch"] %>">
                    </div>
                </div>
                 <div class="layui-inline">
                    <label class="layui-form-label">板号</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other9" id="other9" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other9"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">订单号</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other10" id="other10" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other10"] %>">
                    </div>
                </div>
            </div>
            <div class="layui-form-item">
                <div class="layui-inline">
                    <label class="layui-form-label">有效长</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other1" id="other1" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other1"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">有效宽</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other2" id="other2" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other2"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">有效高</label>
                    <div class="layui-input-inline">
                        <input type="tel" name="other3" id="other3" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other3"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">有效密度</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other4" id="other4" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other4"] %>">
                    </div>
                </div>
            </div>
            <div class="layui-form-item">
                <div class="layui-inline">
                    <label class="layui-form-label">毛坯长</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other12" id="other12" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other12"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">毛坯宽</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other13" id="other13" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other13"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">毛坯高</label>
                    <div class="layui-input-inline">
                        <input type="tel" name="other14" id="other14" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other14"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">毛坯密度</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other15" id="other15" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other15"] %>">
                    </div>
                </div>
            </div>
            <div class="layui-form-item">
                
                <div class="layui-inline">
                    <label class="layui-form-label">体积</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other5" id="other5" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other5"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">质量</label>
                    <div class="layui-input-inline">
                        <input type="tel" name="other6" id="other6" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other6"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">失效日期</label>
                    <div class="layui-input-inline">
                        <input type="tel" name="date" id="date" placeholder="yyyy-MM-dd" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["date"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">生产日期</label>
                    <div class="layui-input-inline">
                        <input type="tel" name="date1" id="date1" placeholder="yyyy-MM-dd" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["date1"] %>">
                    </div>
                </div>
            </div>
            <div class="layui-form-item">
                <div class="layui-inline">
                    <label class="layui-form-label">等级</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other7" id="other7" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other7"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">质量描述</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other8" id="other8" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other8"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">炮孔</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other11" id="other11" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other11"] %>">
                    </div>
                </div>
                <div class="layui-inline">
                    <label class="layui-form-label">备注</label>
                    <div class="layui-input-inline">
                        <input type="text" name="other16" id="other16" autocomplete="off" class="layui-input" value="<%=gett().Rows[0]["other16"] %>">
                    </div>
                </div>
            </div>


            <div class="layui-form-item">
                <div class="layui-input-block">
                    <button class="layui-btn" lay-submit lay-filter="*">立即提交</button>
                </div>
            </div>
        </div>


        <table class="layui-table" id="titles" lay-filter="titles"></table>


    </div>
    <%--<div style="margin: 20px;">
        <div class="demoTable layui-form" id="btn">
            往来单位：
             <div class="layui-inline layui-form-item">
                 <select class="layui-input" name="customerID" id="customerID" style="-webkit-appearance: auto;" lay-filter="buildingFilter" lay-verify="" lay-search>
                     <option value="" selected="">------请选择------</option>
                 </select>
             </div>
            产品：
            <div class="layui-inline layui-form-item">
                <select class="layui-input" name="inventoryID" id="inventoryID" style="-webkit-appearance: auto;" lay-filter="houseIdFilter" lay-verify="" lay-search>
                    <option value="" selected="">------请选择------</option>
                </select>
            </div>
            
        </div>
        <table class="layui-table" id="subjectTable" lay-filter="subjectTable">
        </table>
    </div>--%>
    <span class="layui-layer-shad"></span>
    <%--<script type="text/html" id="barDemo">
        <a class="layui-btn layui-btn-primary layui-btn-xs" lay-event="edit">修改</a>
    </script>--%>
    <script type="text/html" id="toolbar">
        <div class="layui-btn-container">
            <%--<button class="layui-btn layui-btn-sm" onclick="addrow()">新增行</button>
            <button class="layui-btn layui-btn-sm" onclick="deleterow">删除行</button>--%>
            <a class="layui-btn layui-btn-danger layui-btn-xs" lay-event="del">删除</a>
            <%--<button class="layui-btn layui-btn-sm" lay-event="downloadTemplate">模板下载</button>
            <input type="file" class="layui-btn layui-btn-primary" style="display: none;" id="file" accept=".xls,.xlsx">
            <button class="layui-btn layui-btn-sm" onclick="upload()">导入数据</button>
            <button class="layui-btn layui-btn-sm" onclick="download()">导出所有数据</button>--%>
        </div>
    </script>
    <script type="text/html" id="toolbars">
        <%--<div class="layui-btn-container">
  <a class="layui-btn  layui-btn-xs" lay-event="add">新增行</a>
        </div>--%>
    </script>

    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script>
        var role = "4";
        var customer = "";
        var table = layui.table;
        <%--$.ajax({
            type: "post",
            url: "ajax/GetData2.aspx",
            data: { id: "<%=gett().Rows[0]["id"] %>" },
            dataType: "json",
            success: function (data) {
                table.reload('titles', {
                    url: ''
                    , data: eval(data.data),
                    limit: data.totalRow,
                });
            }
        });--%>
        var role = "<%=GetroleID()%>";
        if (role == "1") {
            var txt = document.getElementById('inventoryID');
            txt.disabled = true;
            var txt2 = document.getElementById('batch');
            txt2.disabled = true;
            var txt3 = document.getElementById('other1');
            txt3.disabled = true;
            var txt4 = document.getElementById('other2');
            txt4.disabled = true;
            var txt5 = document.getElementById('other3');
            txt5.disabled = true;
            var txt6 = document.getElementById('other4');
            txt6.disabled = true;
            var txt7 = document.getElementById('other5');
            txt7.disabled = true;
            var txt8 = document.getElementById('other6');
            txt8.disabled = true;
            var txt9 = document.getElementById('other7');
            txt9.disabled = true;
            var txt10 = document.getElementById('other8');
            txt10.disabled = true;
            var txt13 = document.getElementById('other11');
            txt13.disabled = true;
            var txt14 = document.getElementById('other12');
            txt14.disabled = true;
            var txt15 = document.getElementById('other13');
            txt15.disabled = true;
            var txt16 = document.getElementById('other14');
            txt16.disabled = true;
            var txt17 = document.getElementById('other15');
            txt17.disabled = true;
            var txt18 = document.getElementById('date');
            txt18.disabled = true;
            var txt19 = document.getElementById('date1');
            txt19.disabled = true;
            var txt20 = document.getElementById('titles');
            txt20.disabled = true;
        }
        else if (role == "2") {
            var txt10 = document.getElementById('other8');
            txt10.disabled = true;
            var txt11 = document.getElementById('other9');
            txt11.disabled = true;
            var txt12 = document.getElementById('other10');
            txt12.disabled = true;
            var txt13 = document.getElementById('other11');
            txt13.disabled = true;
            var txt = document.getElementById('inventoryID');
            txt.disabled = true;
            var txt2 = document.getElementById('batch');
            txt2.disabled = true;
            var txt13 = document.getElementById('titles');
            txt13.disabled = true;
        }
        else if (role == "3") {
            var txt = document.getElementById('inventoryID');
            txt.disabled = true;
            var txt2 = document.getElementById('batch');
            txt2.disabled = true;
            var txt3 = document.getElementById('other1');
            txt3.disabled = true;
            var txt4 = document.getElementById('other2');
            txt4.disabled = true;
            var txt5 = document.getElementById('other3');
            txt5.disabled = true;
            var txt6 = document.getElementById('other4');
            txt6.disabled = true;
            var txt7 = document.getElementById('other5');
            txt7.disabled = true;
            var txt8 = document.getElementById('other6');
            txt8.disabled = true;
            var txt11 = document.getElementById('other9');
            txt11.disabled = true;
            var txt12 = document.getElementById('other10');
            txt12.disabled = true;
            var txt14 = document.getElementById('other12');
            txt14.disabled = true;
            var txt15 = document.getElementById('other13');
            txt15.disabled = true;
            var txt16 = document.getElementById('other14');
            txt16.disabled = true;
            var txt17 = document.getElementById('other15');
            txt17.disabled = true;
            var txt18 = document.getElementById('date');
            txt18.disabled = true;
            var txt19 = document.getElementById('date1');
            txt19.disabled = true;
        }
        else if (role == "4") {

        }
        else {
            var txt = document.getElementById('inventoryID');
            txt.disabled = true;
            var txt2 = document.getElementById('batch');
            txt2.disabled = true;
            var txt3 = document.getElementById('other1');
            txt3.disabled = true;
            var txt4 = document.getElementById('other2');
            txt4.disabled = true;
            var txt5 = document.getElementById('other3');
            txt5.disabled = true;
            var txt6 = document.getElementById('other4');
            txt6.disabled = true;
            var txt7 = document.getElementById('other5');
            txt7.disabled = true;
            var txt8 = document.getElementById('other6');
            txt8.disabled = true;
            var txt9 = document.getElementById('other7');
            txt9.disabled = true;
            var txt10 = document.getElementById('other8');
            txt10.disabled = true;
            var txt11 = document.getElementById('other9');
            txt11.disabled = true;
            var txt12 = document.getElementById('other10');
            txt12.disabled = true;
            var txt13 = document.getElementById('other11');
            txt13.disabled = true;
            var txt14 = document.getElementById('other12');
            txt14.disabled = true;
            var txt15 = document.getElementById('other13');
            txt15.disabled = true;
            var txt16 = document.getElementById('other14');
            txt16.disabled = true;
            var txt17 = document.getElementById('other15');
            txt17.disabled = true;
            var txt18 = document.getElementById('date');
            txt18.disabled = true;
            var txt19 = document.getElementById('date1');
            txt19.disabled = true;
            var txt20 = document.getElementById('titles');
            txt20.disabled = true;
        }
        layui.use('form', function () {
            var form = layui.form;

            form.on('submit(*)', function (data) {
                console.log(data.elem) //被执行事件的元素DOM对象，一般为button对象
                console.log(data.form) //被执行提交的form对象，一般在存在form标签时才会返回
                console.log(data.field) //当前容器的全部表单字段，名值对形式：{name: value}
                //return false; //阻止表单跳转。如果需要表单跳转，去掉这段即可。


                $.post("ajax/SubmitOrder.aspx", data.field, function (data) {
                    console.log(data);
                    var datas = eval(data);
                    console.log(datas.code);
                    if (datas.code == 0) {
                        layer.msg(datas.msg);
                        var index = parent.layer.getFrameIndex(window.name); //获取当前窗口的name
                        parent.layer.close(index);//关闭窗口
                    } else {
                        alert(datas.msg);
                    }
                });
            });
        });
        getHousing(0);


        var cols = [];
        var colsnum = 0;
        var todays = new Date();
        layui.use('laydate', function () {
            var laydate = layui.laydate;
            //laydate.render({
            //    elem: '#test-range' //开始时间和结束时间所在 input 框的父选择器
            //  //设置开始日期、日期日期的 input 选择器
            //    , range: ['#startDate', '#endDate'],
            //    done: function () {

            //        var inventoryID = $('#inventoryID').val();
            //        var startDate = $('#startDate').val();
            //        var endDate = $('#endDate').val();
            //        getHousing(0);
            //        var table = layui.table;
            //        //var customerID = $('#customerID').val();
            //        if (inventoryID != "") {
            //            $.ajax({
            //                type: "post",
            //                url: "ajax/GetData2.aspx",
            //                data: { startDate: startDate, endDate: endDate, inventory: inventoryID },
            //                dataType: "json",
            //                success: function (data) {
            //                    table.reload('titles', {
            //                        url: ''
            //                        , data: eval(data.data),
            //                        limit:data.totalRow,
            //                    });
            //                }
            //            });
            //        }

            //    }
            //});
            //日期
            laydate.render({
                elem: '#date'
            });
            laydate.render({
                elem: '#date1'
            });
        })
        $.ajax({
            type: "post",
            url: "ajax/GetTitle.aspx",
            dataType: "json",
            success: function (data) {
                var tlist = eval(data.data);
                if (data.code == "0") {
                    cols[0] = { type: "checkbox", fixed: 'left', width: 40, rowspan: 2 };
                    //cols[1] = { field: "testDate", title: "检测日期", width: 150, edit: 'text', align: "center",rowspan:2 , fixed:'left' };
                    //cols[2] = { field: "batch", title: "生产批号\性能指标", width: 150, edit: 'text', align: "center",rowspan:2, fixed:'left'   };
                    //cols[3] = { field: "testItem", title: "项目", align: "center", width: 150, edit: 'text',rowspan:2  };

                    for (var i = 0; i < tlist.length; i++) {
                        if (i < 2) {
                            cols[i] = { field: tlist[i].id, title: tlist[i].name, width: 150, align: "center", edit: 'text', rowspan: 2, fixed: 'left' };
                        } else {
                            cols[i] = { field: tlist[i].id, title: tlist[i].name, width: 150, align: "center", edit: 'text', rowspan: 2 };
                        }

                    }

                    console.log(cols);
                    $.ajax({
                        type: "post",
                        url: "ajax/GetData2.aspx",
                        data: { id: "<%=gett().Rows[0]["id"] %>" },//$('#inventoryID').val()
                        dataType: "json",
                        success: function (data) {
                            console.log(eval(data.data));
                            layui.use('table', function () {
                                var table = layui.table;

                                table.render({
                                    elem: "#titles",
                                    data: eval(data.data),
                                    url: '',
                                    //url: "ajax/GetData.aspx",
                                    page: false,
                                    title: '产品价格表',
                                    toolbar: '#toolbars',
                                    totalRow: false,
                                    loading: true,
                                    fiexdRowHeight: false,
                                    limit: data.totalRow,
                                    //autoColumnWidth: {init:true},
                                    cols: [[
                                        { field: "", title: "型号", colspan: 29, align: "center" }
                                    ],
                                        cols
                                        //[
                                        //{type: "checkbox",fixed: 'left', width: 40,rowspan:2 },
                                        //{ field: "testDate", title: "检测日期", width: 150, edit: 'text', align: "center",rowspan:2 , fixed:'left' },
                                        //{ field: "batch", title: "生产批号\性能指标", width: 150, edit: 'text', align: "center",rowspan:2, fixed:'left'   },
                                        //{ field: "testItem", title: "项目", align: "center", width: 150, edit: 'text',rowspan:2  },
                                        //{ field: "ys1", title: "压缩密度", align: "center", width: 150, edit: 'text',rowspan:2  },
                                        //{ field: "ys2", title: "压缩强度", align: "center",width: 100, edit: 'text',rowspan:2  },
                                        //{ field: "ys3", title: "压缩模量", align: "center",width: 100, edit: 'text',rowspan:2  },
                                        //{ field: "ys4", title: "压缩标准与样品尺寸", align: "center",width: 160, edit: 'text',rowspan:2  },
                                        //{ field: "ls1", title: "拉伸密度", align: "center",width: 100, edit: 'text',rowspan:2  },
                                        //{ field: "ls2", title: "拉伸强度", align: "center",width: 100, edit: 'text',rowspan:2  },
                                        //{ field: "ls3", title: "弹性模量", align: "center",width: 100, edit: 'text',rowspan:2  },
                                        //{ field: "ls4", title: "拉长率", align: "center",width: 100, edit: 'text',rowspan:2 },
                                        //{ field: "ls5", title: "拉伸标准与样品型号", width: 160, edit: 'text', align: "center",rowspan:2 },
                                        //{ field: "jq1", title: "剪切密度", align: "center",width: 100, edit: 'text',rowspan:2  },
                                        //{ field: "jq2", title: "剪切强度", align: "center",width: 100, edit: 'text',rowspan:2 },
                                        //{ field: "jq3", title: "剪切模量", align: "center",width: 100, edit: 'text',rowspan:2 },
                                        //{ field: "jq4", title: "剪切标准与样品尺寸", align: "center",width: 160, edit: 'text',rowspan:2 },
                                        //{ field: "rb1", title: "蠕变条件", align: "center",width: 100, edit: 'text',rowspan:2 },
                                        //{ field: "", title: "蠕变测试结果", align: "center", width: 100, edit: 'text', colspan: 3 },
                                        //{ field: "", title: "", align: "center", width: 100,rowspan:2, hide: true},
                                        //{ field: "", title: "", align: "center",width: 100 ,rowspan:2, hide: true},
                                        //{ field: "wq1", title: "弯曲强度", align: "center",width: 100, edit: 'text',rowspan:2 },
                                        //{ field: "wq2", title: "最大变形", align: "center",width: 100, edit: 'text',rowspan:2  },
                                        //{ field: "wq3", title: "弯曲标准与样品尺寸", width: 160, edit: 'text', align: "center",rowspan:2  },
                                        //{ field: "wd", title: "热变形温度", align: "center",width: 100, edit: 'text',rowspan:2  },
                                        //{ field: "pk", title: "泡孔等级", align: "center",width: 100, edit: 'text',rowspan:2 },
                                        //{ field: "lj", title: "测试报告链接", align: "center",width: 100, edit: 'text',rowspan:2 },
                                        //{ field: "remark", title: "备注", align: "center", width: 100, edit: 'text', rowspan: 2 },
                                        //{fixed: 'right', width:60, align:'center', toolbar: '#toolbar'}
                                        //]
                                    ],
                                    parseData: function (res) {
                                        return {
                                            "code": res.code,
                                            "mag": res.mag,
                                            "data": eval(res.data),
                                            "count": res.totalRow
                                        }
                                    },
                                    done: function (res, curr, count) {
                                        //merge(res);
                                    }

                                });
                                //监听单元格编辑
                                table.on('edit(titles)', function (obj) {
                                    console.log("obj", obj);
                                    var rowIndex = $(obj.tr).attr("data-index");
                                    console.log("rowIndex", rowIndex);
                                    var value = obj.value;//修改后的数据
                                    var field = obj.field;//修改的字段名
                                    var data = obj.data;//修改的当行数据
                                    //获取修改行的ID值
                                    var ID = $("#id").val();//data.id;
                                    var sort = "0";
                                    if (rowIndex < 4) {
                                        var sort = data.sort;
                                    }
                                    if ($('#batch').val() == "") {
                                        layer.msg("请先填写并确认批次号");
                                    } else {
                                        $.post("ajax/AddPrice.aspx", { id: ID, typeID: field, datas: value, batch: $('#batch').val(), inventory: "<%=gett().Rows[0]["inventoryID"] %>", sort: sort, role: role }, function (data) {
                                            if (data.code == "0") {
                                                layer.msg(data.msg);
                                            } else {
                                                layer.msg(data.msg);
                                            }
                                        });
                                    }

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
                                            $.post("ajax/DeleteRow.aspx", { id: data.id }, function (data) {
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
                                    var data = obj.data;
                                    var layEvent = obj.event;
                                    var tr = obj.tr;
                                    var tableId = "titles";
                                    if (layEvent === 'add') {

                                        var oldDatas = table.cache[tableId];
                                        var newData = {
                                            id: 0, inventory: '', testDate: getNowFormatDate(), batch: '', testItem: '', sort: 0, ys1: '',
                                            ys2: '', ys3: '', ys4: '', ls1: '', ls2: '',
                                            ls3: '', ls4: '', ls5: '', jq1: '', jq2: '',
                                            jq3: '', jq4: '', rb1: '', rb2: '',
                                            rb3: '', rb4: '', wq1: '',
                                            wq2: '', wq3: '', wd: '', pk: '', lj: '', remark: '', status: 0, excelID: 0
                                        };//newData
                                        oldDatas.push(newData);
                                        var length = oldDatas.length;
                                        table.reload("titles", {
                                            data: oldDatas,
                                            limit: length
                                        })
                                    }
                                });
                            })
                        }
                    });
                }
            }
        });





        function getNowFormatDate() {
            var date = new Date(),
                seperator1 = '-', //格式分隔符
                year = date.getFullYear(), //获取完整的年份(4位)
                month = date.getMonth() + 1, //获取当前月份(0-11,0代表1月)
                strDate = date.getDate() // 获取当前日(1-31)
            if (month >= 1 && month <= 9) month = '0' + month // 如果月份是个位数，在前面补0
            if (strDate >= 0 && strDate <= 9) strDate = '0' + strDate // 如果日是个位数，在前面补0

            var currentdate = year + seperator1 + month + seperator1 + strDate
            return currentdate
        }


        function download() {
            window.open("./images/导入模板.xls");
        }
        function upload() {
            $("#file").click();
            $('#file').change(function (e) {
                var fileName = e.target.files[0];//js 获取文件对象
                if (fileName !== undefined) {
                    var file_typename = fileName.name.substring(fileName.name.lastIndexOf('.'));
                    if (file_typename === '.xls') {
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
            $.ajax({
                beforeSend: function () {
                    layui.layer.load();
                },
                url: 'ajax/UploadTestData.aspx',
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
        function merge(res) {

            var trArr = $(".layui-table-body>.layui-table").find("tr");
            for (var i = 0; i < 4; i++) {
                trArr.eq(i).find("td").eq(18).attr("colspan", 3);
                //trArr.eq(i).find("td").eq(17).attr("width", 300);
                trArr.eq(i).find("td").eq(19).css("display", "none");
                trArr.eq(i).find("td").eq(20).css("display", "none");
            }
            var j = 0;
            trArr.eq(0).find("td").eq(j).attr("rowspan", 4);
            trArr.eq(1).find("td").eq(j).css("display", "none");
            trArr.eq(2).find("td").eq(j).css("display", "none");
            trArr.eq(3).find("td").eq(j).css("display", "none");
            var j2 = 17;
            trArr.eq(0).find("td").eq(j2).attr("rowspan", 4);
            trArr.eq(1).find("td").eq(j2).css("display", "none");
            trArr.eq(2).find("td").eq(j2).css("display", "none");
            trArr.eq(3).find("td").eq(j2).css("display", "none");
            var j3 = 29;
            trArr.eq(0).find("td").eq(j3).attr("rowspan", 4);
            trArr.eq(1).find("td").eq(j3).css("display", "none");
            trArr.eq(2).find("td").eq(j3).css("display", "none");
            trArr.eq(3).find("td").eq(j3).css("display", "none");

        }
        //
        //var cols = [];
        //var colsnum = 0;
        //$(function () {

        //    getBuilding();
        //    getHousing(0);
        //    //获取表头
        //    $.ajax({
        //        type: "post",
        //        url: "ajax/GetTitle.aspx",
        //        //data: { username: $("#username").val(), content: $("#content").val() },
        //        dataType: "json",
        //        success: function (data) {
        //            var tlist = eval(data.data);
        //            if (data.code == "0") {
        //                for (var i = 0; i < tlist.length; i++) {
        //                    cols[i] = { field: tlist[i].id, title: tlist[i].name, width: 220, align: "center", edit: 'numbers' };
        //                }
        //                colsnum = tlist.length;
        //                //table
        //                layui.use('table', function () {
        //                    var table = layui.table;

        //                    table.render({
        //                        elem: "#subjectTable",
        //                        url: "ajax/GetPriceList.aspx",
        //                        page: true,
        //                        title: '产品价格表',
        //                        toolbar: '#toolbar',
        //                        totalRow: false,
        //                        loading: true,
        //                        cols: [[
        //                            { field: "name", title: "型号", rowspan: 2, align: "center", width: 150, fixed: 'left' },
        //                            { title: "（元/齿/米 宽度）", colspan: colsnum, align: "center" },
        //                        ], cols],
        //                        parseData: function (res) {
        //                            return {
        //                                "code": res.code,
        //                                "mag": res.mag,
        //                                "count": res.count,
        //                                "data": eval(res.data),
        //                                "count": res.totalRow
        //                            }
        //                        }
        //                    });
        //                    //工具栏
        //                    table.on('toolbar(subjectTable)', function (obj) {
        //                        var data = obj.data;
        //                        if (obj.event === 'downloadTemplate') {
        //                            window.open("./images/价格表导入模板.xlsx");
        //                        }
        //                        if (obj.event === 'inputdata') {
        //                            layer.prompt({
        //                                formType: 2
        //                                , value: data.email
        //                            }, function (value, index) {
        //                                obj.update({
        //                                    email: value
        //                                });
        //                                layer.close(index);
        //                            });
        //                        }
        //                    });
        //                    var active = {
        //                        reload: function () {
        //                            var customerID = $('#customerID').val();
        //                            var inventoryID = $('#inventoryID').val()
        //                            table.reload('subjectTable', {
        //                                url: 'ajax/GetPriceList.aspx'
        //                                , request: {
        //                                    pageName: 'page'
        //                                    , limitName: 'pageSize'
        //                                }
        //                                , where: {
        //                                    customerID: customerID,
        //                                    inventoryID: inventoryID
        //                                }
        //                                , page: {
        //                                    curr: 1
        //                                }
        //                            });
        //                        }
        //                    }

        //                    $('#btn .layui-btn').on('click', function () {
        //                        var type = $(this).data('type');
        //                        active[type] ? active[type].call(this) : '';
        //                    });

        //                    //监听单元格编辑
        //                    table.on('edit(subjectTable)', function (obj) {
        //                        console.log("obj", obj);
        //                        var value = obj.value;//修改后的数据
        //                        var field = obj.field;//修改的字段名
        //                        var data = obj.data;//修改的当行数据
        //                        //获取修改行的ID值
        //                        var ID = data.id;
        //                        $.post("ajax/AddPrice.aspx", { customerID: $('#customerID').val(), inventoryID: $('#inventoryID').val(), specID: data.id, typeID: field, price: value }, function (data) {
        //                            if (data.code == "0") {
        //                                layer.msg(data.msg);
        //                            } else {
        //                                layer.msg(data.msg);
        //                            }
        //                        });
        //                    });
        //                });
        //            } else {
        //                alert("获取表头信息失败");
        //            }

        //        }
        //    });
        //});
        //function UpladFile(fileObj) {
        //    var form = new FormData();
        //    form.append("file", fileObj);
        //    $.ajax({
        //        beforeSend: function () {
        //            layui.layer.load();
        //        },
        //        url: 'ajax/UploadData.aspx',
        //        type: 'POST',
        //        data: form,
        //        dataType: 'JSON',
        //        cache: false,
        //        processData: false,
        //        contentType: false,
        //        success: function (data) {
        //            layui.layer.closeAll();
        //            if (data.code == "0") {
        //                alert(data.msg);
        //            } else {
        //                var r = confirm(data.msg);
        //                if (r == true) {
        //                    window.location.reload();
        //                }
        //                else {
        //                    window.location.reload();
        //                }
        //                //alert(data.msg);
        //                //location.reload();
        //            }

        //        },
        //        error: function (data) {
        //            alert(data.msg);
        //        }
        //    });
        //}
        //function upload() {
        //    $("#file").click();
        //    $('#file').change(function (e) {
        //        var fileName = e.target.files[0];//js 获取文件对象
        //        if (fileName !== undefined) {
        //            var file_typename = fileName.name.substring(fileName.name.lastIndexOf('.'));
        //            if (file_typename === '.xlsx' || file_typename === '.xls') {
        //                $("#filename").css("display", "block");
        //                $("#filename").val(fileName.name);
        //                UpladFile(fileName);
        //            } else {
        //                console.log("请选择正确的文件类型！")
        //            }
        //        } else {
        //            console.log("请选择正确的文件！")
        //        }
        //    });
        //}
        //function download() {
        //    loading = layer.load(1, { shade: [0.3, '#fff'] });
        //    var $ = layui.jquery;
        //    var excel = layui.excel;
        //    $.ajax({
        //        url: 'ajax/downlaodData.aspx',
        //        dataType: 'json',
        //        data: {

        //        },
        //        success: function (res) {
        //            layer.close(loading);
        //            //layer.msg(res.msg);
        //            // 假如返回的 res.data 是需要导出的列表数据
        //            console.log(eval(res.data));//
        //            var datas = eval(res.data);
        //            // 1. 数组头部新增表头
        //            datas.unshift({ customer: '客户名称', inventoryCode: '存货分类编码', inventory: '存货分类名称', spec: '型号', pricetype: '价格类型', price: '型号价格' });
        //            // 3. 执行导出函数，系统会弹出弹框
        //            excel.exportExcel({
        //                sheet1: datas
        //            }, '价格表数据.xlsx', 'xlsx');
        //        },
        //        error: function (res) {
        //            layer.close(loading);
        //            layer.msg(res.msg);
        //        }
        //    });
        //}
        //// 得到客户
        //function getBuilding() {
        //    $.ajax({
        //        url: "ajax/GetCustomer.aspx",
        //        dataType: 'json',
        //        type: 'post',
        //        success: function (data) {
        //            var datas = eval(data.data);
        //            $.each(datas, function (index, item) {
        //                $('#customerID').append(new Option(item.name, item.id));// 下拉菜单里添加元素
        //            });
        //            layui.form.render("select");//重新渲染 固定写法
        //        }
        //    });
        //};
        // 得到产品
        function getHousing(data) {
            var sstatus = data;

            //检查项目添加到下拉框中
            $.ajax({
                url: "ajax/GetInventory.aspx",
                dataType: 'json',
                contentType: "application/json",
                type: 'post',
                success: function (data) {
                    var datas = eval(data.data);
                    $("#inventoryID").empty();//清空下拉框的值
                    $('#inventoryID').append(new Option("", ""));
                    $.each(datas, function (index, item) {
                        $('#inventoryID').append(new Option(item.name, item.id));// 下拉菜单里添加元素
                    });
                    console.log(data);
                    if (sstatus == 0) {
                        console.log("<%=gett().Rows[0]["inventoryID"] %>");
                        $("#inventoryID").val("<%=gett().Rows[0]["inventoryID"] %>");
                    }
                    layui.form.render("select");//重新渲染 固定写法
                    <%--if (datas.length > 0) {
                        var table = layui.table;
                        //var customerID = $('#customerID').val();
                        var inventoryID = datas[0].id;
                        var startDate = $('#startDate').val();
                        var endDate = $('#endDate').val();
                        $.ajax({
                            type: "post",
                            url: "ajax/GetData2.aspx",
                            data: { id: "<%=gett().Rows[0]["id"] %>" },
                            dataType: "json",
                            success: function (data) {
                                table.reload('titles', {
                                    url: ''
                                    , data: eval(data.data),
                                    limit: data.totalRow,
                                });
                            }
                        });
                    }--%>
                }
            });
        };
        //// 联动
        layui.use('form', function () {
            var form = layui.form;
            form.on('select(buildingFilter)', function (data) {
                var inventoryID = $('#inventoryID').val();
                var startDate = $('#startDate').val();
                var endDate = $('#endDate').val();
                //getHousing(data);
                var table = layui.table;
                //var customerID = $('#customerID').val();
                $.ajax({
                    type: "post",
                    url: "ajax/GetData2.aspx",
                    data: { id: "<%=gett().Rows[0]["id"] %>" },
                    dataType: "json",
                    success: function (data) {
                        table.reload('titles', {
                            url: ''
                            , data: eval(data.data),
                            limit: data.totalRow,
                        });
                    }
                });

            });
            //form.on('select(houseIdFilter)', function (data) {
            //    var table = layui.table;
            //    var customerID = $('#customerID').val();
            //    var inventoryID = $('#inventoryID').val()
            //    table.reload('subjectTable', {
            //        url: 'ajax/GetPriceList.aspx'
            //        , request: {
            //            pageName: 'page'
            //            , limitName: 'limit'
            //        }
            //        , where: {
            //            customerID: customerID,
            //            inventoryID: inventoryID
            //        }
            //        , page: {
            //            curr: 1
            //        }
            //    });
            //});
        });
    </script>

</body>
</html>






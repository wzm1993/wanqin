<%@ Page Language="C#" AutoEventWireup="true" CodeFile="report2.aspx.cs" Inherits="report2" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>生产看板</title>
    <link rel="stylesheet" href="css/bootstrap.min.css" />
	<link rel="stylesheet" href="css/app.css" />
    <link rel="stylesheet" href="js/css/layui.css" media="all">
    <link rel="stylesheet" href="js/css/modules/laydate/default/laydate.css" >
    <style>
        layui-progress { vertical-align: middle!important; }
        .layui-table {
            position:fixed;
        }
        #fixed-div { 
            position: fixed; 
            top: 0px; 
            right: 0px; 
            color:#5dc2fe;
            z-index:999;
        } 
    </style>
</head>
<body class="bg06">
		<header class="header">
			<h3>生产看板</h3>
		</header>
		<div >
            <%--<input id="dates" style="position: fixed;right:0;background-color:transparent;"/>--%>
            <p id="dates" style="position: fixed;top:0px;right:10px;background-color:transparent;color:#5dc2fe;z-index:999;font-size:24px;"></p>
		</div>
		<div class="wrapper">
			<div class="container-fluid">
				<div class="row fill-h">

					<div class="col-lg-12 fill-h">
						<div class="xpanel-wrapper xpanel-wrapper-1">
							<div id="alarmTableContainer" class="xpanel no-padding no-bg ">
								<table class="layui-table layui-hide" id="subjectTable" lay-filter="subjectTable" ></table>
							</div>
						</div>
					</div>

				</div>
			</div>
		</div>
		<script src="js/layui.js" charset="utf-8"></script>
		<script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
		<script type="text/javascript">
            $(function () {
                var rownum = 0;
                var myDate = new Date();
                var year = myDate.getFullYear();    //获取完整的年份(4位,1970-????)
                var month = myDate.getMonth()+1;       //获取当前月份(1-12)
                var day = myDate.getDate();        //获取当前日(1-31)
                var newDay = year + "年" + month + "月" + day + "日";
                //$("#dates").val(newDay);
                var myDiv = document.getElementById("dates");
                myDiv.innerHTML = newDay;
                //获取完整年月日
               
                function TableScroller(tableContainer, interval) {
                    // 响应鼠标事件
                    var that = this;
                    tableContainer.on('mouseover', function () {
                        that.pause();
                    });
                    tableContainer.on('mouseleave', function () {
                        that.resume();
                    });
 
                    // 隐藏表格滚动条
                    var bodyContainer = tableContainer.find('.layui-table-body');
                    bodyContainer.css('overflow-x', 'hidden');
                    bodyContainer.css('overflow-y', 'hidden');
                    //debugger;
                    this.timerID = null;
                    this.interval = interval;
                    this._bodyTable = bodyContainer.find('table');
                    this._tbody = this._bodyTable.find('tbody');
 
                    this.start = function () {
                        var that = this;
                        that.timerID = setInterval(function () {
                            that._scroll(that._bodyTable, that._tbody, that.interval);
                        }, that.interval);
                    };
                    this.pause = function () {
                        var that = this;
                        if (that.timerID === null) {
                            return;
                        }
 
                        clearInterval(that.timerID);
                        that.timerID = null;
                    };
                    this.resume = function () {
                        var that = this;
                        if (that.timerID !== null || that.callback === null || that.interval === null) {
                            return;
                        }
                        that.timerID = setInterval(function () {
                            that._scroll(that._bodyTable, that._tbody, that.interval);
                        }, that.interval);
                    };
                    this.stop = function () {
                        var that = this;
                        if (this.timerID === null) {
                            return;
                        }
 
                        clearInterval(that.timerID);
                        that.callback = null;
                        that.interval = null;
                        that.timerID = null;
                    };
                    this._scroll = function (bodyTable, tbody, interval) {
                        var firstRow = tbody.find('tr:first');
                        var rowHeight = firstRow.height();
                        bodyTable.animate({ top: '-' + rowHeight + 'px' }, interval * 0.5, function () {
                            tbody.append(firstRow.prop("outerHTML"));
                            bodyTable.css('top', '0px');
                            firstRow.remove();
                            rownum++;
                            console.log(rownum);
                            if (rownum == 10) {
                                var scroller = new TableScroller(alarmTableContainer, 2000);
                                                scroller.stop();
                                layui.use(['layer', 'table', 'util', 'element'], function () {
                                    var table = layui.table;
                                    var element = layui.element;
                                    table.reload('subjectTable', {
                                        done: function (res, curr, count) {
                                            element.render();
                                            if (count > 20) {
                                                var scroller = new TableScroller(alarmTableContainer, 2000);
                                                scroller.start();
                                            }
                                        }
                                    });
                                    rownum = 0;
                                });
                            }
                        });
                        
                    }
                };

                var alarmTableContainer = $('#alarmTableContainer');
                $.ajax({
                    url: "ajax/WQGetReport2.aspx",
                    dataType: 'json',
                    type: 'post',
                    data: {
                        
                    },
                    success: function (data) {
                        var str = '';
                        var datas = eval(data.data);
                        layui.use(['layer', 'table', 'util','element'], function () {
                            var table = layui.table;
                            var element = layui.element;
                            table.render({
                                elem: "#subjectTable",
                                data:datas,
                                //url: "ajax/GetInventory.aspx",
                                page: false,
                                height:alarmTableContainer.height() - 16,
                                title: '生产报表',
                                limit: datas.length,
                                //where: {
                                //    customerID: ""
                                //}, 
                                //toolbar: '#toolbar',
                                totalRow: false,
                                loading: true,
                                cols: [[
                                    { field: "MoCode", title: "生产订单号", align: "center",  align: 'center' },
                                    { field: "InvCode", title: "存货编码", align: "center",  align: 'center' },
                                    { field: "InvName", title: "存货名称", align: "center",  align: 'center' },
                                    { field: "InvStd", title: "规格型号", align: "center",  align: 'center' },
                                    { field: "heatNum", title: "牌号", align: "center",  align: 'center' },
                                    { field: "heatNum", title: "炉号", align: "center",  align: 'center' },
                                    { field: "MakeDates", title: "开工日期", align: "center", align: 'center' },
                                    { field: "DueDates", title: "完工日期", align: "center", align: 'center' },
                                    { field: "Qty", title: "计划量", align: "center", align: 'center' },
                                    { field: "hasdo", title: "已完成量", align: "center", align: 'center' },
                                    { field: "needdo", title: "未完成量", align: "center", align: 'center' },
                                    //{
                                    //    field: "makestatus", title: "在制状态", align: "center", align: 'center',
                                    //    templet: function (d) {
                                    //        //var html = '';
                                    //        //html += '<div class="layui-progress layui-progress-big " lay-showpercent="true">';
                                    //        if (d.makestatus < 100) {
                                    //            return '<div class="layui-table-cell laytable-cell-1" style="background-color: red;color: white;border-radius: 10px;"><span>'+ d.makestatus +'%</span></div>';
                                    //        //    if (d.makestatus < 5) {
                                    //        //    html += '<div class="layui-progress-bar layui-bg-red layui-font-red" lay-percent="' + d.makestatus + '%"></div>';
                                    //        //} else {
                                    //        //    html += '<div class="layui-progress-bar layui-bg-red" lay-percent="' + d.makestatus + '%"></div>';
                                    //        //}
                                                
                                    //        } else { 
                                    //            return '<div class="layui-table-cell laytable-cell-1" style="background-color: green;color: white;border-radius: 10px;"><span>'+ d.makestatus +'%</span></div>';
                                    //        }
                                            
                                    //        //    html += "</div>";
                                    //        //    return html;
                                    //    }
                                    //},
                                    //{ field: "needquantity", title: "待产数量", align: "center",  align: 'center' },
                                    //{ field: "productquantioty", title: "计划生产量", align: "center",  align: 'center' },
                                    //{
                                    //    field: "grate", title: "材料领用进度", align: "center", align: 'center',
                                    //    templet: function (d) {
                                    //        //var html = '';
                                    //        //html += '<div class="layui-progress layui-progress-big " lay-showpercent="true">';
                                    //        if (d.getrate < 100) {
                                    //            return '<div class="layui-table-cell laytable-cell-1" style="background-color: red;color: white;border-radius: 10px;"><span>'+ d.getrate +'%</span></div>';
                                    //            //html += '<div class="layui-progress-bar layui-bg-red" lay-percent="' + d.getrate + '%"></div>';
                                    //        } else { 
                                    //            return '<div class="layui-table-cell laytable-cell-1" style="background-color: green;color: white;border-radius: 10px;"><span>'+ d.getrate +'%</span></div>';
                                    //            //html += '<div class="layui-progress-bar" lay-percent="' + d.getrate + '%"></div>';
                                    //        }
                                            
                                    //            //html += "</div>";
                                    //            //return html;
          
                                    //    }
                                    //},
                                    //{ field: "inquantity", title: "入库数量", align: "center", align: 'center' },
                                    //{
                                    //    field: "outrate", title: "出库状态", align: "center", align: 'center',
                                    //    templet: function (d) {
                                    //        //var html = '';
                                    //        //html += '<div class="layui-progress layui-progress-big " lay-showpercent="true">';
                                    //        if (d.outrate < 100) {
                                    //            return '<div class="layui-table-cell laytable-cell-1" style="background-color: red;color: white;border-radius: 10px;"><span>'+ d.outrate +'%</span></div>';
                                    //            //html += '<div class="layui-progress-bar layui-bg-red" lay-percent="' + d.outrate + '%"></div>';
                                    //        } else { 
                                    //            return '<div class="layui-table-cell laytable-cell-1" style="background-color: green;color: white;border-radius: 10px;"><span>'+ d.outrate +'%</span></div>';
                                    //            //html += '<div class="layui-progress-bar" lay-percent="' + d.outrate + '%"></div>';
                                    //        }
                                            
                                    //            //html += "</div>";
                                    //            //return html;

                                    //    }
                                    //}
                                ]],
                                //parseData: function (res) {
                                //    return {
                                //        "code": res.code,
                                //        "mag": res.mag,
                                //        "count": res.count,
                                //        "data": eval(res.data),
                                //        "count": res.totalRow
                                //    }
                                //},
                                done: function (res, curr, count) {
                                    element.render();
                                    if (count > 20) {
                                        var scroller = new TableScroller(alarmTableContainer, 2000);
                                        scroller.start();
                                    }
                                }
                            });
                        });
                    }
                });
                
				/********** 窗口大小改变时，重置报表大小 ********************/
				window.onresize = function() {
					//wordChart.resize();
					//ballChart.resize();
					//relationChart.resize();
					//fireworksChart.resize();
					//mapChart.resize();
				};
			});
		</script>
	</body>
</html>


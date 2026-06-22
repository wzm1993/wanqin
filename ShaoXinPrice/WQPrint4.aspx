<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WQPrint4.aspx.cs" Inherits="WQPrint4" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <title>QR Code Example</title>
    <link rel="stylesheet" href="js/css/layui.css" media="all">
    <script src="js/layui.js" charset="utf-8"></script>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/excel.js" charset="utf-8"></script>
    <script src="js/qrcode.min.js"></script>
    <style>
        table {
            border-collapse: collapse; /* 可选，用于合并相邻单元格的边框 */
        }

        table, th, td {
            border: 1px solid black; /* 为表格、表头和单元格添加边框 */
            padding:5px;
        }
    </style>
</head>
<body>
    <div id="printhtml">
        <table style="width: 100%; text-align: center; padding: 5px;border:none;">
            <tr style="border:none;">
                <td colspan="5" style="font-size:25px;font-weight:bolder;border:none;">万青完工工票
                </td>
                <td style="border:none;float:initial;">
                    <div id="qrcode"></div>
                </td>
            </tr>
            <tr>
                <td style="border:none;">工票号：
                </td>
                <td style="border:none;">BG<%=gett2().Rows[0]["id"] %>
                </td>
                <td style="border:none;">生产加工单号：
                </td>
                <td style="border:none;"><%=gett().Rows[0]["MoCode"] %>
                </td>
                <td style="border:none;">日期：
                </td>
                <td style="border:none;"><%=gett2().Rows[0]["reportDate"] %>
                </td>
            </tr>
        </table>
        <table style="width: 100%; text-align: center; padding: 5px;margin:5px;border-collapse: collapse; ">
            <tr>
                <td style="border: 1px solid black;padding:5px;">产品名称：
                </td>
                <td colspan="2" style="border: 1px solid black;padding:5px;"><%=gett().Rows[0]["InvCode"] %>
                </td>
                <td style="border: 1px solid black;padding:5px;">炉批号
                </td>
                <td colspan="3" style="border: 1px solid black;padding:5px;"><%=getph() %>
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black;padding:5px;">牌号：
                </td>
                <td style="border: 1px solid black;padding:5px;"><%=gett().Rows[0]["Free1"] %>
                </td>
                <td style="border: 1px solid black;padding:5px;">领用数
                </td>
                <td style="border: 1px solid black;padding:5px;"><%=gett().Rows[0]["Qty"] %>
                </td>
                <td style="border: 1px solid black;padding:5px;">工序名称
                </td>
                <td colspan="2" style="border: 1px solid black;padding:5px;"><%=gett().Rows[0]["cInvName"] + "-" + gett().Rows[0]["cInvName"]%>
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black;padding:5px;">操作人：
                </td>
                <td style="border: 1px solid black;padding:5px;">产线：
                </td>
                <td style="border: 1px solid black;padding:5px;">合格数
                </td>
                <td style="border: 1px solid black;padding:5px;">责废数
                </td>
                <td style="border: 1px solid black;padding:5px;">责废原因
                </td>
                <td style="border: 1px solid black;padding:5px;">料废数
                </td>
                <td style="border: 1px solid black;padding:5px;">料废原因
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black;padding:5px;">
                    <%=gett2().Rows[0]["worker"] %>
                </td>
                <td style="border: 1px solid black;padding:5px;">
                    <%=gett1().Rows[0]["cx"] %>
                </td>
                <td style="border: 1px solid black;padding:5px;">
                     <%= gett2().Rows.Count > 0 && Convert.ToInt32(gett2().Rows[0]["reportNum1"]) > 0 
       ? gett2().Rows[0]["reportNum1"].ToString() 
       : "" %>
                </td>
                <td style="border: 1px solid black;padding:5px;">
                     <%= gett2().Rows.Count > 0 && Convert.ToInt32(gett2().Rows[0]["reportNum2"]) > 0 
       ? gett2().Rows[0]["reportNum2"].ToString() 
       : "" %>
                </td>
                <td style="border: 1px solid black;padding:5px;">
                    <%=gett2().Rows[0]["reason1"] %>
                </td>
                <td style="border: 1px solid black;padding:5px;">
                     <%= gett2().Rows.Count > 0 && Convert.ToInt32(gett2().Rows[0]["reportNum3"]) > 0 
       ? gett2().Rows[0]["reportNum3"].ToString() 
       : "" %>
                </td>
                <td style="border: 1px solid black;padding:5px;">
                    <%=gett2().Rows[0]["reason2"] %>
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black;padding:5px;">开工日期：
                </td>
                <td style="border: 1px solid black;padding:5px;"><%=gett().Rows[0]["MakeDates"] %>
                </td>
                <td style="border: 1px solid black;padding:5px;">完工日期
                </td>
                <td style="border: 1px solid black;padding:5px;"><%=gett().Rows[0]["DueDates"] %>
                </td>
                <td style="border: 1px solid black;padding:5px;">备注
                </td>
                <td style="border: 1px solid black;padding:5px;">
                </td>
            </tr>
        </table>
        
    </div>
    <div style="text-align:center;">
        <button class="layui-btn " onclick="printgp()">打印</button>
    </div>

    <script>
        // 初始化二维码生成器
        var qrcode = new QRCode(document.getElementById("qrcode"), {
            text: "BG"+"<%=gett2().Rows[0]["id"] %>", // 需要编码的内容
            width: 60,
            height: 60,
            colorDark: "#000000",
            colorLight: "#ffffff",
            correctLevel: QRCode.CorrectLevel.H
        });
        function printgp() {
            var printContents = document.getElementById("printhtml").innerHTML;
            var printWindow = window.open('', '_blank');
              printWindow.document.write(printContents);
              
            printWindow.print();
            printWindow.close();
        }
    </script>

</body>
</html>

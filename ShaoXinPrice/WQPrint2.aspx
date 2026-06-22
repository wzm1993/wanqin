<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WQPrint2.aspx.cs" Inherits="WQPrint2" %>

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
                <td colspan="5" style="font-size:25px;font-weight:bolder;border:none;">万青委外票据
                </td>
                <td style="border:none;float:initial;">
                    <div id="qrcode"></div>
                </td>
            </tr>
            <tr>
                <td style="border:none;">委外商：
                </td>
                <td style="border:none;"><%=GetMainValue("cVenName") %>
                </td>
                <td style="border:none;">委外加工单号：
                </td>
                <td style="border:none;"><%=GetMainValue("MoCode") %>
                </td>
                <td style="border:none;">日期：
                </td>
                <td style="border:none;"><%=GetMainValue("modate") %>
                </td>
            </tr>
        </table>
        <table style="width: 100%; text-align: center; padding: 5px;margin:5px;border-collapse: collapse; ">
            <tr>
                <td style="border: 1px solid black;padding:5px;">产品名称：
                </td>
                <td  style="border: 1px solid black;padding:5px;"><%=GetMainValue("cInvCode") %>
                </td>
                <td style="border: 1px solid black;padding:5px;">炉批号
                </td>
                <td colspan="3" style="border: 1px solid black;padding:5px;"><%=getph() %>
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black;padding:5px;">牌号：
                </td>
                <td style="border: 1px solid black;padding:5px;"><%=GetMainValue("cFree1") %>
                </td>
                <td style="border: 1px solid black;padding:5px;">委外数量
                </td>
                <td style="border: 1px solid black;padding:5px;"><%=GetMainValue("iQuantity") %>
                </td>
                <td style="border: 1px solid black;padding:5px;">工序名称
                </td>
                <td style="border: 1px solid black;padding:5px;"><%=GetMainValue("cInvName") %>
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black;padding:5px;">接收人：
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
                    <%=GetReceiveValue("cPersonNames") %>
                </td>
                <td style="border: 1px solid black;padding:5px;">
                    <%=GetReceiveValue("quantity") %>
                </td>
                <td style="border: 1px solid black;padding:5px;">
                </td>
                <td style="border: 1px solid black;padding:5px;">
                </td>
                <td style="border: 1px solid black;padding:5px;">
                </td>
                <td style="border: 1px solid black;padding:5px;">
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black;padding:5px;">发料日期：
                </td>
                <td style="border: 1px solid black;padding:5px;"><%=GetMainValue("dStartDate") %>
                </td>
                <td style="border: 1px solid black;padding:5px;">入库日期
                </td>
                <td style="border: 1px solid black;padding:5px;"><%=GetMainValue("dArriveDate") %>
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
            text: "WW"+"<%=GetMainValue("MODetailsID") %>", // 需要编码的内容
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

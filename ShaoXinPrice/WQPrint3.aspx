<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WQPrint3.aspx.cs" Inherits="WQPrint3" %>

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
        @page {
            size: A4; /* 或者使用 size: 210mm 297mm; */
            margin: 120mm; /* 设置页边距 */
          }
        table {
            width: 100%;
            height: 100%;
            border-collapse: collapse; /* 可选，用于合并相邻单元格的边框 */
        }

        table, th, td {
            border: 1px solid black; /* 为表格、表头和单元格添加边框 */
            padding: 5px;
        }
    </style>
</head>
<body>
    <div id="printhtml" style="width: 100%;">
        <table style="width: 100%; height: 100%; border-collapse: collapse;" id="ptable">
            <tr>
                <td style="border: 1px solid black; padding: 5px; height: 25%;">
                    <div style="display: flex;">
                        <div style="display: flex; flex-direction: column; flex: 1;">
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="code1"><%=getcount()>0?gett().Rows[0]["cPersonCode"]:" " %></div>
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="name1"><%=getcount()>0?gett().Rows[0]["cPersonName"]:" " %></div>
                        </div>
                        <div style="flex: 1;">
                            <div style="height: 100%; margin: 5px;" id="qrcode1"></div>
                        </div>
                    </div>
                </td>
                <td style="border: 1px solid black; padding: 5px; height: 25%;">
                    <div style="display: flex;">
                        <div style="display: flex; flex-direction: column; flex: 1;">
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="code2"><%=getcount()>1?gett().Rows[1]["cPersonCode"]:" " %></div>
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="name2"><%=getcount()>1?gett().Rows[1]["cPersonName"]:" " %></div>
                        </div>
                        <div style="flex: 1;">
                            <div style="height: 100%; margin: 5px;" id="qrcode2"></div>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black; padding: 5px; height: 25%;">
                    <div style="display: flex;">
                        <div style="display: flex; flex-direction: column; flex: 1;">
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="code3"><%=getcount()>2?gett().Rows[2]["cPersonCode"]:" " %></div>
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="name3"><%=getcount()>2?gett().Rows[2]["cPersonName"]:" " %></div>
                        </div>
                        <div style="flex: 1;">
                            <div style="height: 100%; margin: 5px;" id="qrcode3"></div>
                        </div>
                    </div>
                </td>
                <td style="border: 1px solid black; padding: 5px; height: 25%;">
                    <div style="display: flex;">
                        <div style="display: flex; flex-direction: column; flex: 1;">
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="code4"><%=getcount()>3?gett().Rows[3]["cPersonCode"]:" " %></div>
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="name4"><%=getcount()>3?gett().Rows[3]["cPersonName"]:" " %></div>
                        </div>
                        <div style="flex: 1;">
                            <div style="height: 100%; margin: 5px;" id="qrcode4"></div>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black; padding: 5px; height: 25%;">
                    <div style="display: flex;">
                        <div style="display: flex; flex-direction: column; flex: 1;">
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="code5"><%=getcount()>4?gett().Rows[4]["cPersonCode"]:" " %></div>
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="name5"><%=getcount()>4?gett().Rows[4]["cPersonName"]:" " %></div>
                        </div>
                        <div style="flex: 1;">
                            <div style="height: 100%; margin: 5px;" id="qrcode5"></div>
                        </div>
                    </div>
                </td>
                <td style="border: 1px solid black; padding: 5px; height: 25%;">
                    <div style="display: flex;">
                        <div style="display: flex; flex-direction: column; flex: 1;">
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="code6"><%=getcount()>5?gett().Rows[5]["cPersonCode"]:" " %></div>
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="name6"><%=getcount()>5?gett().Rows[5]["cPersonName"]:" " %></div>
                        </div>
                        <div style="flex: 1;">
                            <div style="height: 100%; margin: 5px;" id="qrcode6"></div>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td style="border: 1px solid black; padding: 5px; height: 25%;">
                    <div style="display: flex;">
                        <div style="display: flex; flex-direction: column; flex: 1;">
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="code7"><%=getcount()>6?gett().Rows[6]["cPersonCode"]:" " %></div>
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="name7"><%=getcount()>6?gett().Rows[6]["cPersonName"]:" " %></div>
                        </div>
                        <div style="flex: 1;">
                            <div style="height: 100%; margin: 5px;" id="qrcode7"></div>
                        </div>
                    </div>
                </td>
                <td style="border: 1px solid black; padding: 5px; height: 25%;">
                    <div style="display: flex;">
                        <div style="display: flex; flex-direction: column; flex: 1;">
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="code8"><%=getcount()>7?gett().Rows[7]["cPersonCode"]:" " %></div>
                            <div style="height: 50%; margin: 5px; font-size: 20px; display: flex; align-items: center; justify-content: center;" id="name8"><%=getcount()>7?gett().Rows[7]["cPersonName"]:" " %></div>
                        </div>
                        <div style="flex: 1;">
                            <div style="height: 100%; margin: 5px;" id="qrcode8"></div>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
    </div>
    <div style="text-align: center;">
        <button class="layui-btn " onclick="printgp()">打印</button>
    </div>

    <script>
        var table = document.getElementById("ptable");
        var allrow = parseInt("<%=getcount()%>");
        if (parseInt("<%=getcount()%>") > 0) {
            var qrcode = new QRCode(document.getElementById("qrcode1"), {
                    text: "<%=getcount()>0?gett().Rows[0]["cPersonCode"].ToString()+gett().Rows[0]["cPersonName"].ToString():"" %>", 
                    width: 180,
                    height: 180,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
            });
            if (parseInt("<%=getcount()%>") == 1) {
                var qrcode = new QRCode(document.getElementById("qrcode2"), {
                    text: "", 
                    width: 180,
                    height: 180,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
                });
                document.getElementById("code2").innerHTML="&nbsp;&nbsp;&nbsp;"
                document.getElementById("name2").innerHTML="&nbsp;&nbsp;&nbsp;"
            }
            
        }
        if (parseInt("<%=getcount()%>") > 1) {
            var qrcode = new QRCode(document.getElementById("qrcode2"), {
                    text: "<%=getcount()>1?gett().Rows[1]["cPersonCode"].ToString()+gett().Rows[1]["cPersonName"].ToString():"" %>", 
                    width: 180,
                    height: 180,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
            });
        }
        if (parseInt("<%=getcount()%>") > 2) {
            var qrcode = new QRCode(document.getElementById("qrcode3"), {
                    text: "<%=getcount()>2?gett().Rows[2]["cPersonCode"].ToString()+gett().Rows[2]["cPersonName"].ToString():"" %>", 
                    width: 180,
                    height: 180,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
            });
        }
        if (parseInt("<%=getcount()%>") > 3) {
            var qrcode = new QRCode(document.getElementById("qrcode4"), {
                    text: "<%=getcount()>3?gett().Rows[3]["cPersonCode"].ToString()+gett().Rows[3]["cPersonName"].ToString():"" %>", 
                    width: 180,
                    height: 180,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
            });
        }
        if (parseInt("<%=getcount()%>") > 4) {
            var qrcode = new QRCode(document.getElementById("qrcode5"), {
                    text: "<%=getcount()>4?gett().Rows[4]["cPersonCode"].ToString()+gett().Rows[4]["cPersonName"].ToString():"" %>", 
                    width: 180,
                    height: 180,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
            });
        }
        if (parseInt("<%=getcount()%>") > 5) {
            var qrcode = new QRCode(document.getElementById("qrcode6"), {
                    text: "<%=getcount()>5?gett().Rows[5]["cPersonCode"].ToString()+gett().Rows[5]["cPersonName"].ToString():"" %>", 
                    width: 180,
                    height: 180,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
            });
        }
        if (parseInt("<%=getcount()%>") > 6) {
            var qrcode = new QRCode(document.getElementById("qrcode7"), {
                    text: "<%=getcount()>6?gett().Rows[6]["cPersonCode"].ToString()+gett().Rows[6]["cPersonName"].ToString():"" %>", 
                    width: 180,
                    height: 180,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
            });
        }
        if (parseInt("<%=getcount()%>") > 7) {
            var qrcode = new QRCode(document.getElementById("qrcode8"), {
                    text: "<%=getcount()>7?gett().Rows[7]["cPersonCode"].ToString()+gett().Rows[7]["cPersonName"].ToString():"" %>", 
                    width: 180,
                    height: 180,
                    colorDark: "#000000",
                    colorLight: "#ffffff",
                    correctLevel: QRCode.CorrectLevel.H
            });
        }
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

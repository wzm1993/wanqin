



<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login2.aspx.cs" Inherits="Login2" %>

<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <title>万青ERP</title>
    <link rel="stylesheet" href="js/css/layui.css" media="all">
    <style>
        body {
    margin: 0;
    height: 100vh;
    display: flex;
    justify-content: center;
    align-items: center;
    background: #f7f7f7;
  }
  .login-container {
    width: 100%;
    max-width: 400px;
    padding: 20px;
    background: #ffffff;
    box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1);
    border-radius: 8px;
  }
  .login-container h2 {
    text-align: center;
    margin-bottom: 20px;
  }
  .login-input {
    width: 94%;
    margin-bottom: 10px;
    padding: 10px;
    border: 1px solid #dddddd;
    border-radius: 4px;
  }
  .login-button {
    width: 100%;
    padding: 10px;
    background-color: #333333;
    color: white;
    border: none;
    border-radius: 4px;
    cursor: pointer;
  }
  .login-button:hover {
    background-color: #555555;
  }
        body, html {
            height: 100%;
            margin: 0;
            padding: 0;
            overflow: hidden;
        }

        .login-container {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            background-color: rgba(255, 255, 255, 0.8); /* 半透明背景 */
            padding: 20px;
            border-radius: 5px;
        }

        .login-bg {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-image: url('images/5d05a1c532122607.png'); /* 替换为你的背景图片 */
            background-size: cover;
            background-position: center;
            z-index: -1;
        }

        .header {
            top: 0;
            height: 60px;
            background: #637d8b url(../images/logos.png) no-repeat 0 center;
            position: absolute;
            left: 0px;
            right: 0;
            width: 100%;
            z-index: 99;
        }
    </style>
</head>
<body>
    <div class="header"></div>
    <div class="login-bg"></div>
    <div class="login-container">
        <div class="layui-card">
            <div class="layui-card-body">
                <form class="layui-form">
                    <div class="layui-form-item">
                        <div >
                            <input type="text" id="qrcode" name="qrcode" required placeholder="扫描身份卡或手动输入账号密码登录" autocomplete="off" class="login-input" style="display:none;">
                            <%----%>
                        </div>
                    </div>
                    <div class="layui-form-item">
                        <%--<label class="layui-form-label">用户名</label>--%>
                        <div >
                            <input type="text" name="username" lay-verify="required" required placeholder="请输入用户名" autocomplete="off" class="login-input">
                        </div>
                    </div>
                    <div class="layui-form-item">
                        <%--<label class="layui-form-label">密码</label>--%>
                        <div >
                            <input type="password" name="password" lay-verify="required" required placeholder="请输入密码" autocomplete="off" class="login-input">
                        </div>
                    </div>
                    <div class="layui-form-item">
                        <div >
                            <button class="login-button" lay-submit lay-filter="login">登录</button>
                        </div>
                    </div>
                </form>
            </div>
        </div>
    </div>
    <script src="js/jquery/1.9.1/jquery.min.js" charset="utf-8"></script>
    <script src="js/layui.js" charset="utf-8"></script>
    <script>
        window.onload = function() {
            document.getElementById('qrcode').focus();
        }
        layui.use('form', function () {
            var form = layui.form;
            form.on('submit(login)', function (data) {
                console.log(data.field); 
                $.post("ajax/login2.aspx", data.field, function (data) {
                    if (data.code == "0") {
                        window.location.href = './baogong.aspx';
                    } else {
                        document.getElementById('qrcode').focus();
                        layer.msg(data.msg);
                    }
                });
                return false;
            });
        });
        $('#qrcode').on('change', function () {
            var inputValue = $(this).val();
            
            $.post("ajax/login3.aspx", { qrcode: inputValue }, function (data) {
                    if (data.code == "0") {
                        window.location.href = './baogong.aspx';
                    } else {
                        layer.msg(data.msg);
                    }
                });
        });
    </script>

</body>
</html>


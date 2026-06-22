using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
using System.Security.Cryptography;

public partial class ajax_Login2 : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {

            string username = Request["username"] == null ? "" : Request["username"];
            string password = Request["password"] == null ? "" : Request["password"];
            if (!SqlFilter(username) && !SqlFilter(password))
            {
                string sql = "Select * from T_Users where state = 0 and roleid in (1,2) and username='" + username + "' and userpsd='" + password + "'";
                DataTable Dt = Gettablebysql2(sql);
                if (Dt.Rows.Count < 1)
                {
                    string sql1 = " SELECT * FROM Person where cPersonCode = '" + username + "'";
                    DataTable Dt1 = Gettablebysql(sql1);
                    string sql2= "select * from T_Users where state = 0 and username = '" + username + "'";
                    DataTable Dt2 = Gettablebysql2(sql2);
                    if (Dt1.Rows.Count > 0 && Dt2.Rows.Count == 0)
                    {
                        string sql001 = "insert into T_Users (username,loginname,userpsd,state,roleid,companylist,allowcompany) values ('" + Dt1.Rows[0]["cPersonCode"] + "','" + Dt1.Rows[0]["cPersonName"] + "','123456','0','2','0','0'); select @@identity;";
                        object adds = Addbysqlgetid2(sql001);
                        Session["loginUser"] = username;
                        JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                        jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

                        response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                        response.count = Dt.Rows.Count;
                        response.code = 0;
                        response.msg = "获取成功";
                    }
                    else {
                        response.code = 1;
                        response.msg = "登录失败，请确认账号或者密码正确！";
                    }
                    
                }
                else
                {
                    Session["loginUser"] = username;
                    JsonSerializerSettings jsSettings = new JsonSerializerSettings();
                    jsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

                    response.data = JsonConvert.SerializeObject(Dt, jsSettings);
                    response.count = Dt.Rows.Count;
                    response.code = 0;
                    response.msg = "获取成功";
                }
            }
            else
            {
                response.code = 1;
                response.msg = "存在非法字符串，登录失败";
            }


        }
        catch (Exception ex)
        {
            response.code = 1;
            response.msg = ex.ToString();
        }
        ResponseWriteJson(response);
    }
    #region 浏览器传入参数过滤
    /// <summary>
    /// 浏览器传入参数过滤
    /// </summary>
    /// <param name="InText">参数值</param>
    /// <returns></returns>
    public static bool SqlFilter(string InText)
    {
        if (InText == null || InText.Trim() == string.Empty)
            return false;


        //判断参数是否带注释符号
        if (InText.IndexOf("--") >= 0)
            return true;

        string word = "and|exec|insert|select|delete|update|chr|mid|master|or|truncate|char|declare|join|drop";
        foreach (string i in word.Split('|'))
        {
            if ((InText.ToLower().IndexOf(i + " ") > -1) || (InText.ToLower().IndexOf(" " + i) > -1))
            {
                return true;
            }
        }
        return false;
    }
    #endregion
    #region MD5加密
    /// <summary>   
    /// MD5加密   
    /// </summary>   
    /// <param name="strSource">需要加密的字符串</param>   
    /// <returns>MD5加密后的字符串</returns>   
    public static string Md5Encrypt(string strSource)
    {
        //把字符串放到byte数组中   
        byte[] bytIn = System.Text.Encoding.Default.GetBytes(strSource);
        //建立加密对象的密钥和偏移量           
        byte[] iv = { 102, 16, 93, 156, 78, 4, 218, 32 };//定义偏移量   
        byte[] key = { 55, 103, 246, 79, 36, 99, 167, 5 };//定义密钥   
        //实例DES加密类   
        DESCryptoServiceProvider mobjCryptoService = new DESCryptoServiceProvider();
        mobjCryptoService.Key = iv;
        mobjCryptoService.IV = key;
        ICryptoTransform encrypto = mobjCryptoService.CreateEncryptor();
        //实例MemoryStream流加密密文件   
        System.IO.MemoryStream ms = new System.IO.MemoryStream();
        CryptoStream cs = new CryptoStream(ms, encrypto, CryptoStreamMode.Write);
        cs.Write(bytIn, 0, bytIn.Length);
        cs.FlushFinalBlock();
        return System.Convert.ToBase64String(ms.ToArray());
    }
    #endregion
}
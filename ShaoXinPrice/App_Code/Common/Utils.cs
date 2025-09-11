using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Net;
using System.Xml.Linq;
using System.IO;


/// <summary>
/// Summary description for Utils
/// </summary>
public class Utility
{
    public static string Sign(string userId)
    {
        var salt = "8485811F-EB2A-46B0-BFEE-C611EFEB9167";
        if (userId == null)
            userId = String.Empty;
        return SHA(userId + salt);
    }

    public static string SHA(string str)
    {
        var sha1 = SHA1.Create();
        var data = Encoding.UTF8.GetBytes(str);
        var dataHashed = sha1.ComputeHash(data, 0, data.Length);
        return BitConverter.ToString(dataHashed, 0, dataHashed.Length).Replace("-", "").ToLower();
    }

    /// <summary>
    /// 查询请求字符串
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="name"></param>
    /// <returns></returns>
    public static T GetQuery<T>(string name)
    {
        return GetQuery<T>(name, default(T));
    }

    /// <summary>
    /// 查询请求字符串
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="name"></param>
    /// <param name="defaultValue"></param>
    /// <returns></returns>
    public static T GetQuery<T>(string name, T defaultValue)
    {
        HttpContext currentContext = HttpContext.Current;
        if (currentContext == null)
            return defaultValue;

        string queryString = currentContext.Request.QueryString[name];
        if (String.IsNullOrEmpty(queryString))
            return defaultValue;

        return (T)Convert.ChangeType(queryString, typeof(T));
    }

    /// <summary>
    /// 分页
    /// </summary>
    /// <param name="pageSize">每页大小</param>
    /// <param name="totalRecordCount">总共的记录数</param>
    /// <returns>分页的HTML</returns>
    public static string Pager(int pageSize, int totalRecordCount)
    {
        string normalLinkCss = "padding:5px; height:11px; line-height:11px; border:#D5D5D5 solid 1px; float:left; margin-left:5px; text-decoration:none";
        string currentLinkCss = "padding:5px; height:11px; line-height:11px; border:#81AEFF solid 1px; background:#2E6AB1; float:left; margin-left:5px; color:#FFFFFF; text-decoration:none";

        int currentPage;
        int maxPageShow = 5;  // 最多显示几页的链接，前后各5个
        // 总共的页数
        int totalPageCount = (int)Math.Ceiling(totalRecordCount * 1.0 / pageSize);

        if (totalPageCount <= 1)
        {
            return String.Empty;
        }
        else
        {
            string pageQuery = HttpContext.Current.Request.QueryString["page"];
            if (!Int32.TryParse(pageQuery, out currentPage))
            {
                currentPage = 1;
            }
            if (currentPage > totalPageCount)
                currentPage = 1;

            StringBuilder sb = new StringBuilder();
            string _path = HttpContext.Current.Request.Path;
            sb.Append("<div>");

            string queryString = HttpContext.Current.Request.QueryString.ToString();
            if (queryString.IndexOf("page=") < 0)
            {
                queryString += "&page=" + currentPage;
            }
            // 替换页数，不影响其他QueryString
            Regex re = new Regex(@"page=\d+", RegexOptions.IgnoreCase);
            string result = re.Replace(queryString, "page={0}");

            // 不是第一页的时候，显示第一页和上一页
            if (currentPage > 1)
            {
                sb.AppendFormat("<span><a style='{2}' href='{0}' title='第一页'>{1}</a></span>", _path + "?" + string.Format(result, 1), "<<", normalLinkCss);
                sb.AppendFormat("<span><a style='{2}' href='{0}' title='上一页'>{1}</a></span>", _path + "?" + string.Format(result, currentPage - 1), "<", normalLinkCss);
            }

            if (currentPage > (maxPageShow + 1))
            {
                sb.AppendFormat("<span><a style='{2}' href='{0}' title='前" + (maxPageShow + 1) + "页'>{1}</a></span>", _path + "?" + string.Format(result, currentPage - (maxPageShow + 1)), "...", normalLinkCss);
            }
            for (int i = currentPage - maxPageShow; i <= currentPage + maxPageShow; i++)
            {
                if (i == currentPage)
                {
                    sb.AppendFormat("<span style='{1}'>{0}</span>", i, currentLinkCss);
                }
                else
                {
                    if (i > 0 & i <= totalPageCount)
                    {
                        sb.AppendFormat("<span><a style='{2}' href='{0}'>{1}</a></span>", _path + "?" + string.Format(result, i), i, normalLinkCss);
                    }
                }
            }
            if (currentPage < (totalPageCount - (maxPageShow)))
            {
                sb.AppendFormat("<span><a style='{2}' href='{0}' title='后" + (maxPageShow + 1) + "页'>{1}</a></span>", _path + "?" + string.Format(result, currentPage + (maxPageShow + 1)), "...", normalLinkCss);

            }
            if (currentPage < totalPageCount)
            {
                sb.AppendFormat("<span><a style='{2}' href='{0}' title='下一页'>{1}</a></span>", _path + "?" + string.Format(result, currentPage + 1), ">", normalLinkCss);
                sb.AppendFormat("<span><a style='{2}' href='{0}' title='最后一页'>{1}</a></span>", _path + "?" + string.Format(result, totalPageCount), ">>", normalLinkCss);
            }
            sb.AppendFormat("<span style='{0}'>共{1}页</span>", currentLinkCss, totalPageCount);
            sb.Append("</div>");
            return sb.ToString();
        }
    }

    /// <summary>
    /// 分页
    /// </summary>
    /// <param name="pageSize">每页大小</param>
    /// <param name="totalRecordCount">总共的记录数</param>
    /// <returns>分页的HTML</returns>
    public static string PagerBootstrap(int pageSize, int totalRecordCount)
    {
        int currentPage;
        int maxPageShow = 5;  // 最多显示几页的链接，前后各5个
        // 总共的页数
        int totalPageCount = (int)Math.Ceiling(totalRecordCount * 1.0 / pageSize);

        if (totalPageCount <= 1)
        {
            return String.Empty;
        }
        else
        {
            string pageQuery = HttpContext.Current.Request.QueryString["page"];
            if (!Int32.TryParse(pageQuery, out currentPage))
            {
                currentPage = 1;
            }
            if (currentPage > totalPageCount)
                currentPage = 1;

            StringBuilder sb = new StringBuilder();
            string _path = HttpContext.Current.Request.Path;
            sb.Append("<div class='pagination'><ul>");

            string queryString = HttpContext.Current.Request.QueryString.ToString();
            if (queryString.IndexOf("page=") < 0)
            {
                queryString += "&page=" + currentPage;
            }
            // 替换页数，不影响其他QueryString
            Regex re = new Regex(@"page=\d+", RegexOptions.IgnoreCase);
            string result = re.Replace(queryString, "page={0}");

            // 不是第一页的时候，显示第一页和上一页
            if (currentPage > 1)
            {
                sb.AppendFormat("<li><a href='{0}' title='第一页'>{1}</a></li>", _path + "?" + string.Format(result, 1), "<<");
                sb.AppendFormat("<li><a href='{0}' title='上一页'>{1}</a></li>", _path + "?" + string.Format(result, currentPage - 1), "<");
            }

            if (currentPage > (maxPageShow + 1))
            {
                sb.AppendFormat("<li><ahref='{0}' title='前" + (maxPageShow + 1) + "页'>{1}</a></li>", _path + "?" + string.Format(result, currentPage - (maxPageShow + 1)), "...");
            }
            for (int i = currentPage - maxPageShow; i <= currentPage + maxPageShow; i++)
            {
                if (i == currentPage)
                {
                    sb.AppendFormat("<li class='disabled'><a href='javascript:void(0)'>{0}</a></li>", i);
                }
                else
                {
                    if (i > 0 & i <= totalPageCount)
                    {
                        sb.AppendFormat("<li><a href='{0}'>{1}</a></li>", _path + "?" + string.Format(result, i), i);
                    }
                }
            }
            if (currentPage < (totalPageCount - (maxPageShow)))
            {
                sb.AppendFormat("<li><a href='{0}' title='后" + (maxPageShow + 1) + "页'>{1}</a></li>", _path + "?" + string.Format(result, currentPage + (maxPageShow + 1)), "...");

            }
            if (currentPage < totalPageCount)
            {
                sb.AppendFormat("<li><a href='{0}' title='下一页'>{1}</a></li>", _path + "?" + string.Format(result, currentPage + 1), ">");
                sb.AppendFormat("<li><a href='{0}' title='最后一页'>{1}</a></li>", _path + "?" + string.Format(result, totalPageCount), ">>");
            }
            sb.AppendFormat("<li class='disabled'>共{0}页</li>", totalPageCount);
            sb.Append("</ul></div>");
            return sb.ToString();
        }
    }

    public static Tuple<double, double> ConvertPositionToBaidu(int type, Tuple<double, double> point)
    {
        try
        {
            using (var client = new WebClient())
            {
                var url = String.Format("http://api.map.baidu.com/ag/coord/convert?x={0}&y={1}&from={2}&to=4&mode=1", point.Item1, point.Item2, type);
                var json = client.DownloadString(url);
                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                var ret = serializer.Deserialize<List<BaiduConvertResultItem>>(json);
                if (ret.Count > 0)
                {
                    var result = ret[0];
                    var x = Encoding.UTF8.GetString(Convert.FromBase64String(result.x));
                    var y = Encoding.UTF8.GetString(Convert.FromBase64String(result.y));
                    return new Tuple<double, double>(Convert.ToDouble(x), Convert.ToDouble(y));
                }
            }
        }
        catch
        {
            return new Tuple<double, double>(0, 0);
        }

        return new Tuple<double, double>(0, 0);
    }

    public static string ConvertPositionToAddress(double lng, double lat)
    {
        try
        {
            using (var client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                var url = String.Format("http://api.map.baidu.com/geocoder?output=xml&key=77dbcea317f28603104f0a9ad32a33b6&location={0},{1}", lat, lng);
                var xml = client.DownloadString(url);
                var doc = XDocument.Parse(xml);
                return doc.Root.Element("result").Element("addressComponent").Element("district").Value;
            }
        }
        catch
        {
            return "";
        }
    }

    public static Tuple<double, double> ConvertAddressToPosition(string address)
    {
        var apiUrl = "http://api.map.baidu.com/geocoder?output=xml&key=77dbcea317f28603104f0a9ad32a33b6&address=";
        var url = apiUrl + HttpUtility.UrlEncode(address);
        var request = WebRequest.Create(url) as HttpWebRequest;
        request.UserAgent = "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/31.0.1650.48 Safari/537.36";
        using (var sr = new StreamReader(request.GetResponse().GetResponseStream()))
        {
            try
            {
                var xml = sr.ReadToEnd();
                var doc = XDocument.Parse(xml);
                var location = doc.Root.Element("result").Element("location");
                var lng = location.Element("lng").Value;
                var lat = location.Element("lat").Value;

                return new Tuple<double, double>(Convert.ToDouble(lng), Convert.ToDouble(lat));
            }
            catch
            {

            }
        }
        return new Tuple<double, double>(0, 0);
    }

    public static T HttpGet<T>(string url, Dictionary<string, object> args)
    {
        var s = from item in args
                select String.Format("{0}={1}", item.Key, HttpUtility.UrlEncode(item.Value.ToString()));
        if (s.Count() > 0)
        {
            url = url + "?" + String.Join("&", s.ToArray());
        }
        HttpWebRequest request = HttpWebRequest.Create(url) as HttpWebRequest;
        request.Method = "GET";
        using (var sr = new StreamReader(request.GetResponse().GetResponseStream()))
        {
            var str = sr.ReadToEnd();
            var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            return serializer.Deserialize<T>(str);
        }
    }

    public static T HttpPost<T>(string url, Dictionary<string, object> args)
    {
        HttpWebRequest request = HttpWebRequest.Create(url) as HttpWebRequest;
        request.Method = "POST";
        using (var sw = new StreamWriter(request.GetRequestStream()))
        {
            var s = from item in args
                    select String.Format("{0}={1}", item.Key, HttpUtility.UrlEncode(item.Value.ToString()));
            sw.Write(String.Join("&", s.ToArray()));
        }
        using (var sr = new StreamReader(request.GetResponse().GetResponseStream()))
        {
            var s = sr.ReadToEnd();
            var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            return serializer.Deserialize<T>(s);
        }
        return default(T);
    }

    public static string HttpPost(string url, string rawContent)
    {
        HttpWebRequest request = HttpWebRequest.Create(url) as HttpWebRequest;
        request.Method = "POST";
        using (var sw = new StreamWriter(request.GetRequestStream()))
        {
            sw.Write(rawContent);
        }
        using (var sr = new StreamReader(request.GetResponse().GetResponseStream()))
        {
            var s = sr.ReadToEnd();
            return s;
        }
    }

    public static string Base64Decode(string sData)
    {
        string sResult = "";
        try
        {
            byte[] outputb = Convert.FromBase64String(sData);
            sResult = System.Text.Encoding.Default.GetString(outputb);
        }
        catch
        {
            sResult = "";
        }
        return sResult;
    }

    public static string Base64Encode(string sData)
    {
        try
        {
            byte[] bytes = System.Text.Encoding.Default.GetBytes(sData);
            return Convert.ToBase64String(bytes);
        }
        catch
        {
            return "";
        }
    }

    public static string ClearHtml(string html)
    {
        if (String.IsNullOrEmpty(html))
        {
            return "";
        }
        return Regex.Replace(html, "(<([^>]+)>)", "");
    }

    public static string ClearUbb(string html)
    {
        if (String.IsNullOrEmpty(html))
        {
            return "";
        }
        return Regex.Replace(html, @"(\[([^\]]+)\])", "");
    }

    public static string Base64DecodeForUser(string sData)
    {
        string sResult = "";
        try
        {
            sData = sData.Replace("-", "+").Replace("_", "/");
            byte[] outputb = Convert.FromBase64String(sData);
            sResult = System.Text.Encoding.UTF8.GetString(outputb);
        }
        catch
        {
            sResult = "";
        }
        return sResult;
    }

    public static string Base64EncodeForUser(string sData)
    {
        try
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(sData);
            return Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "-");
        }
        catch
        {
            return "";
        }
    }

    //public static string GetAccessToken(string publicOpenId, string appId, string appSecret)
    //{
    //using (var db = new DB.WeixinAPIDataContext())
    //{
    //    var account = db.PublicAccountAccessToken.FirstOrDefault(i => i.PublicOpenId == publicOpenId);
    //    if (account != null && account.ExpireDate > DateTime.Now && !String.IsNullOrEmpty(account.AccessToken))
    //    {
    //        return account.AccessToken;

    //    }
    //    else
    //    {
    //        if (account == null)
    //        {
    //            account = new DB.PublicAccountAccessToken()
    //            {
    //                UpdateDate = DateTime.Now,
    //                AccessToken = "",
    //                ExpireDate = DateTime.Now,
    //                PublicOpenId = publicOpenId
    //            };
    //            db.PublicAccountAccessToken.InsertOnSubmit(account);
    //        }

    //        var url = String.Format("https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={0}&secret={1}", appId, appSecret);
    //        var accessTokenEntity = HttpGet<WeixinAccessTokenEntity>(url, new Dictionary<string, object>());
    //        if (!String.IsNullOrEmpty(accessTokenEntity.access_token))
    //        {
    //            account.AccessToken = accessTokenEntity.access_token;
    //            account.ExpireDate = DateTime.Now.AddSeconds(accessTokenEntity.expires_in - 60);
    //            account.UpdateDate = DateTime.Now;
    //            db.SubmitChanges();
    //            return account.AccessToken;
    //        }
    //    }
    //}
    //return "";
    //}

    //public static WeixinUserInfo GetWeixinUserInfo(string publicOpenId, string openId)
    //{
    //    var token = GetAccessToken(publicOpenId, PublicAccountConfig.NingboLifeAppId, PublicAccountConfig.NingboLifeAppSecret);
    //    if (String.IsNullOrEmpty(token))
    //        return null;

    //    var url = String.Format("https://api.weixin.qq.com/cgi-bin/user/info?access_token={0}&openid={1}&lang=zh_CN", token, openId);
    //    var info = HttpGet<WeixinUserInfo>(url, new Dictionary<string, object>());
    //    return info;
    //}

    //public static void SendMessageToUser(string publicOpenId, string openId, string message)
    //{
    //    var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
    //    var json = serializer.Serialize(new WeixinMessage()
    //        {
    //            msgtype = "text",
    //            text = new WeixinMessageContent() { content = message },
    //            touser = openId
    //        });
    //    var url = String.Format("https://api.weixin.qq.com/cgi-bin/message/custom/send?access_token={0}", GetAccessToken(publicOpenId, PublicAccountConfig.NingboLifeAppId, PublicAccountConfig.NingboLifeAppSecret));
    //    var ret = HttpPost(url, json);
    //    LogInfo("发送消息：" + ret);
    //}
}

public class BaiduConvertResultItem
{
    public int error { get; set; }

    public string x { get; set; }

    public string y { get; set; }
}

public class WeixinMessage
{
    public string touser { get; set; }

    public string msgtype { get; set; }

    public WeixinMessageContent text { get; set; }
}

public class WeixinMessageContent
{
    public string content { get; set; }
}
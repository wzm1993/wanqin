using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Linq;

namespace CommonLib
{
    /// <summary>
    /// ASP.NET辅助类
    /// </summary>
    public static class WebHelper
    {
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
        /// 获取当前登录用户名
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentUser()
        {
            HttpContext currentContext = HttpContext.Current;
            if (currentContext != null && currentContext.User != null && currentContext.User.Identity != null && currentContext.User.Identity.IsAuthenticated)
            {
                return currentContext.User.Identity.Name.Trim();
            }
            return String.Empty;
        }

        /// <summary>
        /// 序列化成JSON字符串
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string ConvertToJson(object obj)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Serialize(obj);
        }

        /// <summary>
        /// 反序列化JSON字符串
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonString"></param>
        /// </summary>
        /// <returns></returns>
        public static T ConvertFromJson<T>(string jsonString)
            where T : class, new()
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Deserialize<T>(jsonString);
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

        public static string PagerKq(int pageSize, int totalRecordCount)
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
                sb.Append("<div class='kq-pager'>");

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
                    sb.AppendFormat("<a href='{0}' title='第一页'>{1}</a>\r\n", _path + "?" + string.Format(result, 1), "首页");
                    sb.AppendFormat("<a href='{0}' title='上一页'>{1}</a>\r\n", _path + "?" + string.Format(result, currentPage - 1), "上一页");
                }

                if (currentPage > (maxPageShow + 1))
                {
                    sb.AppendFormat("<a href='{0}' title='前" + (maxPageShow + 1) + "页'>{1}</a>\r\n", _path + "?" + string.Format(result, currentPage - (maxPageShow + 1)), "...");
                }
                for (int i = currentPage - maxPageShow; i <= currentPage + maxPageShow; i++)
                {
                    if (i == currentPage)
                    {
                        sb.AppendFormat("<a href='#' class='selected'>{0}</a>\r\n", i);
                    }
                    else
                    {
                        if (i > 0 & i <= totalPageCount)
                        {
                            sb.AppendFormat("<a href='{0}'>{1}</a>\r\n", _path + "?" + string.Format(result, i), i);
                        }
                    }
                }
                if (currentPage < (totalPageCount - (maxPageShow)))
                {
                    sb.AppendFormat("<a href='{0}' title='后" + (maxPageShow + 1) + "页'>{1}</a>\r\n", _path + "?" + string.Format(result, currentPage + (maxPageShow + 1)), "...");

                }
                if (currentPage < totalPageCount)
                {
                    sb.AppendFormat("<a href='{0}' title='下一页'>{1}</a>\r\n", _path + "?" + string.Format(result, currentPage + 1), "下一页");
                    sb.AppendFormat("<a href='{0}' title='最后一页'>{1}</a>\r\n", _path + "?" + string.Format(result, totalPageCount), "尾页");
                }
                //sb.AppendFormat("<li class='disabled'>共{0}页</li>", totalPageCount);
                sb.Append("</div>");
                return sb.ToString();
            }
        }

        public static string PagerPublicSentiment(int pageSize, int totalRecordCount)
        {
            int currentPage;
            int maxPageShow = 3;  // 最多显示几页的链接，前后各5个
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
                sb.Append("<div style=\"width: 100%; height: 36px; margin-top: 20px;\"><div class='pclady_page'>");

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
                    sb.AppendFormat("<a href='{0}' title='第一页'>{1}</a>\r\n", _path + "?" + string.Format(result, 1), "首页");
                    sb.AppendFormat("<a href='{0}' title='上一页'>{1}</a>\r\n", _path + "?" + string.Format(result, currentPage - 1), "上一页");
                }

                if (currentPage > (maxPageShow + 1))
                {
                    sb.AppendFormat("<a href='{0}' title='前" + (maxPageShow + 1) + "页'>{1}</a>\r\n", _path + "?" + string.Format(result, currentPage - (maxPageShow + 1)), "...");
                }
                for (int i = currentPage - maxPageShow; i <= currentPage + maxPageShow; i++)
                {
                    if (i == currentPage)
                    {
                        sb.AppendFormat("<span>{0}</span>\r\n", i);
                    }
                    else
                    {
                        if (i > 0 & i <= totalPageCount)
                        {
                            sb.AppendFormat("<a href='{0}'>{1}</a>\r\n", _path + "?" + string.Format(result, i), i);
                        }
                    }
                }
                if (currentPage < (totalPageCount - (maxPageShow)))
                {
                    sb.AppendFormat("<a href='{0}' title='后" + (maxPageShow + 1) + "页'>{1}</a>\r\n", _path + "?" + string.Format(result, currentPage + (maxPageShow + 1)), "...");

                }
                if (currentPage < totalPageCount)
                {
                    sb.AppendFormat("<a href='{0}' title='下一页'>{1}</a>\r\n", _path + "?" + string.Format(result, currentPage + 1), "下一页");
                    sb.AppendFormat("<a href='{0}' title='最后一页'>{1}</a>\r\n", _path + "?" + string.Format(result, totalPageCount), "尾页");
                }
                //sb.AppendFormat("<li class='disabled'>共{0}页</li>", totalPageCount);
                sb.Append("</div></div>");
                return sb.ToString();
            }
        }

        public static string PageHilam(int pageSize, int totalRecordCount)
        {
            int currentPage;
            int maxPageShow = 3;  // 最多显示几页的链接，前后各5个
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
                sb.Append("<div style=\" float: right;\"><div class='pageZone' id='pageZone'>");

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
                    sb.AppendFormat("<span title='转到首页' class='prev number'><a href='{0}'>{1}</a></span>\r\n", _path + "?" + string.Format(result, 1), "首页");
                    sb.AppendFormat("<span title='转到上一页' class='prev number'><a href='{0}'>{1}</a></span>\r\n", _path + "?" + string.Format(result, currentPage - 1), "上一页");
                }

                if (currentPage > (maxPageShow + 1))
                {
                    sb.AppendFormat("<span title='转到前" + (maxPageShow + 1) + "页' class='number'><a href='{0}'>{1}</a></span>\r\n", _path + "?" + string.Format(result, currentPage - (maxPageShow + 1)), "...");
                }
                for (int i = currentPage - maxPageShow; i <= currentPage + maxPageShow; i++)
                {
                    if (i == currentPage)
                    {
                        sb.AppendFormat("<span title='您正在浏本页' class='isNow number'>{0}</span>\r\n", i);
                    }
                    else
                    {
                        if (i > 0 & i <= totalPageCount)
                        {
                            sb.AppendFormat("<span title='第{0}页' class='number'><a href='{1}'>{2}</a></span>\r\n", i, _path + "?" + string.Format(result, i), i);
                        }
                    }
                }
                if (currentPage < (totalPageCount - (maxPageShow)))
                {
                    sb.AppendFormat("<span title='转到后" + (maxPageShow + 1) + "页' class='number'><a href='{0}'>{1}</a></span>\r\n", _path + "?" + string.Format(result, currentPage + (maxPageShow + 1)), "...");

                }
                if (currentPage < totalPageCount)
                {
                    sb.AppendFormat("<span title='转到下一页' class='next number'><a href='{0}'>{1}</a></span>\r\n", _path + "?" + string.Format(result, currentPage + 1), "下一页");
                    sb.AppendFormat("<span title='转到最后一页' class='prev number'><a href='{0}' title='最后一页'>{1}</a></span>\r\n", _path + "?" + string.Format(result, totalPageCount), "尾页");
                }
                //sb.AppendFormat("<li class='disabled'>共{0}页</li>", totalPageCount);
                sb.Append("</div></div>");
                return sb.ToString();
            }
        }

        public static List<string> GetImages(string message)
        {
            if (String.IsNullOrEmpty(message))
            {
                return new System.Collections.Generic.List<string>();
            }
            var result = new List<string>();
            Regex regImg = new Regex(@"<img\b[^<>]*?\bsrc[\s\t\r\n]*=[\s\t\r\n]*[""']?[\s\t\r\n]*(?<imgUrl>[^\s\t\r\n""'<>]*)[^<>]*?/?[\s\t\r\n]*>", RegexOptions.IgnoreCase);

            // 搜索匹配的字符串   
            MatchCollection matches = regImg.Matches(message);

            // 取得匹配项列表   
            foreach (Match match in matches)
                result.Add(match.Groups["imgUrl"].Value);
            return result.Where(i => !i.Contains("emote")).ToList();
        }
    }
}

namespace System.Web.UI.WebControls
{
    public static class WebControlsExt
    {
        public static string SaveAsUpload(this FileUpload uploader)
        {
            if (uploader == null || !uploader.HasFile)
            {
                return String.Empty;
            }

            return uploader.PostedFile.SaveAsUpload();
        }
    }
}

namespace System.Web
{
    public static class HttpPostedFileExt
    {
        public static string SaveAsUpload(this HttpPostedFile file)
        {
            if (file == null || file.ContentLength == 0)
            {
                return String.Empty;
            }

            var origFileName = file.FileName;
            var origFileExt = Path.GetExtension(origFileName);
            var newFileName = Guid.NewGuid() + origFileExt;
            var newFileFolder = String.Format("uploads/{0}/{1}/{2}/", DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day);
            var newFileFolderPath = HttpContext.Current.Server.MapPath("~/" + newFileFolder);
            try
            {
                if (!Directory.Exists(newFileFolderPath))
                {
                    Directory.CreateDirectory(newFileFolderPath);
                }
                var newFilePath = newFileFolderPath + newFileName;
                file.SaveAs(newFilePath);

                return newFileFolder + newFileName;
            }
            catch
            {
                return String.Empty;
            }
        }
    }
}
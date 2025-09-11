using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for LinqExt
/// </summary>
namespace System.Linq
{
    /// <summary>
    /// 集合扩展，For Linq
    /// </summary>
    public static class EnumerableExt
    {
        /// <summary>
        /// 遍历
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <param name="source"></param>
        /// <param name="action"></param>
        public static void ForEach<TSource>(this IEnumerable<TSource> source, Action<TSource> action)
        {
            if (source == null)
                throw new ArgumentNullException("source");
            if (action == null)
                throw new ArgumentNullException("action");

            foreach (TSource item in source)
            {
                action(item);
            }
        }


        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            HashSet<TKey> seenKeys = new HashSet<TKey>();
            foreach (TSource element in source)
            {
                if (seenKeys.Add(keySelector(element)))
                {
                    yield return element;
                }
            }
        }
    }

    /// <summary>
    /// 对象扩展
    /// </summary>
    public static class ObjectExt
    {
        #region 整型

        public static int ToInt(this object obj)
        {
            if (obj == null)
                return 0;
            if (obj == DBNull.Value)
                return 0;

            try
            {
                return Convert.ToInt32(obj);
            }
            catch
            {
            }
            return 0;
        }

        public static int? ToInt(this object obj, bool nullable)
        {
            if (obj == null)
                return nullable ? (int?)null : 0;
            if (obj == DBNull.Value)
                return nullable ? (int?)null : 0;

            try
            {
                return Convert.ToInt32(obj);
            }
            catch
            {
            }
            return nullable ? (int?)null : 0;
        }

        #endregion

        #region 浮点

        public static double ToDouble(this object obj)
        {
            if (obj == null)
                return 0.0;
            if (obj == DBNull.Value)
                return 0.0;

            try
            {
                return Convert.ToDouble(obj);
            }
            catch
            {
            }
            return 0.0;
        }

        public static double? ToDouble(this object obj, bool nullable)
        {
            if (obj == null)
                return nullable ? (double?)null : 0.0;
            if (obj == DBNull.Value)
                return nullable ? (double?)null : 0.0;

            try
            {
                return Convert.ToDouble(obj);
            }
            catch
            {
            }
            return nullable ? (double?)null : 0.0;
        }

        #endregion

        #region 日期

        public static DateTime ToDateTime(this object obj)
        {
            if (obj == null)
                return default(DateTime);
            if (obj == DBNull.Value)
                return default(DateTime);

            try
            {
                return Convert.ToDateTime(obj);
            }
            catch
            {
            }
            return default(DateTime);
        }

        public static DateTime ToDateTime(this object obj, DateTime defaultDate)
        {
            if (obj == null)
                return defaultDate;
            if (obj == DBNull.Value)
                return defaultDate;

            try
            {
                return Convert.ToDateTime(obj);
            }
            catch
            {
            }
            return defaultDate;
        }

        public static DateTime? ToDateTime(this object obj, bool nullable)
        {
            if (obj == null)
                return nullable ? (DateTime?)null : default(DateTime);
            if (obj == DBNull.Value)
                return nullable ? (DateTime?)null : default(DateTime);

            try
            {
                return Convert.ToDateTime(obj);
            }
            catch
            {
            }
            return nullable ? (DateTime?)null : default(DateTime);
        }

        #endregion

        public static byte[] ToData(this string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }
    }

    public static class StringExt
    {
        public static string Cut(this string str, int length)
        {
            if (str.Length >= length)
                return str.Substring(0, length) + "...";
            return str;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Collections.Generic;

public class Page_Base : System.Web.UI.Page
{
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
    }

    /// <summary>
    /// 向页面输出内容
    /// </summary> 
    protected void ResponseWriteJson(Object jsonObject)
    {
        JavaScriptSerializer serializer = new JavaScriptSerializer();
        serializer.MaxJsonLength = Int32.MaxValue;
        System.Web.HttpContext.Current.Response.Clear();
        System.Web.HttpContext.Current.Response.ContentType = "application/json";
        System.Web.HttpContext.Current.Response.Expires = 0;
        System.Web.HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        System.Web.HttpContext.Current.Response.Write(serializer.Serialize(jsonObject));
        System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
    }
    


    public static string sqlPage(int currentPage, int pageSize, string tabelName, string tableby, string returnColumn, string sqlwhere)//分页查询
    {
        if (returnColumn == "")
        {
            returnColumn = "*";
        }
        string sql = "select top (select " + pageSize + ") * from(select row_number() over (order by " + tableby + ") as rownumber, " + returnColumn + " from " + tabelName + " " + sqlwhere + ") temp_row where rownumber > (" + currentPage + " - 1) * " + pageSize + ";";
        return sql;
    }

    public static string sqlWhereLike(Dictionary<string, string> str, string field)
    {
        string sqlwhere = "";
        if (str.ContainsKey(field))
        {
            string fields = "";
            str.TryGetValue(field, out fields);

            sqlwhere += " and " + field + " like '%" + fields + "%'";
        }
        return sqlwhere;
    }

    public static string sqlWhereEqual(Dictionary<string, string> str, string field)
    {
        string sqlwhere = "";
        if (str.ContainsKey(field))
        {
            string fields = "";
            str.TryGetValue(field, out fields);

            sqlwhere += " and " + field + " = '" + fields + "'";
        }
        return sqlwhere;
    }

    public static int Addbysqlgetid(string sql)//返回插入ID
    {
        int count = 0;
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return count;
    }
    public static int Addbysqlgetid3(string sql)//返回插入ID
    {
        int count = 0;
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr2"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return count;
    }
    public static object Addbysqlgetid2(string sql)//返回插入ID
    {
        object count ;
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr2"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                count = cmd.ExecuteScalar();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return count;
    }
    public static int Deletebysqlgetcount(string sql)//返回删除行
    {
        int count = 0;
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                count = cmd.ExecuteNonQuery();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return count;
    }

    public static int Updatebysqlgetcount(string sql)//返回修改行数
    {
        int count = 0;
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                count = cmd.ExecuteNonQuery();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return count;
    }
    public static int Updatebysqlgetcount2(string sql)//返回修改行数
    {
        int count = 0;
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr2"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                count = cmd.ExecuteNonQuery();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return count;
    }

    public static DataTable Gettablebysql(string sql)//返回查询table
    {
        DataTable Dt = new DataTable();
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                SqlDataReader sdr = cmd.ExecuteReader();
                Dt.Load(sdr);
                sdr.Close();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return Dt;
    }
    public static DataTable Gettablebysql2(string sql)//返回查询table
    {
        DataTable Dt = new DataTable();
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr2"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                SqlDataReader sdr = cmd.ExecuteReader();
                Dt.Load(sdr);
                sdr.Close();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return Dt;
    }
    public static DataTable Gettablebysql3(string sql)//返回查询table
    {
        DataTable Dt = new DataTable();
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr3"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                SqlDataReader sdr = cmd.ExecuteReader();
                Dt.Load(sdr);
                sdr.Close();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return Dt;
    }
    public static DataTable Gettablebysql4(string sql)//返回查询table
    {
        DataTable Dt = new DataTable();
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["test"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                SqlDataReader sdr = cmd.ExecuteReader();
                Dt.Load(sdr);
                sdr.Close();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return Dt;
    }
    public static Object Getobjectbysql(string sql)//返回查询boject,第一行，第一列
    {
        Object obj = new Object();
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                obj = cmd.ExecuteScalar();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return obj;
    }
    public static Object Getobjectbysql2(string sql)//返回查询boject,第一行，第一列
    {
        Object obj = new Object();
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnStr2"].ToString()))
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                obj = cmd.ExecuteScalar();
            }
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        return obj;
    }
    public static void sqlBulkCopy(DataTable dt, string dtname)//整表插入
    {
        SqlBulkCopy sqlbulkcopysim = new SqlBulkCopy(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString(), SqlBulkCopyOptions.UseInternalTransaction);
        sqlbulkcopysim.DestinationTableName = dtname;//表名
        sqlbulkcopysim.WriteToServer(dt);
        sqlbulkcopysim.Close();
    }

    public static DataTable getOnePageTable(DataTable dtAll, int pageNo, int pageSize)
    {
        var totalCount = dtAll.Rows.Count;
        var totalPage = getTotalPage(totalCount, pageSize);
        var currentPage = pageNo;
        currentPage = (currentPage > totalPage ? totalPage : currentPage);//如果PageNo过大，则较正PageNo=PageCount
        currentPage = (currentPage <= 0 ? 1 : currentPage);//如果PageNo<=0，则改为首页
                                                           //----克隆表结构到新表
        var onePageTable = dtAll.Clone();
        //----取出1页数据到新表
        var rowBegin = (currentPage - 1) * pageSize;
        var rowEnd = currentPage * pageSize;
        rowEnd = (rowEnd > totalCount ? totalCount : rowEnd);
        for (var i = rowBegin; i <= rowEnd - 1; i++)
        {
            var newRow = onePageTable.NewRow();
            var oldRow = dtAll.Rows[i];
            foreach (DataColumn column in dtAll.Columns)
            {
                newRow[column.ColumnName] = oldRow[column.ColumnName];
            }
            onePageTable.Rows.Add(newRow);
        }
        return onePageTable;
    }
    public static int getTotalPage(int totalCount, int pageSize)
    {
        var totalPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
        return totalPage;
    }
    
}
using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Collections.Generic;

namespace LiQinKB.DAL
{
    public class DBhelp
    {

        public static string sqlPage(int currentPage, int pageSize, string tabelName, string tableby, string returnColumn, string sqlwhere)//分页查询
        {
            if (returnColumn == "")
            {
                returnColumn = "*";
            }
            string sql = "select top (select " + pageSize + ") * from(select row_number() over (order by " + tableby + ") as rownumber, " + returnColumn + " from " + tabelName + " " + sqlwhere + ") temp_row where rownumber > (" + currentPage + " - 1) * " + pageSize + ";";
            return sql;
        }

        public static string sqlWhereLike(Dictionary<string, string> str,string field) {
            string sqlwhere = "";
            if (str.ContainsKey(field))
            {
                string fields = "";
                str.TryGetValue(field, out fields);

                sqlwhere += " and "+ field + " like '%" + fields + "%'";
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

        public static void sqlBulkCopy(DataTable dt, string dtname)//整表插入
        {
            SqlBulkCopy sqlbulkcopysim = new SqlBulkCopy(ConfigurationManager.ConnectionStrings["sqlConnStr"].ToString(), SqlBulkCopyOptions.UseInternalTransaction);
            sqlbulkcopysim.DestinationTableName = dtname;//表名
            sqlbulkcopysim.WriteToServer(dt);
            sqlbulkcopysim.Close();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace Two_Three_Layer
{
    public class ConnectionClass
    {
        SqlConnection con;
        SqlCommand cmd;
        public ConnectionClass()
        {
            con = new SqlConnection(@" server=DESKTOP-0LRUIAJ\SQLEXPRESS02;database=Two_Three_LayerDB;Integrated security=true");

        }
        public int Fun_exenonquery(string sqlquery) //insert, delete, update
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();

            }


            cmd = new SqlCommand(sqlquery, con);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            return i;
        }
        public string Fun_exescalar(string sqlquery) //scalar functions
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();

            }
            cmd = new SqlCommand(sqlquery, con);
            con.Open();
            String s = cmd.ExecuteScalar().ToString();
            con.Close();
            return s;
        }
        public SqlDataReader Fun_exeReader(string sqlquery) //select
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();

            }
            cmd = new SqlCommand(sqlquery, con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            return dr;


        }
        public DataSet Fun_exeAdapter(string sqlquery) //select
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();

            }
            SqlDataAdapter da = new SqlDataAdapter(sqlquery, con); //da= values
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataTable Fun_exedataTable(string sqlquery) //select
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();

            }
            SqlDataAdapter da = new SqlDataAdapter(sqlquery, con); //da= values
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }





    }
using Alfatah_Mart_Portal.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace TMS_NEW.Models
{
    public class DbHelper
    {
        //private readonly string _connectionString;
        //private readonly string _connectionStringTest;
       // public static string _connectionString { get; set; }
        public static string _connectionStringpharmacy { get; set; }
        //private SqlConnection con;
        //private SqlCommand cmd;
        //private SqlDataAdapter adp;

        public DbHelper()
        {
          //  _connectionString = ConfigurationManager.AppSettings["connString"];
            _connectionStringpharmacy = ConfigurationManager.AppSettings["connStringpharmacy"];

        }

        //public static SqlConnection GetConnection()
        //{
        //    return new SqlConnection(_connectionString);
        //}

        public static SqlConnection GetConnectionPharmacy()
        {
            return new SqlConnection(_connectionStringpharmacy);
        }






        public DbActionResult SaveChanges(string Query, CommandType Type, SqlParameter[] parameter)
        {
            var message = 0;
            var dbar = new DbActionResult();
            try
            {
                SqlConnection con = GetConnectionPharmacy();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = Type;
                    cmd.CommandText = Query;
                    cmd.Parameters.AddRange(parameter);
                    con.Open();
                    message = cmd.ExecuteNonQuery();
                    con.Close();
                }
                dbar.Action = true;
                dbar.Message = message.ToString();
                return dbar;
            }
            catch (Exception ex)
            {
                dbar.Action = false;
                dbar.ErrorMessage = ex.Message;
                return dbar;
            }
        }
        public DbActionResult SaveChangesWithoutPara(string Query, CommandType Type)
        {
            var message = 0;
            var dbar = new DbActionResult();
            try
            {
                SqlConnection con = GetConnectionPharmacy();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = Type;
                    cmd.CommandText = Query;
                    con.Open();
                    message = cmd.ExecuteNonQuery();
                    con.Close();
                }
                dbar.Action = true;
                dbar.Message = message.ToString();
                return dbar;
            }
            catch (Exception ex)
            {
                dbar.Action = false;
                dbar.ErrorMessage = ex.Message;
                return dbar;
            }
        }


        public DbActionResult SaveChangeswithTransaction(string Query, CommandType Type, SqlParameter[] parameter)
        {
            var dbar = new DbActionResult();
            SqlTransaction trans = null;
            try
            {
                SqlConnection con = GetConnectionPharmacy();
                trans = con.BeginTransaction();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = Type;
                    cmd.Transaction = trans;
                    cmd.CommandText = Query;
                    cmd.Parameters.AddRange(parameter);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                dbar.Action = true;
                trans.Commit();
                return dbar;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                dbar.Action = false;
                dbar.ErrorMessage = ex.Message;
                return dbar;
            }
        }
        public DataTable ExececuteQuery(string sPName, CommandType type)
        {
            DataTable dt = new DataTable();
            SqlConnection con = GetConnectionPharmacy();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            cmd.Connection = con;
            cmd.CommandType = type;
            cmd.CommandText = sPName;
            con.Open();
            adp.Fill(dt);
            con.Close();

            return dt;
        }
        public DataTable BindGrid(string Query, CommandType Type, SqlParameter[] parameter)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlConnection con = GetConnectionPharmacy();
                SqlCommand cmd = new SqlCommand();
                SqlDataAdapter adp = new SqlDataAdapter(cmd);

                cmd.Connection = con;
                cmd.CommandType = Type;
                cmd.CommandText = Query;
                cmd.Parameters.AddRange(parameter);
                con.Open();
                adp.Fill(ds);
                con.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds.Tables[0];
        }

        public bool getDataProcedureDatatable(SqlCommand cmd, DataTable dt) //all data from a dataset
        {

            SqlConnection con = GetConnectionPharmacy();
            cmd.Connection = con;
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            con.Open();
            adp.Fill(dt);
            con.Close();
            return true;
        }
        public DataSet ExecuteDataset(string Query, CommandType Type, SqlParameter[] parameter)
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = null;
            SqlDataAdapter adp = null;

            try
            {
                SqlConnection con = GetConnectionPharmacy();
                cmd = new SqlCommand();
                adp = new SqlDataAdapter(cmd);

                cmd.Connection = con;
                cmd.CommandType = Type;
                cmd.CommandText = Query;
                cmd.Parameters.AddRange(parameter);
                con.Open();
                adp.Fill(ds);
                con.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                adp.Dispose();
                cmd.Dispose();
            }
            return ds;
        }

        public DbActionResult GetColumn(string Query, CommandType Type, SqlParameter[] parameter)
        {
            var dbar = new DbActionResult();
            try
            {
                SqlConnection con = GetConnectionPharmacy();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = Type;
                    cmd.CommandText = Query;
                    cmd.Parameters.AddRange(parameter);
                    con.Open();
                    dbar.Value = cmd.ExecuteScalar();
                    con.Close();
                }
                dbar.Action = true;
            }
            catch (Exception ex)
            {
                dbar.ErrorMessage = ex.Message;
            }
            return dbar;
        }

        public int Duplicate(string Query, CommandType Type, SqlParameter[] parameter)
        {
            int count = 0;
            try
            {
                SqlConnection con = GetConnectionPharmacy();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = Type;
                    cmd.CommandText = Query;
                    cmd.Parameters.AddRange(parameter);
                    con.Open();
                    count = int.Parse(cmd.ExecuteScalar().ToString());
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return count;
        }
        public DbActionResult SaveReturnValue(string Query, CommandType Type, SqlParameter[] parameter)
        {
            var dbar = new DbActionResult();
            SqlTransaction trans = null;
            try
            {
                SqlConnection con = GetConnectionPharmacy();
                con.Open();
                trans = con.BeginTransaction();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = Type;
                    cmd.Transaction = trans;
                    cmd.CommandText = Query;
                    cmd.Parameters.AddRange(parameter);

                    dbar.Value = cmd.ExecuteScalar();


                }
                dbar.Action = true;
                trans.Commit();
                con.Close();
                dbar.Message = "Record Saved Successfully !";
                return dbar;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                dbar.Action = false;
                dbar.ErrorMessage = ex.Message;
                return dbar;
            }

        }
        public void UpdateChanges(string Query, CommandType Type, SqlParameter[] parameter)
        {
            try
            {
                SqlConnection con = GetConnectionPharmacy();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = Type;
                    cmd.CommandText = Query;
                    cmd.Parameters.AddRange(parameter);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }





        public DataTable ExecQueryReturnTable(string Query, CommandType type)
        {
            DataTable dt = new DataTable();
            SqlConnection con = GetConnectionPharmacy();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            cmd.Connection = con;
            cmd.CommandType = type;
            cmd.CommandText = Query;
            con.Open();
            da.Fill(dt);
            con.Close();

            return dt;
        }
        public DataSet ExecQueryReturnDataset(string Query, CommandType type)
        {
            DataSet ds = new DataSet();
            SqlConnection con = GetConnectionPharmacy();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            cmd.Connection = con;
            cmd.CommandType = type;
            cmd.CommandText = Query;
            con.Open();
            da.Fill(ds);
            con.Close();

            return ds;
        }


        public static DbActionResult SaveChangesTransaction(string query, CommandType type, SqlParameter[] parameter, SqlConnection con = null, SqlTransaction trans = null)

        {
            var dbar = new DbActionResult();

            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.Transaction = trans;
                    cmd.CommandType = type;
                    cmd.CommandText = query;
                    cmd.Parameters.AddRange(parameter);

                    dbar.Value = cmd.ExecuteScalar();
                }

                dbar.Action = true;
                dbar.Message = "Record Saved Successfully !";

                return dbar;
            }
            catch (Exception ex)
            {
                dbar.Action = false;
                dbar.ErrorMessage = ex.Message;
                return dbar;
            }
        }

        public DataTable ExecQueryReturnTablePharmacy(string Query, CommandType type)
        {
            DataTable dt = new DataTable();
            SqlConnection con = GetConnectionPharmacy();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            cmd.Connection = con;
            cmd.CommandType = type;
            cmd.CommandText = Query;
            con.Open();
            da.Fill(dt);
            con.Close();

            return dt;
        }
        public DbActionResult SaveChangesWithoutParaPharmacy(string Query, CommandType Type)
        {
            var message = 0;
            var dbar = new DbActionResult();
            try
            {
                SqlConnection con = GetConnectionPharmacy();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = Type;
                    cmd.CommandText = Query;
                    con.Open();
                    message = cmd.ExecuteNonQuery();
                    con.Close();
                }
                dbar.Action = true;
                dbar.Message = message.ToString();
                return dbar;
            }
            catch (Exception ex)
            {
                dbar.Action = false;
                dbar.ErrorMessage = ex.Message;
                return dbar;
            }
        }
    }
}
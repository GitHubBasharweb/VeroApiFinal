using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
/// <summary>
/// Summary description for Common
/// </summary>
/// 

namespace PFUCommonCLass
{
    public class Common
    {
        public Common()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        public static DataTable GetDataTableModify(string NameCommand)
        {

            // SqlConnection objConn = null;

            SqlDataAdapter objAdapter = null;
            DataTable ds = null;
            try
            {
                SqlConnection objConn = new SqlConnection(ConfigurationManager.ConnectionStrings["CARCENTERConnectionString"].ConnectionString);
                objAdapter = new SqlDataAdapter(NameCommand, objConn);
                //  objAdapter.SelectCommand.Parameters.AddWithValue("@strOrganization", Fld_Faculty_Id);
                objAdapter.SelectCommand.CommandType = CommandType.Text;
                ds = new DataTable();
                objAdapter.Fill(ds);
            }
            catch
            {
                return null;
            }
            return ds;

        }

        public static DataTable GetDate1( string store)
        {

            // SqlConnection objConn = null;

            SqlDataAdapter objAdapter = null;
            DataTable ds = null;
            try
            {
                SqlConnection objConn = new SqlConnection(ConfigurationManager.ConnectionStrings["CARCENTERConnectionString"].ConnectionString);
                objAdapter = new SqlDataAdapter(store, objConn);
             //   objAdapter.SelectCommand.Parameters.AddWithValue("@Fld_Date", Fld_Date);
                objAdapter.SelectCommand.CommandType = CommandType.StoredProcedure ;
                ds = new DataTable();
                objAdapter.Fill(ds);
            }
            catch
            {
                return null;
            }
            return ds;

        }


        public static DataTable GetDate2(string store)
        {

            // SqlConnection objConn = null;

            SqlDataAdapter objAdapter = null;
            DataTable ds = null;
            try
            {
                SqlConnection objConn = new SqlConnection(ConfigurationManager.ConnectionStrings["CARCENTERConnectionString"].ConnectionString);
                objAdapter = new SqlDataAdapter(store, objConn);
                //   objAdapter.SelectCommand.Parameters.AddWithValue("@Fld_Date", Fld_Date);
                objAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                ds = new DataTable();
                objAdapter.Fill(ds);
            }
            catch
            {
                return null;
            }
            return ds;

        }
     
    }
}
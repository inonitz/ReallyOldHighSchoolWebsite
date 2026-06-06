using System;
using System.Configuration;
using System.Data.SqlClient;


namespace WebsiteAndShit.src.server_side
{
    public static class AgentReturnCode
    {
        const byte AgentDefaultNull  = 0xFF;
        const byte AgentDoesntExist  = 0xFE;
        const byte AgentInvalidData  = 0xFD;
        const byte AgentInvalidField = 0xFC;
        const byte AgentSuccessCode  = 0x00;
    }


    public class Agent
    {
        public String uname;
        public String pwd;
        public byte lvl;

        public Agent(String Username, String Password, byte AccessLevel)
        {
            uname = Username;
            pwd = Password;
            lvl = AccessLevel;
        }

        public Agent()
        {
            uname = "";
            pwd   = "";
            lvl   = 0xFF;
        }

        public static bool operator ==(Agent a, Agent b) {
            return a.uname == b.uname && a.pwd == b.pwd && a.lvl == b.lvl;
        }   
        public static bool operator !=(Agent a, Agent b) {
            return a.uname != b.uname || a.pwd != b.pwd || a.lvl != b.lvl;
        }


        public override bool Equals(object obj)
        {
            var asAgent = obj as Agent;
            if (asAgent == null)
                return false;

            return asAgent.uname.Equals(uname);
        }


        public override int GetHashCode()
        {
            return uname.GetHashCode() + pwd.GetHashCode() + lvl.GetHashCode();
        }


        public bool isValid()
        {
            return uname.Length <= 17 && pwd.Length < 32;
        }

        public bool isEmpty()
        {
            return uname == "" && pwd == "" && lvl == 0xFF;
        }
    }


    public struct QueryData
    {
        public SqlConnection conn;
        public SqlCommand    cmd;
    }


    public partial class AgentModifier : System.Web.UI.Page
    {
        protected QueryData GetQueryData(String queryString)
        {
            SqlConnection conn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString
            );
            SqlCommand cmd = new SqlCommand(queryString, conn);
            
            QueryData aaaa; aaaa.conn = conn; aaaa.cmd = cmd;
            return aaaa;
        }




        // Verifies Agent Data against an already existing entry inside the SQL Table
        // useful for login script
        protected byte AgentCheckInfo(
            String Username, 
            String Password, 
            byte   AccessLevel
        ) {
            // connection to sql db
            String    ConnectQuery = "Select * from dbo.[Agents] where Username=@uname";
            QueryData query = GetQueryData(ConnectQuery);
            // specify entry by primary key
            query.cmd.Parameters.AddWithValue("@uname", Username);
            

            // agent structs
            Agent a = new Agent(Username, Password, AccessLevel);
            Agent b = new Agent();


            query.conn.Open();

            // check data inside table
            SqlDataReader read = query.cmd.ExecuteReader();
            while(read.Read())
            {
                b.uname = read["username"].ToString();
                b.pwd   = read["password"].ToString();
                b.lvl   = (byte)read["access_lvl"];
            }
            read.Close();

            query.conn.Close();


            // return code based on what function needs to do and check
            if (b.isEmpty())  return 0xFE;                             // DOESNT EXIST IN TABLE
            if (!a.isValid()) return 0xFD;                             // INVALID INPUT
            if (a == b)       return 0x00;                             // EXISTS AND IS EQUAL
            if ((a.uname != b.uname) || (a.pwd != b.pwd)) return 0xFc; // INVALID USERNAME OR PASSWORD
            return 0xFF;                                               // invalid return value. horrible shit happens here
        }




        // modify an entry in the SQL Database
        // return TRUE if successful change was made
        // else FALSE
        // useful for admin/owner data modification,
        // change password queries, etc...
        protected bool AgentModifyEntry(
            String Username,
            String newUsername,
            String newPassword,
            byte   newAccessLevel
        ) {
            // connection to sql db
            String    ConnectQuery = "SELECT FROM dbo.[Agents] where Username=@uname";
            QueryData query        = GetQueryData(ConnectQuery);
            Agent     a            = new Agent();
            
            // specify entry by primary key
            query.cmd.Parameters.AddWithValue("@uname", Username);

            query.conn.Open();


            // get agent data (if exists)
            SqlDataReader read = query.cmd.ExecuteReader();
            while (read.Read())
            {
                a.uname = read["username"].ToString();
                a.pwd = read["password"].ToString();
                a.lvl = (byte)read["access_lvl"];
            }
            read.Close();


            // we shouldn't change anything if didn't find the entry
            if (!a.isValid())
            {
                query.conn.Close();
                return false;
            }
            query.cmd.CommandText = "UPDATE dbo.[Agents] SET username = @uname, password = @pwd, access_level = @lvl WHERE username = @FirstUsername";
            query.cmd.Parameters.AddWithValue("@uname"        , newUsername   );
            query.cmd.Parameters.AddWithValue("@pwd"          , newPassword   );
            query.cmd.Parameters.AddWithValue("lvl"           , newAccessLevel);
            query.cmd.Parameters.AddWithValue("@FirstUsername", Username      );
            int status = query.cmd.ExecuteNonQuery();
            

            query.conn.Close();

            return status == 1;
        }

        protected bool AgentDelete(String Username) 
        {
            // connection to sql db
            String    ConnectQuery = "DELETE FROM Agents WHERE username = @user";
            QueryData query        = GetQueryData(ConnectQuery);
            Agent     a            = new Agent();
            
            // specify entry by primary key
            query.cmd.Parameters.AddWithValue("@uname", Username);

            query.conn.Open();


            // get agent data (if exists)
            SqlDataReader read = query.cmd.ExecuteReader();
            while (read.Read())
            {
                a.uname = read["username"].ToString();
                a.pwd = read["password"].ToString();
                a.lvl = (byte)read["access_lvl"];
            }
            read.Close();


            // we shouldn't delete anything if didn't find the entry
            if (!a.isValid())
            {
                query.conn.Close();
                return false;
            }

            // we actually found the entry
            query.cmd.Parameters.AddWithValue("@user", Username);
            int status = query.cmd.ExecuteNonQuery();


            query.conn.Close();
            return status == 1;
        }
    }
}
using System;
/*using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;*/
using System.Configuration;
using System.Data.SqlClient;




namespace WebsiteAndShit.src.pages.contact
{
    public partial class contact : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }


        bool verify_valid_submit(object Sender, EventArgs e)
        {
            return fName.Text.Length < 10 && lName.Text.Length < 10 && (emailaddr.Text.Length < 30 && emailaddr.Text.Contains("@"))&& msg.Text.Length < 2000;
        }


        protected void submit_msg_form(object sender, EventArgs e)
        {
            if (!verify_valid_submit(sender, e))
            {
                Response.Write("Your First Name OR last Name OR Email Address OR Message, are too long.\n");
                return;
            }
            try
            {
                SqlConnection conn = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString
                );
                string insertion_query = "INSERT into dbo.[Contact] (firstName,lastName,emailAddr,msg,add_info) VALUES (@fName, @lName, @emailaddr, @msg, @add_info)";
                SqlCommand comm = new SqlCommand(insertion_query, conn);

                conn.Open();

                comm.Parameters.AddWithValue("@fName", fName.Text);
                comm.Parameters.AddWithValue("@lName", lName.Text);
                comm.Parameters.AddWithValue("@emailaddr", emailaddr.Text);
                comm.Parameters.AddWithValue("@msg", msg.Text);
                comm.Parameters.AddWithValue("@add_info", add_info.Text);
                comm.ExecuteNonQuery();

                Response.Write("Message Delivered Successfully!");
                conn.Close();
            }
            catch (Exception C)
            {
                Response.Write("Failed to Send Message! Error Trace:\n" + C.ToString());
            }
        }


        protected void reset_msg_Form(object sender, EventArgs e)
        {
            fName.Text = "";
            lName.Text = "";
            emailaddr.Text = "";
            msg.Text = "";
            add_info.Text = "";
        }
    }
}
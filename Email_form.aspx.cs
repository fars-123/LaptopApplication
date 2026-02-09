using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;

namespace LaptopApplication
{
    public partial class Email_form : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                string s1 = "select Email from User_reg where User_Id = '" + Session["uid"] + "'";
                string email = ob.Fn_Scalar(s1);
                Label4.Text = email;
            }
            
            

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string s = "select User_Name from User_Reg where User_Id ='" + Session["uid"]+ "'";
            string name = ob.Fn_Scalar(s);

            SendEmail2("Farsana P S", "farzzz186@gmail.com", "hirw slxn olzs gshb",name, Label4.Text, TextBox1.Text, TextBox2.Text);

            string up = "update Feedback_Tab set Reply_msg = '" + TextBox2.Text + "',Fdbk_status =0 where User_Id='"+Session["uid"]+"'";
            int i = ob.Fn_Nonquery(up);

        }
        public static void SendEmail2(string yourName, string yourGmailUserName, string yourGmailPassword, string toName, string toEmail, string subject, string body)
        {
            {
                string to = toEmail; //To address    
                string from = yourGmailUserName; //From address    
                MailMessage message = new MailMessage(from, to);

                string mailbody = body;
                message.Subject = subject;
                message.Body = mailbody;
                message.BodyEncoding = Encoding.UTF8;
                message.IsBodyHtml = true;
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail smtp    
                System.Net.NetworkCredential basicCredential1 = new
                System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = basicCredential1;
                try
                {
                    client.Send(message);
                }

                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }





    }
    
}
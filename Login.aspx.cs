using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace LaptopApplication
{
    public partial class Login : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select count(Reg_Id) from Login_Tab where Username='" + TextBox1.Text + "' and Password='" + TextBox2.Text + "'";
            string s = ob.Fn_Scalar(sel);
            int cid = Convert.ToInt32(s);
            if (cid == 1)
            {
                string str1 = "select Reg_Id from Login_Tab where Username='" + TextBox1.Text + "' and Password='" + TextBox2.Text + "'";
                string rid = ob.Fn_Scalar(str1);
                Session["uid"] = rid;

                string str2 = "select Log_Type from Login_Tab where Username='" + TextBox1.Text + "' and Password='" + TextBox2.Text + "'";
                string logtype = ob.Fn_Scalar(str2);
                if (logtype == "admin")
                {
                    Response.Redirect("AdHome.aspx");

                }
                else if (logtype == "user")
                {
                    string s2 ="select User_status from User_reg where User_Id ='" + Session["uid"] + "'";
                    string status = ob.Fn_Scalar(s2);
                    if (status == "active")
                    {
                        Session["uid"] = rid;
                        Response.Redirect("UsrHome.aspx");

                    }
                    else
                    {
                        string up = "update Login_Tab set status='inactive' where User_Id='"+ Session["uid"] + "'";
                        int i = ob.Fn_Nonquery(up);

                        Label3.Visible = true;
                        Label3.Text="Inactive User";

                    }


                }
            }
        }
    }
    
}
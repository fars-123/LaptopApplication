using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace LaptopApplication
{
    public partial class FeedBack_Page : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
            string s = "select User_Name,Email from User_reg where User_Id = '" + Session["uid"] + "'";
            SqlDataReader dr = ob.Fn_Reader(s);
            while(dr.Read())
            {
                Label2.Text = dr["User_Name"].ToString();
                Label3.Text = dr["Email"].ToString();
            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string ins = "insert into Feedback_Tab values('" + Session["uid"] + "','" + TextBox1.Text + "','nill',1)";
            int i = ob.Fn_Nonquery(ins);
            if(i==1)
            {
                Label6.Visible = true;
                Label6.Text = "FeedBack Successfully Send";
            }
        }
    }
}
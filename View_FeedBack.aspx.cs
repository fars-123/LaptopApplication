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
    public partial class View_FeedBack : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                string s = "select * from FeedBack_Tab";
                DataSet ds = ob.Fn_Adapter(s);
                GridView2.DataSource = ds;
                GridView2.DataBind();
            }
            
               

            
     
        }

        protected void Button1_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            Session["uid"] = id;

            Response.Redirect("Email_form.aspx");
        }
    }
}
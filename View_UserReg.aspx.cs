using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;


namespace LaptopApplication
{
    public partial class View_UserReg : System.Web.UI.Page
    {
        Class1 ob = new Class1();
   
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                string s = "select * from User_reg";
                DataSet ds = ob.Fn_Adapter(s);
                GridView2.DataSource = ds;
                GridView2.DataBind();

            }
            

        }

        protected void Button1_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            Session["uid"] = id;

            string up = "update User_reg set User_status = 'inactive' where User_Id ='" + Session["uid"] + "'";
            int i = ob.Fn_Nonquery(up);

            string s = "select * from User_reg";
            DataSet ds = ob.Fn_Adapter(s);
            GridView2.DataSource = ds;
            GridView2.DataBind();


        }
    }
}
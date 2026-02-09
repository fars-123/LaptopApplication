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
    public partial class UsrHome : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
          if(!IsPostBack)
            {
                Get_Datalist();
            }
           
        
        }
        public void Get_Datalist()
        {
            string sel = "select * from Category_Tab";
            DataSet ds = ob.Fn_Adapter(sel);
            DataList1.DataSource = ds;
            DataList1.DataBind();
        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            Session["pid"] = id;
            Response.Redirect("View_all_Products.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("FeedBack_Page.aspx");
        }
    }
}
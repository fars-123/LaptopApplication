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
    public partial class ViewPaidDetails : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
            string s = "select * from Order_Tab where Order_status='Paid' OR Order_status='delivered'";


            DataSet ds = ob.Fn_Adapter(s);
            GridView2.DataSource = ds;
            GridView2.DataBind();


            string up = "update Order_Tab set Order_status='delivered' where Order_status='Paid'";
            int i =ob.Fn_Nonquery(up);

            GridView2.DataSource = ds;
            GridView2.DataBind();



        }

    }
}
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
    public partial class Bill_display : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
            string s2 = "SELECT dbo.User_reg.User_Id, dbo.Order_Tab.Order_Id, dbo.Order_Tab.Order_date, dbo.User_reg.User_Name, dbo.Bill_Tab.Grand_total FROM dbo.Bill_Tab INNER JOIN dbo.User_reg ON dbo.Bill_Tab.User_Id = dbo.User_reg.User_Id INNER JOIN dbo.Order_Tab ON dbo.User_reg.User_Id = dbo.Order_Tab.User_Id where Order_Tab.User_Id = " + Session["uid"] + " and Order_status='order'";
            SqlDataReader dr = ob.Fn_Reader(s2);
            while (dr.Read())
            {
                Label4.Text = dr["Order_Id"].ToString();
                Label5.Text = dr["User_Name"].ToString();
                Label6.Text = (dr["Order_date"]).ToString();
                Label10.Text = dr["Grand_total"].ToString();

                Session["grandtotal"] = dr["Grand_total"];

            }
            string s1 = "SELECT dbo.Product_Tab.Prd_name, dbo.Order_Tab.Quantity, dbo.Product_Tab.Prd_price, dbo.Order_Tab.Subtotal FROM dbo.Order_Tab INNER JOIN dbo.Product_Tab ON dbo.Order_Tab.Prd_Id = dbo.Product_Tab.Prd_Id where Order_Tab.User_Id ="+Session["uid"]+" and Order_status='order'";
            DataSet ds = ob.Fn_Adapter(s1);
            GridView1.DataSource = ds;
            GridView1.DataBind();


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("View_Payment.aspx");
        }
    }
}
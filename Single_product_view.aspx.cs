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
    public partial class Single_product_view : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Load_Product();
            }
        }
        public void Load_Product()
        {
            int pid = Convert.ToInt32(Session["pid"]);  // read the prd id

            string sel = "select Prd_Id,Prd_image,Prd_name,Prd_Description,Prd_stock,Prd_price from Product_Tab where Prd_Id =" + pid+"";
            SqlDataReader dr = ob.Fn_Reader(sel);


            while (dr.Read())
            {
                Image1.ImageUrl = dr["Prd_image"].ToString();
                Label1.Text = dr["Prd_name"].ToString();
                Label2.Text = dr["Prd_price"].ToString();
                Label3.Text = dr["Prd_Description"].ToString();
                Session["stk"] = dr["Prd_stock"].ToString();
                Session["price"] = dr["Prd_price"].ToString();
                Session["pid"] = dr["Prd_Id"].ToString();

                int stock = Convert.ToInt32(Session["stk"]);

                if (stock > 0)
                {
                    TextBox1.Text = "1";
                    Label4.Visible = true;
                    Label4.Text = "InStock";
                }
                else
                {
                    TextBox1.Text = "0";
                    Label4.Visible = true;
                    Label4.Text = "OutofStock";


                }
            }
        }       

        protected void Button1_Click(object sender, EventArgs e)
        {
            int stock = Convert.ToInt32(Session["stk"]);
            int qt = Convert.ToInt32(TextBox1.Text);
          
            if (qt < stock)
            {           
                qt = qt + 1;
                TextBox1.Text = qt.ToString();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int qt = Convert.ToInt32(TextBox1.Text);

            if (qt>1)
            {
                qt = qt - 1;
                TextBox1.Text = qt.ToString();
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
           
            int price = Convert.ToInt32(Session["price"]);
            int quantity = Convert.ToInt32(TextBox1.Text);
            int total = quantity * price;

            string s1 = "select count(Cart_Id) from Cart_Tab where User_Id=" + Session["uid"] + " and Prd_Id=" + Session["pid"] + "";
            int s =Convert.ToInt32(ob.Fn_Scalar(s1));
            Session["cid"] = s;

            if (s==0)
            {
                string ins = "insert into Cart_Tab values(" + Session["uid"] + "," + Session["pid"] + "," + quantity + "," + total + ",'1')";
                int i = ob.Fn_Nonquery(ins);

            }

            else if(s>0)
            {
                string sel= "select Quantity,Subtotal from Cart_Tab where User_Id=" + Session["uid"] + " and Prd_Id=" + Session["pid"] + "";
                SqlDataReader dr = ob.Fn_Reader(sel);
                while (dr.Read())
                {
                    int sub = Convert.ToInt32(dr["Subtotal"]);
                    int qut = Convert.ToInt32(dr["Quantity"]);


                    
                }
            }
                                        
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            Response.Redirect("Viewcart.aspx");
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("UsrHome.aspx");
        }
    }
}
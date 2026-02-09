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
    public partial class Viewcart : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                Bind_Grid();
            }
        }
        public void Bind_Grid()
        {

            string sel = "select Cart_Tab.*, Product_Tab.Prd_name, Product_Tab.Prd_price, Product_Tab.Prd_image from Cart_Tab join Product_Tab on Cart_Tab.Prd_Id = Product_Tab.Prd_Id where Cart_Tab.User_Id = " + Session["uid"] + ""; 

            DataSet ds = ob.Fn_Adapter(sel);
            GridView1.DataSource = ds;
            GridView1.DataBind();

        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string s = "delete from Cart_Tab where Cart_Id=" + getid + "";
            int j = ob.Fn_Nonquery(s);
            Bind_Grid();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            Bind_Grid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {

            GridView1.EditIndex = -1;
            Bind_Grid();

        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);

            TextBox txtquantity = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            TextBox txtprice = (TextBox)GridView1.Rows[i].Cells[2].Controls[0];

            int newqu = Convert.ToInt32(txtquantity.Text);
            int price = Convert.ToInt32(txtprice.Text);

            int newtotal = newqu * price;
            string upd = "Update Cart_Tab set Quantity=" + newqu + ", Subtotal=" + newtotal + " where Cart_Id=" + getid + "";
            int j = ob.Fn_Nonquery(upd);
            GridView1.EditIndex = -1;
            Bind_Grid();

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int uid = Convert.ToInt32(Session["uid"]);

            string s1 = "select Prd_Id from Cart_Tab where User_Id=" + uid + " and Cart_status='1'";
            SqlDataReader dr = ob.Fn_Reader(s1);
            List<int> prdidlist = new List<int>();
            while (dr.Read())
            {
                prdidlist.Add(Convert.ToInt32(dr["Prd_Id"]));
            }
            foreach (int pid in prdidlist)
            {
                string s2 = "select * from Cart_Tab where User_Id=" + uid + " and Prd_Id=" + pid + "";
                SqlDataReader dr1 = ob.Fn_Reader(s2);

                int quantity = 0;
                int subtotal = 0;
                while (dr1.Read())
                {
                    quantity = Convert.ToInt32(dr1["Quantity"]);
                    subtotal = Convert.ToInt32(dr1["Subtotal"]);
                }
                string ins = "insert into Order_Tab values(" + Session["uid"] + "," + pid + "," + quantity + "," + subtotal + ",GETDATE(),'order')";
                int i = ob.Fn_Nonquery(ins);

                string upd = "update Cart_Tab set Cart_status=0 where User_Id=" + Session["uid"] + " and Prd_Id=" + pid + "";
                int j = ob.Fn_Nonquery(upd);

            }
                    
                  
            string s3 = "select sum(Subtotal) from Order_Tab where User_Id=" + Session["uid"] + "and Order_status = 'order'";

            int grandtotal = Convert.ToInt32(ob.Fn_Scalar(s3));
            
            Session["g_total"] = grandtotal;

            string s4 = "insert into Bill_Tab values(" + Session["uid"] + "," + grandtotal + ",GETDATE())";
            int i2 = ob.Fn_Nonquery(s4);
            Response.Redirect("View_bill.aspx");


        }
    }
}



    


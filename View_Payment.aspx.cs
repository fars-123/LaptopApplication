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
    public partial class View_Payment : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int g_total = Convert.ToInt32(Session["grandtotal"]);
                Label9.Text = g_total.ToString();
            }

        }


        protected void Button3_Click(object sender, EventArgs e)
        {
            string s = "insert into Account_Tab values('" + Session["uid"] + "','" + TextBox2.Text + "','" + TextBox3.Text + "'," + TextBox4.Text + ")";
            int i = ob.Fn_Nonquery(s);
            if (i == 1)
            {
                Label7.Visible = true;
                Label7.Text = "Account created successfully";
            }
        }



        protected void Button2_Click(object sender, EventArgs e)
        {
            bal_n_up_reqst.ServiceClient obj = new bal_n_up_reqst.ServiceClient();
            int bal_amt = Convert.ToInt32(obj.bal_check(TextBox1.Text));
            int g_total = Convert.ToInt32(Session["grandtotal"]);


            if (bal_amt >= g_total)
            {
                int remaining = bal_amt - g_total;
                obj.update_Balance(TextBox1.Text, remaining);

               

                ScriptManager.RegisterStartupScript(this, GetType(), "ok", "alert('Payment Successful');", true);




                string upcart = "delete from Cart_Tab where User_Id = " + Session["uid"]+" and Cart_status =0";
                ob.Fn_Nonquery(upcart);


                string upordr = "update Order_Tab set Order_status = 'Paid' where User_Id=" + Session["uid"] + "";
                int i2 = ob.Fn_Nonquery(upordr);


            }
            else
            {
              ScriptManager.RegisterStartupScript(this, GetType(), "err", "alert('Insufficient Balance');", true);

            }
            
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("View_all_Products.aspx");
        }
    }
}
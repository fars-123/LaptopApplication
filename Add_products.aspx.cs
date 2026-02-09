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
    public partial class Add_products : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                string s = "select Category_Id,Category_Name from Category_Tab";
                DataSet ds = ob.Fn_Adapter(s);

                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "Category_Name";
                DropDownList1.DataValueField = "Category_Id";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, "-select-");


            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            string p = "~/product_images/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));


            string ins = "insert into Product_Tab values(" + DropDownList1.SelectedItem.Value + ",'" + TextBox5.Text + "','" + TextBox1.Text + "','" + p + "'," + TextBox2.Text + "," + TextBox3.Text + ",'" + TextBox4.Text + "')";
            int i = ob.Fn_Nonquery(ins);
            if (i == 1)
            {
                
                Label8.Text = "product inserted successfully";
            }
            else
            {
                Label8.Text = "invalid entry";
            }
        }
    }
}
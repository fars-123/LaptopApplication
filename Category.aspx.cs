using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaptopApplication
{
    public partial class Category : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/category_images/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));
            string s = "insert into Category_Tab values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + p + "','available')";
            int i = ob.Fn_Nonquery(s);
            if(i==1)
            {
                Label4.Text = "category inserted successfully";
            }


        }
    }
}
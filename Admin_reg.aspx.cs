using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LaptopApplication
{

    public partial class Admin_reg : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select Max(Reg_Id) from Login_Tab";
            string maxregid = ob.Fn_Scalar(sel);
            int regid = 0;
            if (maxregid == "")
            {
                regid = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(maxregid);
                regid = newregid + 1;
            }
            string ins = "insert into Admin_reg values(" + regid + ",'" + TextBox1.Text + "','" + TextBox2.Text + "')";
            int i = ob.Fn_Nonquery(ins);
            if (i == 1)
            {
                string inlog = "insert into Login_Tab values(" + regid + ",'" + TextBox3.Text + "','" + TextBox4.Text + "','admin','active')";
                int j = ob.Fn_Nonquery(inlog);
                if (j == 1 && i == 1)
                {
                    Label5.Text = "Registered Successfully";
                }

            }
        }
    }
}
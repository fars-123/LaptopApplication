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
    public partial class Register : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select max (Reg_Id) from Login_Tab";
            string regid = ob.Fn_Scalar(sel);
            int reg_id = 0;
            if (regid == "")
            {
                reg_id = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(regid);
                reg_id = newregid + 1;
            }
            string ins = "insert into User_reg values(" + reg_id + ",'" + TextBox1.Text + "'," + TextBox2.Text + ",'"+TextBox3.Text+"','"+TextBox4.Text+"',"+TextBox5.Text+",'"+RadioButtonList1.SelectedItem.Text+"','"+TextBox6.Text+"','"+DropDownList1.SelectedItem.Text+"','"+DropDownList2.SelectedItem.Text+"'," +TextBox7.Text+ ",'active')";
            int i = ob.Fn_Nonquery(ins);
            if (i == 1)
            {
                string inslog = "insert into Login_Tab values(" + reg_id + ",'" + TextBox8.Text + "','" + TextBox9.Text + "','user','active')";
                int j = ob.Fn_Nonquery(inslog);
                Label13.Text = "Registered successfully";

            }
        }
    }
}
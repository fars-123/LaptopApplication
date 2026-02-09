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
    public partial class Edit_Product : System.Web.UI.Page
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
            string s = "select * from Product_Tab";
            DataSet ds = ob.Fn_Adapter(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();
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
            TextBox txtprice= (TextBox)GridView1.Rows[i].Cells[6].Controls[0];
            TextBox txtstock = (TextBox)GridView1.Rows[i].Cells[7].Controls[0];
            TextBox txtstatus = (TextBox)GridView1.Rows[i].Cells[8].Controls[0];

            FileUpload fileUpload = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
            string imagepath = "";
            if (fileUpload.HasFile)
            {
                string folderpath = Server.MapPath("~/product_images/");
                fileUpload.SaveAs(folderpath + fileUpload.FileName);
                imagepath = "~/product_images/" + fileUpload.FileName;
            }
            else
            {
                string sel = "select Prd_image from Product_Tab where Prd_Id=" + getid + "";
                object old = ob.Fn_Scalar(sel);
                if (old != null)
                {
                    imagepath = old.ToString();
                }
            }
            string str = "update Product_Tab set Prd_image='" + imagepath + "',Prd_price=" + txtprice.Text + ",Prd_stock ="+ txtstock.Text+ ", Prd_status='" + txtstatus.Text + "' where Prd_Id =" + getid + "";
            int i1 = ob.Fn_Nonquery(str);
            if (i1 == 1)
            {
                Label1.Text = "Updated";
            }
            GridView1.EditIndex = -1;
            Bind_Grid();
        }
    }
}
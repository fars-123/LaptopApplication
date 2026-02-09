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
    public partial class Edit_category : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                Bind_Grid();
            }

        }
        public void Bind_Grid()
        {
            string s = "select * from Category_Tab";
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
            TextBox txtdescription = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            TextBox txtstatus = (TextBox)GridView1.Rows[i].Cells[5].Controls[0];

            FileUpload fileUpload = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
            string imagep = "";
            if(fileUpload.HasFile)
            {
                string folderp = Server.MapPath("~/category_images/");
                fileUpload.SaveAs(folderp + fileUpload.FileName);
                imagep = "~/category_images/" + fileUpload.FileName;
            }
            else
            {
                string se = "select Category_image from Category_Tab where Category_Id=" + getid+"";
                object old = ob.Fn_Scalar(se);
                if(old!=null)
                {
                    imagep = old.ToString();
                }
            }
            string str = "update Category_Tab set Category_Description='" + txtdescription.Text + "',Category_image='" + imagep + "', Category_status='" + txtstatus.Text + "' where Category_Id="+getid+"";
            int j = ob.Fn_Nonquery(str);
            if(j==1)
            {
                Label1.Text = "Updated";
            }
            GridView1.EditIndex = -1;
            Bind_Grid();

        }
    }
}
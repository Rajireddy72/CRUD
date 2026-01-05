using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASP.NETCRUD
{
    public partial class Employee : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataBind();
                btnSave.Visible = true;
                btnUpdate.Visible = false;

            }
        }
            string cs = "Data Source=LENOVO\\SQLEXPRESS;Initial Catalog=SqlServerDb;Integrated Security=True;";
        
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string gender = "";
            if (radiomale.Checked)
                gender = "Male";
            else if (radiofemale.Checked)
                gender = "Female";
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("insert into Emp_tbl values(@Name,@doj,@salary,@gender,@location)", con);
            cmd.Parameters.AddWithValue("@name", txtname.Text);
            cmd.Parameters.AddWithValue("@doj", txtdoj.Text);
            cmd.Parameters.AddWithValue("@salary", decimal.Parse(txtsal.Text));
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@location", ddlLoc.SelectedValue);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0)
            {
                lblmsg.Text = "Record Inserted SuccessFully";
                ClearAllFields();
                DataBind();
            }

            else
                lblmsg.Text = "Record Not Inserted";

        }
        private void ClearAllFields()
        {
            txtname.Text = "";
            txtdoj.Text = "";
            txtsal.Text = "";
            radiomale.Checked= false;
            radiofemale.Checked=false;
            ddlLoc.SelectedIndex = 0;
        }
        public void DataBind()
        {
            SqlConnection con=new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("select * from Emp_tbl", con);
            con.Open();
            SqlDataReader dr=cmd.ExecuteReader();
            GridViewEmp.DataSource = dr;
            GridViewEmp.DataBind();
            con.Close();
        }

        protected void GridViewEmp_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int empid = Convert.ToInt32(GridViewEmp.DataKeys[e.RowIndex].Value);
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("delete from Emp_tbl where EmployeeId=@id",con);
            cmd.Parameters.AddWithValue("@id", empid);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0)
            {
                lblmsg.Text = "Record Deleted SuccessFully";
                ClearAllFields();
                DataBind();
            }
            else
                lblmsg.Text = "Record Not Deleted";

        }

        protected void GridViewEmp_RowEditing(object sender, GridViewEditEventArgs e)
        {
            e.Cancel = true;
            btnSave.Visible = false;
            btnUpdate.Visible = true;
            GridViewRow row = GridViewEmp.Rows[e.NewEditIndex];
            ViewState["EmpId"] = row.Cells[1].Text;
            txtname.Text = row.Cells[2].Text;
            txtdoj.Text=row.Cells[3].Text;
            txtsal.Text=row.Cells[4].Text;

            string gender=row.Cells[5].Text;
            if(gender=="Male")
            {
                radiomale.Checked = true;
                radiofemale.Checked = false;
            }
            else if(gender=="Female")
            {
                radiomale.Checked = false;
                radiofemale.Checked = true;
            }
            ddlLoc.SelectedValue = row.Cells[6].Text;

        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string gender = "";
            if (radiomale.Checked)
                gender = "Male";
            else if (radiofemale.Checked)
                gender = "Female";
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("update Emp_tbl set Name=@name,Doj=@doj,salary=@salary,Gender=@gender,Location=@location where EmployeeId=@id", con);
            cmd.Parameters.AddWithValue("@id", ViewState["EmpId"]);
            cmd.Parameters.AddWithValue("@name", txtname.Text);
            cmd.Parameters.AddWithValue("@doj", txtdoj.Text);
            cmd.Parameters.AddWithValue("@salary", decimal.Parse(txtsal.Text));
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@location", ddlLoc.SelectedValue);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0)
            {
                lblmsg.Text = "Record Updated SuccessFully";
                ClearAllFields();
                DataBind();
            }
            else
                lblmsg.Text = "Record Not Updated";

        }
    }
}
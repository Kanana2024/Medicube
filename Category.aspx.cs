using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Medicube
{
    public partial class AddCategory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }
        public void clearInputs()
        {
            txtCategoryName.Text = " ";
            txtDescription.Text = " ";
        }
        // DISPLAY CATEGORIES
        private void LoadCategories(string search = "")
        {
            string query = @"
        SELECT CategoryID, CategoryName
        FROM Categories
        WHERE CategoryName LIKE @Search
        ORDER BY CategoryID DESC";

            SqlConnection con = new SqlConnection();

            con.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ELITEBOOK\Documents\Projects\Medicube\App_Data\medicubedb.mdf;Integrated Security=True";

            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvCategories.DataSource = dt;
            gvCategories.DataBind();

            con.Close();
        }

        // SHOW ALL CATEGORIES
        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadCategories();
        }

        // SEARCH CATEGORY
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCategories(txtSearch.Text.Trim());
        }

        // EDIT CATEGORY
        protected void gvCategories_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCategories.EditIndex = e.NewEditIndex;
            LoadCategories(txtSearch.Text.Trim());
        }

        // CANCEL EDIT
        protected void gvCategories_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCategories.EditIndex = -1;
            LoadCategories(txtSearch.Text.Trim());
        }

        // UPDATE CATEGORY
        protected void gvCategories_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int categoryID = Convert.ToInt32(gvCategories.DataKeys[e.RowIndex].Value);

            string categoryName = e.NewValues["CategoryName"].ToString().Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                lblMessage.Text = "Category name cannot be empty.";
                lblMessage.CssClass = "text-danger d-block mb-3";
                e.Cancel = true;
                return;
            }

            string query = @"
        UPDATE Categories
        SET CategoryName = @CategoryName
        WHERE CategoryID = @CategoryID";

            // Create connection
            SqlConnection con = new SqlConnection();
            // Connection string
            con.ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\ELITEBOOK\\Documents\\Projects\\Medicube\\App_Data\\medicubedb.mdf;Integrated Security=True";

            // Open connection
            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@CategoryName", categoryName);
            cmd.Parameters.AddWithValue("@CategoryID", categoryID);

            cmd.ExecuteNonQuery();

            con.Close();

            gvCategories.EditIndex = -1;

            lblMessage.Text = "Category updated successfully!";
            lblMessage.CssClass = "text-success d-block mb-3";

            LoadCategories(txtSearch.Text.Trim());
        }

        // DELETE CATEGORY
        protected void gvCategories_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int categoryID = Convert.ToInt32(gvCategories.DataKeys[e.RowIndex].Value);

            try
            {
                string query = @"
            DELETE FROM Categories
            WHERE CategoryID = @CategoryID";
                SqlConnection con = new SqlConnection();

                con.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ELITEBOOK\Documents\Projects\Medicube\App_Data\medicubedb.mdf;Integrated Security=True";
                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CategoryID", categoryID);

                cmd.ExecuteNonQuery();

                con.Close();

                lblMessage.Text = "Category deleted successfully!";
                lblMessage.CssClass = "text-success d-block mb-3";
            }
            catch (SqlException)
            {
                lblMessage.Text = "Cannot delete this category because it is linked to existing medicines.";
                lblMessage.CssClass = "text-danger d-block mb-3";
            }

            LoadCategories(txtSearch.Text.Trim());
        }

        protected void btnAddCategory_Click(object sender, EventArgs e)
        {
            // Declare variables
            string categoryname = txtCategoryName.Text;
            string description = txtDescription.Text;
            // SQL query
            string sql = @"INSERT INTO Categories
            (CategoryName, Description)
            VALUES
            (@categoryName, @description)";
            // Create connection
            SqlConnection con = new SqlConnection();
            // Connection string
            con.ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\ELITEBOOK\\Documents\\Projects\\Medicube\\App_Data\\medicubedb.mdf;Integrated Security=True";

            // Open connection
            con.Open();

            // Create command
            SqlCommand cmd = new SqlCommand(sql, con);
            // Bind parameters
            cmd.Parameters.AddWithValue("@categoryName", categoryname);
            cmd.Parameters.AddWithValue("@description", description);
            // Execute query
            cmd.ExecuteNonQuery();

            lblMessage.Text = "Category added successfully!";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            clearInputs();

            // Close connection
            con.Close();
        }
    }
}
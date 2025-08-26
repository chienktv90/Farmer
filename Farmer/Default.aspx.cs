using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Farmer
{
    public partial class _Default : Page
    {
        int farmerID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GridView1.AllowPaging = true;
                GridView1.PageSize = 10;
                FillGridView();
            }
        }

        private void FillGridView(string searchText = "")
        {
            string connectionString = @"Server=DESKTOP-GN6VIRQ\SER_VCCI; Database=WebFormTest; Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT FarmerId, FarmerCode, FarmerName, FarmerNameEN, InsertDate, Updateddate 
                         FROM Farmers";

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query += " WHERE FarmerCode LIKE @search OR FarmerName LIKE @search";
                }

                query += " ORDER BY FarmerName";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }


        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            FillGridView();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            HideFarmerID.Value = "";
            txtFarmerCode.Text = txtFarmerName.Text = txtFarmerNameEN.Text = txtAddress.Text = txtPhone1.Text = txtPhone2.Text = "";
            lblSuccessMessage.Text = lblErrorMessage.Text = "";
            btnSave.Text = "Save";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFarmerCode.Text) || string.IsNullOrWhiteSpace(txtFarmerName.Text))
            {
                lblErrorMessage.Text = "FarmerCode và FarmerName là bắt buộc. Vui lòng nhập đầy đủ.";
                lblSuccessMessage.Text = "";
                return;
            }

            string connectionString = @"Server=DESKTOP-GN6VIRQ\SER_VCCI; Database=WebFormTest; Integrated Security=True";
            SqlConnection sqlConn = new SqlConnection(connectionString);
            sqlConn.Open();

            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Farmers WHERE FarmerCode = @FarmerCode" +
                                                 (btnSave.Text == "Update" ? " AND FarmerId != @FarmerId" : ""), sqlConn);

            checkCmd.Parameters.AddWithValue("@FarmerCode", txtFarmerCode.Text);
            if (btnSave.Text == "Update")
            {
                checkCmd.Parameters.AddWithValue("@FarmerId", HideFarmerID.Value);
            }

            if ((int)checkCmd.ExecuteScalar() > 0)
            {
                lblErrorMessage.Text = "FarmerCode đã tồn tại. Vui lòng nhập mã khác.";
                lblSuccessMessage.Text = "";
                sqlConn.Close();
                return;
            }

            if (btnSave.Text == "Update")
            {
                SqlCommand cmd = new SqlCommand(@"  UPDATE Farmers 
                                                    SET FarmerCode = @FarmerCode, 
                                                        FarmerName = @FarmerName, 
                                                        FarmerNameEN = @FarmerNameEN, 
                                                        Address = @Address, 
                                                        Phone1 = @Phone1, 
                                                        Phone2 = @Phone2 
                                                    WHERE FarmerId = @FarmerId", sqlConn);

                cmd.Parameters.AddWithValue("@FarmerCode", txtFarmerCode.Text);
                cmd.Parameters.AddWithValue("@FarmerName", txtFarmerName.Text);
                cmd.Parameters.AddWithValue("@FarmerNameEN", txtFarmerNameEN.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Phone1", txtPhone1.Text);
                cmd.Parameters.AddWithValue("@Phone2", txtPhone2.Text);
                cmd.Parameters.AddWithValue("@FarmerId", HideFarmerID.Value);
                cmd.ExecuteNonQuery();
            }
            else
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Farmers (FarmerCode, FarmerName, FarmerNameEN, Address, Phone1, Phone2) " +
                                                            "VALUES (@FarmerCode, @FarmerName, @FarmerNameEN, @Address, @Phone1, @Phone2)", sqlConn);

                cmd.Parameters.AddWithValue("@FarmerCode", txtFarmerCode.Text);
                cmd.Parameters.AddWithValue("@FarmerName", txtFarmerName.Text);
                cmd.Parameters.AddWithValue("@FarmerNameEN", txtFarmerNameEN.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Phone1", txtPhone1.Text);
                cmd.Parameters.AddWithValue("@Phone2", txtPhone2.Text);
                cmd.ExecuteNonQuery();
            }
            sqlConn.Close();
            Response.Redirect("Default.aspx");
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            farmerID = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Delete")
            {
                try
                {
                    string sql = "delete Farmers where FarmerId = " + farmerID + "";
                    string connectionString = @"Server=DESKTOP-GN6VIRQ\SER_VCCI; Database=WebFormTest; Integrated Security=True";
                    SqlConnection sqlConn = new SqlConnection(connectionString);
                    sqlConn.Open();
                    SqlCommand cmd = new SqlCommand(sql, sqlConn);
                    cmd.ExecuteNonQuery();
                    sqlConn.Close();
                    FillGridView();
                }
                catch (Exception)
                {
                    Response.Write("<script>alert('In This Farmer Contain Many Reviews. Delete failed ...')</script>");
                }
            }
            else
            {
                string connectionString = @"Server=DESKTOP-GN6VIRQ\SER_VCCI; Database=WebFormTest; Integrated Security=True";
                SqlConnection sqlConn = new SqlConnection(connectionString);
                sqlConn.Open();
                DataTable dtbl = new DataTable();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT FarmerId, FarmerCode, FarmerName, FarmerNameEN, Address, Phone1, Phone2 FROM Farmers WHERE FarmerId = " + farmerID + "", sqlConn);
                sqlConn.Close();
                adapter.Fill(dtbl);
                txtFarmerCode.Text = dtbl.Rows[0]["FarmerCode"].ToString();
                txtFarmerName.Text = dtbl.Rows[0]["FarmerName"].ToString();
                txtFarmerNameEN.Text = dtbl.Rows[0]["FarmerNameEN"].ToString();
                txtAddress.Text = dtbl.Rows[0]["Address"].ToString();
                txtPhone1.Text = dtbl.Rows[0]["Phone1"].ToString();
                txtPhone2.Text = dtbl.Rows[0]["Phone2"].ToString();
                HideFarmerID.Value = farmerID.ToString();
                btnSave.Text = "Update";
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            FillGridView(searchText);
        }


        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {

        }
    }
}
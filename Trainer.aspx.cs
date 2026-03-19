using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TrainerManagement
{
    public partial class Trainer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["Ado1"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand("Select * from Trainer", con);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            gvTrainer.DataSource = reader;
            gvTrainer.DataBind();
            lblmassage.Text = "Data Loaded Successfully";
            con.Close();
        }
    }
}
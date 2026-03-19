using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TrainerManagement
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txt1.Value = "Aspx Textbox"; //html text box 

            TextBox1.Text = "html Textbox";//Asp.net Value

            if (IsPostBack)
            {
                Response.Write("Post Request-Page Load <br/>");

            }
            else
            {
                Response.Write("Get Request-Page Load");

            }
        }
        protected void Page_Init(object sender, EventArgs e) //runs first
        {
            Response.Write("Page Init<br/>");
        }
        protected void Page_PreRender(object sender, EventArgs e)//runs last
        {
            Response.Write("Page PreRender <br/>");

        }
        protected void btnLoad_Click( object sender, EventArgs e)
        {
            Response.Write("Button Click");
        }

    }
}
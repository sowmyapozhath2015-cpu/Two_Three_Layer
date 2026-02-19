using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Two_Three_Layer
{
    public partial class ProfileView : System.Web.UI.Page
    {
        ConnectionClass objcls = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            string sel = "select name, age, address, photo from tab1 where id = " + Session["uid"] + "";
            SqlDataReader dr = objcls.Fun_exeReader(sel);
            while (dr.Read())
            {
                Label1.Text = dr["Name"].ToString();
                Label2.Text = dr["Age"].ToString();
                Label3.Text = dr["Address"].ToString();
                Image1.ImageUrl = dr["Photo"].ToString();


            }

            //DataSet ds = objcls.Fun_exeAdapter(sel);
            //GridView1.DataSource = ds;
            //GridView1.DataBind();

            DataTable dt = objcls.Fun_exedataTable(se);
            DataList1.DataSource = dt;
            DataList1.DataBind();
            

        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

public partial class SSoPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string strCodeMeli = Request.QueryString["Nationalcode"].ToString();
        string US = GetSathUser(strCodeMeli);
        Session["usertype"] = US;
        Session["Login"] = "True";
        Session["NameUser"] = Request.QueryString["NameUser"].ToString();
        Session["FamilyUser"] = Request.QueryString["FamilyUser"].ToString();
        Session["Nationalcode"] = strCodeMeli;
        Response.Redirect("~/Default.aspx");


        //if ((US == "3") || (US == "8") || (US == "12")) 
        //    Response.Redirect("~/DefaultShr.aspx");
        //else
        //if (US == "15") 
        //    Response.Redirect("~/DefaultKeshavarz.aspx");
        //else
        //    Response.Redirect("~/Default.aspx");




        //Session["Login"] = "True";
        //Session["NameUser"] = " ";
        //Session["FamilyUser"] = " ";
        ////Session["NameUser"] = "آقای";
        ////Session["FamilyUser"] = "فولادیان";
        //Session["usertype"] = "2";
        //Response.Redirect("~/DefaultKeshavarz.aspx");
    }
    private string GetSathUser(string codeMeli)
    {
        string RetVal = "5";
        SqlConnection MyConnection = new SqlConnection();
        MyConnection.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        MyConnection.Open();

        SqlCommand MyCommand = new SqlCommand("SP_GetSathUser", MyConnection);
        MyCommand.CommandType = CommandType.StoredProcedure;
        MyCommand.Parameters.AddWithValue("@Inlogin_CodeMeli", codeMeli);
        MyCommand.UpdatedRowSource = UpdateRowSource.OutputParameters;
        SqlDataReader dr;
        dr = MyCommand.ExecuteReader();
        if (dr.HasRows == true)
        {
            dr.Read();
            RetVal = dr["Login_UserSathCode"].ToString();

        }
        return RetVal;
    }




}
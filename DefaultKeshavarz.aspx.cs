using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
public partial class _Default : System.Web.UI.Page
{

    string str_usertype, str_Name, str_Family, str_FatherName, str_SherkatCode, str_OsCode, str_ShCode, str_CodeMeli, str_loginCode;
    public string str_active, FontSize = "12px";
    public void CreateSub4(string MenuID, HtmlGenericControl liSub3, string SathUser)
    {
        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlCommand sqlcmdSub = new SqlCommand();
        sqlcmdSub.CommandText = "SP_SetMenuItems";
        sqlcmdSub.Parameters.AddWithValue("@SathUser", SathUser);
        sqlcmdSub.Parameters.AddWithValue("@MenuLevel", 4);
        sqlcmdSub.Parameters.AddWithValue("@MenuID", MenuID);
        sqlcmdSub.CommandType = CommandType.StoredProcedure;
        sqlcmdSub.Connection = sqlcn;
        SqlDataAdapter daSub = new SqlDataAdapter();
        daSub.SelectCommand = sqlcmdSub;
        DataTable dtSub4 = new DataTable();
        daSub.Fill(dtSub4);
        if (dtSub4.Rows.Count > 0)
        {
            HtmlGenericControl ul = new HtmlGenericControl("ul");
            ul.Attributes.Add("runat", "server");
            for (int i = 0; i < dtSub4.Rows.Count; i++)
            {
                HtmlGenericControl liSub4 = new HtmlGenericControl("li");
                liSub3.Controls.Add(ul);
                HtmlGenericControl ahref = new HtmlGenericControl("a");
                ahref.Attributes.Add("href", dtSub4.Rows[i]["Link"].ToString());
                ahref.Attributes.Add("target", "mainIFrame");
                ahref.Attributes.Add("style", "font-size:" + FontSize + "");
                ahref.InnerText = dtSub4.Rows[i]["Sub4Title"].ToString();
                liSub4.Controls.Add(ahref);
                ul.Controls.Add(liSub4);
            }
        }
    }
    public void CreateSub3(string MenuID, HtmlGenericControl liSub2, string SathUser)
    {
        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlCommand sqlcmdSub = new SqlCommand();
        sqlcmdSub.CommandText = "SP_SetMenuItems";
        sqlcmdSub.Parameters.AddWithValue("@SathUser", SathUser);
        sqlcmdSub.Parameters.AddWithValue("@MenuLevel", 3);
        sqlcmdSub.Parameters.AddWithValue("@MenuID", MenuID);
        sqlcmdSub.CommandType = CommandType.StoredProcedure;
        sqlcmdSub.Connection = sqlcn;
        SqlDataAdapter daSub = new SqlDataAdapter();
        daSub.SelectCommand = sqlcmdSub;
        DataTable dtSub3 = new DataTable();
        daSub.Fill(dtSub3);
        if (dtSub3.Rows.Count > 0)
        {
            HtmlGenericControl ul = new HtmlGenericControl("ul");
            ul.Attributes.Add("runat", "server");
            for (int i = 0; i < dtSub3.Rows.Count; i++)
            {
                HtmlGenericControl liSub3 = new HtmlGenericControl("li");
                liSub2.Controls.Add(ul);
                HtmlGenericControl ahref = new HtmlGenericControl("a");
                ahref.Attributes.Add("href", dtSub3.Rows[i]["Link"].ToString());
                ahref.Attributes.Add("target", "mainIFrame");
                ahref.Attributes.Add("style", "font-size:" + FontSize + "");
                ahref.InnerText = dtSub3.Rows[i]["Sub3Title"].ToString();
                liSub3.Controls.Add(ahref);
                ul.Controls.Add(liSub3);
                CreateSub4(dtSub3.Rows[i]["PKSub3ID"].ToString(), liSub3, SathUser);
            }
        }
    }
    public void CreateSub2(string MenuID, HtmlGenericControl liSub1, string SathUser)
    {
        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlCommand sqlcmdSub = new SqlCommand();
        sqlcmdSub.CommandText = "SP_SetMenuItems";
        sqlcmdSub.Parameters.AddWithValue("@SathUser", SathUser);
        sqlcmdSub.Parameters.AddWithValue("@MenuLevel", 2);
        sqlcmdSub.Parameters.AddWithValue("@MenuID", MenuID);
        sqlcmdSub.CommandType = CommandType.StoredProcedure;
        sqlcmdSub.Connection = sqlcn;
        SqlDataAdapter daSub = new SqlDataAdapter();
        daSub.SelectCommand = sqlcmdSub;
        DataTable dtSub2 = new DataTable();
        daSub.Fill(dtSub2);
        if (dtSub2.Rows.Count > 0)
        {
            HtmlGenericControl ul = new HtmlGenericControl("ul");
            ul.Attributes.Add("runat", "server");
            //ul.Attributes.Add("class", "vertical-sub-level");
            for (int i = 0; i < dtSub2.Rows.Count; i++)
            {
                HtmlGenericControl liSub2 = new HtmlGenericControl("li");
                liSub1.Controls.Add(ul);
                HtmlGenericControl ahref = new HtmlGenericControl("a");
                ahref.Attributes.Add("href", dtSub2.Rows[i]["Link"].ToString());
                ahref.Attributes.Add("target", "mainIFrame");
                ahref.Attributes.Add("style", "font-size:" + FontSize + "");
                ahref.InnerText = dtSub2.Rows[i]["Sub2Title"].ToString();
                liSub2.Controls.Add(ahref);
                ul.Controls.Add(liSub2);
                CreateSub3(dtSub2.Rows[i]["PKSub2ID"].ToString(), liSub2, SathUser);
            }
        }
    }
    public void CreateSub1(string MenuID, HtmlGenericControl li, string SathUser)
    {
        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlCommand sqlcmdSub = new SqlCommand();
        sqlcmdSub.CommandText = "SP_SetMenuItems";
        sqlcmdSub.Parameters.AddWithValue("@SathUser", SathUser);
        sqlcmdSub.Parameters.AddWithValue("@MenuLevel", 1);
        sqlcmdSub.Parameters.AddWithValue("@MenuID", MenuID);
        sqlcmdSub.CommandType = CommandType.StoredProcedure;
        sqlcmdSub.Connection = sqlcn;
        SqlDataAdapter daSub = new SqlDataAdapter();
        daSub.SelectCommand = sqlcmdSub;
        DataTable dtSub1 = new DataTable();
        daSub.Fill(dtSub1);
        if (dtSub1.Rows.Count > 0)
        {
            HtmlGenericControl ul = new HtmlGenericControl("ul");
            ul.Attributes.Add("runat", "server");
            for (int i = 0; i < dtSub1.Rows.Count; i++)
            {
                HtmlGenericControl liSub1 = new HtmlGenericControl("li");
                li.Controls.Add(ul);
                HtmlGenericControl ahref = new HtmlGenericControl("a");
                ahref.Attributes.Add("href", dtSub1.Rows[i]["Link"].ToString());
                ahref.Attributes.Add("target", "mainIFrame");
                ahref.Attributes.Add("style", "font-size:" + FontSize + "");
                ahref.InnerText = dtSub1.Rows[i]["Sub1Title"].ToString();
                liSub1.Controls.Add(ahref);
                ul.Controls.Add(liSub1);
                CreateSub2(dtSub1.Rows[i]["PKSub1ID"].ToString(), liSub1, SathUser);
            }
        }
    }
    private void Set_Menu_Items(string SathUser)
    {
        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlCommand sqlcmd = new SqlCommand();
        sqlcmd.CommandText = "SP_SetMenuItems";
        sqlcmd.Parameters.AddWithValue("@SathUser", SathUser);
        sqlcmd.Parameters.AddWithValue("@MenuLevel", 0);
        sqlcmd.Parameters.AddWithValue("@MenuID", 0);
        sqlcmd.CommandType = CommandType.StoredProcedure;
        sqlcmd.Connection = sqlcn;
        SqlDataAdapter sqladp = new SqlDataAdapter();
        sqladp.SelectCommand = sqlcmd;
        DataTable dt = new DataTable();
        sqladp.Fill(dt);
        SqlDataReader dr;
        dr = sqlcmd.ExecuteReader();
        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                HtmlGenericControl li = new HtmlGenericControl("li");
                HtmlGenericControl ahref = new HtmlGenericControl("a");
                ahref.Attributes.Add("href", dt.Rows[i]["Link"].ToString());
                ahref.Attributes.Add("target", "mainIFrame");
                ahref.Attributes.Add("style", "font-size:" + FontSize + "");
                ahref.InnerText = dt.Rows[i]["MenuTitle"].ToString();
                li.Controls.Add(ahref);
                ulMain.Controls.Add(li);
                CreateSub1(dt.Rows[i]["PKMenuID"].ToString(), li, SathUser);
            }
        }
        HtmlGenericControl li2 = new HtmlGenericControl("li");
        HtmlGenericControl ahref2 = new HtmlGenericControl("a");
        ahref2.Attributes.Add("href", "UI/BaseForms/LoginForm.aspx");
        ahref2.Attributes.Add("style", "font-size:" + FontSize + "");
        ahref2.InnerText = "خروج از سامانه";
        li2.Controls.Add(ahref2);
        ulMain.Controls.Add(li2);

    }
    private void Set_Menu_Clear()
    {
        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlCommand sqlcmd = new SqlCommand();
        sqlcmd.CommandText = "SELECT * FROM Menu Where PKMenuID=-1";
        sqlcmd.CommandType = CommandType.Text;
        sqlcmd.Connection = sqlcn;
        SqlDataAdapter da = new SqlDataAdapter();
        da.SelectCommand = sqlcmd;
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                HtmlGenericControl li = new HtmlGenericControl("li");
                HtmlGenericControl ahref = new HtmlGenericControl("a");
                ahref.Attributes.Add("href", dt.Rows[i]["Link"].ToString());
                ahref.Attributes.Add("target", "mainIFrame");
                ahref.Attributes.Add("style", "font-size:" + FontSize + "");
                ahref.InnerText = dt.Rows[i]["MenuTitle"].ToString();
                li.Controls.Add(ahref);
                ulMain.Controls.Add(li);
            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        string s = Convert.ToString(Session["usertype"]);
        Set_Menu_Items(s);
    }
}
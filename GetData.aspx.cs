using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.IO;
using Stimulsoft.Report;
using Stimulsoft.Report.Dictionary;
using System.Globalization;

public partial class GetData : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //int x = Convert.ToInt32(Label1.Text);
        //int y = x + 1;
        //Label1.Text = y.ToString();
        try
        {
            CopyToTemp();
            TashihCodeMeliMob();
            HavalehListTempGetFamily();
            GetNameFamily();
            CopyToHavaleh();
            LblResult.Text = "عملیات با موفقیت انجام شد";
        }
        catch (Exception ex)
        {
            //  Page.Controls.Add(new LiteralControl("<script language=javascript>" + "window.alert('خطا در انجام عملیات')" + "</script>")); return;
        }

    }

    protected void CopyToTemp()
    {
        try
        {
            //string Aztarikh = txtDate.Text;
            //string Tatarikh = txtDate.Text;
            string Aztarikh = ShamsiDate();
            string Tatarikh = ShamsiDate();
            var service = new PayeshGetAllHavaleh.H0305Client();
            var ResultAcc = service.darkhast_kesh2("enttaksrv", "E02ksr@1", Aztarikh, Tatarikh);
           // string codemeli = ResultAcc[0].ToString();
            HavalehListTempDelete();
            int i = 0;
            while (ResultAcc[i].ToString() != "")
            {
                try { HavalehListTempInsert(ResultAcc[i].ToString()); } catch (Exception ex) { }
                i = i + 1;
            }
        }
        catch (Exception ex)
        {
            // Page.Controls.Add(new LiteralControl("<script language=javascript>" + "window.alert('خطا در انجام عملیات')" + "</script>")); return;
        }

    }
    protected void TashihCodeMeliMob()
    {
        try
        {
            //HavalehListTempUpdateLenCodeMeli8();
            //HavalehListTempUpdateLenCodeMeli9();
            //HavalehListTempUpdateLenMobile();
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "HavalehListTemp_SetShmeliMobLenth_SP";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.ExecuteNonQuery();
            sqlcn.Close();


        }
        catch (Exception ex)
        {
            //        Page.Controls.Add(new LiteralControl("<script language=javascript>" + "window.alert('خطا در انجام عملیات')" + "</script>")); return;
        }

    }
    public void GetNameFamily()
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "SELECT ShMeli from HavalehListTemp where FirstName='0'";
            cmd.CommandType = CommandType.Text;
            SqlDataReader dr = cmd.ExecuteReader();
            var service = new PahnehBahrehbardaran.PahneServicesSoapClient();

            while (dr.Read() == true)
            {
                try
                {
                    var Result = service.GetPahneBarheBardarInfo("taavon", "9tj534NDD", Convert.ToString(dr["ShMeli"]));
                    HavalehListTempNameFamilyUpdate(Result.CodeMeli.ToString(), Result.Name, Result.LastName);
                }

                catch (Exception)
                {

                }

            }
            sqlcn.Close();
        }
        catch (Exception ex)
        {
            //    Page.Controls.Add(new LiteralControl("<script language=javascript>" + "window.alert('خطا در انجام عملیات')" + "</script>")); return;
        }

    }
    public void CopyToHavaleh()
    {
        try
        {
            HavalehListTempSetTarikh();
            GetHavalehListTemp();
            HavalehUpdateHavalehNumString();

            HavalehListTempUpdateLenMobile();
            //HavalehListTempUpdateLenCodeMeli8();
            //HavalehListTempUpdateLenCodeMeli9();
            //HavalehListTempUpdateLenMobile();

            HavalehGetLogInsert();

        }
        catch (Exception ex)
        {
            Page.Controls.Add(new LiteralControl("<script language=javascript>" + "window.alert('خطا در انجام عملیات')" + "</script>")); return;
        }

    }
    public void GetHavalehListTemp()
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "SELECT * from HavalehListTemp";
            cmd.CommandType = CommandType.Text;
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read() == true)
            {
                try
                {
                   // string tarikh = Convert.ToString(dr["Tarikh"]);
                    string tarikhMain=Convert.ToString(dr["Tarikh"]);
                    //if (tarikh.Length == 8)
                    //{
                    //    tarikhMain = tarikh.Substring(0, 4) + "/" + tarikh.Substring(4, 2) + "/" + tarikh.Substring(6, 2);
                    //}
                    //else
                    //    tarikhMain = tarikh;
                    double hn = Convert.ToDouble(dr["HavalehNum"]);
                    if (IsInsertedBefore(hn) == false)
                        HavalehListInsert(Convert.ToString(dr["radif"]), hn, Convert.ToString(dr["SabtKoodi"]), Convert.ToInt64(dr["Meghdar"]), Convert.ToString(dr["ShMeli"]), Convert.ToString(dr["CodeKargozar"]), tarikhMain, Convert.ToString(dr["Mobile"]), Convert.ToString(dr["Foroshrafteh"]), Convert.ToString(dr["FirstName"]), Convert.ToString(dr["LastName"]), Convert.ToString(dr["VaziyatHavaleh"]));
                }
                catch (Exception ex)
                {

                }
            }
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }
    }
    public void HavalehGetLogInsert()
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
//            cmd.CommandText = "INSERT INTO HavalehGetLog(TarikhJari,TarikhEstelam,Time,Karbar) VALUES('" + ShamsiDate() + "','" + ShamsiDate() + "','" + SaatAlan() + "','" + Session["Login_CodeMeli"].ToString() + "')";
            cmd.CommandText = "INSERT INTO HavalehGetLog(TarikhJari,TarikhEstelam,Time,Karbar) VALUES('" + ShamsiDate() + "','" + ShamsiDate() + "','" + SaatAlan() + "','AutoInsert')";
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }

    }
    public string ShamsiDate()
    {
        string StrDay, StrMonth, date;
        int Day, Month;
        PersianCalendar PCalender = new PersianCalendar();
        Day = PCalender.GetDayOfMonth(DateTime.Now);
        if (Day < 10)
            StrDay = ("0") + Convert.ToString(Day);
        else
            StrDay = Convert.ToString(Day);
        Month = PCalender.GetMonth(DateTime.Now);
        if (Month < 10)
            StrMonth = ("0") + Convert.ToString(Month);
        else
            StrMonth = Convert.ToString(Month);
        //        date = PCalender.GetYear(DateTime.Now) + ("/") + StrMonth + ("/") + StrDay;
        date = PCalender.GetYear(DateTime.Now) + StrMonth + StrDay;
        return date;
    }
    private string SaatAlan()
    {
        DateTime dt = DateTime.Parse(System.DateTime.Now.ToString());
        return dt.ToString("HH:mm");
    }
    public bool IsInsertedBefore(double HavalehNum)
    {
        try
        {
            bool RetVal = false;
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "SELECT HavalehNum from HavalehList where HavalehNum=" + HavalehNum;
            cmd.CommandType = CommandType.Text;
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.HasRows == true)
                RetVal = true;
            sqlcn.Close();
            return RetVal;
        }
        catch (Exception ex)
        {
            return false;
        }


    }
    public void HavalehListTempNameFamilyUpdate(string ShMeli, string Fname, string Lname)
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "update HavalehListTemp set FirstName='" + Fname + "',LastName='" + Lname + "' where ShMeli ='" + ShMeli + "'";
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }
    }
    public void HavalehListInsert(string radif, double HavalehNum, string SabtKoodi, Int64 Meghdar, string ShMeli, string CodeKargozar, string Tarikh, string Mobile, string Foroshrafteh, string FirstName, string LastName, string VaziyatHavaleh)
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "INSERT INTO HavalehList(radif,HavalehNum,SabtKoodi,Meghdar,ShMeli,CodeKargozar,Tarikh,Mobile,Foroshrafteh,FirstName,LastName,IsBatel,VaziyatHavaleh) VALUES(" + radif + "," + HavalehNum + "," + SabtKoodi + "," + Meghdar + "," + ShMeli + "," + CodeKargozar + ",'" + Tarikh + "'," + Mobile + ",'" + Foroshrafteh + "','" + FirstName + "','" + LastName + "','No','" + VaziyatHavaleh + "')";
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }

    }
    public void HavalehListTempInsert(string Data)
    {
        try
        {

            //string s = Data;
            //Int32 l = Data.Length;
            //string vaziyat = Data.Substring(l - 4, 4);
            //string DataMain = Data.Substring(0, l - 5);
            //string cmdTxt;
            //if (vaziyat == "فعال")
            //    cmdTxt = "INSERT INTO HavalehListTemp(radif,HavalehNum,SabtKoodi,Meghdar,ShMeli,CodeKargozar,Tarikh,Mobile,Foroshrafteh,FirstName,LastName,VaziyatHavaleh) VALUES(" + DataMain + ",'No','0','0','Enable')";
            //else
            //    return;
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "INSERT INTO HavalehListTemp(radif,HavalehNum,SabtKoodi,Meghdar,ShMeli,CodeKargozar,Tarikh,Mobile,VaziyatHavaleh,Foroshrafteh,FirstName,LastName) VALUES(" + Data + ",'No','0','0')"; ;
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            sqlcn.Close();



            //string s = Data;
            //Int32 l = Data.Length;
            //string vaziyat = Data.Substring(l - 4, 4);
            //string DataMain = Data.Substring(0, l - 5);
            //string cmdTxt;
            //if (vaziyat == "فعال")
            //    cmdTxt = "INSERT INTO HavalehListTemp(radif,HavalehNum,SabtKoodi,Meghdar,ShMeli,CodeKargozar,Tarikh,Mobile,Foroshrafteh,FirstName,LastName,VaziyatHavaleh) VALUES(" + DataMain + ",'No','0','0','Enable')";
            //else
            //    return;
            //SqlConnection sqlcn = new SqlConnection();
            //sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            //sqlcn.Open();
            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = sqlcn;
            //cmd.CommandText = cmdTxt;
            //cmd.CommandType = CommandType.Text;
            //cmd.ExecuteNonQuery();
            //sqlcn.Close();
        }
        catch (Exception ex)
        {

        }

    }
    public void HavalehListTempDelete()
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "delete from HavalehListTemp";
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }

    }
    public void HavalehListTempSetTarikh()
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "HavalehListTemp_SetTarikhLen_SP";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.ExecuteNonQuery();
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }

    }
    public void HavalehListTempGetFamily()
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "HavalehListTemp_GetNameFamily_SP";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.ExecuteNonQuery();
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }

    }
    public void HavalehListTempUpdateLenCodeMeli8()
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "update HavalehListTemp set ShMeli='00'+ShMeli  WHERE LEN(ShMeli) = 8";
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }

    }
    public void HavalehListTempUpdateLenCodeMeli9()
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "update HavalehListTemp set ShMeli='0'+ShMeli  WHERE LEN(ShMeli) = 9";
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }

    }
    public void HavalehListTempUpdateLenMobile()
    {
        try
        {
            SqlConnection sqlcn = new SqlConnection();
            sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
            sqlcn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlcn;
            cmd.CommandText = "update HavalehListTemp set Mobile='0'+Mobile  WHERE LEN(Mobile) <> 11";
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            sqlcn.Close();
        }
        catch (Exception ex)
        {

        }
    }
    public void HavalehUpdateHavalehNumString()
    {

        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = sqlcn;
        cmd.CommandText = "update HavalehList set HavalehNumString=CAST(CAST(HavalehNum AS decimal(30,0)) AS NVARCHAR(100))";
        cmd.CommandType = CommandType.Text;
        cmd.ExecuteNonQuery();
        sqlcn.Close();
    }
   
}
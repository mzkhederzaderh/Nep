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
            ErsalToPayeshAuto();

            LblResult.Text = "عملیات با موفقیت انجام شد";
        }
        catch (Exception ex)
        {
            //  Page.Controls.Add(new LiteralControl("<script language=javascript>" + "window.alert('خطا در انجام عملیات')" + "</script>")); return;
        }

    }
    private void ErsalToPayeshAuto()
    {
        int i = 1;
        string ret;
        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = sqlcn;
        cmd.CommandText = "SELECT  Code FROM  dbo.AnbarOutPut WHERE  (S1 <> '') AND (S1 <> '0') AND (S1 <> 'Dasti') AND (Tarikh >= N'1402/12/01') AND (S2 = N'0') AND (B3 = 0) AND (LEN(S1) > 9)";
        cmd.CommandType = CommandType.Text;
        cmd.ExecuteNonQuery();
        SqlDataReader dr;
        dr = cmd.ExecuteReader();
        while (dr.Read())
        {

            ret = SendOutputToPayesh(dr["Code"].ToString());
        }
        sqlcn.Close();
    }
    protected string SendOutputToPayesh(string MCode)
    {

        Int32 noi_sanad, cod_malek, cod_anbar_mabda, shom_barnam, shom_factor, cod_kargozar;

        string tar_barnam, serial_barnameh, tar_factor, sabt_koodi, shom_maja, tarikh_marja, cod_mli_keshavarz, nam_keshavarz, nam_kahnevadegi_keshavarz, mobile_keshavarz, namekarbari, pass, RetVal = "OK";
        double meghdar, fi;

        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlDataReader MyReader;
        SqlDataAdapter sqladp = new SqlDataAdapter();
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandText = "AnbarOutPut_SP";
            sqlcmd.Parameters.AddWithValue("@InParam1", MCode);
            sqlcmd.Parameters.AddWithValue("@InParam2", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam3", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam4", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam5", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam6", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam7", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam8", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam9", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam10", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam11", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam12", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam13", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam14", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam15", "-1");
            sqlcmd.Parameters.AddWithValue("@InSP_Name", "SendOutput");
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.Connection = sqlcn;
            sqladp.SelectCommand = sqlcmd;
            MyReader = sqlcmd.ExecuteReader();
            while (MyReader.Read())
            {
                noi_sanad = Convert.ToInt32(MyReader["noi_sanad"]);
                cod_malek = Convert.ToInt32(MyReader["cod_malek"]);
                cod_anbar_mabda = Convert.ToInt32(MyReader["cod_anbar_mabda"]);
                shom_barnam = 0;// Convert.ToInt32(MyReader["shom_barnam"]);
                tar_barnam = MyReader["tar_barnam"].ToString().Replace("/", "");
                //serial_barnameh = MyReader["serial_barnameh"].ToString();
                serial_barnameh = MyReader["shom_barnam"].ToString();
                shom_factor = Convert.ToInt32(MyReader["shom_factor"]);
                tar_factor = MyReader["tar_factor"].ToString().Replace("/", "");
                cod_mli_keshavarz = MyReader["cod_mli_keshavarz"].ToString();
                nam_keshavarz = MyReader["nam_keshavarz"].ToString();
                nam_kahnevadegi_keshavarz = MyReader["nam_kahnevadegi_keshavarz"].ToString();
                mobile_keshavarz = MyReader["mobile_keshavarz"].ToString();
                cod_kargozar = Convert.ToInt32(MyReader["cod_kargozar"]);
                sabt_koodi = MyReader["sabt_koodi"].ToString();
                meghdar = Convert.ToDouble(MyReader["meghdar"]);
                fi = Convert.ToDouble(MyReader["fi"]);
                shom_maja = MyReader["shom_maja"].ToString();
                tarikh_marja = MyReader["tarikh_marja"].ToString().Replace("/", "");
                namekarbari = "enttaksrv";
                pass = "E02ksr@1";
                var service = new Tozie.H0302Client();
                var ResultAcc = service.payesh_sbt(noi_sanad, cod_malek, cod_anbar_mabda, shom_barnam, tar_barnam, serial_barnameh, shom_factor, tar_factor, cod_mli_keshavarz, nam_keshavarz, nam_kahnevadegi_keshavarz, mobile_keshavarz, cod_kargozar, sabt_koodi, meghdar, fi, shom_maja, tarikh_marja, namekarbari, pass);
                string s = ResultAcc[0].ToString();
                if (ResultAcc[0].ToString() == "0")
                {
                    UpdateOutputCode(ResultAcc[5].ToString(), MCode);
                    RetVal = "OK";
                }
                else
                if ((ResultAcc[0].ToString() == "1") && (ResultAcc[1].ToString().Contains("unique constraint") == true))
                {
                    UpdateOutputCode(ResultAcc[5].ToString(), MCode);
                    RetVal = "OK";
                }
                else
                if (ResultAcc[0].ToString() == "1")
                {
                    UpdateOutputErrorCode(ResultAcc[5].ToString(), ResultAcc[1].ToString(), MCode);
                    RetVal = "OK";
                }
                else
                {
                    RetVal = ResultAcc[1].ToString();
                }
            }
            MyReader.Close();
            return RetVal;
            // this.Controls.Add(new LiteralControl("<script language=javascript>" + "window.alert('عملیات با موفقیت انجام شد')" + "</script>"));
        }
        catch (Exception ex)
        {
            return RetVal;
            this.Controls.Add(new LiteralControl("<script language=javascript>" + "window.alert('خطادر انجام عملیات')" + "</script>"));
        }
        finally
        {

            sqlcn.Close();
        }
    }
    protected void UpdateOutputCode(string CodeSabtdarPayesh, string mCode2)
    {
        string FullnameDateTime = Session["NameUser"].ToString() + " " + Session["FamilyUser"] + "=>" + Functions.ShamsiDate() + "=>" + SaatAlan();

        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlDataReader MyReader;
        SqlDataAdapter sqladp = new SqlDataAdapter();
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandText = "AnbarOutPut_SP";
            sqlcmd.Parameters.AddWithValue("@InParam1", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam2", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam3", CodeSabtdarPayesh);
            sqlcmd.Parameters.AddWithValue("@InParam4", FullnameDateTime);
            sqlcmd.Parameters.AddWithValue("@InParam5", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam6", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam7", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam8", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam9", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam10", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam11", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam12", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam13", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam14", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam15", mCode2);
            sqlcmd.Parameters.AddWithValue("@InSP_Name", "UpdateOutputCode_Auto");
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.Connection = sqlcn;
            sqladp.SelectCommand = sqlcmd;
            MyReader = sqlcmd.ExecuteReader();
            MyReader.Close();
        }
        finally
        {
            sqlcn.Close();
        }
    }

    protected void UpdateOutputErrorCode(string CodeSabtdarPayesh, string ErrorDetail, string mCode2)
    {
        string FullnameDateTime = Session["NameUser"].ToString() + " " + Session["FamilyUser"] + "=>" + Functions.ShamsiDate() + "=>" + SaatAlan();

        SqlConnection sqlcn = new SqlConnection();
        sqlcn.ConnectionString = ConfigurationManager.ConnectionStrings["NahadehWeb"].ConnectionString;
        sqlcn.Open();
        SqlDataReader MyReader;
        SqlDataAdapter sqladp = new SqlDataAdapter();
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandText = "AnbarOutPut_SP";
            sqlcmd.Parameters.AddWithValue("@InParam1", "Error");
            sqlcmd.Parameters.AddWithValue("@InParam2", CodeSabtdarPayesh);
            sqlcmd.Parameters.AddWithValue("@InParam3", ErrorDetail);
            sqlcmd.Parameters.AddWithValue("@InParam4", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam5", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam6", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam7", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam8", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam9", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam10", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam11", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam12", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam13", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam14", "-1");
            sqlcmd.Parameters.AddWithValue("@InParam15", mCode2);
            sqlcmd.Parameters.AddWithValue("@InSP_Name", "UpdateOutputErrorCode");
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.Connection = sqlcn;
            sqladp.SelectCommand = sqlcmd;
            MyReader = sqlcmd.ExecuteReader();
            MyReader.Close();
        }
        finally
        {
            sqlcn.Close();
        }
    }

    private string SaatAlan()
    {
        DateTime dt = DateTime.Parse(System.DateTime.Now.ToString());
        return dt.ToString("HH:mm");
    }




}
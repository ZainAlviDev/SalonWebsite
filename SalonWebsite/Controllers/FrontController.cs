using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonWebsite.Models;

namespace SalonWebsite.Controllers
{
    public class FrontController : Controller
    {
        public static SqlConnection cn;
        public IActionResult Index()
        {
            string str = @"Data Source=DESKTOP-V08LBJK;initial catalog=SalonWeb;integrated security=true;";
            cn = new SqlConnection(str);
            try
            {
                cn.Open();
                ViewData["Message"] = "Connection Build";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
            return View();
        }
        [HttpPost]
        public IActionResult Login(Login l)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                string query = "select * from Users where Email=@email and Password=@password";
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter();
                cmd.Connection = cn;
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@email", l.Email);
                cmd.Parameters.AddWithValue("@password", l.Password);
                da.SelectCommand = cmd;
                cmd.ExecuteNonQuery();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    HttpContext.Session.SetString("UserID", dt.Rows[0]["UserID"].ToString());
                    HttpContext.Session.SetString("UserName", dt.Rows[0]["Name"].ToString());

                    return View("Index");
                }
                else
                {
                    ViewData["Message"] = "Invalid UserName or Password";
                }
            }
            catch (SqlException ex) { ViewData["Message"] = ex.Message; }
            return View();
        }
        public IActionResult Logout()
        {

            HttpContext.Session.Clear();

            return RedirectToAction("Index");
        }
        public IActionResult Signup()
        {
            
            return View();
        }
        [HttpPost]
        
        public IActionResult Signup(signup s)
        {

            try
            {
                SqlCommand cmd = new SqlCommand();
                string query = "insert into Users(Name,Contact,Email,Password) values(@Name,@Contact,@Email,@Password)";
                cmd.Connection = cn;
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Contact", s.Contact);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Password", s.Password);


                cmd.ExecuteNonQuery();
                ViewData["Message"] = "Account Createded successfully";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
            
            return View();
        }

        public IActionResult Login()
        {

            return View();
        }
        public static int did;
        public static string t;

        public IActionResult Booking()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult Booking(Booking s)
        {
            string query;
                try
                {
                    SqlCommand cmd = new SqlCommand();
                if (s.Type == "Package")
                {
                     query = "insert into Bookings(BName,BContact,BDate,BTime,CDate,UserID,PackageID,BStatus) values(@BName,@BContact,@BDate,@BTime,@CDate,@UserID,@DealID,@BStatus)";
                    cmd.Connection = cn;
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@BName", s.BName);
                    cmd.Parameters.AddWithValue("@BContact", s.BContact);
                    cmd.Parameters.AddWithValue("@UserID", HttpContext.Session.GetString("UserID"));
                    cmd.Parameters.AddWithValue("@BDate", s.BDate);
                    cmd.Parameters.AddWithValue("@BTime", s.BTime);
                    cmd.Parameters.AddWithValue("@CDate", DateTime.Now.ToShortDateString());

                    cmd.Parameters.AddWithValue("@DealID", s.DealID);
                    cmd.Parameters.AddWithValue("@BStatus", "Request");

                    cmd.ExecuteNonQuery();
                    ViewData["Message"] = "Package Booking Placed successfully";

                }
                else
                {
                     query = "insert into Bookings(BName,BContact,BDate,BTime,CDate,UserID,DealID,BStatus) values(@BName,@BContact,@BDate,@BTime,@CDate,@UserID,@DealID,@BStatus)";

                    cmd.Connection = cn;
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@BName", s.BName);
                    cmd.Parameters.AddWithValue("@BContact", s.BContact);
                    cmd.Parameters.AddWithValue("@UserID", HttpContext.Session.GetString("UserID"));
                    cmd.Parameters.AddWithValue("@BDate", s.BDate);
                    cmd.Parameters.AddWithValue("@BTime", s.BTime);
                    cmd.Parameters.AddWithValue("@CDate", DateTime.Now.ToShortDateString());

                    cmd.Parameters.AddWithValue("@DealID", s.DealID);
                    cmd.Parameters.AddWithValue("@BStatus", "Request");

                    cmd.ExecuteNonQuery();
                    ViewData["Message"] = "Deal Booking Placed successfully";

                }



            }
                catch (SqlException ex)
                {
                    ViewData["Message"] = ex.Message;
                }
            return View();
            /*
                 try
                 {
                     SqlCommand cmd = new SqlCommand();
                     string query = "insert into Bookings(BName,BContact,BDate,BTime,CDate,UserID,PackageID) values(@BName,@BContact,@BDate,@BTime,@CDate,@UserID,@PackageID)";
                     cmd.Connection = cn;
                     cmd.CommandText = query;
                     cmd.Parameters.AddWithValue("@BName", s.BName);
                     cmd.Parameters.AddWithValue("@BContact", s.BContact);
                     cmd.Parameters.AddWithValue("@UserID", s.UserID);
                     cmd.Parameters.AddWithValue("@BDate", s.BDate);
                     cmd.Parameters.AddWithValue("@BTime", s.BTime);
                     cmd.Parameters.AddWithValue("@CDate", DateTime.Now.ToShortDateString());

                     cmd.Parameters.AddWithValue("@PackageID", d[1]);


                     cmd.ExecuteNonQuery();
                     ViewData["Message"] = "Package Booking Placed successfully";
                 }
                 catch (SqlException ex)
                 {
                     ViewData["Message"] = ex.Message;
                 }*/


        }
        public IActionResult Contact()
        {

            return View();
        }
        public IActionResult Services()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from  Packages  order by ServiceID asc";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Packages"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from  Services a left join Salon b on a.SalonID=b.SalonID  order by a.ServiceID asc";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Services"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }
        public IActionResult Deals()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from Deals a left join Salon b on a.SalonID=b.SalonID";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Deals"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }
        public IActionResult MyBooking()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from Bookings a left join Users b on a.UserID=b.UserID left join Packages c on a.PackageID=c.PackageID left join Services d on c.ServiceID=d.ServiceID left join Salon x on d.SalonID=x.SalonID where a.PackageID is not null and a.UserID=@uid ";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                cmd6.Parameters.AddWithValue("@uid", HttpContext.Session.GetString("UserID"));

                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                if (dt6.Rows.Count > 0)
                {
                    ViewData["BookingPackage"] = dt6;

                }
                SqlCommand cmd2 = new SqlCommand();
                string query2 = "select * from Bookings a left join Users b on a.UserID=b.UserID left join Deals c on a.DealID=c.DealID left join salon x on c.SalonID=x.SalonID where a.DealID is not null and a.UserID=@uid";
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter();
                cmd2.Connection = cn;
                cmd2.CommandText = query2;
                cmd2.Parameters.AddWithValue("@uid", HttpContext.Session.GetString("UserID"));

                da2.SelectCommand = cmd2;
                cmd2.ExecuteNonQuery();
                da2.Fill(dt2);
                if (dt2.Rows.Count > 0)
                {
                    ViewData["BookingDeal"] = dt2;
                }
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }
      
    }
}

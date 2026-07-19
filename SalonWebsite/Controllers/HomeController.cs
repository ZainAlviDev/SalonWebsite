using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SalonWebsite.Models;

namespace SalonWebsite.Controllers
{
    public class HomeController : Controller
    {
       
        public static SqlConnection cn;

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("AdminID") != null)
            {
                try
                {
                    SqlCommand cmd6 = new SqlCommand();
                    string query6 = "select * from Bookings a left join Users b on a.UserID=b.UserID left join Packages c on a.PackageID=c.PackageID left join Services d on c.ServiceID=d.ServiceID left join Salon x on d.SalonID=x.SalonID where a.PackageID is not null and a.BStatus=@status ";
                    DataTable dt6 = new DataTable();
                    SqlDataAdapter da6 = new SqlDataAdapter();
                    cmd6.Connection = cn;
                    cmd6.CommandText = query6;
                    cmd6.Parameters.AddWithValue("@status", "Request");

                    da6.SelectCommand = cmd6;
                    cmd6.ExecuteNonQuery();
                    da6.Fill(dt6);
                    if (dt6.Rows.Count > 0)
                    {
                        ViewData["BookingPackage"] = dt6;

                    }
                    SqlCommand cmd2 = new SqlCommand();
                    string query2 = "select * from Bookings a left join Users b on a.UserID=b.UserID left join Deals c on a.DealID=c.DealID left join Salon x on a.SalonID=x.SalonID where a.DealID is not null and a.BStatus=@status";
                    DataTable dt2 = new DataTable();
                    SqlDataAdapter da2 = new SqlDataAdapter();
                    cmd2.Connection = cn;
                    cmd2.CommandText = query2;
                    cmd2.Parameters.AddWithValue("@status", "Request");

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
            else
            {
                return RedirectToAction("Login");
            }
        }

        public IActionResult Login()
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
                string query = "select * from Admin where Email=@email and Password=@password";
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
                    HttpContext.Session.SetString("AdminID", dt.Rows[0]["AdminID"].ToString());
                    HttpContext.Session.SetString("AdminName", dt.Rows[0]["AdminName"].ToString());

                    return View("Index");
                }
                else
                {
                    ViewData["Message"] = "Invalid UserName or Password";
                }
            }
            catch(SqlException ex) { ViewData["Message"] = ex.Message; }
            return View();
        }
        public IActionResult Logout()
        {
            
            HttpContext.Session.Clear();

            return RedirectToAction("Index");
        }
        public IActionResult AddSalon()
        {
            return View();
        }
        private readonly IHostingEnvironment _environment;
        public HomeController(IHostingEnvironment environment)
        {
            _environment = environment ?? throw new ArgumentNullException(nameof(environment));
        }
        [HttpPost]
        public IActionResult AddSalon(Salon s, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Content("file not selected");

            var path = Path.Combine(_environment.WebRootPath, "images", Path.GetFileName(file.FileName));

            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            try
            {
                SqlCommand cmd = new SqlCommand();
                string query = "insert into Salon(SalonName,Owner,Contact,Location,Logo) values(@SalonName,@Owner,@Contact,@Location,@Logo)";
                cmd.Connection = cn;
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@SalonName", s.SalonName);
                cmd.Parameters.AddWithValue("@Owner", s.Owner);
                cmd.Parameters.AddWithValue("@Contact", s.Contact);
                cmd.Parameters.AddWithValue("@Location", s.Location);
                cmd.Parameters.AddWithValue("@Logo", Path.GetFileName(path));
                cmd.ExecuteNonQuery();
                ViewData["Message"] = "Salon Added successfully";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
            return View();
        }
        public IActionResult ViewSalon()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from Salon";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Salon"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }
        public IActionResult AddService()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from  Salon";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Salon"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }
        [HttpPost]
        public IActionResult AddService(Services s)
        {
          
            try
            {
                SqlCommand cmd = new SqlCommand();
                string query = "insert into Services(SalonID,ServiceName) values(@SalonID,@ServiceName)";
                cmd.Connection = cn;
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@SalonID", s.SalonID);
                cmd.Parameters.AddWithValue("@ServiceName", s.ServiceName);
               
                cmd.ExecuteNonQuery();
                ViewData["Message"] = "Service Added successfully";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from  Salon";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Salon"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }


        public IActionResult ViewServices()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from Services a left join Salon b on a.SalonID=b.SalonID";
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


        public IActionResult AddPackage()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from  Services";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Service"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }
        [HttpPost]
        public IActionResult AddPackage(Packages s, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Content("file not selected");
            
            var path = Path.Combine(_environment.WebRootPath, "images", Path.GetFileName(file.FileName));

            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            try
            {
                SqlCommand cmd = new SqlCommand();
                string query = "insert into Packages(PackageName,ServiceID,Description,Price,Photo) values(@PackageName,@ServiceID,@Description,@Price,@Photo)";
                cmd.Connection = cn;
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@PackageName", s.PackageName);
                cmd.Parameters.AddWithValue("@ServiceID", s.ServiceID);
                cmd.Parameters.AddWithValue("@Description", s.Description);
                cmd.Parameters.AddWithValue("@Price", s.Price);
                cmd.Parameters.AddWithValue("@Photo", Path.GetFileName(path));
                cmd.ExecuteNonQuery();
                ViewData["Message"] = "Service Package Added successfully";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from  Services";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Service"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }
        public IActionResult ViewPackages()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from Packages a left join Services b on a.ServiceID=b.ServiceID";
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
            return View();
        }


        public IActionResult AddDeal()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from  Salon";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Salon"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }
        [HttpPost]
        public IActionResult AddDeal(Deals s, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Content("file not selected");

            var path = Path.Combine(_environment.WebRootPath, "images", Path.GetFileName(file.FileName));

            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            try
            {
                SqlCommand cmd = new SqlCommand();
                string query = "insert into Deals(DealName,Description,Price,FromDate,ToDate,Photo,SalonID) values(@DealName,@Description,@Price,@FromDate,@ToDate,@Photo,@SalonID)";
                cmd.Connection = cn;
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@DealName", s.DealName);
                cmd.Parameters.AddWithValue("@Description", s.Description);
                cmd.Parameters.AddWithValue("@Price", s.Price);
                cmd.Parameters.AddWithValue("@FromDate", s.FromDate);
                cmd.Parameters.AddWithValue("@ToDate", s.ToDate);
                cmd.Parameters.AddWithValue("@SalonID", s.SalonID);

                cmd.Parameters.AddWithValue("@Photo", Path.GetFileName(path));
                cmd.ExecuteNonQuery();
                ViewData["Message"] = "Deal Added successfully";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from  Salon";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Salon"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View();
        }
        public IActionResult ViewDeals()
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

        public IActionResult ViewBR()
        {
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from Bookings a left join Users b on a.UserID=b.UserID left join Packages c on a.PackageID=c.PackageID  left join Services d on c.ServiceID=d.ServiceID left join Salon x on d.SalonID=x.SalonID where a.PackageID is not null  ";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;

                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                if (dt6.Rows.Count > 0)
                {
                    ViewData["BookingPackage"] = dt6;

                }
                SqlCommand cmd2 = new SqlCommand();
                string query2 = "select * from Bookings a left join Users b on a.UserID=b.UserID left join Deals c on a.DealID=c.DealID left join salon x on c.SalonID=x.SalonID where a.DealID is not null ";
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter();
                cmd2.Connection = cn;
                cmd2.CommandText = query2;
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

        public IActionResult DeleteSalon(int id)
        {
            try
            {
                SqlCommand cmd3 = new SqlCommand();
                string query3 = "Delete from Salon where SalonID=@SalonID";
                cmd3.Connection = cn;
                cmd3.CommandText = query3;
                cmd3.Parameters.AddWithValue("@SalonID", id);
                cmd3.ExecuteNonQuery();
                ViewData["Message"] = "Record Deleted Successfully.";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from Salon";
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter();
                cmd6.Connection = cn;
                cmd6.CommandText = query6;
                da6.SelectCommand = cmd6;
                cmd6.ExecuteNonQuery();
                da6.Fill(dt6);
                ViewData["Salon"] = dt6;
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;

            }
            return View("ViewSalon");
        }
        public IActionResult DeleteService(int id)
        {
            try
            {
                SqlCommand cmd3 = new SqlCommand();
                string query3 = "Delete from Services where ServiceID=@ServiceID";
                cmd3.Connection = cn;
                cmd3.CommandText = query3;
                cmd3.Parameters.AddWithValue("@ServiceID", id);
                cmd3.ExecuteNonQuery();
                ViewData["Message"] = "Record Deleted Successfully.";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from Services a left join Salon b on a.SalonID=b.SalonID";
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
            return View("ViewServices");
        }

        public IActionResult DeletePackage(int id)
        {
            try
            {
                SqlCommand cmd3 = new SqlCommand();
                string query3 = "Delete from Packages where PackageID=@PackageID";
                cmd3.Connection = cn;
                cmd3.CommandText = query3;
                cmd3.Parameters.AddWithValue("@PackageID", id);
                cmd3.ExecuteNonQuery();
                ViewData["Message"] = "Record Deleted Successfully.";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
            try
            {
                SqlCommand cmd6 = new SqlCommand();
                string query6 = "select * from Packages a left join Services b on a.ServiceID=b.ServiceID";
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
            return View("ViewPackages");
        }
        public IActionResult DeleteDeal(int id)
        {
            try
            {
                SqlCommand cmd3 = new SqlCommand();
                string query3 = "Delete from Deals where DealID=@DealID";
                cmd3.Connection = cn;
                cmd3.CommandText = query3;
                cmd3.Parameters.AddWithValue("@DealID", id);
                cmd3.ExecuteNonQuery();
                ViewData["Message"] = "Record Deleted Successfully.";
            }
            catch (SqlException ex)
            {
                ViewData["Message"] = ex.Message;
            }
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
            return View("ViewDeals");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

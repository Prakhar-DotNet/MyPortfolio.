using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace MyPortfolio.Controllers
{
    public class HomeController : Controller
    {
       public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(string name,string email, string mobile, string subject,string message)
        {
            string ConStr = "Data Source=SANATANI\\SQLEXPRESS;Initial Catalog=Portfolio;Integrated Security=True;Encrypt=False";
            try
            {
                SqlConnection con = new SqlConnection(ConStr);
                string Query = "INSERT INTO Contact(Fullname,Email,Mobile, Subject,Message)VALUES (@Fullname, @Email, @Mobile, @Subject, @Message)";
                SqlCommand cmd = new SqlCommand(Query, con);
                cmd.Parameters.AddWithValue("@FullName", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Mobile", mobile);
                cmd.Parameters.AddWithValue("@Subject", subject);
                cmd.Parameters.AddWithValue("@Message", message);
                if(con.State==System.Data.ConnectionState.Closed)
                {
                    con.Open();
                }

             
                 int result = cmd.ExecuteNonQuery();
                if(result > 0)
                {
                    return Content("<script>alert('Contact Saved Successfully');location.href='/home/index'</script>", "text/html");
                }
                else
                {
                    return Content("<script>alert('Contact Not Saved Successfully');location.href='/home/index'</script>","text/html");
                }
               
            }
            catch(Exception ex)
            {
                return Content("<script>alert('Contact Not Saved Successfully');location.href='/home/index'</script>", "text/html");
            }
            return View();
        }
        public ActionResult SetSession()
        {
            Session["Username"] = "Prakhar";
            Session["Mobile"] = "9219550000";
            TempData["TempEmail"] = "pandey@gmail.com";
            return RedirectToAction("GetSession");
        }
        public ViewResult GetSession()
        {
            return View();
        }
        public ViewResult login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult login(string UserName, string Password, string Mobile)

        {
            Session["Login_UserName"] = UserName;
            Session["Login_Password"]= Password;
            Session["Login_Mobile"]= Mobile;
            return RedirectToAction("ContactData");
        }
        public ActionResult ContactData()
        {
            if(Session["Login_UserName"]!= null && Session["Login_Password"] != null)
            {
                if (Session["Login_UserName"].ToString() == "Techpile" && Session["Login_Password"].ToString() ==
                    "Techpile@123")
                {
                    string ConStr = "Data Source=SANATANI\\SQLEXPRESS;Initial Catalog=Portfolio;Integrated Security=True;Encrypt=False";
                    SqlConnection con = new SqlConnection(ConStr);
                    String Query = "Select ContactID, FullName, Email, Mobile, Subject, Message FROM Contact";
                    SqlCommand cmd= new SqlCommand(Query, con);
                    SqlDataAdapter adpater = new SqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adpater.Fill(table);
                    return View(table);
                }
                else
                {
                    return Content("<script>alert('Invalid Credentials Please try again'); location.href= '/home/login'</script>", "text/html");
                }
            }
            else
            {
                return Content("<script>alert('Please login first');location.href='/home/login'</script>", "text/html");
            }
        }
    }
}
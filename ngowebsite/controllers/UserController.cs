using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ngowebsite.Models;
using System.Drawing;

namespace ngowebsite.controllers
{
    public class UserController : Controller
    {
        private myContext _mycontext;
        private IWebHostEnvironment _env;

        public UserController(myContext mycontext, IWebHostEnvironment env)
        {
            _mycontext = mycontext;
            _env = env;

        }
        public IActionResult home()
        {
            return View();
        }
        public IActionResult partners()
        {
            var row = _mycontext.tbl_ngo.ToList();


            return View(row);
        }

        public IActionResult faqfetch()
        {
            var row = _mycontext.tbl_faq.ToList();


            return View(row);
        }

        public IActionResult contact()
        {
            return View();
        }
        [HttpPost]
        public IActionResult contact(Contact con)
        {
            _mycontext.tbl_contact.Add(con);
            _mycontext.SaveChanges();
            return View();
        }

        //donation work
        public IActionResult donation()
        {
            var user = HttpContext.Session.GetString("user_session");
            if (user != null)
            {
                ViewBag.getdonation = _mycontext.tbl_niche.ToList();
                return View();
            }
            else
            {
                return RedirectToAction("loginuser");
            }
          
            
        }
        [HttpPost]
        public IActionResult donation(donate d)
        {

            _mycontext.tbl_donate.Add(d);
            _mycontext.SaveChanges();
            TempData["message"] = "you donate the amount successfully ";
            return RedirectToAction("donation");
        }
       
       

        public IActionResult checkout()
        {

            return View();
        }



        //register user

        public IActionResult reguser()
        {
            return View();
        }
        [HttpPost]
        public IActionResult reguser(tbluser u)
        {
            /*insert query*/
            _mycontext.tbl_user.Add(u);
            _mycontext.SaveChanges();
            TempData["register"] = "you have successfully registered ";

            return RedirectToAction("loginuser");
        }

        public IActionResult loginuser()
        {
            return View();
        }
        [HttpPost]
        public IActionResult loginuser(string Username, string Userpassword)
        {

            var admin_data = _mycontext.tbl_user.FirstOrDefault(user => user.user_name == Username);
            if (admin_data != null && admin_data.user_password == Userpassword)
            {
                HttpContext.Session.SetString("user_session", admin_data.user_id.ToString());
                return RedirectToAction("donation");
            }
            else
            {
                return View();
            }

            


        }
        //about us
        public IActionResult wedofetch()
        {
             var row=_mycontext.tbl_wedo.ToList();
            return View(row);
        }

        public IActionResult missionfetch()
        {
            var row = _mycontext.tbl_mission.ToList();
            return View(row);
        }

        public IActionResult teamfetch()
        {
            var row = _mycontext.tbl_team.ToList();
            return View(row);
        }
        public IActionResult careerfetch()
        {
            var row = _mycontext.tbl_career.ToList();
            return View(row);
        }

        public IActionResult achievefetch()
        {
            var row = _mycontext.tbl_achieve.ToList();
            return View(row);
        }
        public IActionResult supportfetch()
        {
            var row = _mycontext.tbl_supporter.ToList();
            return View(row);
        }
        public IActionResult readfetch()
        {
            var row = _mycontext.tbl_read.ToList();
            return View(row);
        }
        public IActionResult galleryfetch()
        {
            var row = _mycontext.tbl_gallery.ToList();
            return View(row);
        }
    }
}

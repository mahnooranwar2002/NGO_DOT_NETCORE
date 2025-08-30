using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ngowebsite.Models;

namespace ngowebsite.controllers
{
    public class AdminController : Controller
    {
        private myContext _mycontext;
        private IWebHostEnvironment _env;

        public AdminController(myContext mycontext, IWebHostEnvironment env)
        {
            _mycontext = mycontext;
            _env = env;

        }
        public IActionResult adminhome()
        {
             var user = HttpContext.Session.GetString("admin_session");


             if (user != null)
             {
                 /*ngo count*/
                var ngo_count = _mycontext.tbl_ngo.Count();
                TempData["ngo"]=ngo_count;
                /*Contact count*/
                var contact_count = _mycontext.tbl_contact.Count();
                TempData["contact"] = contact_count;
                /*donation count*/
                var donation_count = _mycontext.tbl_donate.Count();
                TempData["donation"] = donation_count;
                /*user count*/
                var user_count = _mycontext.tbl_user.Count();
                TempData["user"] = user_count;

                /*admin name fetch*/
                var userdata = _mycontext.tbl_admin.Where(e => e.adm_id == int.Parse(user)).ToList();
                 return View(userdata);

             }
             else
             {
                 return RedirectToAction("logadmin");
             }

        }

        public IActionResult regadmin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult regAdmin(tbladmin u)
        {
        /*insert query*/
            _mycontext.tbl_admin.Add(u);
            _mycontext.SaveChanges();
            return RedirectToAction("logadmin");
        }
        public IActionResult adminfetch()
        {
           var row=_mycontext.tbl_admin.ToList();
            return View(row);
        }
        public IActionResult adminprofile(int id)
        {
            /*   var details = _mycontext.tbl_admin.FirstOrDefault(n => n.adm_id == id);*/
            var details = _mycontext.tbl_admin.Find(id);
            return View(details);
        }
        


        public IActionResult logadmin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult logAdmin(string Uname, string Upassword)
        {

            var admin_data = _mycontext.tbl_admin.FirstOrDefault(admin => admin.adm_name == Uname);
            if (admin_data != null && admin_data.adm_password == Upassword)
            {
                HttpContext.Session.SetString("admin_session", admin_data.adm_id.ToString());
                return RedirectToAction("adminhome");
            }
            else
            {
                return View();
            }

        }
        public IActionResult logoutadmin()
        {
            HttpContext.Session.Remove("admin_session");
            return RedirectToAction("logadmin");
        }

        /*user register fetch*/

        public IActionResult userfetch()
        {
            var row = _mycontext.tbl_user.ToList();
            return View(row);
        }

        /* for ngo*/

        public IActionResult ngo()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ngo(IFormFile ngo_image, ngo engio)
        {
            


            /*            to upload file in wwwroot / imgepath
            */
            string fileName = Path.GetFileName(ngo_image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath, "ngoimages", fileName);
            /*            2nd
            *//*            to create folder for sepaerate user we create directory
            *//*            Directory.CreateDirectory(directorypath);
            *//*            3rd
            *//*            string filePath = Path.Combine(directorypath, fileName);*/
            FileStream fs = new FileStream(directorypath, FileMode.Create);
            ngo_image.CopyTo(fs);
            /*            to upload image in database
            */
            /*null value shows if we not wrote this line*/
            engio.ngo_image = fileName;
            _mycontext.tbl_ngo.Add(engio);
            _mycontext.SaveChanges();


            return View();
        }

        public IActionResult ngoupdate(int id)
        {
            var upd = _mycontext.tbl_ngo.Find(id);
            return View(upd);
        }


        [HttpPost]
        public IActionResult ngoupdate(IFormFile ngo_image, ngo user)
        {
            /*            to create folder of user 1st
            */
            string username = user.ngo_name;

            /*            to upload file in wwwroot / imgepath
            */
            string fileName = Path.GetFileName(ngo_image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath, "ngoimages", fileName);
            /*            2nd
            *//*            to create folder for sepaerate user we create directory
            *//*            Directory.CreateDirectory(directorypath);
            *//*            3rd
            *//*            string filePath = Path.Combine(directorypath, fileName);*/
            FileStream fs = new FileStream(directorypath, FileMode.Create);
            ngo_image.CopyTo(fs);
            /*            to upload image in database
            */
            user.ngo_image = fileName;
            _mycontext.tbl_ngo.Update(user);
            _mycontext.SaveChanges();

            return RedirectToAction("ngofetch");
        }
        public IActionResult ngofetch()
        {
            var row = _mycontext.tbl_ngo.ToList();


            return View(row);
        }

        public IActionResult ngodetails(int id)
        {
            var details = _mycontext.tbl_ngo.FirstOrDefault(n => n.ngo_id == id);
            return View(details);
        }
        public IActionResult ngodelete(int id)
        {
            var find = _mycontext.tbl_ngo.Find(id);
            _mycontext.tbl_ngo.Remove(find);
            _mycontext.SaveChanges();
            return RedirectToAction("ngofetch");
        }

        public IActionResult faq()
        {
            return View();
        }
        [HttpPost]
        public IActionResult faq(faq f )
        {
            _mycontext.tbl_faq.Add(f);
            _mycontext.SaveChanges();
            return View();
        }

        public IActionResult adminfaqfetch()
        {
            var row = _mycontext.tbl_faq.ToList();


            return View(row);
        }
        public IActionResult deletefaq(int id)
        {
            var rem = _mycontext.tbl_faq.Find(id);
            _mycontext.tbl_faq.Remove(rem);
            _mycontext.SaveChanges();
            return RedirectToAction("adminfaqfetch");
        }
        public IActionResult updatefaq(int id)
        {
             var data=_mycontext.tbl_faq.Find(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult updatefaq(faq fa)
        {
            _mycontext.tbl_faq.Update(fa);
            _mycontext.SaveChanges();
            return RedirectToAction("adminfaqfetch");
        }

        public IActionResult fetchcontact()
        {
            var fetch = _mycontext.tbl_contact.ToList();
            return View(fetch);
        }

        public IActionResult delcontact(int id)
        {
            var del = _mycontext.tbl_contact.Find(id);
            _mycontext.tbl_contact.Remove(del);
            _mycontext.SaveChanges();
            return RedirectToAction("fetchcontact");
        }

        public IActionResult updcontact(int id)
        {
            var upd = _mycontext.tbl_contact.Find(id);
            return View(upd);

        }
        [HttpPost]
        public IActionResult updcontact(Contact con)
        {
            _mycontext.tbl_contact.Update(con);
            _mycontext.SaveChanges();
            return RedirectToAction("fetchcontact");
        }


        //donation work

        // 1. category
        public IActionResult nichee()
        {
            return View();
        }
        [HttpPost]
        public IActionResult nichee(niche n)
        {
            _mycontext.tbl_niche.Add(n);
            _mycontext.SaveChanges();
            return View();
        }

        public IActionResult fetchnichee()
        {
            var fetch = _mycontext.tbl_niche.ToList();
            return View(fetch);

        }
        public IActionResult deletenichee(int id)
        {
            var find = _mycontext.tbl_niche.Find(id);
            _mycontext.tbl_niche.Remove(find);
            _mycontext.SaveChanges();
            return RedirectToAction("fetchnichee");

        }

        // 2. donation
        public IActionResult fetchdonate()
        {
            var row = _mycontext.tbl_donate.Include(x => x.Niche).ToList();
            return View(row);
        }

        public IActionResult deldonation(int id)
        {
            var find = _mycontext.tbl_donate.Find(id);
            _mycontext.tbl_donate.Remove(find);
            _mycontext.SaveChanges();
            return RedirectToAction("fetchdonate");
        }

        //******ABOUT US******

        //1ST

        public IActionResult wedo()
        {
            return View();
        }
        [HttpPost]
        public IActionResult wedo(IFormFile image, awedo wd)
        {
            /*            to upload file in wwwroot / imgepath
            */
            string fileName = Path.GetFileName(image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath, "images", fileName);
            
            FileStream fs = new FileStream(directorypath, FileMode.Create);
            image.CopyTo(fs);
            /*            to upload image in database
            */
            /*null value shows if we not wrote this line*/
            wd.image = fileName;
            _mycontext.tbl_wedo.Add(wd);
            _mycontext.SaveChanges();


            return View();
        }
        public IActionResult wedofetchadmin()
        {
            var row = _mycontext.tbl_wedo.ToList();
            return View(row);
        }

        public IActionResult wedoupdate(int id)
        {
            var upd = _mycontext.tbl_wedo.Find(id);
            return View(upd);
        }


        [HttpPost]
        public IActionResult wedoupdate(IFormFile image, awedo wd)
        {
          
            string fileName = Path.GetFileName(image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath,"images", fileName);
            
            FileStream fs = new FileStream(directorypath, FileMode.Create);
            image.CopyTo(fs);
            
            wd.image = fileName;
            _mycontext.tbl_wedo.Update(wd);
            _mycontext.SaveChanges();

            return RedirectToAction("wedofetchadmin");
        }

		//2nd

		public IActionResult mission()
		{
			return View();
		}
        [HttpPost]
		public IActionResult mission(IFormFile image, amission m)
        {
			
				/*            to upload file in wwwroot / imgepath
				*/
				string fileName = Path.GetFileName(image.FileName);
				string directorypath = Path.Combine(_env.WebRootPath, "images", fileName);

				FileStream fs = new FileStream(directorypath, FileMode.Create);
				image.CopyTo(fs);
				/*            to upload image in database
				*/
				/*null value shows if we not wrote this line*/
				m.image = fileName;
				_mycontext.tbl_mission.Add(m);
				_mycontext.SaveChanges();


				return View();
			}

		public IActionResult missionfetchadmin()
		{
			var row = _mycontext.tbl_mission.ToList();
			return View(row);
		}
        public IActionResult missionupdate(int id)
        {
            var upd = _mycontext.tbl_mission.Find(id);
            return View(upd);
        }


        [HttpPost]
        public IActionResult missionupdate(IFormFile image, amission wd)
        {

            string fileName = Path.GetFileName(image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath, "images", fileName);

            FileStream fs = new FileStream(directorypath, FileMode.Create);
            image.CopyTo(fs);

            wd.image = fileName;
            _mycontext.tbl_mission.Update(wd);
            _mycontext.SaveChanges();

            return RedirectToAction("missionfetchadmin");
        }
        public IActionResult delmission(int id)
        {
            var find = _mycontext.tbl_mission.Find(id);
            _mycontext.tbl_mission.Remove(find);
            _mycontext.SaveChanges();
            return RedirectToAction("missionfetchadmin");
        }

		//3rd

		public IActionResult team()
		{
			return View();
		}
		[HttpPost]
		public IActionResult team(IFormFile image, ateam m)
		{

			/*            to upload file in wwwroot / imgepath
			*/
			string fileName = Path.GetFileName(image.FileName);
			string directorypath = Path.Combine(_env.WebRootPath, "images", fileName);

			FileStream fs = new FileStream(directorypath, FileMode.Create);
			image.CopyTo(fs);
			/*            to upload image in database
			*/
			/*null value shows if we not wrote this line*/
			m.image = fileName;
			_mycontext.tbl_team.Add(m);
			_mycontext.SaveChanges();


			return View();
		}
        public IActionResult teamfetchadmin()
        {
            var row = _mycontext.tbl_team.ToList();
            return View(row);
        }
        public IActionResult teamupdate(int id)
        {
            var upd = _mycontext.tbl_team.Find(id);
            return View(upd);
        }


        [HttpPost]
        public IActionResult teamupdate(IFormFile image, ateam wd)
        {

            string fileName = Path.GetFileName(image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath, "images", fileName);

            FileStream fs = new FileStream(directorypath, FileMode.Create);
            image.CopyTo(fs);

            wd.image = fileName;
            _mycontext.tbl_team.Update(wd);
            _mycontext.SaveChanges();

            return RedirectToAction("teamfetchadmin");
        }
        public IActionResult delteam(int id)
        {
            var find = _mycontext.tbl_team.Find(id);
            _mycontext.tbl_team.Remove(find);
            _mycontext.SaveChanges();
            return RedirectToAction("teamfetchadmin");
        }

		//4th

		public IActionResult career()
		{
			return View();
		}
		[HttpPost]
		public IActionResult career(IFormFile image, acareer m)
		{

			/*            to upload file in wwwroot / imgepath
			*/
			string fileName = Path.GetFileName(image.FileName);
			string directorypath = Path.Combine(_env.WebRootPath, "images", fileName);

			FileStream fs = new FileStream(directorypath, FileMode.Create);
			image.CopyTo(fs);
			/*            to upload image in database
			*/
			/*null value shows if we not wrote this line*/
			m.image = fileName;
			_mycontext.tbl_career.Add(m);
			_mycontext.SaveChanges();


			return View();
		}
		public IActionResult careerfetchadmin()
		{
			var row = _mycontext.tbl_career.ToList();
			return View(row);
		}
		public IActionResult careerupdate(int id)
		{
			var upd = _mycontext.tbl_career.Find(id);
			return View(upd);
		}


		[HttpPost]
		public IActionResult careerupdate(IFormFile image, acareer wd)
		{

			string fileName = Path.GetFileName(image.FileName);
			string directorypath = Path.Combine(_env.WebRootPath,"images", fileName);

			FileStream fs = new FileStream(directorypath, FileMode.Create);
			image.CopyTo(fs);

			wd.image = fileName;
			_mycontext.tbl_career.Update(wd);
			_mycontext.SaveChanges();

			return RedirectToAction("teamfetchadmin");
		}
		public IActionResult delcareer(int id)
		{
			var find = _mycontext.tbl_career.Find(id);
			_mycontext.tbl_career.Remove(find);
			_mycontext.SaveChanges();
			return RedirectToAction("careerfetchadmin");
		}

		//5th
		public IActionResult achieve()
		{
			return View();
		}
		[HttpPost]
		public IActionResult achieve(IFormFile image, achieve m)
		{

			/*            to upload file in wwwroot / imgepath
			*/
			string fileName = Path.GetFileName(image.FileName);
			string directorypath = Path.Combine(_env.WebRootPath,"images", fileName);

			FileStream fs = new FileStream(directorypath, FileMode.Create);
			image.CopyTo(fs);
			/*            to upload image in database
			*/
			/*null value shows if we not wrote this line*/
			m.image = fileName;
			_mycontext.tbl_achieve.Add(m);
			_mycontext.SaveChanges();


			return View();
		}
		public IActionResult achievefetchadmin()
		{
			var row = _mycontext.tbl_achieve.ToList();
			return View(row);
		}
		public IActionResult achieveupdate(int id)
		{
			var upd = _mycontext.tbl_achieve.Find(id);
			return View(upd);
		}


		[HttpPost]
		public IActionResult achieveupdate(IFormFile image, achieve wd)
		{

			string fileName = Path.GetFileName(image.FileName);
			string directorypath = Path.Combine(_env.WebRootPath,"images", fileName);

			FileStream fs = new FileStream(directorypath, FileMode.Create);
			image.CopyTo(fs);

			wd.image = fileName;
			_mycontext.tbl_achieve.Update(wd);
			_mycontext.SaveChanges();

			return RedirectToAction("achievefetchadmin");
		}
		public IActionResult delachieve(int id)
		{
			var find = _mycontext.tbl_achieve.Find(id);
			_mycontext.tbl_achieve.Remove(find);
			_mycontext.SaveChanges();
			return RedirectToAction("achievefetchadmin");
		}

        //6th

		public IActionResult support()
		{
			return View();
		}
		[HttpPost]
		public IActionResult support(IFormFile image, asupporter m)
		{

			/*            to upload file in wwwroot / imgepath
			*/
			string fileName = Path.GetFileName(image.FileName);
			string directorypath = Path.Combine(_env.WebRootPath, "images", fileName);

			FileStream fs = new FileStream(directorypath, FileMode.Create);
			image.CopyTo(fs);
			/*            to upload image in database
			*/
			/*null value shows if we not wrote this line*/
			m.image = fileName;
			_mycontext.tbl_supporter.Add(m);
			_mycontext.SaveChanges();


			return View();
		}
		public IActionResult supportfetchadmin()
		{
			var row = _mycontext.tbl_supporter.ToList();
			return View(row);
		}
		public IActionResult supportupdate(int id)
		{
			var upd = _mycontext.tbl_supporter.Find(id);
			return View(upd);
		}


		[HttpPost]
		public IActionResult supportupdate(IFormFile image, asupporter wd)
		{

			string fileName = Path.GetFileName(image.FileName);
			string directorypath = Path.Combine(_env.WebRootPath, "images", fileName);

			FileStream fs = new FileStream(directorypath, FileMode.Create);
			image.CopyTo(fs);

			wd.image = fileName;
			_mycontext.tbl_supporter.Update(wd);
			_mycontext.SaveChanges();

			return RedirectToAction("achievefetchadmin");
		}
		public IActionResult delsupport(int id)
		{
			var find = _mycontext.tbl_supporter.Find(id);
			_mycontext.tbl_supporter.Remove(find);
			_mycontext.SaveChanges();
            return RedirectToAction("achievefetchadmin");
		}
        //7th
        public IActionResult read()
        {
            return View();
        }
        [HttpPost]
        public IActionResult read(IFormFile image, aread m)
        {

            /*            to upload file in wwwroot / imgepath
			*/
            string fileName = Path.GetFileName(image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath, "images", fileName);

            FileStream fs = new FileStream(directorypath, FileMode.Create);
            image.CopyTo(fs);
            /*            to upload image in database
			*/
            /*null value shows if we not wrote this line*/
            m.image = fileName;
            _mycontext.tbl_read.Add(m);
            _mycontext.SaveChanges();


            return View();
        }
        public IActionResult readfetchadmin()
        {
            var row = _mycontext.tbl_read.ToList();
            return View(row);
        }
        public IActionResult readupdate(int id)
        {
            var upd = _mycontext.tbl_read.Find(id);
            return View(upd);
        }


        [HttpPost]
        public IActionResult readupdate(IFormFile image, aread wd)
        {

            string fileName = Path.GetFileName(image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath,"images", fileName);

            FileStream fs = new FileStream(directorypath, FileMode.Create);
            image.CopyTo(fs);

            wd.image = fileName;
            _mycontext.tbl_read.Update(wd);
            _mycontext.SaveChanges();

            return RedirectToAction("achievefetchadmin");
        }
        public IActionResult delread(int id)
        {
            var find = _mycontext.tbl_read.Find(id);
            _mycontext.tbl_read.Remove(find);
            _mycontext.SaveChanges();
            return RedirectToAction("achievefetchadmin");
        }

        //about finish

        //gallery
        public IActionResult gallery()
        {
            return View();
        }
        [HttpPost]
        public IActionResult gallery(IFormFile image, gallery wd)
        {
            /*            to upload file in wwwroot / imgepath
            */
            string fileName = Path.GetFileName(image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath,"gallery", fileName);

            FileStream fs = new FileStream(directorypath, FileMode.Create);
            image.CopyTo(fs);
            /*            to upload image in database
            */
            /*null value shows if we not wrote this line*/
            wd.image = fileName;
            _mycontext.tbl_gallery.Add(wd);
            _mycontext.SaveChanges();


            return View();
        }
        public IActionResult galleryfetchadmin()
        {
            var row = _mycontext.tbl_gallery.ToList();
            return View(row);
        }
        public IActionResult galleryupdate(int id)
        {
            var upd = _mycontext.tbl_gallery.Find(id);
            return View(upd);
        }


        [HttpPost]
        public IActionResult galleryupdate(IFormFile image, gallery wd)
        {

            string fileName = Path.GetFileName(image.FileName);
            string directorypath = Path.Combine(_env.WebRootPath,"gallery", fileName);

            FileStream fs = new FileStream(directorypath, FileMode.Create);
            image.CopyTo(fs);

            wd.image = fileName;
            _mycontext.tbl_gallery.Update(wd);
            _mycontext.SaveChanges();

            return RedirectToAction("galleryfetchadmin");
        }
        public IActionResult delgallery(int id)
        {
            var find = _mycontext.tbl_gallery.Find(id);
            _mycontext.tbl_gallery.Remove(find);
            _mycontext.SaveChanges();
            return RedirectToAction("galleryfetchadmin");
        }





    }
}

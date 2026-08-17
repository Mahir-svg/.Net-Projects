using BloodDonationManagementSystem.EF;
using BloodDonationManagementSystem.EF.Tables;
using BloodDonationManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;

using static System.Runtime.InteropServices.JavaScript.JSType;


namespace BloodDonationManagementSystem.Controllers
{
    public class BloodDonateController : Controller
    {
        BloodBankDbContext db;
        public BloodDonateController(BloodBankDbContext db) {
            this.db = db;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Donor d)
        {
            if (ModelState.IsValid)
            {

                db.Donors.Add(d);
                var rs = db.SaveChanges();
                if (rs > 0)
                {
                    return RedirectToAction("List");
                }
            }
                return View(d); 
            }

        public IActionResult List()
        {
            var data= db.Donors.ToList();
            return View(data);  
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = db.Donors.Find(id);

            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(Donor formObj)
        {
            var exObj = db.Donors.Find(formObj.DonorId);

            exObj.FullName = formObj.FullName;
            exObj.BloodGroup = formObj.BloodGroup;
            exObj.ContactNo = formObj.ContactNo;
            exObj.City = formObj.City;
            exObj.LastDonationDate = formObj.LastDonationDate;

            db.SaveChanges();

            return RedirectToAction("List");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = db.Donors.Find(id);

            return View(data);
        }

        [HttpPost]
        public IActionResult Delete(string Dcsn, int DonorId)
        {
            if (Dcsn == "Yes")
            {
                var data = db.Donors.Find(DonorId);

                db.Donors.Remove(data);

                db.SaveChanges();
            }

            return RedirectToAction("List");
        }

        public IActionResult FindByGroup(string bloodGroup)
        {
            var data=db.Donors.ToList();
            if (!string.IsNullOrEmpty(bloodGroup))
            {
                 data = (from d in db.Donors
                            where d.BloodGroup == bloodGroup
                            select d).ToList();
                
            }
           // ViewBag.SelectGroup = bloodGroup;
            return View(data);
            
        }

        public IActionResult DesendingOrder()
        {
            var data = (from d in db.Donors
                        orderby d.LastDonationDate descending
                        select d).ToList();
            return View(data);
        }

        public IActionResult DonationCount()
        {
            var data = (from d in db.Donors
                        select new DonorCount
                        {
                            DonorId = d.DonorId,
                            FullName = d.FullName,
                            BloodGroup = d.BloodGroup,
                            TotalDonations = db.Donations.Count(x => x.DonorId == d.DonorId)
                        }).ToList();
            return View(data);
        }

        public IActionResult TotalDonation()
        {
            var total = (from x in db.Donations
                         select x.VolumeMl).Sum();
            ViewBag.TotalDonation = total;
            return View();
        }

       
        [HttpGet]
        public IActionResult DonationCreate()
        {
            
            ViewBag.DonorList = db.Donors.ToList();
            return View();
        }

        
        [HttpPost]
        public IActionResult DonationCreate(Donation don)
        {
            if (ModelState.IsValid)
            {
                db.Donations.Add(don);
                var rs = db.SaveChanges();

                if (rs > 0)
                {
                    return RedirectToAction("List");
                }
            }

           
            ViewBag.DonorList = db.Donors.ToList();
            return View(don);
        }




        public IActionResult Index()
        {
            return View();
        }
    }
}

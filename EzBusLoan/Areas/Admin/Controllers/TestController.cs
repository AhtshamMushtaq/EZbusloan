using EzBusLoan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EzBusLoan.Areas.Admin.Controllers
{
    public class TestController : Controller
    {
        // GET: Admin/Test
        intervee_EXBusLoanEntities db;
        public ActionResult Index()
        {
            using (db = new intervee_EXBusLoanEntities())
            {
                var query = (from b in db.Blogs where b.ID == 6 select b).FirstOrDefault();
                return View(query);
            }
        }
    }
}
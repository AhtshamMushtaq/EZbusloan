using EzBusLoan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EzBusLoan.Controllers
{
    public class BlogController : Controller
    {
        intervee_EXBusLoanEntities db;
        // GET: Blog
        public ActionResult Index()
        {
            using (db = new intervee_EXBusLoanEntities())
            {
                var query = (from b in db.Blogs select b).ToList().OrderByDescending(x => x.ID);
                return View(query);
            }
                
        }
    }
}
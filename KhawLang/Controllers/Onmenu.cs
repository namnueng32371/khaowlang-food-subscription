using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KhawLang.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.AspNetCore.Mvc.Rendering;

using KhawLang.Models;

namespace KhawLang.Controllers
{
    public class Onmenu : Controller
    {

        private readonly ApplicationDBContext _db;

        public Onmenu(ApplicationDBContext db)
        {
            _db = db;
        }

        // public IActionResult Index()
        // {
        //     IEnumerable<Product> allproduct = _db.Products;
        //     return View(allproduct);
        // }
        // public IActionResult Index()
        // {
        // 	IEnumerable<Meal> allMeals = _db.Meals;
        // 	return View(allMeals);
        // }
        public IActionResult Index()
        {
            IEnumerable<MealTag> mealTags = _db.MealTags.Include(mt => mt.Meal).Include(mt => mt.Tag);
            var groupedMeals = mealTags.GroupBy(mt => mt.Meal);
            return View(groupedMeals);
        }
        [HttpPost]
        public IActionResult GetFilterMeal(string tagName)
        {
            var tag = _db.Tags.SingleOrDefault(t => t.Name == tagName);
            if (tag == null)
                return PartialView("_FilteredMeals", Enumerable.Empty<IGrouping<Meal, MealTag>>());

            IEnumerable<MealTag> mealTags = _db.MealTags.Include(mt => mt.Meal).Include(mt => mt.Tag).Where(t => t.TagId == tag.TagId);
            var groupedMeals = mealTags.GroupBy(mt => mt.Meal);

            return PartialView("_FilteredMeals", groupedMeals);
        }
    }
}


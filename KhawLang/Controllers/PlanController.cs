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
    public class Plan : Controller
    {

        private readonly ApplicationDBContext _db;

        public Plan(ApplicationDBContext db)
        {
            _db = db;
        }

		public IActionResult Plans()
		{
			IEnumerable<MealTag> mealTags = _db.MealTags.Include(mt => mt.Meal).Include(mt => mt.Tag);
			var groupedMeals = mealTags.GroupBy(mt => mt.Meal);
			return View(groupedMeals);
		}

		public IActionResult SelectMeals()
		{
			IEnumerable<MealTag> mealTags = _db.MealTags.Include(mt => mt.Meal).Include(mt => mt.Tag);
			var groupedMeals = mealTags.GroupBy(mt => mt.Meal);
			return View(groupedMeals);
		}

        [HttpPost]
        public IActionResult GetFilterMealBox(string[] typeTagNames, string[] ingredientTagNames)
        {
            try
            {
                IEnumerable<MealTag> mealTags;

                if (typeTagNames != null && typeTagNames.Length > 0)
                {
                    var typeTags = _db.Tags.Where(t => typeTagNames.Contains(t.Name)).ToList();
                    var typeTagIds = typeTags.Select(t => t.TagId).ToList();
                    mealTags = _db.MealTags.Include(mt => mt.Meal).Include(mt => mt.Tag)
                        .Where(mt => typeTagIds.Contains(mt.TagId));
                }
                else
                {
                    mealTags = _db.MealTags.Include(mt => mt.Meal).Include(mt => mt.Tag);
                }

                var groupedMeals = mealTags.GroupBy(mt => mt.Meal);

                if (ingredientTagNames != null && ingredientTagNames.Length > 0)
                {
                    var ingredientTags = _db.Tags.Where(t => ingredientTagNames.Contains(t.Name)).ToList();
                    var ingredientTagIds = ingredientTags.Select(t => t.TagId).ToList();

                    if (groupedMeals.Any())
                    {
                        // If meals are present, filter based on ingredient tags
                        groupedMeals = groupedMeals.Where(group =>
                            !group.Any(mt => ingredientTagIds.Contains(mt.TagId))
                        );
                    }
                    else
                    {
                        // If no meals are present, directly return an empty result
                        return PartialView("_FilteredMealsBox", Enumerable.Empty<IGrouping<Meal, MealTag>>());
                    }
                }

                return PartialView("_FilteredMealsBox", groupedMeals);
            }
            catch (Exception ex)
            {
                // Handle exceptions, log the error, or return an appropriate response
                Console.WriteLine($"An error occurred: {ex.Message}");
                return PartialView("_FilteredMealsBox", Enumerable.Empty<IGrouping<Meal, MealTag>>());
            }
        }
    }
}
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using WebApplication19.Models;
using WebApplication19.services;
using static System.Collections.Specialized.BitVector32;

namespace WebApplication19.Controllers
{
    public class CalculatorController : Controller
    {
      
            private calculatorservices _calculatorService = new calculatorservices();
            private const string HistorySessionKey = "CalculationHistory";
            private const string ModeSessionKey = "CurrentMode";
            private const string AngleUnitSessionKey = "AngleUnit";

            [HttpGet]
            public ActionResult Index() // Changed from IActionResult to ActionResult
            {
                var model = new CalculatorViewModel
                {
                    History = GetHistoryFromSession(),
                    CurrentMode = GetCurrentMode(),
                    AngleUnit = GetAngleUnit()
                };
                return View(model);
            }

            [HttpPost]
            public ActionResult Index(string expression, string mode) // Changed from IActionResult to ActionResult
            {
                var model = new CalculatorViewModel();
                model.History = GetHistoryFromSession();
                model.CurrentMode = mode ?? GetCurrentMode();
                model.AngleUnit = GetAngleUnit();

                if (!_calculatorService.ValidateExpression(expression, out string errorMessage))
                {
                    model.ErrorMessage = errorMessage;
                    return View(model);
                }

                var result = _calculatorService.Calculate(expression, model.CurrentMode, model.AngleUnit);
                model.Result = result;
                model.Expression = expression;

                if (!result.StartsWith("Error:") && !result.Contains("Invalid") && result != "Undefined")
                {
                    var entry = new CalculationEntry
                    {
                        Expression = expression,
                        Result = result,
                        Mode = model.CurrentMode,
                        AngleUnit = model.AngleUnit
                    };
                    AddToHistory(entry);
                    model.History = GetHistoryFromSession();
                }
                else
                {
                    model.ErrorMessage = result;
                }

                return View(model);
            }

            [HttpPost]
            public ActionResult ClearHistory() // Changed from IActionResult to ActionResult
            {
                Session.Remove(HistorySessionKey);
                return RedirectToAction("Index");
            }

            [HttpPost]
            public ActionResult ToggleMode(string mode) // Changed from IActionResult to ActionResult
            {
                Session[ModeSessionKey] = mode;
                return RedirectToAction("Index");
            }

            [HttpPost]
            public ActionResult ToggleAngleUnit(string unit)
            {
                Session[AngleUnitSessionKey] = unit;
                return RedirectToAction("Index");
            }

            [HttpPost]
            public JsonResult CalculateAjax(string expression)
            {
                if (!_calculatorService.ValidateExpression(expression, out string errorMessage))
                {
                    return Json(new { success = false, error = errorMessage });
                }

                var mode = GetCurrentMode();
                var angleUnit = GetAngleUnit();
                var result = _calculatorService.Calculate(expression, mode, angleUnit);

                if (!result.StartsWith("Error:") && !result.Contains("Invalid") && result != "Undefined")
                {
                    var entry = new CalculationEntry
                    {
                        Expression = expression,
                        Result = result,
                        Mode = mode,
                        AngleUnit = angleUnit
                    };
                    AddToHistory(entry);
                    return Json(new { success = true, result = result });
                }

                return Json(new { success = false, error = result });
            }

            private List<CalculationEntry> GetHistoryFromSession()
            {
                var historyJson = Session[HistorySessionKey] as string;
                if (string.IsNullOrEmpty(historyJson))
                    return new List<CalculationEntry>();

                return JsonConvert.DeserializeObject<List<CalculationEntry>>(historyJson)
                       ?? new List<CalculationEntry>();
            }

            private void AddToHistory(CalculationEntry entry)
            {
                var history = GetHistoryFromSession();
                history.Insert(0, entry);

                if (history.Count > 20)
                    history = history.GetRange(0, 20);

                Session[HistorySessionKey] = JsonConvert.SerializeObject(history);
            }

            private string GetCurrentMode()
            {
                return Session[ModeSessionKey] as string ?? "Basic";
            }

            private string GetAngleUnit()
            {
                return Session[AngleUnitSessionKey] as string ?? "Degrees";
            }
    }
}





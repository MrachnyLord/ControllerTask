using ControllerTask.Models.CalculatorModel;
using Microsoft.AspNetCore.Mvc;

namespace ControllerTask.Controllers
{
    public class CalculatorController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new CalculatorModel());
        }
        [HttpPost]
        public IActionResult Index(CalculatorModel model)
        {
            if (ModelState.IsValid)
            {
                switch (model.Operation)
                {
                    case "+":
                        model.Result = model.Number1 + model.Number2;
                        break;
                    case "-":
                        model.Result = model.Number1 - model.Number2;

                        break;
                    case "*":
                        model.Result = model.Number1 * model.Number2;

                        break;
                    case "/":
                        if (model.Number2 != 0)
                            model.Result = model.Number1 / model.Number2;
                        else
                            ModelState.AddModelError("", "Cannot divide by zero.");
                        break;
                    default:
                        ModelState.AddModelError("", "Invalid operation.");
                        break;
                }
            }
            return View(model);
        }
    }
}

using System.Threading.Tasks;
using DailyTask.Domain.Enums;
using DailyTask.Service.Services;
using DailyTask.Service.Services.Models;
using Microsoft.AspNetCore.Mvc;

namespace DailyTask.MVC.Controllers;

public class DailyTasksController(IMyTaskService dailyTaskService) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            var result = await dailyTaskService.GetAllAsync();

            return View(result);
        }
        catch (Exception e)
        {
            ViewBag.ExceptionMessage = e.Message;
            return View();
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(MyTaskCreateModel model)
    {
        try
        {
            await dailyTaskService.CreateAsync(model);

            return RedirectToAction();
        }
        catch (Exception e)
        {
            ViewBag.ExceptionMessage = e.Message;
            return View();
        }
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        try
        {
            var result = await dailyTaskService.GetAsync(id);

            return View(result);
        }
        catch (Exception e)
        {
            ViewBag.ExceptionMessage = e.Message;
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, MyTaskUpdateModel model)
    {
        try
        {
            await dailyTaskService.UpdateAsync(id, model);

            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            ViewBag.ExceptionMessage = e.Message;
            return View();
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await dailyTaskService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            ViewBag.ExceptionMessage = e.Message;
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id, Status status)
    {
        try
        {
            await dailyTaskService.ChangeStatusAsync(id,status);
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            ViewBag.ExceptionMessage = e.Message;
            return View();
        }
    }
}


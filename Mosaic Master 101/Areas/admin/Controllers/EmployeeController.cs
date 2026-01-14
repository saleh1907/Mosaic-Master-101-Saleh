using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mosaic_Master_101.Context;
using Mosaic_Master_101.Models;
using Mosaic_Master_101.ViewModels.EmployeeViewModel;
using NuGet.DependencyResolver;

namespace Mosaic_Master_101.Areas.admin.Controllers;
[Area("Admin")]
public class EmployeeController : Controller
{

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly string _foldePath;

    public EmployeeController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        _foldePath = Path.Combine(_environment.WebRootPath, "images"); 
    }

    public async Task<IActionResult> Index()
        
    {
        var Employee = await _context.Employees.Select(x=>new EmployeeGetVM
        {
            Id=x.Id,
            Name=x.Name,
            Description=x.Description,
            ImagePath=x.ImagePath,
            PositionName=x.Position.Name
        }).ToListAsync();
        


        return View(Employee);
    }
    public async Task<IActionResult> Create()
    {
        await _sendPositionswithViewBag();
        return View();
    }

    private async Task _sendPositionswithViewBag()
    {
        var position = await _context.Positions.Select(p => new SelectListItem()
        {
            Value = p.Id.ToString(),
            Text = p.Name
        }).ToListAsync();

        ViewBag.Positions = position;
    }

    [HttpPost]

    public async Task<IActionResult> Create(EmployeeCreateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        
        var isExistPosition = await _context.Positions.AnyAsync(x=>x.Id==vm.PositionId);
        if (!isExistPosition)
        {
            ModelState.AddModelError("PositionId", "This Position is not found");
            return View(vm);
        }

        if (vm.Image.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError("Image", "seklin olcusu 2 mbdan coxdur");
            return View(vm);
        }
        if (!vm.Image.ContentType.Contains("image"))
        {
            ModelState.AddModelError("Image", "You can upload file in only image format");
            return View(vm);
        }

        string uniqueFileName = Guid.NewGuid().ToString() + vm.Image.FileName;



        string path = Path.Combine(_foldePath, uniqueFileName);


        using FileStream stream = new(path, FileMode.Create);

        await vm.Image.CopyToAsync(stream);

        Employee employee = new()
        {
            Name=vm.Name,
            Description=vm.Description,
            PositionId=vm.PositionId,
            ImagePath=uniqueFileName
        };
        await _context.Employees.AddAsync(employee);

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");

    }
    

         public async Task<IActionResult> Delete(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee is null)
            return NotFound();
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        string deleteImagePath = Path.Combine(_foldePath, employee.ImagePath);

        if (System.IO.File.Exists(deleteImagePath))
            System.IO.File.Delete(deleteImagePath);
        return RedirectToAction(nameof(Index));

    }
}

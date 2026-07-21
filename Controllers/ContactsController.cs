using CrudContactMVC.Data;
using CrudContactMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CrudContactMVC.Controllers;

public class ContactsController : Controller
{
    private readonly ApplicationDbContext _context;
    // Inyección de la dependencia usando el parámetro en el constructor
    public ContactsController(ApplicationDbContext context)
    {
        _context = context;
    }
    // GET: /Contacts/Index
    // podríamos haber obviado [HttpGet] 
    [HttpGet]
    // ejecución asíncrona 
    public async Task<IActionResult> Index()
    {
        var contacts = await _context.Contacts.ToListAsync();
        return View(contacts);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]   //protege de ataques CSRF  
    public async Task<IActionResult> Create(Contact contact)
    {
        if (ModelState.IsValid)
        {
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(contact);
    }

    [HttpGet]
    public async Task<IActionResult> Update(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contact = await _context.Contacts.FindAsync(id);
        if (contact == null)
        {
            return NotFound();
        }
        return View(contact);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Contact contact)
    {
        if (ModelState.IsValid)
        {
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(contact);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        //https://bravedeveloper.com/2026/01/15/cuando-usar-findasync-o-firstordefaultasync-en-ef-core/
        //var contact = await _context.Contacts.FirstOrDefaultAsync(m => m.Id == id);
        var contact = await _context.Contacts.FindAsync(id);
        if (contact == null)
        {
            return NotFound();
        }
        return View(contact);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        // Tu lógica para buscar el Contacto y pasarlo a la vista
        var contact = await _context.Contacts.FindAsync(id);
        if (contact == null)
        {
            return NotFound();
        }
        return View(contact);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var contacto = await _context.Contacts.FindAsync(id);
        if (contacto == null)
        {
            return NotFound();
        }

        _context.Contacts.Remove(contacto);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }



}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TopicName.Data;
using TopicName.Models;

namespace TopicName.Controllers
{
    public class TopicNameController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TopicNameController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /TopicName
        public async Task<IActionResult> Index()
        {
            var topics = await _context.Topics.ToListAsync();
            return View(topics);
        }

        // GET: /TopicName/Add
        public IActionResult Add()
        {
            return View();
        }

        // POST: /TopicName/Add
        [HttpPost]
        public async Task<IActionResult> Add(Topic topic)
        {
            if (ModelState.IsValid)
            {
                _context.Add(topic);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(topic);
        }

        // GET: /TopicName/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var topic = await _context.Topics.FindAsync(id);
            if (topic == null) return NotFound();
            return View(topic);
        }

        // POST: /TopicName/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Topic topic)
        {
            if (id != topic.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                _context.Update(topic);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(topic);
        }

        // GET: /TopicName/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var topic = await _context.Topics.FindAsync(id);
            if (topic != null)
            {
                _context.Topics.Remove(topic);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}

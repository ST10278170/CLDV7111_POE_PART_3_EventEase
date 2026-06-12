using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CLDV7111_POE_PART_1_EventEase.Data;
using CLDV7111_POE_PART_1_EventEase.Models;

namespace CLDV7111_POE_PART_1_EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index(
            string search,
            int? eventTypeId,
            DateTime? startDate,
            DateTime? endDate,
            bool? isAvailable,
            string sortOrder,
            int page = 1)
        {
            int pageSize = 5;

            var bookings = _context.Bookings
                .Include(b => b.Event)
                    .ThenInclude(e => e.EventType)
                .Include(b => b.Venue)
                .AsQueryable();

            // SEARCH
            if (!string.IsNullOrEmpty(search))
            {
                bookings = bookings.Where(b =>
                    b.Event.EventName.Contains(search) ||
                    b.BookingId.ToString() == search
                );
            }

            // FILTER: EVENT TYPE
            if (eventTypeId.HasValue && eventTypeId.Value > 0)
            {
                bookings = bookings.Where(b => b.Event.EventTypeId == eventTypeId.Value);
            }

            // FILTER: DATE RANGE (by Event date)
            if (startDate.HasValue)
            {
                bookings = bookings.Where(b => b.Event.EventDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                bookings = bookings.Where(b => b.Event.EventDate <= endDate.Value);
            }

            // FILTER: VENUE AVAILABILITY
            if (isAvailable.HasValue)
            {
                bookings = bookings.Where(b => b.Venue.IsAvailable == isAvailable.Value);
            }

            // SORTING
            bookings = sortOrder switch
            {
                "date_asc" => bookings.OrderBy(b => b.Event.EventDate),
                "date_desc" => bookings.OrderByDescending(b => b.Event.EventDate),
                _ => bookings.OrderBy(b => b.BookingId)
            };

            // PAGINATION
            int totalRecords = await bookings.CountAsync();
            ViewBag.TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;

            // DROPDOWNS FOR FILTERS
            ViewBag.EventTypeId = new SelectList(_context.EventTypes, "EventTypeId", "Name");

            var paginated = await bookings
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(paginated);
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewBag.EventId = new SelectList(_context.Events, "EventId", "EventName");
            ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName");
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("BookingId,BookingDate,EventId,VenueId")] Booking booking)
        {
            // Basic model validation
            if (!ModelState.IsValid)
            {
                ViewBag.EventId = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
                ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
                return View(booking);
            }

            // Load related Event and Venue
            var ev = await _context.Events.FindAsync(booking.EventId);
            var venue = await _context.Venues.FindAsync(booking.VenueId);

            if (ev == null)
                ModelState.AddModelError(string.Empty, "Selected event does not exist.");

            if (venue == null)
                ModelState.AddModelError(string.Empty, "Selected venue does not exist.");

            if (!ModelState.IsValid)
            {
                ViewBag.EventId = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
                ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
                return View(booking);
            }

            // Check venue availability flag
            if (!venue.IsAvailable)
            {
                ModelState.AddModelError(string.Empty, "This venue is marked as unavailable.");
                ViewBag.EventId = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
                ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
                return View(booking);
            }

            // Ensure booking date matches event date (POE requirement)
            if (booking.BookingDate.Date != ev.EventDate.Date)
            {
                ModelState.AddModelError(string.Empty, "Booking date must match the event date.");
                ViewBag.EventId = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
                ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
                return View(booking);
            }

            // Prevent double booking of a venue on the same date (POE requirement)
            bool venueTakenSameDay = await _context.Bookings.AnyAsync(b =>
                b.VenueId == booking.VenueId &&
                b.BookingDate.Date == booking.BookingDate.Date &&
                b.BookingId != booking.BookingId
            );

            if (venueTakenSameDay)
            {
                ModelState.AddModelError(string.Empty,
                    "This venue is already booked for another event on the selected date.");

                ViewBag.EventId = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
                ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
                return View(booking);
            }

            // Save booking safely
            try
            {
                _context.Add(booking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Safety net: DB index still catches duplicates
                ModelState.AddModelError(string.Empty,
                    "A booking conflict occurred. This venue is already booked for the selected date.");

                ViewBag.EventId = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
                ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
                return View(booking);
            }

            return RedirectToAction(nameof(Index));
        }


        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
                return NotFound();

            ViewBag.EventId = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);

            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("BookingId,BookingDate,EventId,VenueId")] Booking booking)
        {
            if (id != booking.BookingId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.EventId = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
                ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
                return View(booking);
            }

            try
            {
                _context.Update(booking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(booking.BookingId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking != null)
                _context.Bookings.Remove(booking);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }


        // GET: Bookings/Consolidated
        public async Task<IActionResult> Consolidated(
            string search,
            string sortOrder,
            int page = 1)
        {
            int pageSize = 10;

            // Base query
            var query = _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .Select(b => new BookingDisplayVM
                {
                    BookingId = b.BookingId,
                    EventName = b.Event.EventName,
                    VenueName = b.Venue.VenueName,
                    BookingDate = b.BookingDate
                })
                .AsQueryable();

            // SEARCH
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b =>
                    b.EventName.Contains(search) ||
                    b.VenueName.Contains(search) ||
                    b.BookingId.ToString() == search
                );
            }

            // SORTING
            ViewBag.DateSort = sortOrder == "date_asc" ? "date_desc" : "date_asc";
            ViewBag.EventSort = sortOrder == "event_asc" ? "event_desc" : "event_asc";
            ViewBag.VenueSort = sortOrder == "venue_asc" ? "venue_desc" : "venue_asc";

            query = sortOrder switch
            {
                "date_asc" => query.OrderBy(b => b.BookingDate),
                "date_desc" => query.OrderByDescending(b => b.BookingDate),

                "event_asc" => query.OrderBy(b => b.EventName),
                "event_desc" => query.OrderByDescending(b => b.EventName),

                "venue_asc" => query.OrderBy(b => b.VenueName),
                "venue_desc" => query.OrderByDescending(b => b.VenueName),

                _ => query.OrderBy(b => b.BookingId)
            };

            // PAGINATION
            int totalRecords = await query.CountAsync();
            ViewBag.TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;

            var paginated = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(paginated);
        }

    }

}

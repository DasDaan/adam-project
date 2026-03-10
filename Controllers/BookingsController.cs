using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using adam_project.Data;
using adam_project.Models;

namespace adam_project.Controllers;

public class BookingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public BookingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Bookings
    public async Task<IActionResult> Index()
    {
        var bookings = await _context.Bookings
            .Include(b => b.Room)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        return View(bookings);
    }

    // GET: Bookings/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // GET: Bookings/Create
    public IActionResult Create()
    {
        ViewData["RoomId"] = new SelectList(_context.Rooms.Where(r => r.IsAvailable), "Id", "Name");
        return View();
    }

    // POST: Bookings/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,RoomId,GuestName,GuestEmail,CheckInDate,CheckOutDate,NumberOfGuests,Notes")] Booking booking)
    {
        // Custom validation: CheckOut must be after CheckIn
        if (booking.CheckOutDate <= booking.CheckInDate)
        {
            ModelState.AddModelError("CheckOutDate", "Check-out date must be after check-in date.");
        }

        // Custom validation: Check-in must not be in the past
        if (booking.CheckInDate.Date < DateTime.Today)
        {
            ModelState.AddModelError("CheckInDate", "Check-in date cannot be in the past.");
        }

        // Custom validation: Check for overlapping bookings
        if (await HasOverlappingBooking(booking.RoomId, booking.CheckInDate, booking.CheckOutDate, null))
        {
            ModelState.AddModelError("", "This room is already booked for the selected dates. Please choose different dates.");
        }

        // Validate number of guests against room capacity
        var room = await _context.Rooms.FindAsync(booking.RoomId);
        if (room != null && booking.NumberOfGuests > room.MaxGuests)
        {
            ModelState.AddModelError("NumberOfGuests", $"This room has a maximum capacity of {room.MaxGuests} guests.");
        }

        if (ModelState.IsValid)
        {
            // Calculate total price
            if (room != null)
            {
                var nights = (booking.CheckOutDate - booking.CheckInDate).Days;
                booking.TotalPrice = room.PricePerNight * nights;
            }

            booking.BookingDate = DateTime.Now;
            _context.Add(booking);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Booking for {booking.GuestName} has been created successfully! Total: €{booking.TotalPrice:N2}";
            return RedirectToAction(nameof(Index));
        }

        ViewData["RoomId"] = new SelectList(_context.Rooms.Where(r => r.IsAvailable), "Id", "Name", booking.RoomId);
        return View(booking);
    }

    // GET: Bookings/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "Name", booking.RoomId);
        return View(booking);
    }

    // POST: Bookings/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,RoomId,GuestName,GuestEmail,CheckInDate,CheckOutDate,NumberOfGuests,Notes,BookingDate")] Booking booking)
    {
        if (id != booking.Id)
        {
            return NotFound();
        }

        // Custom validation: CheckOut must be after CheckIn
        if (booking.CheckOutDate <= booking.CheckInDate)
        {
            ModelState.AddModelError("CheckOutDate", "Check-out date must be after check-in date.");
        }

        // Custom validation: Check for overlapping bookings (excluding current booking)
        if (await HasOverlappingBooking(booking.RoomId, booking.CheckInDate, booking.CheckOutDate, booking.Id))
        {
            ModelState.AddModelError("", "This room is already booked for the selected dates. Please choose different dates.");
        }

        // Validate number of guests against room capacity
        var room = await _context.Rooms.FindAsync(booking.RoomId);
        if (room != null && booking.NumberOfGuests > room.MaxGuests)
        {
            ModelState.AddModelError("NumberOfGuests", $"This room has a maximum capacity of {room.MaxGuests} guests.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Recalculate total price
                if (room != null)
                {
                    var nights = (booking.CheckOutDate - booking.CheckInDate).Days;
                    booking.TotalPrice = room.PricePerNight * nights;
                }

                _context.Update(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Booking for {booking.GuestName} has been updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(booking.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "Name", booking.RoomId);
        return View(booking);
    }

    // GET: Bookings/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // POST: Bookings/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Booking for {booking.GuestName} has been deleted successfully!";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool BookingExists(int id)
    {
        return _context.Bookings.Any(e => e.Id == id);
    }

    private async Task<bool> HasOverlappingBooking(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId)
    {
        var query = _context.Bookings
            .Where(b => b.RoomId == roomId
                && b.CheckInDate < checkOut
                && b.CheckOutDate > checkIn);

        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.Id != excludeBookingId.Value);
        }

        return await query.AnyAsync();
    }
}

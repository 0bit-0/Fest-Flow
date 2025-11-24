using Fest_Flow.Models;
using Fest_Flow.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Fest_Flow.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        ApplicationDbContext _Context;


        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _Context = context;
        }

        public IActionResult Index()
        {
            string imageFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/");

            var images = Directory
                .GetFiles(imageFolder, "*.*", SearchOption.AllDirectories)
                .GroupBy(file => Path.GetDirectoryName(file))
                .Select(group => group.OrderByDescending(file => new FileInfo(file).CreationTime).First()).Take(1) // Get latest file from each folder
                .Select(file => new
                {
                    FullPath = "/Images/" + file.Substring(imageFolder.Length).Replace("\\", "/"),
                    FileName = Path.GetFileName(file)
                }).ToList();
            return View(images);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<JsonResult> bookEvent([FromForm] Event model, [FromForm] IFormFile images)
        {
            try { 
                    var Id = HttpContext.Session.GetString("Id");


                string imagePaths="";
                // Save Images (If Any)
                if (images != null)
                {

                    string ownerFolder = Path.Combine("wwwroot/Images", Id + model.EventTitle.ToString());

                    if (!Directory.Exists(ownerFolder))
                    {
                        Directory.CreateDirectory(ownerFolder);
                    }


                        if (images != null)
                        {
                            string uniqueFileName = Guid.NewGuid().ToString() + "_" + images.FileName;
                            string filePath = Path.Combine(ownerFolder, uniqueFileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await images.CopyToAsync(stream);
                            }

                            imagePaths = filePath;
                        }
                }


                // Save user to database
                var newEvent = new Event
                    {
                        HostUserId = int.Parse(Id), // Assuming Id is the UserId of the host
                        EventTitle = model.EventTitle,
                        Description = model.Description,
                        Location = model.Location,
                        EventType = model.EventType,
                        MaxAttendees = model.MaxAttendees,
                        ImageUrl = imagePaths, 
                        StartDateTime = model.StartDateTime,
                        EndDateTime = model.EndDateTime,
                        IsApproved = false, // Default to false until approved by admin
                        Status = "Pending" // Initial status
                    };

                    _Context.Events.Add(newEvent);
                    await _Context.SaveChangesAsync();
                    return Json(new { success = true, rest = newEvent });
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                return Json(new { success = false, message = "Server error: " + ex.Message });

            }
        }

        [HttpPost]
        public IActionResult ApproveEvent(int Id)
        {
            var ev = _Context.Events.Find(Id);
            if (ev != null)
            {
                ev.IsApproved = true;
                ev.Status = "Approved";
                _Context.SaveChanges();
            }
            return RedirectToAction("admin");
        }

        [HttpPost]
        public IActionResult UnApproveEvent(int Id)
        {
            var evt = _Context.Events.Find(Id);
            if (evt != null)
            {
                evt.IsApproved = false;
                evt.Status = "Rejected";
                _Context.SaveChanges();
            }
            return RedirectToAction("admin");
        }


        public IActionResult UserPage()
        {
            return View();
        }

        public IActionResult admin()
        {

            var unapprovedEvents = _Context.Events.ToList();

            return View(unapprovedEvents);
        }

        public IActionResult Signup(User user)
        {
            // Check if email already exists
            if (_Context.Users.Any(u => u.EmailId == user.EmailId))
            {
                return View("Email already registered. Try logging in.");
            }

            // Get the last UserID and generate the next ID
            var lastUser = _Context.Users.OrderByDescending(u => u.UserId).FirstOrDefault();
            string nextUserId;

            if (lastUser != null && lastUser.UserId.StartsWith("FF"))
            {
                int lastIdNumber = int.Parse(lastUser.UserId.Substring(2)); // Extract the numeric part
                nextUserId = "FF" + (lastIdNumber + 1); // Increment the number
            }
            else
            {
                nextUserId = "FF2100"; // Default starting ID if no users exist
            }

            var userId = nextUserId;

            // Save user to database
            var newUser = new User
            {
                UserId = userId,
                UserName = user.UserName,
                EmailId = user.EmailId,
                Password = user.Password, // Store hashed password
                PhoneNo = user.PhoneNo,
                UserType = user.UserType
            };

            _Context.Users.Add(newUser);
            _Context.SaveChanges();
            return View("Index");
        }

        //login code

        [HttpPost]
        public IActionResult Signin(User user)
        {
            // Retrieve the user from the database
            var dbUser = _Context.Users.FirstOrDefault(u => u.EmailId == user.EmailId && u.Password == user.Password);

            var admin = new
            {
                UserName = "Karan",
                EmailId = "kb@gmail.com",
                UserType = "Admin",
                Password= "shiv1"
            };

            // Check for regular user login
            if (dbUser != null && dbUser.UserType == "Host")
            {
                // Store user data in session
                HttpContext.Session.SetString("UserEmail", dbUser.EmailId);
                HttpContext.Session.SetString("Id", dbUser.Id.ToString());
                HttpContext.Session.SetString("UserName", dbUser.UserName);
                HttpContext.Session.SetString("UserType", dbUser.UserType);
                HttpContext.Session.SetString("UserId", dbUser.UserId.ToString());
                Console.WriteLine("User login successful.");
               
                return RedirectToAction("Host");
            }

            else if(dbUser != null && dbUser.UserType == "Attendee")
                {
                // Store user data in session
                HttpContext.Session.SetString("UserEmail", dbUser.EmailId);
                HttpContext.Session.SetString("Id", dbUser.Id.ToString());
                HttpContext.Session.SetString("UserName", dbUser.UserName);
                HttpContext.Session.SetString("UserType", dbUser.UserType);
                HttpContext.Session.SetString("UserId", dbUser.UserId.ToString());
                Console.WriteLine("Attendee login successful.");
                return RedirectToAction("AttendeePage");
            }

            //for custom admin
            else if (user.EmailId == admin.EmailId && user.Password == admin.Password)
            {
                HttpContext.Session.SetString("UserEmail", admin.EmailId);
                HttpContext.Session.SetString("UserName", admin.UserName);
                HttpContext.Session.SetString("UserType", admin.UserType);

                return RedirectToAction("admin");

            }
                // Invalid login case
                Console.WriteLine("Invalid login credentials.");
            return View("Error");
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        public IActionResult dashboard()
        {
            var UserType = HttpContext.Session.GetString("UserType");

            if(UserType == "Host")
            {
                return RedirectToAction("Host");
            }
            else if(UserType == "Attendee")
            {
                return RedirectToAction("AttendeePage");
            }
            else if(UserType == "Admin")
            {
                return RedirectToAction("admin");
            }
            ViewBag.Message = "You are not logged in or your user type is not recognized.";
            return View("Index");
        }

        public IActionResult BrowseEvent()
        {
            var events = _Context.Events.ToList();
            return View(events);
        }

        public IActionResult UserEventDetail()
        {
            var Id = HttpContext.Session.GetString("Id");
            var userid = int.Parse(Id);

            var userDataList = _Context.Events
            .Where(e => e.HostUserId == userid)
            .ToList();

            return View(userDataList);

        }

        [HttpPost]
        public IActionResult SearchedEvent(Event e1)
        {

            string searchKeyword = e1.EventTitle?.ToLower(); // can be a date or text
            DateTime parsedDate;
            bool isDate = DateTime.TryParse(searchKeyword, out parsedDate);

            var searchedEvents = _Context.Events
                .Where(e =>
                    (isDate &&
                        (e.StartDateTime.Date == parsedDate.Date || e.EndDateTime.Date == parsedDate.Date))
                    ||
                    (!isDate &&
                        (e.EventTitle.ToLower().Contains(searchKeyword) ||
                         e.Description.ToLower().Contains(searchKeyword)))
                ).ToList();


            return View(searchedEvents);
        }

        public IActionResult AttendeePage()
        {
            var Id = HttpContext.Session.GetString("Id");
            var userid = int.Parse(Id);

            // Get user with their registrations
            var dbUser = _Context.Users
                .Include(u => u.Registrations)
                    .ThenInclude(r => r.Event)
                .FirstOrDefault(u => u.Id == userid);

            // Get all approved events with their host information and registration counts
            var allEvents = _Context.Events
                .Include(e => e.HostUser)
                .Include(e => e.Registrations)
                .Where(e => e.IsApproved == true)
                .ToList();

            // Get user's registrations with event details
            var userRegistrations = _Context.Registrations
                .Include(r => r.Event)
                    .ThenInclude(e => e.HostUser)
                .Where(r => r.UserId == userid)
                .ToList();

            // Get user's tickets
            var userTickets = _Context.Tickets
                .Include(t => t.Event)
                .Where(t => t.UserId == userid)
                .ToList();

            // Categorize events
            var upcomingEvents = allEvents.Where(e => e.StartDateTime > DateTime.Now).ToList();
            var ongoingEvents = allEvents.Where(e => e.StartDateTime <= DateTime.Now && e.EndDateTime > DateTime.Now).ToList();
            var pastEvents = allEvents.Where(e => e.EndDateTime < DateTime.Now).ToList();

            // User's registered events
            var userRegisteredEventIds = userRegistrations.Select(r => r.EventId).ToList();
            var registeredEvents = allEvents.Where(e => userRegisteredEventIds.Contains(e.Id)).ToList();

            // Categorize user's registered events
            var upcomingRegisteredEvents = registeredEvents.Where(e => e.StartDateTime > DateTime.Now).ToList();
            var pastRegisteredEvents = registeredEvents.Where(e => e.EndDateTime < DateTime.Now).ToList();

            // Events available for registration (not registered yet)
            var availableEvents = allEvents.Where(e => !userRegisteredEventIds.Contains(e.Id) && e.StartDateTime > DateTime.Now).ToList();

            // Statistics
            var totalRegisteredEvents = userRegistrations.Count;
            var upcomingEventsCount = upcomingRegisteredEvents.Count;
            var completedEventsCount = pastRegisteredEvents.Count;
            var availableEventsCount = availableEvents.Count;

            // Pass comprehensive data to View
            var dashboardData = new AttendeePageViewModel
            {
                User = dbUser,

                // All Events
                AllEvents = allEvents,
                UpcomingEvents = upcomingEvents,
                OngoingEvents = ongoingEvents,
                PastEvents = pastEvents,

                // User's Events
                UserRegistrations = userRegistrations,
                RegisteredEvents = registeredEvents,
                UpcomingRegisteredEvents = upcomingRegisteredEvents,
                PastRegisteredEvents = pastRegisteredEvents,
                AvailableEvents = availableEvents,
                UserTickets = userTickets,

                // Statistics
                TotalRegisteredEvents = totalRegisteredEvents,
                UpcomingEventsCount = upcomingEventsCount,
                CompletedEventsCount = completedEventsCount,
                AvailableEventsCount = availableEventsCount
            };

            return View(dashboardData);
        }

        public IActionResult Host()
        {
            var Id = HttpContext.Session.GetString("Id");
            if (string.IsNullOrEmpty(Id))
            {
                return RedirectToAction("Index");
            }

            var userid = int.Parse(Id);
            var dbUser = _Context.Users
                .Include(u => u.HostedEvents)
                .ThenInclude(e => e.Registrations)
                .FirstOrDefault(u => u.Id == userid);

            if (dbUser == null)
            {
                return RedirectToAction("Index");
            }

            var userEvents = _Context.Events
                .Include(e => e.Registrations)
                .Where(e => e.HostUserId == userid)
                .OrderByDescending(e => e.StartDateTime)
                .ToList();

            var upcomingEvents = userEvents
                .Where(e => e.StartDateTime > DateTime.Now)
                .ToList();

            var completedEvents = userEvents
                .Where(e => e.EndDateTime < DateTime.Now)
                .ToList();

            var totalAttendees = userEvents
                .SelectMany(e => e.Registrations)
                .Count();

            var registrationStats = userEvents
                .Select(e => new RegistrationSummary
                {
                    EventId = e.Id,
                    EventTitle = e.EventTitle,
                    RegistrationCount = e.Registrations?.Count ?? 0,
                    EventDate = e.StartDateTime
                })
                .ToList();

            var viewModel = new HostDashboardViewModel
            {
                User = dbUser,
                Events = userEvents,
                TotalEvents = userEvents.Count,
                UpcomingEventsCount = upcomingEvents.Count,
                CompletedEventsCount = completedEvents.Count,
                TotalAttendeesCount = totalAttendees,
                RecentEvents = userEvents.Take(5).ToList(),
                RegistrationStats = registrationStats
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult RegisterEvent(Event eventdata)
        {
            var Id = HttpContext.Session.GetString("Id");
            if (string.IsNullOrEmpty(Id))
            {
                return RedirectToAction("Index");
            }
            var userId = int.Parse(Id);
            var user = _Context.Users.Find(userId);
            var eventToRegister = _Context.Events.Find(eventdata.Id);
            if (user == null || eventToRegister == null)
            {
                return NotFound();
            }
            // Check if the user is already registered for the event
            var existingRegistration = _Context.Registrations
                .FirstOrDefault(r => r.UserId == userId && r.EventId == eventdata.Id);
            if (existingRegistration != null)
            {
                return View("AlreadyRegistered",eventToRegister);
            }

            // Get the last Registration.ID and generate the next ID
            var lastReg = _Context.Registrations.OrderByDescending(u => u.Id).FirstOrDefault();
            int nextRegId;

            if (lastReg != null)
            {
                int lastRegId = lastReg.Id;
                nextRegId = lastRegId + 1; // Increment the number
            }
            else
            {
                nextRegId = 1; // Default starting ID if no Registration.Id exist
            }

            var ReId = nextRegId;

            // Get the last RegistrationID and generate the next ID
            var lastUser = _Context.Registrations.OrderByDescending(u => u.RegistrationId).FirstOrDefault();
            string nextUserId;

            if (lastUser != null && lastUser.RegistrationId.StartsWith("RR"))
            {
                int lastIdNumber = int.Parse(lastUser.RegistrationId.Substring(2)); // Extract the numeric part
                nextUserId = "RR" + (lastIdNumber + 1); // Increment the number
            }
            else
            {
                nextUserId = "RR2100"; // Default starting ID if no users exist
            }

            var RegId = nextUserId;

            var HostUserIdNumber = _Context.Events.FirstOrDefault(e => e.Id == eventdata.Id);

            // Create a new registration
            var registration = new Registration
            {
                Id = ReId,
                RegistrationId = RegId,
                UserId = userId,
                EventId = eventdata.Id,
                HostUserId = HostUserIdNumber.HostUserId,
                RegisteredOn = DateTime.Now
            };
            _Context.Registrations.Add(registration);
            _Context.SaveChanges();
            return RedirectToAction("AttendeePage");
        }

        [HttpPost]
        public async Task<IActionResult> CancelRegistration(int eventId)
        {
            var userId = int.Parse(HttpContext.Session.GetString("Id"));

            var registration = await _Context.Registrations
                .FirstOrDefaultAsync(r => r.UserId == userId && r.EventId == eventId);

            if (registration != null)
            {
                _Context.Registrations.Remove(registration);
                await _Context.SaveChangesAsync();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Registration not found" });
        }

        public IActionResult DeleteEvent(int eventId)
        {
            var data = _Context.Events.FirstOrDefault(e => e.Id == eventId);
            _Context.Remove(data);
            _Context.SaveChanges();
            return RedirectToAction("dashboard");
        }

        public IActionResult AlreadyRegistered()
        { 
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult UpdateProfile(User user)
        {
            var userdata = _Context.Users.FirstOrDefault(u => u.UserId == user.UserId);

            if (userdata != null)
            {
                userdata.UserName = user.UserName;
                userdata.PhoneNo = user.PhoneNo;
                userdata.EmailId = user.EmailId;
                _Context.SaveChanges();
                return RedirectToAction("dashboard");
            }
            return View();
        }

        public IActionResult Profile()
        { 
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

using HotelSystem.Core.Services;
using HotelSystem.Infrastructure.Repositories;
using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;
using DotNetEnv;

Env.Load();

var connectionString =
    Environment.GetEnvironmentVariable("HOTEL_DB_CONNECTION")
    ?? throw new InvalidOperationException("Database connection string is missing.");


var roomRepository = new RoomRepository(connectionString);
var customerRepository = new CustomerRepository(connectionString);
var reservationRepository = new ReservationRepository(connectionString);
var reviewRepository = new ReviewRepository(connectionString);
var reservationService = new ReservationService(roomRepository, reservationRepository);
var customerService = new CustomerService(customerRepository);
var roomService = new RoomService(roomRepository);
var reviewService = new ReviewService(reviewRepository);

while(true)
{
    Console.WriteLine("Welcome to the Hotel Management System!");
    List<string> mainOptions = new List<string>
    {
        "Create a new reservation",
        "View existing reservations",
        "Check in or check out a reservation",
        "Cancel a reservation",
        "Manage rooms and room types",
        "Review Management",
        "Exit"
    };

    for (int i = 0; i < mainOptions.Count; i++)
    {
        Console.WriteLine(i + 1 + ". " + mainOptions[i]);
    }

    switch (Console.ReadKey(true).KeyChar.ToString())
    {
        case "1":
            CreateReservation(reservationService, customerService);
            break;
        case "2":
            // logik för att visa alla reservationer
            ViewReservations(reservationService);
            break;
        case "3":
            CheckInAndOutMenu(reservationService);
            break;
        case "4":
            // logik för att avboka
            break;
        case "5":
            ManageRoomsMenu(roomService);
            break;
        case "6":
            ReviewMenu(reviewService);
            break;
        case "7":
            // logic to exit the system
            Console.WriteLine("Exiting the system. Goodbye!");
            return;
        default:
            // invalid option, prompt the user to try again
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}

// metod för att skapa en ny reservation
void CreateReservation(ReservationService reservationService, CustomerService customerService)
{

    // ta emot arrivaldate och departuredate
    // checka så att arrivaldate är före departuredate
    Console.Write("Arrival date (yyyy-MM-dd): ");
    if (!DateOnly.TryParse(Console.ReadLine(), out var arrivalDate))
    {
        Console.WriteLine("Invalid arrival date.");
        return;
    }

    Console.Write("Departure date (yyyy-MM-dd): ");
    if (!DateOnly.TryParse(Console.ReadLine(), out var departureDate))
    {
        Console.WriteLine("Invalid departure date.");
        return;
    }
    try
    {
        reservationService.ValidateStayDates(arrivalDate, departureDate);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
        return;
    }

    // mer user input för antal gäster och kund email
    Console.Write("Number of guests: ");
    if (!int.TryParse(Console.ReadLine(), out var numOfGuests))
    {
        Console.WriteLine("Invalid number of guests.");
        return;
    }

    Console.Write("Customer email: ");
    var customerEmail = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(customerEmail))
    {
        Console.WriteLine("Customer email is required.");
        return;
    }

    var customer = customerService.GetCustomerByEmail(customerEmail);
    int customerId;

    // om kunden inte finns, skapa en ny kund
    // annars använd den befintliga kundens ID
    if (customer == null)
    {
        Console.WriteLine("Customer not found, proceeding to registration.");
        Console.Write("First name: ");
        var firstName = Console.ReadLine();
        Console.Write("Last name: ");
        var lastName = Console.ReadLine();
        Console.Write("Phone number: ");
        var phoneNumber = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(phoneNumber))
        {
            Console.WriteLine("All fields are required for registration.");
            return;
        }
        customerId = customerService.CreateCustomer(new Customer
        {
            FirstName = firstName,
            LastName = lastName,
            Email = customerEmail,
            PhoneNumber = phoneNumber
        });
    } else {
        customerId = customer.Id;
    }

    // hämta alla tillgängliga rum för de valda datumen
    var availableRooms = reservationService.GetAvailableRooms(arrivalDate, departureDate);

    if (availableRooms.Count == 0)
    {
        Console.WriteLine("No rooms are available for the selected dates.");
        return;
    }

    Console.WriteLine("Available rooms:");
    foreach (var room in availableRooms)
    {
        Console.WriteLine($"Room {room.RoomNumber}, Floor {room.Floor}, Type: {room.RoomTypeName}, Capacity: {room.RoomTypeCapacity}, Price per night: ${room.RoomTypePricePerNight:F2}");
    }

    // välja ett rum från listan med tillgängliga rum
    RoomDetails? selectedRoom = null;
    while (selectedRoom == null)
    {
        Console.Write("Enter the room number you want to reserve (0 to exit): ");
        var input = Console.ReadLine()?.Trim();

        if (input == "0")
        {
            Console.WriteLine("Reservation process cancelled.");
            return;
        }
          
        foreach (var room in availableRooms)
        {
            if (room.RoomNumber == input)
            {
                selectedRoom = room;
                break;
            }
        }
        if (selectedRoom == null)
        {
            Console.WriteLine("Invalid room number. Please try again.");
        }
    }

    Console.WriteLine($"Selected room(s): {selectedRoom.RoomNumber}, Floor: {selectedRoom.Floor}");
    // lista med valda rum, just nu bara ett rum, men tanken är att utöka till flera rum senare
    List<int> roomIds = new List<int> { selectedRoom.RoomId };

    int reservationId;
    // skapa reservationen och returnera reservationId
    try
    {
        reservationId = reservationService.ReserveRoom(customerId, numOfGuests, arrivalDate, departureDate, roomIds);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
        return;
    }

    Console.WriteLine($"Reservation confirmed! Your reservation ID is {reservationId}.");
    // printa kvittot
    PrintReceipt(reservationId);

}

void PrintReceipt(int reservationId)
{
    var reservation = reservationRepository.GetReservationById(reservationId);
    if (reservation == null)
    {
        Console.WriteLine("Reservation not found.");
        return;
    }

    var customer = customerService.GetCustomerById(reservation.CustomerId);
    if (customer == null)
    {
        Console.WriteLine("Customer not found.");
        return;
    }

    Console.WriteLine("----- Reservation Receipt -----");
    Console.WriteLine($"Reservation ID: {reservation.Id}");
    Console.WriteLine($"Customer: {customer.FirstName} {customer.LastName}");
    Console.WriteLine($"Email: {customer.Email}");
    Console.WriteLine($"Phone: {customer.PhoneNumber}");
    Console.WriteLine($"Number of Guests: {reservation.NumOfGuests}");
    foreach (var reservationRoom in reservationService.GetReservationRooms(reservationId))
{
    Console.WriteLine($"Arrival: {reservationRoom.ArrivalDate:d}");
    Console.WriteLine($"Departure: {reservationRoom.DepartureDate:d}");
}
    Console.WriteLine($"Total Price: ${reservation.TotalPrice:F2}");
    Console.WriteLine("-------------------------------");
}

// metod för att hämta alla reservationer
// hämtar just nu bara reservationer och kundnamn, men tanken är att utöka till 
// att hämta alla rum som är kopplade till en viss reservation
void ViewReservations(ReservationService reservationService)
{
    var reservations = reservationService.GetAllReservations();
    if (reservations.Count == 0)
    {
        Console.WriteLine("No reservations found.");
        return;
    }

    Console.WriteLine("----- All Reservations -----");
    foreach (var reservation in reservations)
    {
        var customer = customerService.GetCustomerById(reservation.CustomerId);
        Console.WriteLine($"Reservation ID: {reservation.Id}");
        Console.WriteLine($"Customer: {customer?.FirstName} {customer?.LastName}");
        Console.WriteLine($"Number of Guests: {reservation.NumOfGuests}");
        foreach (var reservationRoom in reservationService.GetReservationRooms(reservation.Id))
        {
            Console.WriteLine($"Arrival: {reservationRoom.ArrivalDate:d}");
            Console.WriteLine($"Departure: {reservationRoom.DepartureDate:d}");
        }
        Console.WriteLine($"Total Price: ${reservation.TotalPrice:F2}");
        Console.WriteLine("-------------------------------");
    }    
}

// metod för att checka in en reservation
void CheckInReservation(ReservationService reservationService)
{
    Console.Write("Enter the reservation ID to check in: ");
    if (!int.TryParse(Console.ReadLine(), out var reservationId))
    {
        Console.WriteLine("Invalid reservation ID.");
        return;
    }

    try
    {
        bool success = reservationService.CheckInReservation(reservationId);
        if (success)
        {
            Console.WriteLine("Check-in successful.");
        }
        else
        {
            Console.WriteLine("Check-in failed.");
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
}

// metod för att checka ut en reservation
void CheckOutReservation(ReservationService reservationService, ReviewService reviewService)
{
    Console.Write("Enter the reservation ID to check out: ");
    if (!int.TryParse(Console.ReadLine(), out var reservationId))
    {
        Console.WriteLine("Invalid reservation ID.");
        return;
    }

    bool success = false;

    try
    {
        success = reservationService.CheckOutReservation(reservationId);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }

    if (!success)
    {
        Console.WriteLine("Check-out failed.");
        return;
    }

    Console.WriteLine("Check-out successful.");

    Console.WriteLine("Would you like to leave a review for your stay? (y/n): ");
    
    if (Console.ReadLine()?.Trim().ToLower() == "y")
    {
        LeaveReview(reviewService, reservationId);
    }
}

// metod för check in och ut meny
void CheckInAndOutMenu(ReservationService reservationService)
{
    while (true)
    {
        Console.WriteLine("1. Check in");
        Console.WriteLine("2. Check out");
        Console.WriteLine("3. Back to main menu");
        Console.Write("Choose an option: ");
        Console.WriteLine();
        switch (Console.ReadKey(true).KeyChar.ToString())
        {
            case "1":
                CheckInReservation(reservationService);
                break;
            case "2":
                CheckOutReservation(reservationService, reviewService);
                break;
            case "3":
                return;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
}

// metod för att hantera rum och rumstyper
void ManageRoomsMenu(RoomService roomService)
{
    while (true)
    {
        Console.WriteLine("1. Add a new room");
        Console.WriteLine("2. Add a new room type");
        Console.WriteLine("3. Update room type price");
        Console.WriteLine("4. Set room active/inactive");
        Console.WriteLine("5. Back to main menu");
        Console.Write("Choose an option: ");
        Console.WriteLine();
        switch (Console.ReadKey(true).KeyChar.ToString())
        {
            case "1":
                AddRoom(roomService);
                break;
            case "2":
                AddRoomType(roomService);
                break;
            case "3":
                UpdateRoomTypePrice(roomService);
                break;
            case "4":
                SetRoomActive(roomService);
                break;
            case "5":
                return;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
}

// metod för recensionsmeny
void ReviewMenu(ReviewService reviewService)
{
    while (true)
    {
        Console.WriteLine("1. View all reviews");
        Console.WriteLine("2. View average rating");
        Console.WriteLine("3. Back to main menu");
        Console.Write("Choose an option: ");
        Console.WriteLine();
        switch (Console.ReadKey(true).KeyChar.ToString())
        {
            case "1":
                var reviews = reviewService.GetAllReviews();
                if (reviews.Count == 0)
                {
                    Console.WriteLine("No reviews found.");
                }
                else
                {
                    foreach (var review in reviews)
                    {
                        Console.WriteLine($"ReviewId: {review.Id}, Rating: {review.Rating}, Comment: {review.Comment}, Created At: {review.CreatedAt}");
                    }
                }
                break;
            case "2":
                GetAverageRating(reviewService);
                break;
            case "3":
                return;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
}

// metod för att lägga till rum
void AddRoom(RoomService roomService)
{
    Console.Write("Enter room number: ");
    var roomNumber = Console.ReadLine();

    if (!int.TryParse(roomNumber, out _))
    {
        Console.WriteLine("Room number must be a number.");
        return;
    }

    Console.Write("Enter floor: ");
    if (!int.TryParse(Console.ReadLine(), out var floor))
    {
        Console.WriteLine("Invalid floor.");
        return;
    }
    Console.Write("Is the room active (y/n): ");
    var isActive = Console.ReadLine()?.ToLower() == "y";
    
    Console.Write("Enter room type ID: ");
    if (!int.TryParse(Console.ReadLine(), out var roomTypeId))
    {
        Console.WriteLine("Invalid room type ID.");
        return;
    }

    var room = new Room
    {
        RoomNumber = roomNumber,
        Floor = floor,
        IsActive = isActive,
        RoomTypeId = roomTypeId
    };
    try
    {
        int roomId = roomService.AddRoom(room);
        Console.WriteLine($"Room added with ID: {roomId}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
        return;
    }

}

// metod för att lägga till rumstyp
void AddRoomType(RoomService roomService)
{
    Console.Write("Enter room type name: ");
    var name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Room type name cannot be empty.");
        return;
    }

    Console.Write("Enter room type description: ");
    var description = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(description))
    {
        Console.WriteLine("Room type description cannot be empty.");
        return;
    }

    Console.Write("Enter price per night: ");
    if (!decimal.TryParse(Console.ReadLine(), out var pricePerNight))
    {
        Console.WriteLine("Invalid price.");
        return;
    }
    Console.Write("Enter capacity: ");
    if (!int.TryParse(Console.ReadLine(), out var capacity))
    {
        Console.WriteLine("Invalid capacity.");
        return;
    }

    var roomType = new RoomType
    {
        Name = name,
        Description = description,
        PricePerNight = pricePerNight,
        Capacity = capacity
    };

    try
    {
        int roomTypeId = roomService.AddRoomType(roomType);
        Console.WriteLine($"Room type added with ID: {roomTypeId}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
        return;
    }
}

// metod för att uppdatera priset per natt för en rumstyp
void UpdateRoomTypePrice(RoomService roomService)
{
    Console.Write("Enter room type ID: ");
    if (!int.TryParse(Console.ReadLine(), out var roomTypeId))
    {
        Console.WriteLine("Invalid room type ID.");
        return;
    }

    try
    {
        decimal currentPrice = roomService.GetRoomTypePrice(roomTypeId);
        Console.WriteLine($"Current price per night: ${currentPrice:F2}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
        return;
    }

    Console.Write("Enter new price per night: ");
    if (!decimal.TryParse(Console.ReadLine(), out var newPrice))
    {
        Console.WriteLine("Invalid price.");
        return;
    }

    try
    {
        bool success = roomService.UpdateRoomTypePrice(roomTypeId, newPrice);
        if (success)
        {
            Console.WriteLine("Room type price updated successfully.");
        }
        else
        {
            Console.WriteLine("Failed to update room type price.");
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
        return;
    }
}

// metod för att lägga till en recension
void LeaveReview(ReviewService reviewService, int reservationId)
{
    Console.Write("Enter rating (1-5): ");
    if (!int.TryParse(Console.ReadLine(), out var rating) || rating < 1 || rating > 5)
    {
        Console.WriteLine("Invalid rating. Must be between 1 and 5.");
        return;
    }

    Console.Write("Enter comment (optional): ");
    var comment = Console.ReadLine();

    try
    {
        int reviewId = reviewService.AddReview(rating, comment, reservationId);
        Console.WriteLine($"Review added with ID: {reviewId}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
        return;
    }
}

void GetAverageRating(ReviewService reviewService)
{
    var averageRating = reviewService.GetAverageRating();
    if (averageRating.HasValue)
    {
        Console.WriteLine($"Average rating: {averageRating.Value:F2}");
    }
    else
    {
        Console.WriteLine("No reviews found.");
    }
}   

// metod för att ändra status på ett rum
void SetRoomActive(RoomService roomService)
{
    Console.Write("Enter room ID: ");
    if (!int.TryParse(Console.ReadLine(), out var roomId))
    {
        Console.WriteLine("Invalid room ID.");
        return;
    }

    Console.Write("Set room as active? (y/n): ");
    var isActive = Console.ReadLine()?.ToLower() == "y";

    try
    {
        bool success = roomService.SetRoomActive(roomId, isActive);
        if (success)
        {
            Console.WriteLine($"Room {(isActive ? "activated" : "deactivated")} successfully.");
        }
        else
        {
            Console.WriteLine("Failed to update room status.");
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
        return;
    }
}

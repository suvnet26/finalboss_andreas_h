while(true)
{
    Console.WriteLine("Welcome to the Hotel Reservation System!");
    List<string> mainOptions = new List<string>
    {
        "Create a new reservation",
        "View existing reservations",
        "Cancel a reservation",
        "Manage rooms and room types",
        "Leave a review",
        "Exit"
    };

    for (int i = 0; i < mainOptions.Count; i++)
    {
        Console.WriteLine(i + 1 + ". " + mainOptions[i]);
    }

    switch (Console.ReadKey(true).KeyChar.ToString())
    {
        case "1":
            // logic to create a new reservation
            break;
        case "2":
            // logic to view existing reservations
            break;
        case "3":
            // logic to cancel a reservation
            break;
        case "4":
            // logic to manage rooms and room types
            break;
        case "5":
            // logic to leave a review
            break;
        case "6":
            // logic to exit the system
            Console.WriteLine("Exiting the system. Goodbye!");
            return;
        default:
            // invalid option, prompt the user to try again
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}
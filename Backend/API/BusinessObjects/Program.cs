using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// Function to execute multiple update queries
void ExecuteUpdateQueries()
{
    // Define the connection string
    string connectionString = "Server=LAPTOP-55F91ADR;Database=HotelManagement;Uid=sa;Pwd=phanvinhtien;TrustServerCertificate=true";

    // Define the SQL script
    string sqlScript = @"
        USE HotelManagement;

        -- Update Booking table
        UPDATE Bookings
        SET PaymentID = 'PAY000001'
        WHERE BookingID = 'BOOK000001';

        UPDATE Bookings
        SET PaymentID = 'PAY000002'
        WHERE BookingID = 'BOOK000002';

        UPDATE Bookings
        SET PaymentID = 'PAY000003'
        WHERE BookingID = 'BOOK000003';

        -- Update Customer table
        UPDATE Customers
        SET PAN = 'CARD111122223333444'
        WHERE CustomerID = 'cus000001';

        UPDATE Customers
        SET PAN = 'CARD555566667777888'
        WHERE CustomerID = 'cus000002';

        UPDATE Customers
        SET PAN = 'CARD999900001111222'
        WHERE CustomerID = 'cus000003';

        UPDATE Customers
        SET PAN = 'CARD333344445555666'
        WHERE CustomerID = 'cus000004';

        UPDATE Customers
        SET PAN = 'CARD777788889999000'
        WHERE CustomerID = 'cus000005';
    ";

    try
    {
        // Open a connection to the database
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            // Create a command to execute the script
            using (SqlCommand command = new SqlCommand(sqlScript, connection))
            {
                // Execute the script
                int rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"{rowsAffected} rows affected.");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
    }
}

// Call the function
ExecuteUpdateQueries();

app.Run();
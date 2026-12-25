# Cinema Seat Booking

Extract the ZIP and open Cinema Seat Booking.slnx in Visual Studio with .NET 10 support, then press Ctrl+F5. Alternatively, open a terminal in the folder containing the .csproj and run the following command with the .NET 10 SDK installed.

    dotnet run

Program.cs runs 20 independent console tests. A failure prints the assertion or exception and returns exit code 1. Tests/Fixture.cs creates future shows and temporary JSON files. Each run deletes its own temporary files. No external packages or existing cinemaData.json are needed.

## Using the services

- Construct DataManager with a JsonRepository. The default location is cinemaData.json beside the executable. Pass a custom file path to use a separate store.
- Use DataManager to add movies, halls, showtimes and customers. These additions save automatically.
- Use BookingService.Hold followed by Checkout for one or more seats from the same customer and show. Checkout simulates one paid payment per booking. Hold times use local cinema time. Call ExpireHolds before displaying availability.
- Use RefundService.CreateAndProcessRefund with the actual show start time. The existing policy returns 100% at least 24 hours before the show, 50% from 6 to under 24 hours and zero below 6 hours.
- ExchangeService.ExchangePaidTicket assumes the replacement was purchased separately. It credits the original ticket in full. Hall income uses paid amounts less credits. Snack orders track their own totals separately from ticket payments.
- Call manager.SaveData() after service operations and direct object changes. Use service methods for checkout, refunds and exchanges so seat and payment changes stay together.

This is a single-process classroom console project with simulated payments. The test runner is the entry point. The old bin folder contained inconsistent sample records including duplicate approved refunds. The original upload retains those records. They are excluded from this clean build and duplicate records are rejected during loading or saving.

# YallaRide

**Bus Reservation and Trip Management System**

YallaRide is a Windows desktop application designed to make booking bus
trips easier and more organized. Passengers can search for trips, choose
a bus type and available seats, complete a simulated payment, and
receive an electronic ticket.

**GitHub Repository:** https://github.com/Malak-tamer/YallaRide

## Features

-   User registration and login.
-   Search for trips by departure city, destination city, and travel
    date.
-   View available trips, including ticket prices and trip durations.
-   Choose between Standard and VIP bus services.
-   View seat availability and select preferred seats.
-   Calculate the booking total, including service fees and applicable
    discounts.
-   Simulate payment validation.
-   Generate an electronic ticket after successful payment.
-   Download the generated ticket.

## Technologies Used

  Area                                Technology
  ----------------------------------- -------------------------
  Programming language                C#
  Desktop interface                   Windows Forms
  Development environment             Microsoft Visual Studio
  Database                            Microsoft SQL Server
  Project planning                    Jira
  Version control and collaboration   GitHub

## Repository Contents

The repository includes the Visual Studio solution, the application
project files, and SQL scripts related to the database and trip data.

-   `Finally.slnx` --- Visual Studio solution.
-   `SQLQuery1.sql` --- SQL query/script file.
-   `dbo.Trips...sql` --- SQL scripts containing trip-related data.

## Getting Started

### Requirements

-   Windows 10 or Windows 11.
-   Microsoft Visual Studio with C# and Windows Forms development
    support.
-   Microsoft SQL Server.

### Setup

1.  Clone or download this repository.
2.  Open `Finally.slnx` in Microsoft Visual Studio.
3.  Make sure Microsoft SQL Server is installed and running.
4.  Configure the application's database connection to point to your SQL
    Server instance.
5.  Set up the database using the SQL scripts included in the
    repository, as required by the project.
6.  Build and run the application from Visual Studio.

> **Note:** The exact database name, connection-string location, and
> script execution order depend on the project's current configuration.
> Check the solution files and SQL scripts before running the
> application.

## Project Scope

The application focuses on the passenger booking flow. Administrative
trip and bus management dashboards, multi-passenger reservations in one
booking, and changing a reservation after payment confirmation are
outside the documented project scope.

## Project Documentation

The project documentation is included in the Phase 1 report.

------------------------------------------------------------------------

*YallaRide --- Making bus trip booking simpler.*

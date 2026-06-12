CLDV7111 – POE Part 3: EventEase (Final Submission)

Reflective Technical Summary & Implementation Report
This repository contains the final version of the EventEase web application for POE Part 3.
Part 3 focused on extending the system built in Parts 1 and 2 by improving functionality, adding advanced filtering, refining validation, and preparing the project for deployment and submission.

This README serves as a technical explanation of what was required and how each requirement was completed, written from a practical, development‑focused perspective.

1. Overview of Part 3 Requirements
Part 3 required three main deliverables:

A. Advanced Filtering
The system needed to support:
Filtering bookings by Event Type
Filtering bookings by Date Range
Filtering bookings by Venue Availability
Updated codebase demonstrating these features

B. Deployment Updates
Although Azure deployment was part of the rubric, I completed the deployment using local publishing, as I do not have an Azure subscription.
The requirement was still met by:

Publishing the updated system locally
Ensuring all new features were included in the published build
Preparing screenshots for submission

C. Reflective Technical Report
This included:
A full feature list
A discussion of the system components and why they were chosen
A reflection on the development process and lessons learned
This README summarises the technical work completed for Part 3.

2. Advanced Filtering Implementation
2.1 Event Type Filtering
In Part 3, Event Type became a more important part of the system.
To support filtering by Event Type:

The EventType entity was fully integrated into Events and Bookings.
The Bookings page was updated to allow filtering by EventTypeId.
The Events Index page was updated to display the Event Type clearly.
The controller now includes .Include(e => e.EventType) to ensure the type is loaded.
This allows users to quickly narrow down bookings based on the type of event.

2.2 Date Range Filtering
A date‑range filter was added to the Bookings page.
The controller checks:
Start date
End date
Whether the booking falls within the selected range
This was implemented using simple LINQ queries and validated to prevent invalid ranges.

2.3 Venue Availability Filtering
Venue availability was introduced as a boolean field (IsAvailable) in the Venue table.
Filtering works by:
Checking the Venue’s availability status
Ensuring bookings only show venues that are marked as available
Preventing bookings from being created for unavailable venues
This also ties into the validation logic from Part 2.

3. Improvements to Events, Bookings, and Validation
Part 3 required the system to be more complete and consistent.
The following improvements were made:

3.1 Event Type Display
Event Type is now shown:
On the Events Index page
On the Event Details page
In the Edit Event form
In the Create Event form
In the Consolidated Bookings view
This ensures the user always knows what type of event they are working with.

3.2 Validation Enhancements
The system now prevents:
Double‑booking of venues
Booking an event on a date that does not match the event’s actual date
Deleting events that still have active bookings
These checks make the system more realistic and robust.

3.3 Sorting, Searching, and Pagination
All major pages now support:
Sorting (Event Name, Date, etc.)
Searching by name or ID
Pagination for large datasets
This improves usability and aligns with the rubric’s expectations for a functional system.

4. Deployment (Local Publish)
Since Azure deployment was not possible, the system was published locally using Visual Studio’s Folder Publish option.
The steps included:
Cleaning and rebuilding the solution
Publishing to a local folder
Running the published build to confirm all features work
Preparing screenshots for submission
This method still demonstrates the ability to produce a deployable build.

5. Component Discussion (Summary)
5.1 ASP.NET Core MVC
The project uses MVC because it provides:
A clean separation of concerns
Strong support for Razor views
Built‑in model binding and validation
Easy integration with Entity Framework Core

5.2 Entity Framework Core
EF Core was used for:
Database access
Migrations
LINQ queries
Navigation properties (Event → Venue, Event → EventType)
It simplifies data access and keeps the code readable.

5.3 SQL Database
The system uses a relational database because:
The data is structured
Relationships between tables are important
EF Core works naturally with SQL

5.4 Local File Storage
Images are stored in wwwroot/images using:
IFormFile
FileStream
Unique filenames (GUIDs)
This avoids the need for cloud storage.

6. Reflection on the Project
Part 3 was mainly about refining the system and making it feel complete.
Some key reflections:

6.1 Challenges
Ensuring Event Type displayed consistently across all pages
Getting filtering logic correct without breaking existing features
Managing validation rules so they don’t conflict
Cleaning up duplicated or outdated code from earlier parts

6.2 Lessons Learned
Proper controller structure makes later changes much easier
Navigation properties are essential for clean data retrieval
Validation must be handled both in the controller and the database
Publishing locally is straightforward once the project is stable

6.3 Understanding Cloud‑Based Architecture
Even though Azure deployment wasn’t used, the project still reinforced:
How cloud hosting works
How web apps are packaged for deployment
How SQL databases integrate with hosted applications
The importance of clean, maintainable code for cloud environments

7. Conclusion
Part 3 brought the EventEase system to a complete and polished state.
The application now includes:
Advanced filtering
Strong validation
Clean UI improvements
Full Event Type integration
Local deployment
A complete technical report

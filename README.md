Parcel Courier Delivery System

1. Project Overview

The Parcel Courier Delivery System is a desktop application developed using VB.NET Windows Forms and MySQL. It is intended to support the management of parcel booking and delivery operations.

2. Technologies Used

- Programming Language: Visual Basic .NET (VB.NET)
- Application Framework: Windows Forms
- Database: MySQL Server
- IDE: Microsoft Visual Studio
- Database Connectivity: MySql.Data
- Environment Configuration: dotenv.net

3. Prerequisites

Before running the project, ensure you have:

- Microsoft Visual Studio with VB.NET Windows Forms support.
- MySQL Server installed and running.
- NuGet packages: "MySql.Data" and "dotenv.net".

4. Database Setup

1. Install and start MySQL Server.
2. Open the SQL script in the "database" folder.
3. Execute the script to create the project database.
4. Configure your local database credentials in the ".env" file.

5. Environment Configuration

Each team member must create a local ".env" file in the repository root using ".env.example" as a reference.

The ".env" file contains database connection settings. Do not commit this file to GitHub because it may contain private credentials.

6. Running the Application

1. Clone the repository.
2. Open "Parcel Delivery.slnx" in Visual Studio.
3. Restore the required NuGet packages.
4. Configure your local ".env" file.
5. Ensure MySQL Server is running.
6. Build and run the application using Visual Studio.

7. Project Structure

- "database/" – Database creation scripts.
- "screenshots/" – Project screenshots.
- "Parcel Delivery/" – VB.NET application source code.
- ".env.example" – Sample environment configuration.
- ".gitignore" – Files excluded from version control.

8. Team Collaboration

All team members should clone the repository, work on their assigned feature branches, and submit changes through pull requests.
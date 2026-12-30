# Building Management

A WPF application for managing residential buildings, apartments and resident access requests.
Built as a university project for the course *Software Specification and Modeling*.

## Features

- Login for three roles: administrator, manager and resident
- Browse all buildings (sortable by floor count) and search them by address, neighborhood, floor count or apartments
- Resident: register, request access to a building/apartment, view, filter and withdraw own requests
- Manager: view, filter, approve or reject access requests; approve or reject assigned buildings; add apartments
- Administrator: register managers and add buildings

## Tech stack

- C#, .NET 9, WPF
- MVVM pattern
- Data stored in CSV files

## Running

Open the solution in Visual Studio and run the project (the CSV files are read relative to the build output folder, so `dotnet run` will not find them).

## Test accounts

| Role          | Email              | Password    |
|---------------|--------------------|-------------|
| Administrator | admin@gmail.com    | admin123    |
| Manager       | manager@gmail.com  | manager123  |
| Resident      | resident@gmail.com | resident123 |

More managers and residents use `manager2@gmail.com`, `resident2@gmail.com`, and so on, with the same password for the role.

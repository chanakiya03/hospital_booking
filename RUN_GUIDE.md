# How to Run the Hospital Booking System

Follow these simple steps to start the application.

## Prerequisites
- .NET 8.0 SDK installed
- A terminal (Command Prompt, PowerShell, or within Visual Studio Code)

## Steps

1.  **Open Terminal**
    Open your command prompt or terminal.

2.  **Navigate to Project Directory**
    Type the following command and press Enter:
    ```bash
    cd d:\projects\HospitalBookingSystem
    ```

3.  **Run the Application**
    Type the following command and press Enter:
    ```bash
    dotnet run
    ```
    This will build and start the server.

4.  **Access in Browser**
    Once you see output like `Now listening on: http://localhost:5005`, open your web browser and go to:
    **[http://localhost:5005](http://localhost:5005)**

## Troubleshooting
- If you see a "port in use" error, ensure you don't have another instance running. We have configured it to use port **5005** to avoid conflicts with other apps on port 5000.

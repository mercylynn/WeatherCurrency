Currency and Weather Tool

A C# console application built with .NET 10 that allows users to convert currencies and retrieve current weather information using public APIs.

1. Project Overview

The Currency and Weather Tool provides two main features:

Currency Conversion: Converts an amount from one currency to another using exchange rates from the Frankfurter API.
Weather Lookup: Retrieves current weather information for a selected city using the Open-Meteo API.

The application demonstrates how to consume public REST APIs using HttpClient, implement asynchronous programming with async and await, handle network failures, and support request cancellation.

2. Technologies Used
C#

3. Public APIs Used
Frankfurter API – Currency Conversion

Website: https://frankfurter.dev/

The Frankfurter API provides foreign exchange reference rates.

The application sends a request containing the source and target currencies, retrieves the exchange rate, and calculates the converted amount.

Example endpoint:

text
https://api.frankfurter.dev/v2/rate/USD/KES


Conversion formula:

text
Converted Amount = Amount × Exchange Rate

Open-Meteo API – Weather Information

Website: https://open-meteo.com/

The Open-Meteo API provides weather forecast information.

The application uses two endpoints:

Geocoding API

Finds the geographical coordinates of a city using its name.

text
https://geocoding-api.open-meteo.com/v1/search


Weather Forecast API

Uses the latitude and longitude obtained from the geocoding request to retrieve weather information.

text
https://api.open-meteo.com/v1/forecast


The application retrieves information such as:

Temperature
Relative humidity
Feels-like temperature
Weather condition code
Wind speed

Both APIs can be used without an API key for this project.

4. Project Structure
text
CurrencyWeatherTool/
│
├── CurrencyWeatherTool.slnx
│
├── CurrencyWeatherTool/
│   ├── Program.cs
│   ├── CurrencyService.cs
│   ├── WeatherService.cs
│   ├── CurrencyRate.cs
│   └── WeatherData.cs
│
├── CurrencyWeatherTool.Tests/
│   ├── CurrencyWeatherTool.Tests.csproj
│   ├── CurrencyServiceTests.cs
│   └── WeatherServiceTests.cs
│
└── README.md

Architecture and Design

The application uses a simple service-based structure with separation of concerns.

Program.cs

Acts as the application's entry point. It handles the console menu, user input, and displays results.

CurrencyService.cs

Responsible for communicating with the Frankfurter API and performing currency conversion.

WeatherService.cs

Responsible for communicating with the Open-Meteo Geocoding and Weather APIs and retrieving weather information.

CurrencyRate.cs

Defines the structure of the currency API response.

WeatherData.cs

Contains the data models used to deserialize weather and geocoding API responses.

CurrencyWeatherTool.Tests

Contains automated tests for verifying the application's functionality.

This structure keeps API communication separate from the console interface, making the application easier to maintain and test.

5. Requirements
.NET 10 SDK installed.
Visual Studio Code or Visual Studio.
An active internet connection.

6. Installation and Setup
Step 1: Clone the repository
powershell
git clone https://github.com/mercylynn/WeatherCurrency.git

Step 2: Navigate into the project
cd WeatherCurrency

Step 3: Restore dependencies
dotnet restore

Step 4: Build the solution
dotnet build

Step 5: Run the application
powershell
dotnet run --project CurrencyWeatherTool/CurrencyWeatherTool.csproj


An active internet connection is required for retrieving live currency and weather information.

7. Running Automated Tests

The project uses xUnit for automated testing.

To run all tests, execute:
dotnet test

8. Assumptions and Known Limitations
Assumptions
Users have access to an active internet connection.
Currency codes are supplied in the format expected by the Frankfurter API.
City names can be resolved by the Open-Meteo Geocoding API.
Public API availability is outside the application's control.
The application uses the weather information and exchange rates returned by the external services.
Known Limitations

9. Future Improvements

Possible future enhancements include:

Adding more predefined cities for easier weather selection.
Supporting historical currency conversion.
Improving input validation and user feedback.
Adding additional weather information.
Developing a graphical user interface.
# Currency and Weather Tool

A C# console application built with **.NET 10** that converts currencies and shows current weather information using free public APIs.

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Technologies Used](#2-technologies-used)
3. [Public APIs Used](#3-public-apis-used)
4. [Project Structure](#4-project-structure)
5. [Architecture and Design](#5-architecture-and-design)
6. [Requirements](#6-requirements)
7. [Installation and Setup](#7-installation-and-setup)
8. [Running Automated Tests](#8-running-automated-tests)
9. [When Async Is and Is Not Useful](#9-when-async-is-and-is-not-useful)
10. [Assumptions and Known Limitations](#10-assumptions-and-known-limitations)
11. [Future Improvements](#11-future-improvements)

---

## 1. Project Overview

The Currency and Weather Tool has two main features:

| Feature | Description | API |
|---|---|---|
| **Currency Conversion** | Converts an amount from one currency to another using live exchange rates. | Frankfurter |
| **Weather Lookup** | Shows the current weather for a city. | Open-Meteo |

The application demonstrates how to:

- Consume public REST APIs using `HttpClient`
- Use asynchronous programming with `async` and `await`
- Handle network failures gracefully
- Support request cancellation

---

## 2. Technologies Used

- **C#** / **.NET 10**
- **HttpClient** for HTTP requests
- **System.Text.Json** for JSON deserialization
- **xUnit** for automated testing

---

## 3. Public APIs Used

Neither API requires an API key.

### Frankfurter API: Currency Conversion

- **Website:** <https://frankfurter.dev/>
- **Purpose:** Provides foreign exchange reference rates.

The application sends a request with the source and target currencies, gets back the exchange rate, and calculates the converted amount.

**Example endpoint:**

```text
https://api.frankfurter.dev/v2/rate/USD/KES
```

**Conversion formula:**

```text
Converted Amount = Amount × Exchange Rate
```

### Open-Meteo API: Weather Information

- **Website:** <https://open-meteo.com/>
- **Purpose:** Provides weather forecast data.

The application calls two endpoints, one after the other:

| Step | Endpoint | Purpose |
|---|---|---|
| 1 | `https://geocoding-api.open-meteo.com/v1/search` | Finds the latitude and longitude of a city from its name. |
| 2 | `https://api.open-meteo.com/v1/forecast` | Uses those coordinates to get the current weather. |

**Weather information returned:**

- Temperature
- Feels-like temperature
- Relative humidity
- Wind speed
- Weather condition code

---

## 4. Project Structure

```text
CurrencyWeatherTool/
│
├── CurrencyWeatherTool.slnx
│
├── CurrencyWeatherTool/
│   ├── CurrencyWeatherTool.csproj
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
```

---

## 5. Architecture and Design

The application uses a simple **service-based structure** with a clear separation of concerns.

| File | Responsibility |
|---|---|
| `Program.cs` | Entry point. Handles the console menu, reads user input and displays results. |
| `CurrencyService.cs` | Communicates with the Frankfurter API and performs the currency conversion. |
| `WeatherService.cs` | Communicates with the Open-Meteo Geocoding and Forecast APIs and retrieves weather information. |
| `CurrencyRate.cs` | Defines the structure of the currency API response. |
| `WeatherData.cs` | Contains the data models used to deserialize the weather and geocoding responses. |
| `CurrencyWeatherTool.Tests` | Contains the automated tests that check the application's behaviour. |

**Request flow:**

```text
User input (Program.cs)
   │
   ├── Currency ──► CurrencyService ──► Frankfurter API ──► rate × amount ──► result
   │
   └── Weather ───► WeatherService ──► Geocoding API ──► Forecast API ──► result
```

Keeping API communication separate from the console interface makes the application easier to maintain and to test. Each service can be tested on its own without the console menu.

---

## 6. Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio or Visual Studio Code
- An active internet connection

---

## 7. Installation and Setup

**Step 1: Clone the repository**

```powershell
git clone https://github.com/mercylynn/WeatherCurrency.git
```

**Step 2: Go into the project folder**

```powershell
cd WeatherCurrency
```

**Step 3: Restore dependencies**

```powershell
dotnet restore
```

**Step 4: Build the solution**

```powershell
dotnet build
```

**Step 5: Run the application**

```powershell
dotnet run --project CurrencyWeatherTool/CurrencyWeatherTool.csproj
```

> **Note:** An active internet connection is required to retrieve live currency and weather information.

---

## 8. Running Automated Tests

The project uses **xUnit** for automated testing. To run all tests, execute this from the solution folder:

```powershell
dotnet test
```

---

## 9. When Async Is and Is Not Useful

### Where async is useful

Async helps when the program is **waiting** on something outside the CPU:

- **Network calls.** Every request to Frankfurter and Open-Meteo is awaited, so no thread sits blocked while waiting for the server to respond.
- **Several independent requests.** Independent calls can be started together and awaited with `Task.WhenAll`, so the total time is close to the slowest call rather than the sum of all calls.
- **Cancellation and timeouts.** A `CancellationToken` passed into each awaited call lets a slow or unwanted request be stopped cleanly.
- **Other I/O-bound work**, such as reading files or querying databases.
- **UI applications and web servers.** Async keeps a UI responsive and lets a server handle more requests with the same number of threads.

### Where async is unnecessary

- **CPU-bound work.** Calculations such as `Amount × Exchange Rate` are instant and gain nothing from async. Async does not make computation faster.
- **Fast, in-memory operations** such as validating input or formatting output. Making them async only adds overhead and complexity.
- **Wrapping synchronous code in `Task.Run`** just to make it look asynchronous. This uses an extra thread without any real benefit.
- **Blocking on async code** with `.Result` or `.Wait()`. This loses the benefit of async and can cause deadlocks. Once code is async, it should stay async all the way up.

---

## 10. Assumptions and Known Limitations

### Assumptions

- Users have an active internet connection.
- Currency codes are entered in the three-letter format the Frankfurter API expects (for example `USD`, `KES`).
- City names can be resolved by the Open-Meteo Geocoding API.
- Public API availability is outside the application's control.
- The application relies on the exchange rates and weather data returned by the external services.

### Known Limitations

- If a city name matches several places, the first match returned by the geocoding API is used.
- Exchange rates are reference rates and may differ from the rates offered by banks or exchange bureaus.
- Results are not cached, so every request calls the API again.
- The application only shows current conditions, not a multi-day forecast.
- The application cannot work offline.

---

## 11. Future Improvements

- Add predefined cities for quicker weather selection.
- Support historical currency conversion.
- Improve input validation and user feedback.
- Show additional weather information.
- Build a graphical user interface.
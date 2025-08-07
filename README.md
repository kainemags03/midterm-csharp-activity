# midterm-csharp-activity

This project contains a console application developed in C# with three activities, each implemented in separate classes. Additionally, there is a test project that includes unit tests for each activity to ensure functionality and correctness.

## Project Structure

```
midterm-csharp-activity
├── my-console-app
│   └── PROG1-Activities
│       ├── Activity1.cs
│       ├── Activity2.cs
│       └── Activity3.cs
├── my-console-app.Tests
│   ├── Activity1Tests.cs
│   ├── Activity2Tests.cs
│   └── Activity3Tests.cs
│   └── my-console-app.Tests.csproj
├── .github
│   └── workflows
│       └── dotnet.yml
├── my-console-app.sln
└── README.md
```

## Activities

- **Activity1**: Implements the `GetVariableDataTypes` method which returns a formatted string with variable values.
- **Activity2**: Contains its respective methods and logic.
- **Activity3**: Contains its respective methods and logic.

## Testing

The project includes a test suite located in the `my-console-app.Tests` directory. Each activity has corresponding test files that validate their functionality.

## GitHub Actions

The project is configured to use GitHub Actions for continuous integration. The workflow defined in `.github/workflows/dotnet.yml` will automatically build and test the project whenever changes are pushed to the repository.

## Setup Instructions

1. Clone the repository to your local machine.
2. Navigate to the project directory.
3. Restore the dependencies using the command:
   ```
   dotnet restore
   ```
4. Build the project using:
   ```
   dotnet build
   ```
5. Run the application:
   ```
   dotnet run --project my-console-app
   ```
6. To run the tests, use:
   ```
   dotnet test my-console-app.Tests
   ```

## Usage

Follow the instructions above to set up and run the project. Each activity can be executed as part of the main application, and the tests can be run to ensure everything is functioning correctly.
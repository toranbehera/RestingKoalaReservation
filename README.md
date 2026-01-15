# Restaurant Information System (C# Application)

This is a C# application developed using Visual Studio Code for the unit SWE30003. This is a group project that partially implements certain core functions and is not a fully complete project.

## Prerequisites

Before you can run this application, ensure you have the following installed:

1. .NET SDK (version 8.0)
2. Visual Studio Code
3. C# extension for Visual Studio Code

## Installation

### 1. Install .NET SDK

Follow the instructions to install the .NET SDK [here](https://dotnet.microsoft.com/download/dotnet/8.0).

### 2. Install Visual Studio Code

Download and install Visual Studio Code from [here](https://code.visualstudio.com/).

### 3. Install C# extension for Visual Studio Code

Open Visual Studio Code, go to the Extensions view by clicking the square icon in the sidebar or pressing `Ctrl+Shift+X`. Search for "C#" and install the official C# extension by Microsoft.

## Running the Application

1. Clone the repository or download the project files to your local machine.

2. Open the project folder in Visual Studio Code.

3. Restore the dependencies and tools required for the project by running the following command in the terminal:

    ```bash
    dotnet restore
    ```

4. Build the project by running the following command:

    ```bash
    dotnet build
    ```

5. Run the application using one of the following commands depending on the view you want to start:

    - For the waiter view:
      ```bash
      dotnet run waiter
      ```

    - For the kitchen view:
      ```bash
      dotnet run kitchen
      ```

    - For the customer view:
      ```bash
      dotnet run customer
      ```

    There are a total of 3 different views of this app: waiter, kitchen, and customer.

## Project Configuration

The project is configured to target .NET 8.0 and uses the following packages:

- [ConsoleTables](https://www.nuget.org/packages/ConsoleTables) (version 2.6.1)
- [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json) (version 13.0.3)

## Additional Notes

- Ensure your `dotnet` CLI is properly installed and accessible from your terminal.
- For any issues, refer to the official [Microsoft .NET Documentation](https://docs.microsoft.com/en-us/dotnet/).

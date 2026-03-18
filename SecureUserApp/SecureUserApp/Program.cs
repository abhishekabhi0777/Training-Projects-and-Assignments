
using SecureUserApp.Logging;
using SecureUserApp.Services;
UserService service = new UserService();

try
{
    // Register user
    service.Register("abhishek", "12345", "abhi@gmail.com");
    Console.WriteLine("User Registered Successfully!");
    FileLogger.LogInfo("User registered: abhishek");

    // Login user
    bool login = service.Login("abhishek", "12345");

    if (login)
    {
        Console.WriteLine("Login Successful");
        FileLogger.LogInfo("Login success: abhishek");
    }
    else
    {
        Console.WriteLine("Login Failed");
        FileLogger.LogInfo("Login failed: abhishek");
    }
}
catch (Exception ex)
{
    Console.WriteLine("Something went wrong!");
    FileLogger.LogError(ex, "Application error");
}

Console.ReadKey();
namespace SFA.DAS.Funding.SystemAcceptanceTests.Support;

public static class LoggerHelper
{
    public static void WriteLog(string message) => TestContext.Progress.WriteLine(message);
}
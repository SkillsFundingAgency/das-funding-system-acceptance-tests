using SFA.DAS.Funding.SystemAcceptanceTests.Infrastructure.Configuration;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;

public class CoursesSqlClient
{
    private readonly SqlServerClient _sqlServerClient;

    public CoursesSqlClient()
    {
        var connectionString = Configurator.GetConfiguration().CoursesDbConnectionString;
        _sqlServerClient = SqlServerClientProvider.GetSqlServerClient(connectionString);
    }

    public void UpdateEmployerMaxLevyCap(int value)
    {
        const string sql = "update [dbo].[ApprenticeshipFunding] set MaxEmployerLevyCap = @value where LarsCode = 'ZSC00004'";
        _sqlServerClient.Execute(sql, new { value });
        Console.WriteLine($"[CoursesSqlClient] Updated MaxEmployerLevyCap to {value} for LarsCode ZSC00004");
    }

    public void ResetEmployerMaxLevyCap()
    {
        const string sql = "update [dbo].[ApprenticeshipFunding] set MaxEmployerLevyCap = 1000.00 where LarsCode = 'ZSC00004'";
        _sqlServerClient.Execute(sql);
        Console.WriteLine("[CoursesSqlClient] Reset MaxEmployerLevyCap to 1000 for LarsCode ZSC00004");
    }
}

using Azure.Core;
using Azure.Identity;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;

public class AzureTokenHelper
{
    public async Task<string> GetAccessTokenAsync(string scope)
    {
        var credential = new DefaultAzureCredential();
        var token = await credential.GetTokenAsync(new TokenRequestContext([scope]));
        return token.Token;
    }
}
namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;

public class EarningsInnerApiHelper
{
    private readonly EarningsInnerApiClient _apiClient = new();

    public async Task MarkAsCareLeaver(Guid apprenticeshipKey)
    {
        var request = new EarningsInnerApiClient.SaveCareDetailsRequest
        {
            HasEHCP = true,
            IsCareLeaver = true,
            CareLeaverEmployerConsentGiven = true
        };

        var response = await _apiClient.SaveCareDetails(apprenticeshipKey, request);
        response.EnsureSuccessStatusCode();
    }
}
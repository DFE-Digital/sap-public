namespace SAPPub.Core.ServiceModels.Performance;

public class KS2PriorAttainmentPupilProgress
{
    public required string Urn { get; init; }

    public required KS2PupilPerformanceBandings LowPriorAttainers { get; init; }

    public required KS2PupilPerformanceBandings MidPriorAttainers { get; init; }

    public required KS2PupilPerformanceBandings HighPriorAttainers { get; init; }
}

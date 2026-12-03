using SAPPub.Core.Entities.Performance;
using SAPPub.Core.Enums;
using SAPPub.Core.Interfaces.Repositories.Performance;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.Interfaces.Services.Performance;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Core.ValueObjects;

namespace SAPPub.Core.Services.Performance;

public class KS2PupilProgressService(
    IEstablishmentService establishmentService,
    IKS2PerformanceRepository ks2PerformanceRepository) : IKS2PupilProgressService
{
  
    public async Task<KS2PupilPerformanceBandings> GetPupilProgressAsync(string urn, CancellationToken ct = default)
    {
        var performance = await GetPerformanceAsync(urn, ct);

        if (performance is null)
        {
            return new KS2PupilPerformanceBandings { Urn = urn };
        }

        var (establishmentPerformance, laPerformance, englandPerformance) = performance.Value;

        return new KS2PupilPerformanceBandings
        {
            Urn = urn,
            EstablishmentReadingScore = establishmentPerformance?.READPROG_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentWritingScore = establishmentPerformance?.WRITPROG_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentMathsScore = establishmentPerformance?.MATPROG_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentReadingProgressBanding = establishmentPerformance?.READPROG_DESCR_Est_Current_Num_Coded,
            EstablishmentWritingProgressBanding = establishmentPerformance?.WRITPROG_DESCR_Est_Current_Num_Coded,
            EstablishmentMathsProgressBanding = establishmentPerformance?.MATPROG_DESCR_Est_Current_Num_Coded,
            EstablishmentReadingProgressSignificance = establishmentPerformance?.READPROG_SIGNIFICANCE_Est_Current_Num_Coded,
            EstablishmentWritingProgressSignificance = establishmentPerformance?.WRITPROG_SIGNIFICANCE_Est_Current_Num_Coded,
            EstablishmentMathsProgressSignificance = establishmentPerformance?.MATPROG_SIGNIFICANCE_Est_Current_Num_Coded,
            EstablishmentEligiblePupilCount = establishmentPerformance?.TELIG_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentReadingEligbilityPercent = establishmentPerformance?.READPROG_ELIG_Est_Current_Pct_Coded ?? CodedDouble.Empty,
            EstablishmentWritingEligbilityPercent = establishmentPerformance?.WRITPROG_ELIG_Est_Current_Pct_Coded ?? CodedDouble.Empty,
            EstablishmentMathsEligbilityPercent = establishmentPerformance?.MATPROG_ELIG_Est_Current_Pct_Coded ?? CodedDouble.Empty,

            LocalAuthorityReadingScore = laPerformance?.READPROG_LA_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityWritingScore = laPerformance?.WRITPROG_LA_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityMathsScore = laPerformance?.MATPROG_LA_Current_Num_Coded ?? CodedDouble.Empty,

            EnglandAverageReadingScore = englandPerformance?.READPROG_Eng_Current_Num_Coded,
            EnglandAverageWritingScore = englandPerformance?.WRITPROG_Eng_Current_Num_Coded,
            EnglandAverageMathsScore = englandPerformance?.MATPROG_Eng_Current_Num_Coded,

            ReadingProgressBandingPercentages =
            [
                (ProgressBanding.WellAboveAverage, englandPerformance?.ProgBand_Read_Band1_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.AboveAverage, englandPerformance?.ProgBand_Read_Band2_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.Average, englandPerformance?.ProgBand_Read_Band3_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.BelowAverage, englandPerformance?.ProgBand_Read_Band4_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.WellBelowAverage, englandPerformance?.ProgBand_Read_Band5_Eng_Current_Pct_Coded ?? CodedDouble.Empty)
            ],
            WritingProgressBandingPercentages =
            [
                (ProgressBanding.WellAboveAverage, englandPerformance?.ProgBand_Writ_Band1_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.AboveAverage, englandPerformance?.ProgBand_Writ_Band2_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.Average, englandPerformance?.ProgBand_Writ_Band3_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.BelowAverage, englandPerformance?.ProgBand_Writ_Band4_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.WellBelowAverage, englandPerformance?.ProgBand_Writ_Band5_Eng_Current_Pct_Coded ?? CodedDouble.Empty)
            ],
            MathsProgressBandingPercentages =
            [
                (ProgressBanding.WellAboveAverage, englandPerformance?.ProgBand_Math_Band1_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.AboveAverage, englandPerformance?.ProgBand_Math_Band2_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.Average, englandPerformance?.ProgBand_Math_Band3_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.BelowAverage, englandPerformance?.ProgBand_Math_Band4_Eng_Current_Pct_Coded ?? CodedDouble.Empty),
                (ProgressBanding.WellBelowAverage, englandPerformance?.ProgBand_Math_Band5_Eng_Current_Pct_Coded ?? CodedDouble.Empty)
            ]
        };
    }

    public async Task<KS2PupilPerformanceBandings> GetDisadvantagedPupilProgressAsync(string urn, CancellationToken ct = default)
    {
        var performance = await GetPerformanceAsync(urn, ct);

        if (performance is null)
        {
            return new KS2PupilPerformanceBandings { Urn = urn };
        }

        var (establishmentPerformance, laPerformance, englandPerformance) = performance.Value;

        return new KS2PupilPerformanceBandings
        {
            Urn = urn,
            EstablishmentReadingScore = establishmentPerformance?.READPROG_FSM6CLA1A_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentWritingScore = establishmentPerformance?.WRITPROG_FSM6CLA1A_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentMathsScore = establishmentPerformance?.MATPROG_FSM6CLA1A_Est_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityReadingScore = laPerformance?.READPROG_FSM6CLA1A_LA_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityWritingScore = laPerformance?.WRITPROG_FSM6CLA1A_LA_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityMathsScore = laPerformance?.MATPROG_FSM6CLA1A_LA_Current_Num_Coded ?? CodedDouble.Empty,
            EnglandAverageReadingScore = englandPerformance?.READPROG_FSM6CLA1A_Eng_Current_Num_Coded,
            EnglandAverageWritingScore = englandPerformance?.WRITPROG_FSM6CLA1A_Eng_Current_Num_Coded,
            EnglandAverageMathsScore = englandPerformance?.MATPROG_FSM6CLA1A_Eng_Current_Num_Coded
        };
    }

    /// <inheritdoc/>
    public async Task<KS2PupilPerformanceBandings> GetEalPupilProgressAsync(string urn, CancellationToken ct = default)
    {
        var performance = await GetPerformanceAsync(urn, ct);

        if (performance is null)
        {
            return new KS2PupilPerformanceBandings { Urn = urn };
        }

        var (establishmentPerformance, laPerformance, englandPerformance) = performance.Value;

        return new KS2PupilPerformanceBandings
        {
            Urn = urn,
            EstablishmentReadingScore = establishmentPerformance?.READPROG_EAL_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentWritingScore = establishmentPerformance?.WRITPROG_EAL_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentMathsScore = establishmentPerformance?.MATPROG_EAL_Est_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityReadingScore = laPerformance?.READPROG_EAL_LA_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityWritingScore = laPerformance?.WRITPROG_EAL_LA_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityMathsScore = laPerformance?.MATPROG_EAL_LA_Current_Num_Coded ?? CodedDouble.Empty,
            EnglandAverageReadingScore = englandPerformance?.READPROG_EAL_Eng_Current_Num_Coded,
            EnglandAverageWritingScore = englandPerformance?.WRITPROG_EAL_Eng_Current_Num_Coded,
            EnglandAverageMathsScore = englandPerformance?.MATPROG_EAL_Eng_Current_Num_Coded
        };
    }

    public async Task<KS2PupilPerformanceBandings[]> GetGirlBoyPupilProgressAsync(string urn, CancellationToken ct = default)
    {
        var performance = await GetPerformanceAsync(urn, ct);

        if (performance is null)
        {
            return 
                [
                    new() { Urn = urn, CharacteristicName = "Girls" },
                    new() { Urn = urn, CharacteristicName = "Boys" }
                ];
        }

        var (establishmentPerformance, laPerformance, englandPerformance) = performance.Value;

        return [
            new ()
            {
                Urn = urn,
                CharacteristicName = "Girls",
                EstablishmentReadingScore = establishmentPerformance?.READPROG_G_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentWritingScore = establishmentPerformance?.WRITPROG_G_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentMathsScore = establishmentPerformance?.MATPROG_G_Est_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityReadingScore = laPerformance?.READPROG_G_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityWritingScore = laPerformance?.WRITPROG_G_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityMathsScore = laPerformance?.MATPROG_G_LA_Current_Num_Coded ?? CodedDouble.Empty,
                EnglandAverageReadingScore = englandPerformance?.READPROG_G_Eng_Current_Num_Coded,
                EnglandAverageWritingScore = englandPerformance?.WRITPROG_G_Eng_Current_Num_Coded,
                EnglandAverageMathsScore = englandPerformance?.MATPROG_G_Eng_Current_Num_Coded
            },
            new()
            {
                Urn = urn,
                CharacteristicName = "Boys",
                EstablishmentReadingScore = establishmentPerformance?.READPROG_B_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentWritingScore = establishmentPerformance?.WRITPROG_B_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentMathsScore = establishmentPerformance?.MATPROG_B_Est_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityReadingScore = laPerformance?.READPROG_B_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityWritingScore = laPerformance?.WRITPROG_B_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityMathsScore = laPerformance?.MATPROG_B_LA_Current_Num_Coded ?? CodedDouble.Empty,
                EnglandAverageReadingScore = englandPerformance?.READPROG_B_Eng_Current_Num_Coded,
                EnglandAverageWritingScore = englandPerformance?.WRITPROG_B_Eng_Current_Num_Coded,
                EnglandAverageMathsScore = englandPerformance?.MATPROG_B_Eng_Current_Num_Coded
            }
        ];
    }

    /// <inheritdoc/>
    public async Task<KS2PriorAttainmentPupilProgress> GetAttainmentPupilProgressAsync(string urn, CancellationToken ct = default)
    {
        var performance = await GetPerformanceAsync(urn, ct);

        if (performance is null)
        {
            return new KS2PriorAttainmentPupilProgress
            {
                Urn = urn,
                LowPriorAttainers = new KS2PupilPerformanceBandings { Urn = urn },
                MidPriorAttainers = new KS2PupilPerformanceBandings { Urn = urn },
                HighPriorAttainers = new KS2PupilPerformanceBandings { Urn = urn }
            };
        }

        var (establishmentPerformance, laPerformance, englandPerformance) = performance.Value;

        return new KS2PriorAttainmentPupilProgress
        {
            Urn = urn,
            LowPriorAttainers = new KS2PupilPerformanceBandings
            {
                Urn = urn,
                EstablishmentReadingScore = establishmentPerformance?.READPROG_LOW_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentWritingScore = establishmentPerformance?.WRITPROG_LOW_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentMathsScore = establishmentPerformance?.MATPROG_LOW_Est_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityReadingScore = laPerformance?.READPROG_LOW_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityWritingScore = laPerformance?.WRITPROG_LOW_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityMathsScore = laPerformance?.MATPROG_LOW_LA_Current_Num_Coded ?? CodedDouble.Empty,
                EnglandAverageReadingScore = englandPerformance?.READPROG_LOW_Eng_Current_Num_Coded,
                EnglandAverageWritingScore = englandPerformance?.WRITPROG_LOW_Eng_Current_Num_Coded,
                EnglandAverageMathsScore = englandPerformance?.MATPROG_LOW_Eng_Current_Num_Coded
            },
            MidPriorAttainers = new KS2PupilPerformanceBandings
            {
                Urn = urn,
                EstablishmentReadingScore = establishmentPerformance?.READPROG_MID_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentWritingScore = establishmentPerformance?.WRITPROG_MID_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentMathsScore = establishmentPerformance?.MATPROG_MID_Est_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityReadingScore = laPerformance?.READPROG_MID_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityWritingScore = laPerformance?.WRITPROG_MID_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityMathsScore = laPerformance?.MATPROG_MID_LA_Current_Num_Coded ?? CodedDouble.Empty,
                EnglandAverageReadingScore = englandPerformance?.READPROG_MID_Eng_Current_Num_Coded,
                EnglandAverageWritingScore = englandPerformance?.WRITPROG_MID_Eng_Current_Num_Coded,
                EnglandAverageMathsScore = englandPerformance?.MATPROG_MID_Eng_Current_Num_Coded
            },
            HighPriorAttainers = new KS2PupilPerformanceBandings
            {
                Urn = urn,
                EstablishmentReadingScore = establishmentPerformance?.READPROG_HIGH_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentWritingScore = establishmentPerformance?.WRITPROG_HIGH_Est_Current_Num_Coded ?? CodedDouble.Empty,
                EstablishmentMathsScore = establishmentPerformance?.MATPROG_HIGH_Est_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityReadingScore = laPerformance?.READPROG_HIGH_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityWritingScore = laPerformance?.WRITPROG_HIGH_LA_Current_Num_Coded ?? CodedDouble.Empty,
                LocalAuthorityMathsScore = laPerformance?.MATPROG_HIGH_LA_Current_Num_Coded ?? CodedDouble.Empty,
                EnglandAverageReadingScore = englandPerformance?.READPROG_HIGH_Eng_Current_Num_Coded,
                EnglandAverageWritingScore = englandPerformance?.WRITPROG_HIGH_Eng_Current_Num_Coded,
                EnglandAverageMathsScore = englandPerformance?.MATPROG_HIGH_Eng_Current_Num_Coded
            }
        };
    }

    /// <inheritdoc/>
    public async Task<KS2PupilPerformanceBandings> GetNonMobilePupilProgressAsync(string urn, CancellationToken ct = default)
    {
        var performance = await GetPerformanceAsync(urn, ct);

        if (performance is null)
        {
            return new KS2PupilPerformanceBandings { Urn = urn };
        }

        var (establishmentPerformance, laPerformance, englandPerformance) = performance.Value;

        return new KS2PupilPerformanceBandings
        {
            Urn = urn,
            EstablishmentReadingScore = establishmentPerformance?.READPROG_MOBN_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentWritingScore = establishmentPerformance?.WRITPROG_MOBN_Est_Current_Num_Coded ?? CodedDouble.Empty,
            EstablishmentMathsScore = establishmentPerformance?.MATPROG_MOBN_Est_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityReadingScore = laPerformance?.READPROG_MOBN_LA_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityWritingScore = laPerformance?.WRITPROG_MOBN_LA_Current_Num_Coded ?? CodedDouble.Empty,
            LocalAuthorityMathsScore = laPerformance?.MATPROG_MOBN_LA_Current_Num_Coded ?? CodedDouble.Empty,
            EnglandAverageReadingScore = englandPerformance?.READPROG_MOBN_Eng_Current_Num_Coded,
            EnglandAverageWritingScore = englandPerformance?.WRITPROG_MOBN_Eng_Current_Num_Coded,
            EnglandAverageMathsScore = englandPerformance?.MATPROG_MOBN_Eng_Current_Num_Coded
        };
    }

    private async Task<(KS2EstablishmentPerformance? Establishment, KS2LAPerformance? LocalAuthority, KS2EnglandPerformance? England)?> GetPerformanceAsync(string urn, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(urn);
        ct.ThrowIfCancellationRequested();

        var establishment = await establishmentService.GetEstablishmentMinimumAsync(urn, ct);

        if (string.IsNullOrWhiteSpace(establishment?.URN))
        {
            return null;
        }

        var ks2EstablishPerformanceTask = ks2PerformanceRepository.GetEstablishmentPerformanceAsync(urn, ct);
        var ks2LAPerformanceTask = ks2PerformanceRepository.GetLaPerformanceAsync(establishment.LAId, ct);
        var ks2EnglandPerformanceTask = ks2PerformanceRepository.GetEnglandPerformanceAsync(ct);

        await Task.WhenAll(ks2EstablishPerformanceTask, ks2LAPerformanceTask, ks2EnglandPerformanceTask);

        return (await ks2EstablishPerformanceTask, await ks2LAPerformanceTask, await ks2EnglandPerformanceTask);
    }
}
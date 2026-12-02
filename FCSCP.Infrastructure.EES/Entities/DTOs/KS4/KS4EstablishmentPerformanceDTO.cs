using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4Performance.v2_x;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4Performance.v2_x.KS4PerformanceEstablishment;

namespace FCSCP.Infrastructure.EES.Entities.DTOs.KS4
{
    [ExcludeFromCodeCoverage]
    public class KS4EstablishmentPerformanceDTO
    {
        private const string CurrentTimePeriod = EESYearConstants.Year202526;
        private const string PreviousTimePeriod = EESYearConstants.Year202425;
        private const string Previous2TimePeriod = EESYearConstants.Year202324;
 
        public string Id { get; set; } = string.Empty;

        [EESInput(
            Identifiers.AverageAttainment8Score,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
        )]
        public string? Attainment8_Tot_Est_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageAttainment8Score,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
        )]
        public string? Attainment8_Dis_Est_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageAttainment8Score,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
        )]
        public string? Attainment8_Dis_Est_Previous_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageAttainment8Score,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
        )]
        public string? Attainment8_Dis_Est_Previous2_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageAttainment8Score,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Girls
        )]
        public string? Attainment8_Grl_Est_Current_Num_Coded { get; set; }
        [EESInput(
            Identifiers.AverageAttainment8Score,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Boys
        )]
        public string? Attainment8_Boy_Est_Current_Num_Coded { get; set; }
        [EESInput(
            Identifiers.AverageAttainment8Score,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.KnownOrBelievedToBeOtherThanEnglish,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
        )]
        public string? Attainment8_EAL_Est_Current_Num_Coded { get; set; }
        [EESInput(
            Identifiers.AverageAttainment8Score,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.NonMobile,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
        )]
        public string? Attainment8_NMo_Est_Current_Num_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Boys
        )]
        public string? EngMaths49_Boy_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Girls
            )]
        public string? EngMaths49_Grl_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths49_Dis_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.KnownOrBelievedToBeOtherThanEnglish,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths49_EAL_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.NonMobile,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths49_NMo_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths49_Tot_Est_Current_Pct_Coded { get; set; }


        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Boys
            )]
        public string? EngMaths59_Boy_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Girls
            )]
        public string? EngMaths59_Grl_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths59_Dis_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.KnownOrBelievedToBeOtherThanEnglish,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths59_EAL_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.NonMobile,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths59_NMo_Est_Current_Pct_Coded { get; set; }
        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths59_Tot_Est_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Boys
            )]
        public string? EngMaths79_Boy_Est_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Girls
            )]
        public string? EngMaths79_Grl_Est_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths79_Dis_Est_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.KnownOrBelievedToBeOtherThanEnglish,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths79_EAL_Est_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.NonMobile,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths79_NMo_Est_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths79_Tot_Est_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.AverageAttainment8Score,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Attainment8_Tot_Est_Previous_Num_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths49_Tot_Est_Previous_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths59_Tot_Est_Previous_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths79_Tot_Est_Previous_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.AverageProgress8Score,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_Tot_Est_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageProgress8Score,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_Tot_Est_Previous_Num_Coded { get; set; }

        [EESInput(
            Identifiers.Progress8Lower95ConfidenceInterval,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_CI_Lower_Est_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.Progress8Lower95ConfidenceInterval,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_CI_Lower_Est_Previous_Num_Coded { get; set; }

        [EESInput(
            Identifiers.Progress8Upper95ConfidenceInterval,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_CI_Upper_Est_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.Progress8Upper95ConfidenceInterval,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_CI_Upper_Est_Previous_Num_Coded { get; set; }


        [EESInput(
            Identifiers.NumberOfPupilsIncludedInProgress8Measure,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_TotPup_Est_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.NumberOfPupilsIncludedInProgress8Measure,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_TotPup_Est_Previous_Num_Coded { get; set; }

        [EESInput(
            Identifiers.NumberOfPupilsAtTheEndOfKS4,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Pup_Tot_Est_Previous_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageAttainment8Score,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Attainment8_Tot_Est_Previous2_Num_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths49_Tot_Est_Previous2_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths59_Tot_Est_Previous2_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths79_Tot_Est_Previous2_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.NumberOfPupilsIncludedInProgress8Measure,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_Tot_Est_Previous2_Num_Coded { get; set; }

        [EESInput(
            Identifiers.Progress8Lower95ConfidenceInterval,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_CI_Lower_Est_Previous2_Num_Coded { get; set; }

        [EESInput(
            Identifiers.Progress8Upper95ConfidenceInterval,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_CI_Upper_Est_Previous2_Num_Coded { get; set; }

        [EESInput(
            Identifiers.NumberOfPupilsIncludedInProgress8Measure,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? Prog8_TotPup_Est_Previous2_Num_Coded { get; set; }

        [EESInput(
             Identifiers.PercentageOfPupilsAtTheEndOfKS4,
             Previous2TimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? Pup_Tot_Est_Previous2_Num_Coded { get; set; }

        [EESInput(
             Identifiers.PercentageOfPupilsAtTheEndOfKS4,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? Pup_Tot_Est_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.PercentageOfPupilsAchievingAnyPassesAtGCSEOrEquivalent,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? AnyQual_Tot_Est_Current_Pct_Coded { get; set; }

        [EESInput(
             Identifiers.PercentageOfPupilsEnteringBiologyChemistryAndPhysics,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? TripSci_Tot_Est_Current_Pct_Coded { get; set; }

        [EESInput(
             Identifiers.PercentageOfPupilsEnteringAForeignLanguage,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? More1FL_Tot_Est_Current_Pct_Coded { get; set; }

        [EESInput(
             Identifiers.AverageNumberOfGCSEEntries,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? ExamEntriesGSCE_Tot_Est_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.AverageNumberOfKS4Entries,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? ExamEntriesKS4_Tot_Est_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.TotalNumberOfGCSEEntries,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Disadvantaged,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? ExamEntriesGSCE_Dis_Est_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.TotalNumberOfKS4Entries,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Disadvantaged,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? ExamEntriesKS4_Dis_Est_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.NumberOfPupilsAtTheEndOfKS4,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Girls
             )]
        public string? Pup_Grl_Est_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.NumberOfPupilsAtTheEndOfKS4,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Boys
             )]
        public string? Pup_Boy_Est_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.NumberOfPupilsAtTheEndOfKS4,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.KnownOrBelievedToBeOtherThanEnglish,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? Pup_EAL_Est_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.NumberOfPupilsAtTheEndOfKS4,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.NonMobile,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? Pup_NMo_Est_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.NumberOfPupilsAtTheEndOfKS4,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Disadvantaged,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total
             )]
        public string? Pup_Dis_Est_Current_Num_Coded { get; set; }




        public string? GCSESubjectEnteredSum_Est_Current_Num_Coded { get; set; }
        public string? TechSubjectEnteredSum_Est_Current_Num_Coded { get; set; }
    }
}

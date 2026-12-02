using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4Performance.v2_x.KS4PerformanceLocalAuthorityNational;

namespace FCSCP.Infrastructure.EES.Entities.DTOs.KS4
{
    [ExcludeFromCodeCoverage]
    public class KS4EnglandPerformanceDTO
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
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
        )]
        public string? Attainment8_Tot_Eng_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.AverageAttainment8Score,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.NotKnownToBeDisadvantaged,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
             )]
        public string? Attainment8_NDi_Eng_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.AverageAttainment8Score,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Disadvantaged,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
             )]
        public string? Attainment8_Dis_Eng_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.AverageAttainment8Score,
             PreviousTimePeriod,
             Filters.DisadvantagedStatus.Disadvantaged,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
             )]
        public string? Attainment8_Dis_Eng_Previous_Num_Coded { get; set; }

        [EESInput(
             Identifiers.AverageAttainment8Score,
             Previous2TimePeriod,
             Filters.DisadvantagedStatus.Disadvantaged,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
             )]
        public string? Attainment8_Dis_Eng_Previous2_Num_Coded { get; set; }

        [EESInput(
             Identifiers.AverageAttainment8Score,
             PreviousTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
             )]
        public string? Attainment8_Tot_Eng_Previous_Num_Coded { get; set; }

        [EESInput(
             Identifiers.AverageAttainment8Score,
             Previous2TimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
             )]
        public string? Attainment8_Tot_Eng_Previous2_Num_Coded { get; set; }


        [EESInput(
             Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Total,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Boys,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
             )]
        public string? EngMaths49_Boy_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Girls,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths49_Grl_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths49_Dis_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.NotKnownToBeDisadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths49_NDi_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths49_Tot_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Boys,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths59_Boy_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Girls,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths59_Grl_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths59_Dis_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.NotKnownToBeDisadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths59_NDi_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths59_Tot_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Boys,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths79_Boy_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Girls,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths79_Grl_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total, 
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths79_Dis_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.NotKnownToBeDisadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths79_NDi_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths79_Tot_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths49_Tot_Eng_Previous_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total
            )]
        public string? EngMaths59_Tot_Eng_Previous_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            PreviousTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths79_Tot_Eng_Previous_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades4OrAboveInEnglishAndMathsGCSEs,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths49_Tot_Eng_Previous2_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades5OrAboveInEnglishAndMathsGCSEs,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths59_Tot_Eng_Previous2_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingGrades7OrAboveInEnglishAndMathsGCSEs,
            Previous2TimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? EngMaths79_Tot_Eng_Previous2_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.NumberOfPupilsAtTheEndOfKS4,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? Pup_Tot_Eng_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsAchievingAnyPassesAtGCSEOrEquivalent,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? AnyQual_Tot_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsEnteringBiologyChemistryAndPhysics,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? TripSci_Tot_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupilsEnteringMoreThanOneForeignLanguage,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? More1FL_Tot_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.AverageNumberOfGCSEEntriesWithDiscountingApplied,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? ExamEntriesGSCE_Tot_Eng_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageNumberOfKS4EntriesWithDiscountingApplied,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? ExamEntriesKS4_Tot_Eng_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageNumberOfGCSEEntriesWithDiscountingApplied,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? ExamEntriesGSCE_Dis_Eng_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageNumberOfKS4EntriesWithDiscountingApplied,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.Disadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? ExamEntriesKS4_Dis_Eng_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageNumberOfGCSEEntriesWithDiscountingApplied,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.NotKnownToBeDisadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? ExamEntriesGSCE_NDi_Eng_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.AverageNumberOfKS4EntriesWithDiscountingApplied,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.NotKnownToBeDisadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? ExamEntriesKS4_NDi_Eng_Current_Num_Coded { get; set; }

        [EESInput(
             Identifiers.NumberOfPupilsAtTheEndOfKS4,
             CurrentTimePeriod,
             Filters.DisadvantagedStatus.Disadvantaged,
             Filters.FirstLanguage.Total,
             Filters.MobilityStatus.Total,
             Filters.PriorAttainment.Total,
             Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
             )]
        public string? Pup_Dis_Eng_Current_Num_Coded { get; set; }

        [EESInput(
            Identifiers.NumberOfPupilsAtTheEndOfKS4,
            CurrentTimePeriod,
            Filters.DisadvantagedStatus.NotKnownToBeDisadvantaged,
            Filters.FirstLanguage.Total,
            Filters.MobilityStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.Sex.Total,
            Filters.Ethnicity.Total,
            Filters.FreeSchoolMealsStatus.Total,
            Filters.PriorAttainment.Total,
            Filters.SchoolAdmissionsPolicy.Total,
            Filters.SchoolReligiousCharacter.Total,
            Filters.SpecialEducationalNeedsPrimaryNeed.Total,
            Filters.SpecialEducationalNeedsProvision.Total,
            Filters.SpecialEducationalNeedsStatus.Total,
            Filters.YoungCarerIndicator.Total,
            Filters.KS2ScaledScoreGroup.Total
            )]
        public string? Pup_NDi_Eng_Current_Num_Coded { get; set; }
    }
}
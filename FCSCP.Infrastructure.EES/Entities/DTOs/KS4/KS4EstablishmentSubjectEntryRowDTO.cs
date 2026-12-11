using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using System.Diagnostics.CodeAnalysis;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4SubjectEntries.v2_x.KS4SubjectEntriesRecords;

namespace FCSCP.Infrastructure.EES.Entities.DTOs.KS4
{
    [ExcludeFromCodeCoverage]
    public sealed class KS4EstablishmentSubjectEntryDTO
    {
        public static readonly List<string> GCSESubjects = [
            Filters.Qualification.GCSE91FullCourse,
            Filters.Qualification.GCSE91FullCourseDoubleAward
            ];

        public static readonly List<string> VocationalSubjects = [
            Filters.Qualification.BTECTechnicalAwardL12BandCPD,
            Filters.Qualification.Level1Level2VocationalQualificationAnyAOAndGradeStructure,
            Filters.Qualification.OCRLevel12CambridgeNationalCertificate,
            Filters.Qualification.VRQLevel2
        ];

        // This should be added to the KS4 Perf request list, we're manually mapping this but it's part of the csv files as "qualification_type"
        public static readonly Dictionary<string, string> OtherSubjectLookup = new()
        {
            { Filters.Qualification.FreeStandingMathsQualLevel3, "FSMQ"},
            { Filters.Qualification.Grade6DramaMusicLitSpeech, "Grade 6 Performing Arts Graded Examination"},
            { Filters.Qualification.Grade6MusicOrDance, "Grade 6 Performing Arts Graded Examination"},
            { Filters.Qualification.Grade7DramaMusicLitSpeech, "Grade 7 Performing Arts Graded Examination"},
            { Filters.Qualification.Grade7MusicOrDance, "Grade 7 Performing Arts Graded Examination"},
            { Filters.Qualification.Grade8MusicOrDance, "Grade 8 Performing Arts Graded Examination"},
            { Filters.Qualification.GCEASLevel, "AS level"},
        };



        //Mapping to multiple rows is a little more complex then the other models, so we will handle it here instead using properties
        public static List<KS4EstablishmentSubjectEntryRowDTO> Map(string qualification, EESResponseModel responseModel, bool queryDictionary = false)
        {
            var mappedModel = responseModel.Results?
                .Where(x => x.Filters?.ContainsValue(Filters.Grade.TotalExamEntries) == true)
                .Select(x => new KS4EstablishmentSubjectEntryRowDTO
            {
                NumberAchieving = x.Values?[Identifiers.NumberOfEntriesAtGrade],
                Subject = (x.Filters is { } filters
                    && filters.TryGetValue(Filters.Subject.__ParentId, out var subjectId)
                    && DictionaryLookups.TryGetValue("subject_discount_group", out var subjectLookup)
                    && !string.IsNullOrWhiteSpace(subjectId)
                    && subjectLookup.TryGetValue(subjectId, out var subjectValue)
                        ? subjectValue
                    : (x.Filters is { } subjectFilters
                        && subjectFilters.TryGetValue(Filters.Subject.__ParentId, out var fallbackSubjectId)
                            ? (fallbackSubjectId ?? string.Empty)
                            : string.Empty)),
                QualificationType = queryDictionary == false ? qualification :
                    (x.Filters is { } qualificationFilters
                    && qualificationFilters.TryGetValue(Filters.Qualification.__ParentId, out var qualId)
                    && !string.IsNullOrWhiteSpace(qualId)
                    && OtherSubjectLookup.TryGetValue(qualId, out var qualValue)
                        ? qualValue
                    : (x.Filters is { } fallbackQualificationFilters
                        && fallbackQualificationFilters.TryGetValue(Filters.Qualification.__ParentId, out var fallbackQualId)
                            ? (fallbackQualId ?? string.Empty)
                            : string.Empty)),
                }).ToList()
                ?? [];
            return mappedModel;
        }

        public static List<KS4EstablishmentSubjectEntryRowDTO> MapGCSE(EESResponseModel responseModel)
        {
            return Map("GCSE", responseModel);
        }

        public static List<KS4EstablishmentSubjectEntryRowDTO> MapVocational(EESResponseModel responseModel)
        {
            return Map("Vocational", responseModel);
        }

        public static List<KS4EstablishmentSubjectEntryRowDTO> MapOther(EESResponseModel responseModel)
        {
            return Map("Other", responseModel, true);
        }
    }



    [ExcludeFromCodeCoverage]
    public sealed class KS4EstablishmentSubjectEntryRowDTO
    {
        private const string CurrentTimePeriod = EESYearConstants.Year202526;
        public string? Subject { get; set; }
        public string? QualificationType { get; set; }
        [EESInput(
            Identifiers.NumberOfEntriesAtGrade,
            CurrentTimePeriod,
            Filters.Grade.TotalExamEntries
        )]
        public string? NumberAchieving { get; set; }
    }
}

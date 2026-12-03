using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using GeoAPI.Geometries;
using System.Diagnostics.CodeAnalysis;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4SubjectEntries.v2_x.KS4SubjectEntriesRecords;

namespace FCSCP.Infrastructure.EES.Entities.DTOs.KS4
{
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



        //Mapping to multiple rows is a little more complex then the other models, so we will handle it here instead using properties
        public static List<KS4EstablishmentSubjectEntryRowDTO> Map(string qualification, EESResponseModel responseModel)
        {
            var mappedModel = responseModel.Results?
                .Where(x => x.Filters.ContainsValue(Filters.Grade.TotalExamEntries))
                .Select(x => new KS4EstablishmentSubjectEntryRowDTO
            {
                NumberAchieving = x.Values?[Identifiers.NumberOfEntriesAtGrade],
                Subject = x.Filters.TryGetValue(Filters.Subject.__ParentId, out var subjectId)
                    && DictionaryLookups.TryGetValue("subject_discount_group", out var subjectLookup)
                    && !string.IsNullOrWhiteSpace(subjectId)
                    && subjectLookup.TryGetValue(subjectId, out var subjectValue)
                        ? subjectValue
                    : (subjectId ?? string.Empty),
                QualificationType = qualification
                }).ToList();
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
            return Map("Other", responseModel);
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

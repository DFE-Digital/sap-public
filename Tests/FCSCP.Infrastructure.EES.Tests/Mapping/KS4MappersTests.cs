using FCSCP.Infrastructure.EES.Entities.DTOs;
using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Helpers;
using FCSCP.Infrastructure.EES.Mapping;
using SAPPub.Infrastructure.Mapping.ValueCodes;

namespace FCSCP.Infrastructure.EES.Tests.Mapping
{
    public class KS4MappersTests
    {
        [Fact]
        public void EstablishmentMapper_Map_MapsCoreValuesAndInformationRows()
        {
            var parser = CreateParser();
            var performance = new KS4EstablishmentPerformanceDTO
            {
                Attainment8_Tot_Est_Current_Num_Coded = "52.3",
                Attainment8_Tot_Est_Previous_Num_Coded = "z",
                EngMaths49_Boy_Est_Current_Pct_Coded = "61.1"
            };

            var information = new List<KS4EstablishmentInformationDTO>
            {
                new()
                {
                    LAESTAB = "2011001",
                    TimePeriod = "202526",
                    Prog8_Banding_Est_Current = "A",
                    PupEHCP_Tot_Est_Current_Pct_Coded = "2.4",
                    PupSEN_Tot_Est_Current_Pct_Coded = "z"
                },
                new()
                {
                    LAESTAB = "2011001",
                    TimePeriod = "202425",
                    Prog8_Banding_Est_Current = "B"
                },
                new()
                {
                    LAESTAB = "2011001",
                    TimePeriod = "202324",
                    Prog8_Banding_Est_Current = "C"
                }
            };

            var result = KS4EstablishmentPerformanceMapper.Map(parser, "100001", performance, information, "2011001");

            Assert.Equal("100001", result.Id);
            Assert.Equal(52.3, result.Attainment8_Tot_Est_Current_Num);
            Assert.Equal("Not applicable", result.Attainment8_Tot_Est_Previous_Num_Reason);
            Assert.Equal(61.1, result.EngMaths49_Boy_Est_Current_Pct);
            Assert.Equal("A", result.Prog8_Banding_Est_Current);
            Assert.Equal("B", result.Prog8_Banding_Est_Previous);
            Assert.Equal("C", result.Prog8_Banding_Est_Previous2);
            Assert.Equal(2.4, result.PupEHCP_Tot_Est_Current_Pct_Coded.Value);
            Assert.Equal("Not applicable", result.PupSEN_Tot_Est_Current_Pct_Coded.Reason);
        }

        [Fact]
        public void LAMapper_Map_MapsNumericAndReasonValues()
        {
            var parser = CreateParser();
            var performance = new KS4LAPerformanceDTO
            {
                Attainment8_Tot_LA_Current_Num_Coded = "49.9",
                Attainment8_Tot_LA_Previous_Num_Coded = "z",
                Attainment8_Tot_LA_Previous2_Num_Coded = "48.0",
                EngMaths49_Boy_LA_Current_Pct_Coded = "55.2",
                Prog8_Avg_LA_Previous_Num_Coded = "c",
                Prog8_Avg_LA_Previous2_Num_Coded = "0.11"
            };

            var result = KS4LAPerformanceMapper.Map(parser, performance);

            Assert.Equal(49.9, result.Attainment8_Tot_LA_Current_Num);
            Assert.Equal("Not applicable", result.Attainment8_Tot_LA_Previous_Num_Reason);
            Assert.Equal(55.2, result.EngMaths49_Boy_LA_Current_Pct);
            Assert.Equal(0.11, result.Prog8_Avg_LA_Previous2_Num);
            Assert.Equal("Redacted for confidentiality", result.Prog8_Avg_LA_Previous_Num_Reason);
        }

        [Fact]
        public void EnglandMapper_Map_MapsPerformanceSenAndBandingValues()
        {
            var parser = CreateParser();
            var performance = new KS4EnglandPerformanceDTO
            {
                Attainment8_Tot_Eng_Current_Num_Coded = "48.2",
                Attainment8_Tot_Eng_Previous_Num_Coded = "z",
                Attainment8_Tot_Eng_Previous2_Num_Coded = "47.1",
                EngMaths49_Boy_Eng_Current_Pct_Coded = "60.0"
            };

            var sen = new KS4EnglandInformationSENDTO
            {
                PupSEN_Tot_Eng_Current_Pct_Coded = "14.5",
                PupEHCP_Tot_Eng_Current_Pct_Coded = "z"
            };

            var bandings = new List<BandingInformation>
            {
                new()
                {
                    TimePeriod = "202425",
                    ProgressBanding = "Well Above Average",
                    Percentage = "10.5",
                    Description = "High"
                },
                new()
                {
                    TimePeriod = "202324",
                    ProgressBanding = "Well Below Average",
                    Percentage = "3.2",
                    Description = "Low"
                }
            };

            var result = KS4PerformanceMapper.Map(parser, bandings, performance, sen);

            Assert.Equal(48.2, result.Attainment8_Tot_Eng_Current_Num);
            Assert.Equal("Not applicable", result.Attainment8_Tot_Eng_Previous_Num_Reason);
            Assert.Equal(14.5, result.PupSEN_Tot_Eng_Current_Pct_Coded.Value);
            Assert.Equal("Not applicable", result.PupEHCP_Tot_Eng_Current_Pct_Coded.Reason);
            Assert.Equal(10.5, result.Prog8Band_Band1_Eng_Previous_Pct_Coded.Value);
            Assert.Equal("High", result.Prog8Band_Band1_Eng_Previous_Desc.Value);
            Assert.Equal("Low", result.Prog8Band_Band5_Eng_Previous2_Desc.Value);
        }

        private static CodedLightweightParser CreateParser()
        {
            return new CodedLightweightParser(new ReasonCodeLookup(new Dictionary<string, string>
            {
                ["z"] = "Not applicable",
                ["c"] = "Redacted for confidentiality"
            }));
        }
    }
}

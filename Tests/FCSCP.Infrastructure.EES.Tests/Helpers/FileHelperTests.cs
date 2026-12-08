using FCSCP.Infrastructure.EES.Entities.DTOs;
using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Helpers;
using Microsoft.Extensions.Logging.Abstractions;

namespace FCSCP.Infrastructure.EES.Tests.Helpers
{
    public class FileHelperTests : IDisposable
    {
        private readonly string _dataPath = Path.Combine(AppContext.BaseDirectory, "Data");
        private readonly List<string> _createdFiles = [];

        [Fact]
        public void Constructor_WhenLoggerNull_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new FileHelper(null!));
        }

        [Fact]
        public void GetFilePath_WhenFileDoesNotExist_ThrowsFileNotFoundException()
        {
            var sut = CreateSut();
            var fileName = $"missing_{Guid.NewGuid():N}.csv";

            Assert.Throws<FileNotFoundException>(() => sut.GetFilePath(fileName));
        }

        [Fact]
        public void ReadCSV_WithDefaultTypeName_ReadsKs4EstablishmentInformation()
        {
            EnsureDataDirectory();
            var fileName = $"{nameof(KS4EstablishmentInformationDTO)}.csv";
            var fullPath = Path.Combine(_dataPath, fileName);
            _createdFiles.Add(fullPath);

            File.WriteAllText(fullPath,
                "school_urn,time_period,school_laestab,progress8_banding,sen_no_ehcp_pupil_percent,sen_with_ehcp_pupil_percent\n" +
                "100001,2024/25,2011001,A,12.3,1.2\n");

            var sut = CreateSut();

            var result = sut.ReadCSV<KS4EstablishmentInformationDTO>().ToList();

            var row = Assert.Single(result);
            Assert.Equal("100001", row.Id);
            Assert.Equal("2024/25", row.TimePeriod);
            Assert.Equal("2011001", row.LAESTAB);
            Assert.Equal("A", row.Prog8_Banding_Est_Current);
            Assert.Equal("12.3", row.PupSEN_Tot_Est_Current_Pct_Coded);
            Assert.Equal("1.2", row.PupEHCP_Tot_Est_Current_Pct_Coded);
        }

        [Fact]
        public void ReadCSV_WithFileName_ReadsBandingInformation()
        {
            EnsureDataDirectory();
            var fileBaseName = $"BandingInformation_{Guid.NewGuid():N}";
            var fullPath = Path.Combine(_dataPath, $"{fileBaseName}.csv");
            _createdFiles.Add(fullPath);

            File.WriteAllText(fullPath,
                "time_period,progress_banding,percent_schools,banding_description\n" +
                "2024/25,A,20,Well above average\n");

            var sut = CreateSut();

            var result = sut.ReadCSV<BandingInformation>(fileBaseName).ToList();

            var row = Assert.Single(result);
            Assert.Equal("2024/25", row.TimePeriod);
            Assert.Equal("A", row.ProgressBanding);
            Assert.Equal("20", row.Percentage);
            Assert.Equal("Well above average", row.Description);
        }

        private FileHelper CreateSut() => new(NullLogger<FileHelper>.Instance);

        private void EnsureDataDirectory()
        {
            if (!Directory.Exists(_dataPath))
            {
                Directory.CreateDirectory(_dataPath);
            }
        }

        public void Dispose()
        {
            foreach (var file in _createdFiles.Where(File.Exists))
            {
                File.Delete(file);
            }
        }
    }
}

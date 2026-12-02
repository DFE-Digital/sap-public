using CsvHelper;
using FCSCP.Infrastructure.EES.Entities.DTOs;
using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Text;

namespace FCSCP.Infrastructure.EES.Helpers
{


    public class FileHelper : IFileHelper
    {
        private readonly string _filePath;
        private readonly ILogger<FileHelper> _logger;

        public FileHelper(ILogger<FileHelper> logger)
        {
            _logger = logger ?? throw new ArgumentNullException();
            var basePath = AppContext.BaseDirectory;
            _filePath = Path.Combine(basePath, "Data");
        }

        public string GetFilePath(string fileName)
        {
            var fullPath = Path.Combine(_filePath, fileName);
            if (!File.Exists(fullPath))
            {
                _logger.LogError("File not found: {FilePath}", fullPath);
                throw new FileNotFoundException($"File not found: {fullPath}");
            }
            return fullPath;
        }

        public IEnumerable<T> ReadCSV<T>()
        {
            var tName = typeof(T).Name;

            var fullFilePath = GetFilePath($"{tName}.csv");

            List<T> dataMaps;
            using (var reader = new StreamReader(fullFilePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                switch (typeof(T))
                {
                    case var t when t == typeof(KS4EstablishmentInformationDTO):
                        csv.Context.RegisterClassMap<KS4EstablishmentInformationDTOMapping>();
                        break;
                }

                dataMaps = [.. csv.GetRecords<T>()];
            }
            return dataMaps;
        }

        public IEnumerable<T> ReadCSV<T>(string fileName)
        {
            var fullFilePath = GetFilePath($"{fileName}.csv");

            List<T> dataMaps;
            using (var reader = new StreamReader(fullFilePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                switch (typeof(T))
                {
                    case var t when t == typeof(KS4EstablishmentInformationDTO):
                        csv.Context.RegisterClassMap<KS4EstablishmentInformationDTOMapping>();
                        break;
                    case var t when t == typeof(BandingInformation):
                        csv.Context.RegisterClassMap<BandingInformationMapping>();
                        break;
                }

                dataMaps = [.. csv.GetRecords<T>()];
            }
            return dataMaps;
        }
    }
}

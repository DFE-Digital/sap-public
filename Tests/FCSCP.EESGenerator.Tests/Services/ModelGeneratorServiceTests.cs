using System.Collections.Generic;
using System.IO;
using FCSCP.EESGenerator.Services;
using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities;
using FCSCP.Infrastructure.EES.Entities.EES;
using Xunit;

namespace FCSCP.EESGenerator.Tests.Services
{
    public class ModelGeneratorServiceTests
    {
        [Fact]
        public void GenerateModelFromMetadata_GeneratesExpectedFiltersAndIdentifiers()
        {
            var classRoot = $"TestRoot_{Guid.NewGuid():N}";
            var mapping = CreateMapping(classRoot, "GeneratedModel");
            var metadata = new EESMetadataModel
            {
                Filters =
                [
                    new EESMetadataFilter
                    {
                        Id = "schoolType",
                        Label = "School type",
                        Options =
                        [
                            new EESMetadataFilterOption { Id = "maintained", Label = "Maintained" },
                            new EESMetadataFilterOption { Id = "academy", Label = "Academy" },
                            new EESMetadataFilterOption { Id = "academy-2", Label = "Academy" },
                            new EESMetadataFilterOption { Id = "same-name", Label = "School type" },
                            new EESMetadataFilterOption { Id = null, Label = "SkipMe" }
                        ]
                    },
                    new EESMetadataFilter
                    {
                        Label = "School telephone number",
                        Options = [ new EESMetadataFilterOption { Id = "x", Label = "x" } ]
                    }
                ],
                Indicators =
                [
                    new EESMetadataIndicators { Id = "progress_8", Label = "Progress 8" },
                    new EESMetadataIndicators { Id = "progress_8_dup", Label = "Progress 8" },
                    new EESMetadataIndicators { Id = null, Label = "Skip indicator" }
                ]
            };

            try
            {
                ModelGeneratorService.GenerateModelFromMetadata(metadata, mapping);

                var generatedPath = GetGeneratedModelPath(mapping);
                var generatedText = File.ReadAllText(generatedPath);

                Assert.True(File.Exists(generatedPath));
                Assert.Contains("public static class SchoolType", generatedText);
                Assert.Contains("public const string __ParentId = \"schoolType\";", generatedText);
                Assert.Contains("public const string Maintained = \"maintained\";", generatedText);
                Assert.Contains("public const string Academy = \"academy\";", generatedText);
                Assert.Contains("public const string Academy_1 = \"academy-2\";", generatedText);
                Assert.Contains("public const string SchoolTypeValue = \"same-name\";", generatedText);
                Assert.DoesNotContain("SchoolTelephoneNumber", generatedText);

                Assert.Contains("public const string Progress8 = \"progress_8\";", generatedText);
                Assert.Contains("public const string Progress8_1 = \"progress_8_dup\";", generatedText);
            }
            finally
            {
                DeleteGeneratedRoot(classRoot);
            }
        }

        [Fact]
        public void GenerateModelFromMetadata_EscapesStringValuesInGeneratedConstants()
        {
            var classRoot = $"TestRoot_{Guid.NewGuid():N}";
            var mapping = CreateMapping(classRoot, "GeneratedEscapedModel");
            var metadata = new EESMetadataModel
            {
                Filters =
                [
                    new EESMetadataFilter
                    {
                        Label = "Path",
                        Options = [ new EESMetadataFilterOption { Id = "C:\\data\\\"file\"", Label = "Input" } ]
                    }
                ],
                Indicators = []
            };

            try
            {
                ModelGeneratorService.GenerateModelFromMetadata(metadata, mapping);

                var generatedPath = GetGeneratedModelPath(mapping);
                var generatedText = File.ReadAllText(generatedPath);

                Assert.Contains("public const string Input = \"C:\\\\data\\\\\\\"file\\\"\";", generatedText);
            }
            finally
            {
                DeleteGeneratedRoot(classRoot);
            }
        }

        private static EESMapping CreateMapping(string classRoot, string className)
        {
            return new EESMapping
            {
                EESMapId = EESMappingType.KS4PerformanceEstablishment,
                PublicationId = Guid.NewGuid(),
                Name = "Test mapping",
                CurrentMajorVersion = "2.*",
                AutoClassName = className,
                AutoClassRoot = classRoot,
                URL = "https://example.test",
                FilterIdType = "school"
            };
        }

        private static string GetGeneratedModelPath(EESMapping mapping)
        {
            var saveVersion = mapping.CurrentMajorVersion.Replace(".", "_").Replace("*", "x");
            return Path.Combine(ModelGeneratorService._outputPath, mapping.AutoClassRoot, $"v{saveVersion}", mapping.AutoClassName + ".cs");
        }

        private static void DeleteGeneratedRoot(string classRoot)
        {
            var rootPath = Path.Combine(ModelGeneratorService._outputPath, classRoot);
            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, recursive: true);
            }
        }
    }
}

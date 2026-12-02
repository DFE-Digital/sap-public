using FCSCP.EESGenerator.Helpers;
using FCSCP.EESGenerator.Interfaces;
using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using System;
using System.Collections.Generic;
using System.Text;

namespace FCSCP.EESGenerator.Services
{
    public class ModelGeneratorService : IModelGeneratorService
    {
        public static readonly string _outputPath = GetOutputPath();
        public static readonly string _namespaceName = "FCSCP.Infrastructure.EES.Entities.GeneratedModels";

        public static readonly string[] _ignoredFilters =
        [
            "AgeRange",
            "ClosedFlag",
            "ConverterAcademyName",
            "ConverterAcademyOpenDate",
            "ConverterAcademyOpenDate",
            "ConverterAcademyURN",
            "FullAddressOfTheSchool",
            "SchoolTelephoneNumber"

        ];

        public static void GenerateModelFromMetadata(
            EESMetadataModel metadata,
            EESMapping mapping)
        {
            var saveVersion = mapping.CurrentMajorVersion?.Replace(".", "_").Replace("*", "x");

            var sb = new StringBuilder();
            sb.AppendLine("namespace " + _namespaceName + "." + mapping.AutoClassRoot + ".v" + saveVersion);
            sb.AppendLine("{");
            sb.AppendLine("    public static class " + mapping.AutoClassName);
            sb.AppendLine("    {");
            sb.AppendLine("        public static class Filters");
            sb.AppendLine("        {");

            foreach (var filter in metadata.Filters ?? [])
            {
                var filterClassName = ModelGeneratorTransforms.ToValidIdentifier(filter.Label ?? filter.Column ?? filter.Id ?? "Filter");
                if (_ignoredFilters.Contains(filterClassName))
                {
                    continue;
                }
                var enclosingFilterTypeName = $"{filterClassName}";
                sb.AppendLine($"            public static class {enclosingFilterTypeName}");
                sb.AppendLine("            {");

                var usedOptionNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var option in filter.Options ?? [])
                {
                    if (string.IsNullOrWhiteSpace(option.Id) || string.IsNullOrWhiteSpace(option.Label))
                    {
                        continue;
                    }

                    var baseOptionName = ModelGeneratorTransforms.ToValidIdentifier(option.Label);
                    if (string.Equals(baseOptionName, enclosingFilterTypeName, StringComparison.OrdinalIgnoreCase))
                    {
                        baseOptionName += "Value";
                    }

                    var optionName = ModelGeneratorTransforms.GetUniqueName(baseOptionName, usedOptionNames);
                    sb.AppendLine($"                public const string {optionName} = \"{ModelGeneratorTransforms.EscapeString(option.Id)}\";");
                }

                sb.AppendLine("            }");
                sb.AppendLine();
            }

            sb.AppendLine("        }");
            sb.AppendLine();
            sb.AppendLine("        public static class Identifiers");
            sb.AppendLine("        {");

            var usedIdentifierNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var indicator in metadata.Indicators ?? [])
            {
                if (string.IsNullOrWhiteSpace(indicator.Id) || string.IsNullOrWhiteSpace(indicator.Label))
                {
                    continue;
                }

                var identifierName = ModelGeneratorTransforms.GetUniqueName(ModelGeneratorTransforms.ToValidIdentifier(indicator.Label), usedIdentifierNames);
                sb.AppendLine($"            public const string {identifierName} = \"{ModelGeneratorTransforms.EscapeString(indicator.Id)}\";");
            }

            sb.AppendLine("        }");
            sb.AppendLine("    }");
            sb.AppendLine("}");

            var pathCreate = Path.Combine(_outputPath, mapping.AutoClassRoot, $"v{saveVersion}");
            Directory.CreateDirectory(pathCreate);
            File.WriteAllText(Path.Combine(pathCreate, mapping.AutoClassName + ".cs"), sb.ToString());
        }

        private static string GetOutputPath()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null)
            {
                var hasGitRoot = Directory.Exists(Path.Combine(directory.FullName, ".git"));
                var hasSolution = directory.GetFiles("*.sln").Length > 0;
                if (hasGitRoot || hasSolution)
                {
                    return Path.Combine(directory.FullName, "Utilities", "FCSCP.EESGenerator", "_GeneratedModels");
                }

                directory = directory.Parent;
            }

            return Path.Combine(Environment.CurrentDirectory, "_GeneratedModels");
        }
    }
}

using FCSCP.Infrastructure.EES.Helpers;
using SAPPub.Core.ValueObjects;
using SAPPub.Infrastructure.Mapping.ValueCodes;

namespace FCSCP.Infrastructure.EES.Tests.Helpers
{
    public class CodedLightweightParserTests
    {
        [Fact]
        public void Constructor_WhenLookupNull_ThrowsArgumentNullException()
        {
            var exception = Assert.Throws<ArgumentNullException>(() => new CodedLightweightParser(null!));

            Assert.Equal("lookup", exception.ParamName);
        }

        [Fact]
        public void ParseDouble_WhenRawNullOrWhitespace_ReturnsEmptyCodedDouble()
        {
            var sut = CreateSut();

            var fromNull = sut.ParseDouble(null);
            var fromWhitespace = sut.ParseDouble("   ");

            Assert.Equal((double?)null, fromNull.Value);
            Assert.Equal(string.Empty, fromNull.Reason);
            Assert.Equal(string.Empty, fromNull.Raw);

            Assert.Equal((double?)null, fromWhitespace.Value);
            Assert.Equal(string.Empty, fromWhitespace.Reason);
            Assert.Equal(string.Empty, fromWhitespace.Raw);
        }

        [Fact]
        public void ParseDouble_WhenRawNumeric_ParsesNumericValueAndTrimsRaw()
        {
            var sut = CreateSut();

            var result = sut.ParseDouble(" 123.45 ");

            Assert.Equal(123.45, result.Value);
            Assert.Equal(string.Empty, result.Reason);
            Assert.Equal("123.45", result.Raw);
        }

        [Fact]
        public void ParseDouble_WhenRawMatchesReasonCode_ReturnsReason()
        {
            var sut = CreateSut();

            var result = sut.ParseDouble(" z ");

            Assert.Equal((double?)null, result.Value);
            Assert.Equal("Not applicable", result.Reason);
            Assert.Equal("z", result.Raw);
        }

        [Fact]
        public void ParseDouble_WhenRawUnknownCode_PreservesCodeAsReason()
        {
            var sut = CreateSut();

            var result = sut.ParseDouble(" unknown ");

            Assert.Equal((double?)null, result.Value);
            Assert.Equal("unknown", result.Reason);
            Assert.Equal("unknown", result.Raw);
        }

        [Fact]
        public void ParseString_WhenRawNullOrWhitespace_ReturnsEmptyCodedString()
        {
            var sut = CreateSut();

            var fromNull = sut.ParseString(null);
            var fromWhitespace = sut.ParseString("   ");

            Assert.Equal(CodedString.Empty, fromNull);
            Assert.Equal(CodedString.Empty, fromWhitespace);
        }

        [Fact]
        public void ParseString_WhenRawMatchesReasonCode_ReturnsReason()
        {
            var sut = CreateSut();

            var result = sut.ParseString(" z ");

            Assert.Null(result.Value);
            Assert.Equal("Not applicable", result.Reason);
            Assert.Equal("z", result.Raw);
        }

        [Fact]
        public void ParseString_WhenRawRegularText_ReturnsTrimmedValue()
        {
            var sut = CreateSut();

            var result = sut.ParseString(" hello world ");

            Assert.Equal("hello world", result.Value);
            Assert.Equal(string.Empty, result.Reason);
            Assert.Equal("hello world", result.Raw);
        }

        private static CodedLightweightParser CreateSut()
        {
            return new CodedLightweightParser(new ReasonCodeLookup(new Dictionary<string, string>
            {
                ["z"] = "Not applicable"
            }));
        }
    }
}

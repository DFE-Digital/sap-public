using Moq;
using SAPPub.Core.Entities;
using SAPPub.Core.Services;

namespace SAPPub.Core.Tests.Services.Overview;

public class SchoolLinksTests
{
    public SchoolLinksTests()
    {
    }

    //successor links
    [Fact]
    public async Task FindSuccessorLinks_None_ReturnsNull()
    {
        //setup
        IEnumerable<EstablishmentLinks> links = new List<EstablishmentLinks>();
        
        //test
        var result = new SchoolLinksService().FindSuccessorLinks(links);

        //assert
        Assert.Null(result);
    }

    [Fact]
    public async Task FindSuccessorLinks_Successor_ReturnsNull()
    {
        //setup
        IEnumerable<EstablishmentLinks> links = new List<EstablishmentLinks>()
        {
            new EstablishmentLinks
            {
                Urn = "123456",
                LinkUrn = "654321",
                LinkName = "Test School",
                LinkType = "Successor"
            }
        };

        //test
        var result = new SchoolLinksService().FindSuccessorLinks(links);

        //assert
        Assert.NotNull(result);
        Assert.True(result.Count == 1);
        Assert.Equal("654321", result[0].Urn);
        Assert.Equal("Test School", result[0].Name);
    }

    //predecessor links
    [Fact]
    public async Task FindPredecessorLinks_None_ReturnsNull()
    {
        //setup
        IEnumerable<EstablishmentLinks> links = new List<EstablishmentLinks>();

        //test
        var result = new SchoolLinksService().FindPredecessorLinks(links);

        //assert
        Assert.Null(result);
    }

    [Fact]
    public async Task FindPredecessorLinks_Predecessor_ReturnsNull()
    {
        //setup
        IEnumerable<EstablishmentLinks> links = new List<EstablishmentLinks>()
        {
            new EstablishmentLinks
            {
                Urn = "123456",
                LinkUrn = "654321",
                LinkName = "Test School",
                LinkType = "Predecessor"
            }
        };

        //test
        var result = new SchoolLinksService().FindPredecessorLinks(links);

        //assert
        Assert.NotNull(result);
        Assert.True(result.Count == 1);
        Assert.Equal("654321", result[0].Urn);
        Assert.Equal("Test School", result[0].Name);
    }
}

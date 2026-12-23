using Soenneker.Benzinga.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Benzinga.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class BenzingaOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IBenzingaOpenApiClientUtil _openapiclientutil;

    public BenzingaOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IBenzingaOpenApiClientUtil>(true);
    }

    [Test]
    public void Default()
    {

    }
}

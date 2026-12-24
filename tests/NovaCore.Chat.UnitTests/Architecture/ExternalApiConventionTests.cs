using System.Reflection;

using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

using Refit;

namespace NovaCore.Chat.UnitTests.Architecture;

public sealed class ExternalApiConventionTests
{
    private const string _root = "NovaCore.Chat.Infrastructure.ExternalApis";

    private static readonly Assembly _application = typeof(IChannelMessenger).Assembly;
    private static readonly Assembly _infrastructure = typeof(ZaloService).Assembly;

    private static readonly Type[] _infrastructureTypes = _infrastructure
        .GetTypes()
        .Where(t => !t.IsNested)
        .ToArray();

    [Fact]
    public void Refit_InterfacesLiveInAnApisFolderOfAPartner()
    {
        var broken = _infrastructureTypes
            .Where(t => t.IsInterface && UsesRefit(t))
            .Where(t => !IsPartnerApi(t))
            .Select(t => t.FullName)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void ApplicationAndDomain_DoNotReferenceRefit()
    {
        var assemblies = new[]
        {
            _application,
            typeof(NovaCore.Chat.Domain.Channels.ChannelAccount).Assembly,
        };

        var broken = assemblies
            .Where(a => a.GetReferencedAssemblies().Any(r => r.Name == "Refit"))
            .Select(a => a.GetName().Name)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void Interfaces_ThatAdaptersExposeLiveInApplication()
    {
        var broken = _infrastructureTypes
            .Where(t => t.IsInterface && !UsesRefit(t))
            .Where(t => t.Namespace?.StartsWith(_root) == true)
            .Select(t => t.FullName)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void ChannelAdapters_AreServicesOfOnePartnerFolderWithAPartnerInterface()
    {
        var adapters = _infrastructureTypes
            .Where(t => t.IsClass && !t.IsAbstract && typeof(IChannelMessenger).IsAssignableFrom(t))
            .ToArray();

        adapters.ShouldNotBeEmpty();
        var broken = adapters
            .Where(t => !IsPartnerService(t))
            .Select(t => t.FullName)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void ExternalApiTypes_DoNotBuildRequestsByHand()
    {
        var handTypes = new[]
        {
            typeof(HttpClient),
            typeof(IHttpClientFactory),
        };

        var broken = _infrastructureTypes
            .Where(t => t.Namespace?.StartsWith(_root) == true)
            .Where(t => t.GetConstructors().Any(c => c.GetParameters().Any(p => handTypes.Contains(p.ParameterType))))
            .Select(t => t.FullName)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    private static bool UsesRefit(Type type)
    {
        return type
            .GetMethods()
            .Any(m => m.GetCustomAttributes().Any(a => a is HttpMethodAttribute));
    }

    private static bool IsPartnerApi(Type type)
    {
        var parts = (type.Namespace ?? string.Empty).Split('.');

        return type.Namespace?.StartsWith(_root) == true
            && parts[^1] == "Apis";
    }

    private static bool IsPartnerService(Type type)
    {
        var partner = type.Name.Replace("Service", string.Empty);
        var inPartnerFolder = type.Namespace == $"{_root}.{partner}";
        var hasPartnerInterface = type
            .GetInterfaces()
            .Any(i => i.Assembly == _application && i.Name == $"I{type.Name}");

        return type.Name.EndsWith("Service")
            && inPartnerFolder
            && hasPartnerInterface;
    }
}

// -----------------------------------------------------------------------------
// Design.Domain - Domain Registration
// -----------------------------------------------------------------------------
// Registers the domain types that come from DI but are not factories.
// AddNeatooServices registers the generated factories; it does not register
// rules. Rule types are internal, so the domain assembly registers them.
//
// The second method registers the services the domain's CONSTRUCTORS take.
// A constructor's service is resolved wherever the object is built, which is
// both tiers, so the domain assembly registers those too and both
// compositions call it. A service only an operation takes is the server's
// (Design.Infrastructure), not this file's.
// -----------------------------------------------------------------------------

using Design.Domain.FactoryOperations;
using Design.Domain.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Design.Domain.DI;

#region skill-rules-di-registration
/// <summary>
/// Registration for the domain's DI-provided rules. Call on BOTH tiers, after
/// AddNeatooServices: an entity that takes a rule in its constructor is built
/// on the client too.
/// </summary>
public static class DomainRegistration
{
    public static IServiceCollection AddDesignDomainRules(this IServiceCollection services)
    {
        // Transient: each entity instance gets its own rule instance, because
        // a rule tracks execution state
        services.AddTransient<ICheckUsernameAvailabilityRule, CheckUsernameAvailabilityRule>();
        services.AddTransient<IUniqueCodeRule, UniqueCodeRule>();
        // A rule that takes an interface-factory domain service registers the
        // same way; the service itself is the proxy on the client (generated)
        // and the implementation on the server (registered there, not here).
        services.AddTransient<IShippingQuoteRule, ShippingQuoteRule>();
        return services;
    }
}
#endregion

/// <summary>
/// Registration for the services the domain's constructors take. Call on BOTH
/// tiers: a missing one fails when the object is built, and in Development
/// stops an ASP.NET Core host at startup, where the container is validated.
/// </summary>
public static class DomainSharedServicesRegistration
{
    public static IServiceCollection AddDesignDomainSharedServices(this IServiceCollection services)
    {
        // Singleton: it holds no state of any one entity
        services.AddSingleton<ISharedConfiguration, SharedConfiguration>();
        return services;
    }
}

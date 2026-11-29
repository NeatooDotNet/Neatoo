// -----------------------------------------------------------------------------
// Design.Tests - The Server Host Starts
// -----------------------------------------------------------------------------
// In Development an ASP.NET Core host validates its container when it is
// built: every registered type must be constructible from what is registered,
// and no singleton may hold a scoped service. A [Factory] type whose
// constructor takes a service nothing registers stops the host there, before
// the first request. The pair in DesignClientServer does not catch that: a
// bare BuildServiceProvider() validates nothing until a type is resolved.
//
// These tests build the host the way Program.cs does, in Development, and
// resolve the one demo whose constructor takes a [Service] on each tier.
// -----------------------------------------------------------------------------

using Design.Domain.FactoryOperations;
using Design.Server;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Design.Tests.CompositionTests;

[TestClass]
public class HostStartupTests
{
    [TestMethod]
    public async Task Server_BuiltInDevelopment_PassesContainerValidation()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = Environments.Development,
        });
        builder.Services.AddDesignServer();

        // Build() is where Development validation runs; it throws an
        // AggregateException naming every registration it cannot construct.
        await using var app = builder.Build();

        Assert.IsNotNull(app.Services.GetRequiredService<IServiceProviderIsService>());
    }

    [TestMethod]
    public void ConstructorService_OnTheServer_IsResolved()
    {
        var (server, client, _) = DesignClientServer.Scopes();
        using (client)
        using (server)
        {
            var factory = server.ServiceProvider.GetRequiredService<IServiceInjectionDemoFactory>();

            var demo = factory.Create();

            Assert.AreEqual(SharedConfiguration.DefaultNameValue, demo.Name);
        }
    }

    [TestMethod]
    public void ConstructorService_OnTheClient_IsResolved()
    {
        var (server, client, link) = DesignClientServer.Scopes();
        using (client)
        using (server)
        {
            var factory = client.ServiceProvider.GetRequiredService<IServiceInjectionDemoFactory>();

            // A local [Create]: the client builds the object, so the client's
            // container supplies the constructor's service.
            var demo = factory.Create();

            Assert.AreEqual(SharedConfiguration.DefaultNameValue, demo.Name);
            Assert.AreEqual(0, link.Calls, "a local [Create] does not cross to the server");
        }
    }
}

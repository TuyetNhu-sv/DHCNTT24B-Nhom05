using CafeHub.Application;
using CafeHub.Domain.Common;
using NetArchTest.Rules;
using Shouldly;

namespace CafeHub.WebApi.IntegrationTests.Architecture;

/// <summary>
/// Locks the dependency rules from AGENTS.md §4 so a future feature cannot quietly make
/// Domain depend on EF Core or Application depend on Infrastructure.
/// </summary>
public sealed class DependencyRuleTests
{
    private static readonly System.Reflection.Assembly DomainAssembly = typeof(Entity).Assembly;
    private static readonly System.Reflection.Assembly ApplicationAssembly = typeof(DependencyInjection).Assembly;
    private static readonly System.Reflection.Assembly InfrastructureAssembly =
        typeof(CafeHub.Infrastructure.DependencyInjection).Assembly;
    private static readonly System.Reflection.Assembly WebApiAssembly = typeof(Program).Assembly;

    [Fact]
    public void Domain_ShouldNotDependOnOuterLayersOrFrameworks()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "CafeHub.Application",
                "CafeHub.Infrastructure",
                "CafeHub.WebApi",
                "Microsoft.EntityFrameworkCore",
                "MediatR",
                "FluentValidation",
                "Microsoft.AspNetCore",
                "Npgsql")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailureMessage(result));
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructureWebApiOrEfCore()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "CafeHub.Infrastructure",
                "CafeHub.WebApi",
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore",
                "Npgsql")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailureMessage(result));
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnWebApi()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOnAny("CafeHub.WebApi", "Microsoft.AspNetCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailureMessage(result));
    }

    [Fact]
    public void WebApi_ShouldNotDependOnEfCoreDirectly()
    {
        var result = Types.InAssembly(WebApiAssembly)
            .ShouldNot()
            .HaveDependencyOnAny("Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailureMessage(result));
    }

    private static string FailureMessage(NetArchTest.Rules.TestResult result) =>
        result.FailingTypeNames is { Count: > 0 }
            ? $"Violating types: {string.Join(", ", result.FailingTypeNames)}"
            : "Dependency rule violated.";
}

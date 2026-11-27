using Microsoft.Extensions.DependencyInjection;
using SkyWebFramework.DependencyInjection;

namespace SkyWebFramework.DependencyInjection.Tests;

public interface ISampleSingleton { Guid Id { get; } }
public interface ISampleScoped { Guid Id { get; } }
public interface ISampleTransient { Guid Id { get; } }

[Singleton]
public class SampleSingleton : ISampleSingleton
{
    public Guid Id { get; } = Guid.NewGuid();
}

[Scoped]
public class SampleScoped : ISampleScoped
{
    public Guid Id { get; } = Guid.NewGuid();
}

[Transient]
public class SampleTransient : ISampleTransient
{
    public Guid Id { get; } = Guid.NewGuid();
}

public class UnitTest1
{
    [Fact]
    public void AddEasyServicesFromAssembly_RegistersAttributedLifetimes()
    {
        var services = new ServiceCollection();
        services.AddEasyServicesFromAssembly(typeof(UnitTest1).Assembly);

        using var provider = services.BuildServiceProvider();
        using var scope1 = provider.CreateScope();
        using var scope2 = provider.CreateScope();

        var s1 = scope1.ServiceProvider.GetRequiredService<ISampleSingleton>();
        var s2 = scope2.ServiceProvider.GetRequiredService<ISampleSingleton>();
        Assert.Equal(s1.Id, s2.Id);

        var sc1a = scope1.ServiceProvider.GetRequiredService<ISampleScoped>();
        var sc1b = scope1.ServiceProvider.GetRequiredService<ISampleScoped>();
        var sc2 = scope2.ServiceProvider.GetRequiredService<ISampleScoped>();
        Assert.Equal(sc1a.Id, sc1b.Id);
        Assert.NotEqual(sc1a.Id, sc2.Id);

        var t1 = scope1.ServiceProvider.GetRequiredService<ISampleTransient>();
        var t2 = scope1.ServiceProvider.GetRequiredService<ISampleTransient>();
        Assert.NotEqual(t1.Id, t2.Id);
    }
}

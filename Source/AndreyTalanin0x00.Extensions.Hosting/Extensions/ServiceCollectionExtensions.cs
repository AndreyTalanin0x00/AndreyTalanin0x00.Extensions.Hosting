using System;
using System.Reflection;

using AndreyTalanin0x00.Extensions.Hosting.Services;
using AndreyTalanin0x00.Extensions.Hosting.Services.Abstractions;

using Microsoft.Extensions.DependencyInjection;

// Disable the IDE0001 (Simplify name) notification to preserve explicit service types.
#pragma warning disable IDE0001

namespace AndreyTalanin0x00.Extensions.Hosting.Extensions;

/// <summary>
/// Provides a set of extension methods for the <see cref="IServiceCollection" /> <see langword="interface" />.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the startup assembly provider in the specified <see cref="IServiceCollection" /> collection.
    /// </summary>
    /// <typeparam name="TStartup">The <c>Startup</c> type.</typeparam>
    /// <param name="services">The <see cref="IServiceCollection" /> collection for adding service descriptors.</param>
    /// <returns>The same service collection so that multiple calls can be chained.</returns>
    public static IServiceCollection AddStartupAssemblyProvider<TStartup>(this IServiceCollection services)
        where TStartup : class, IStartupEx
    {
        Type startupType = typeof(TStartup);

        StartupAssemblyProvider startupAssemblyProvider = new(startupType);

        return services.AddStartupAssemblyProvider(startupAssemblyProvider);
    }

    /// <summary>
    /// Registers the startup assembly provider in the specified <see cref="IServiceCollection" /> collection and allows access to the singleton instance.
    /// </summary>
    /// <typeparam name="TStartup">The <c>Startup</c> type.</typeparam>
    /// <param name="services">The <see cref="IServiceCollection" /> collection for adding service descriptors.</param>
    /// <param name="startupAssemblyProvider">The <see cref="IStartupAssemblyProvider" /> startup assembly provider singleton instance.</param>
    /// <returns>The same service collection so that multiple calls can be chained.</returns>
    public static IServiceCollection AddStartupAssemblyProvider<TStartup>(this IServiceCollection services, out IStartupAssemblyProvider startupAssemblyProvider)
        where TStartup : class, IStartupEx
    {
        Type startupType = typeof(TStartup);

        startupAssemblyProvider = new StartupAssemblyProvider(startupType);

        return services.AddStartupAssemblyProvider(startupAssemblyProvider);
    }

    /// <summary>
    /// Registers the startup assembly provider in the specified <see cref="IServiceCollection" /> collection.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> collection for adding service descriptors.</param>
    /// <param name="startupType">The <c>Startup</c> type.</param>
    /// <returns>The same service collection so that multiple calls can be chained.</returns>
    public static IServiceCollection AddStartupAssemblyProvider(this IServiceCollection services, Type startupType)
    {
        StartupAssemblyProvider startupAssemblyProvider = new(startupType);

        return services.AddStartupAssemblyProvider(startupAssemblyProvider);
    }

    /// <summary>
    /// Registers the startup assembly provider in the specified <see cref="IServiceCollection" /> collection and allows access to the singleton instance.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> collection for adding service descriptors.</param>
    /// <param name="startupType">The <c>Startup</c> type.</param>
    /// <param name="startupAssemblyProvider">The <see cref="IStartupAssemblyProvider" /> startup assembly provider singleton instance.</param>
    /// <returns>The same service collection so that multiple calls can be chained.</returns>
    public static IServiceCollection AddStartupAssemblyProvider(this IServiceCollection services, Type startupType, out IStartupAssemblyProvider startupAssemblyProvider)
    {
        startupAssemblyProvider = new StartupAssemblyProvider(startupType);

        return services.AddStartupAssemblyProvider(startupAssemblyProvider);
    }

    /// <summary>
    /// Registers the startup assembly provider in the specified <see cref="IServiceCollection" /> collection.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> collection for adding service descriptors.</param>
    /// <param name="startupObject">The <c>Startup</c> object.</param>
    /// <returns>The same service collection so that multiple calls can be chained.</returns>
    public static IServiceCollection AddStartupAssemblyProvider(this IServiceCollection services, IStartupEx startupObject)
    {
        StartupAssemblyProvider startupAssemblyProvider = new(startupObject);

        return services.AddStartupAssemblyProvider(startupAssemblyProvider);
    }

    /// <summary>
    /// Registers the startup assembly provider in the specified <see cref="IServiceCollection" /> collection and allows access to the singleton instance.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> collection for adding service descriptors.</param>
    /// <param name="startupObject">The <c>Startup</c> object.</param>
    /// <param name="startupAssemblyProvider">The <see cref="IStartupAssemblyProvider" /> startup assembly provider singleton instance.</param>
    /// <returns>The same service collection so that multiple calls can be chained.</returns>
    public static IServiceCollection AddStartupAssemblyProvider(this IServiceCollection services, IStartupEx startupObject, out IStartupAssemblyProvider startupAssemblyProvider)
    {
        startupAssemblyProvider = new StartupAssemblyProvider(startupObject);

        return services.AddStartupAssemblyProvider(startupAssemblyProvider);
    }

    /// <summary>
    /// Registers the startup assembly provider in the specified <see cref="IServiceCollection" /> collection.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> collection for adding service descriptors.</param>
    /// <param name="startupAssembly">The startup assembly.</param>
    /// <returns>The same service collection so that multiple calls can be chained.</returns>
    public static IServiceCollection AddStartupAssemblyProvider(this IServiceCollection services, Assembly startupAssembly)
    {
        StartupAssemblyProvider startupAssemblyProvider = new(startupAssembly);

        return services.AddStartupAssemblyProvider(startupAssemblyProvider);
    }

    /// <summary>
    /// Registers the startup assembly provider in the specified <see cref="IServiceCollection" /> collection and allows access to the singleton instance.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> collection for adding service descriptors.</param>
    /// <param name="startupAssembly">The startup assembly.</param>
    /// <param name="startupAssemblyProvider">The <see cref="IStartupAssemblyProvider" /> startup assembly provider singleton instance.</param>
    /// <returns>The same service collection so that multiple calls can be chained.</returns>
    public static IServiceCollection AddStartupAssemblyProvider(this IServiceCollection services, Assembly startupAssembly, out IStartupAssemblyProvider startupAssemblyProvider)
    {
        startupAssemblyProvider = new StartupAssemblyProvider(startupAssembly);

        return services.AddStartupAssemblyProvider(startupAssemblyProvider);
    }

    private static IServiceCollection AddStartupAssemblyProvider(this IServiceCollection services, IStartupAssemblyProvider startupAssemblyProvider)
    {
        services.AddSingleton<IStartupAssemblyProvider>(serviceProvider => startupAssemblyProvider);

        return services;
    }
}

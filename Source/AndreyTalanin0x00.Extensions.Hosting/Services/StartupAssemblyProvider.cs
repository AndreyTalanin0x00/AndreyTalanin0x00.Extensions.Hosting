using System;
using System.Reflection;

using AndreyTalanin0x00.Extensions.Hosting.Services.Abstractions;

namespace AndreyTalanin0x00.Extensions.Hosting.Services;

/// <summary>
/// Represents the service that provides the assembly containing the <c>Startup</c> <see langword="class" />.
/// </summary>
public class StartupAssemblyProvider : IStartupAssemblyProvider
{
    private readonly Assembly m_startupAssembly;

    /// <summary>
    /// Initializes a new instance of the <see cref="StartupAssemblyProvider" /> type using the <c>Startup</c> type.
    /// </summary>
    /// <param name="startupAssemblyType">The <c>Startup</c> type.</param>
    public StartupAssemblyProvider(Type startupAssemblyType)
        : this(startupAssemblyType.Assembly)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StartupAssemblyProvider" /> type using the <c>Startup</c> instance.
    /// </summary>
    /// <param name="startupAssemblyObject">The <c>Startup</c> instance.</param>
    public StartupAssemblyProvider(IStartupEx startupAssemblyObject)
        : this(startupAssemblyObject.GetType())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StartupAssemblyProvider" /> type using the startup assembly.
    /// </summary>
    /// <param name="startupAssembly">The startup assembly.</param>
    public StartupAssemblyProvider(Assembly startupAssembly)
    {
        m_startupAssembly = startupAssembly;
    }

    /// <inheritdoc />
    public Assembly GetStartupAssembly()
    {
        return m_startupAssembly;
    }
}

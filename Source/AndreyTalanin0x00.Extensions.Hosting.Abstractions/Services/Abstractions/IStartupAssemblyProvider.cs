using System.Reflection;

namespace AndreyTalanin0x00.Extensions.Hosting.Services.Abstractions;

/// <summary>
/// Defines a service that provides the assembly containing the <c>Startup</c> <see langword="class" />.
/// </summary>
public interface IStartupAssemblyProvider
{
    /// <summary>
    /// Gets the assembly containing the <c>Startup</c> <see langword="class" />.
    /// </summary>
    /// <returns>The assembly containing the <c>Startup</c> <see langword="class" />.</returns>
    public Assembly GetStartupAssembly();
}

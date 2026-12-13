using System.IO;
using Microsoft.CodeAnalysis.Testing;

namespace Sample.Analyzers.Tests;

internal static class TestReferenceAssemblies
{
    internal static ReferenceAssemblies Net110 { get; } = new(
        targetFramework: "net11.0",
        referenceAssemblyPackage: new PackageIdentity("Microsoft.NETCore.App.Ref", "11.0.0"),
        referenceAssemblyPath: Path.Combine("ref", "net11.0"));
}
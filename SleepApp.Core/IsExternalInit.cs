// Polyfill required for 'init' setters on netstandard2.1
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

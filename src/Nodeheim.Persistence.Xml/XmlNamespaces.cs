namespace Nodeheim.Persistence;

internal static class XmlNamespaces
{
    // The namespace of all XML elements in a Nodeheim document.
    //
    // Format contract: The namespace is compared ordinally and never changes; the year denotes when it was defined,
    // not a version.
    internal const string Nodeheim = "https://schemas.nodeheim.net/2026/anthology";
}

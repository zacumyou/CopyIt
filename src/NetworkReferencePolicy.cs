namespace CopyIt
{
    internal static class NetworkReferencePolicy
    {
        // A connection can rebuild a road without permitting standalone removal
        // or replacement of existing non-network objects.
        internal static bool AllowsExistingEdit(bool isNetwork, bool deletes, bool modifiesOrReplaces)
            => !deletes && (isNetwork || !modifiesOrReplaces);
    }
}

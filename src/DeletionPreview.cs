namespace CopyIt
{
    internal static class DeletionPreview
    {
        internal static bool CanApply(int nativeDeletes, bool originalDeleted, bool blockingError)
            => nativeDeletes>0 && !originalDeleted && !blockingError;
    }
}

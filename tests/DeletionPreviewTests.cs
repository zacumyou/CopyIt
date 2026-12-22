using System;
using System.Collections.Generic;

namespace CopyIt;

internal static class DeletionPreviewTests
{
    internal static void Run()
    {
        // Simulate the original selection and the actual, native-generated deletion set.
        var cases = new[] {
            (selected: 1000, matching: 1000, related: 1, stale: false, expected: true),
            (selected: 1000, matching: 799, related: 250, stale: false, expected: true),
            (selected: 1, matching: 0, related: 4, stale: false, expected: true),
            (selected: 1000, matching: 1000, related: 50000, stale: false, expected: true),
            (selected: 1000, matching: 0, related: 0, stale: false, expected: false),
            (selected: 1000, matching: 1000, related: 1, stale: true, expected: false),
        };
        foreach(var test in cases)
        {
            var native = new HashSet<int>();
            for(int i=0;i<test.matching;i++)native.Add(i);
            for(int i=0;i<test.related;i++)native.Add(test.selected+i);
            if(DeletionPreview.CanApply(native.Count,test.stale,false)!=test.expected)
                throw new InvalidOperationException($"Deletion case failed: {test}");
        }
        if(DeletionPreview.CanApply(1000,false,true))
            throw new InvalidOperationException("Native blocking error ignored");
        Console.WriteLine("PASS: unrestricted native deletion preview, partial roots, related objects, large batches, empty and stale previews.");
    }
}

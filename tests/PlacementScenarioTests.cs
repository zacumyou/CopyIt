using System;
using System.Linq;

namespace CopyIt;

internal static class PlacementScenarioTests
{
    internal static void Run()
    {
        int scenarios = 0;
        void Expect(bool result, bool expected, string scenario)
        {
            scenarios++;
            if (result != expected)
                throw new InvalidOperationException(scenario);
        }

        foreach (var distance in new[]{0f, .009f, .01f, .03f, .049f, .05f, .051f, .5f, 5f, float.NaN, float.PositiveInfinity})
        foreach (var angle in new[]{0f, .5f, 1f, 2f, 4.9f, 5.1f, 30f, 180f, float.NaN})
        {
            float dot=(float)Math.Cos(angle * Math.PI / 360);
            Expect(float.IsFinite(PlacementMath.ObjectPreviewScore(distance*distance,dot)),
                distance <= .05f && angle < 5f,$"preview offset {distance} m and angle {angle} degrees");
        }
        Expect(PlacementMath.ObjectPreviewScore(0,1) < PlacementMath.ObjectPreviewScore(.0004f,1),true,"exact candidate wins");
        Expect(float.IsFinite(PlacementMath.ObjectPreviewScore(0,float.PositiveInfinity)),false,"invalid rotation is rejected");

        foreach (int length in new[]{3,4,5,6,8,16,32,64,128,512,1024})
        foreach (int direction in new[]{1,-1})
        foreach (int offset in new[]{0,1,length/2,length-1}.Distinct())
        {
            var ring=Enumerable.Range(0,length).Select(i=>(offset+direction*i+length)%length).ToArray();
            Expect(PlacementMath.SameSurfaceRing(length,(source,target)=>ring[target]==source),true,
                $"equivalent {length}-vertex ring at offset {offset}, direction {direction}");
            ring[length/2]=-1;
            Expect(PlacementMath.SameSurfaceRing(length,(source,target)=>ring[target]==source),false,
                $"ring with a mismatched vertex at length {length}");
        }
        Expect(PlacementMath.SameSurfaceRing(2,(i,j)=>true),false,"degenerate ring");
        int[] crossedOrder={0,2,1,3};
        Expect(PlacementMath.SameSurfaceRing(4,(i,j)=>i==crossedOrder[j]),false,"same vertices with different boundary");

        foreach (var modifies in new[]{false,true})
        foreach (var deletes in new[]{false,true})
        {
            Expect(NetworkReferencePolicy.AllowsExistingEdit(true,deletes,modifies),!deletes,
                "existing road and road-owned detail");
            Expect(NetworkReferencePolicy.AllowsExistingEdit(false,deletes,modifies),!deletes && !modifies,
                "independent building or prop");
        }

        Console.WriteLine($"PASS: {scenarios} offline placement scenarios (transforms, boundary order and existing edits).");
    }
}

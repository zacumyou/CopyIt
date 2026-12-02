using System;
using System.Collections.Generic;
using System.Diagnostics;
using CopyIt;

internal static class NetworkLoad
{
    internal static void Run()
    {
        const int count=1024;
        foreach(var scene in new[]{"spread","junction","stacked","shared midpoint"}){
            foreach(bool optimized in new[]{false,true}){
                var buckets=new PreviewBuckets<(int,int)>();
                var used=new HashSet<int>();
                var times=new double[25];
                int visits=0;
                for(int pass=-5;pass<times.Length;pass++){
                    var timer=Stopwatch.StartNew();
                    buckets.Reset(count);
                    used.Clear();
                    visits=0;
                    (double start,double end) Geometry(int i) => scene switch {
                        "spread" => (i*4+.999, i*4+2.999),
                        "junction" => (.999, i*4+2.999),
                        "shared midpoint" => (-i*4+.999,i*4+2.999),
                        _ => (.999,2.999)
                    };
                    double Coordinate(int i){
                        var (start,end)=Geometry(i);
                        return start;
                    }
                    for(int i=count-1;i>=0;i--)
                        buckets.Add(((int)Math.Floor(Coordinate(i)),optimized?(int)Math.Floor(Geometry(i).end):0),i);
                    for(int k=0;k<count;k++){
                        int target=scene=="stacked"?k:count-1-k;
                        double x=Coordinate(target)+.002;
                        bool found=false;
                        for(int cell=(int)Math.Floor(x-.01);!found&&cell<=(int)Math.Floor(x+.01);cell++){
                            double end=Geometry(target).end+.002;
                            for(int e=optimized?(int)Math.Floor(end-.01):0;!found&&e<=(optimized?(int)Math.Floor(end+.01):0);e++){
                            var key=(cell,e);
                            int previous=-1;
                            for(int i=buckets.First(key);i>=0;previous=i,i=buckets.Next(i)){
                                visits++;
                                if(used.Contains(i)||i!=target)continue;
                                if(optimized)buckets.Consume(key,previous,i);
                                used.Add(i);
                                found=true;
                                break;
                            }
                        }
                        }
                        if(!found)throw new Exception("Lost network candidate");
                    }
                    if(pass>=0)times[pass]=timer.Elapsed.TotalMilliseconds;
                }
                Array.Sort(times);
                Console.WriteLine($"{scene} optimized={optimized} visits={visits} median={times[12]:F3} ms");
            }
        }
    }
}

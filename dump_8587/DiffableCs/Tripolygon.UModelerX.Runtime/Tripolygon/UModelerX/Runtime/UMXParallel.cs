namespace Tripolygon.UModelerX.Runtime;

public static class UMXParallel
{

	internal static void ForEach(int fromInclusive, int toExclusive, Action<Tuple`2<Int32, Int32>, ParallelLoopState> body) { }

	internal static void ForEach(Partitioner<TSource> source, Action<TSource, ParallelLoopState> body) { }

	internal static OrderablePartitioner<Tuple`2<Int32, Int32>> GetPartitioner(int fromInclusive, int toExclusive) { }

}


namespace Utils.JobsUtility.ParallelWritersArrays;

public struct ParallelWriterArray2 : IParallelWritersArray<T>
{
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter0; //Field offset: 0x0
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter1; //Field offset: 0x0

	public ParallelWriterArray2`1(ParallelWriter<T> parallelWriter0, ParallelWriter<T> parallelWriter1) { }

	public override void AddNoResize(int id, T instance) { }

}


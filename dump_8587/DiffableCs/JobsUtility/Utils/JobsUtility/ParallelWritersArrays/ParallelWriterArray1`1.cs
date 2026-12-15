namespace Utils.JobsUtility.ParallelWritersArrays;

public struct ParallelWriterArray1 : IParallelWritersArray<T>
{
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter0; //Field offset: 0x0

	public ParallelWriterArray1`1(ParallelWriter<T> parallelWriter0) { }

	public override void AddNoResize(int id, T instance) { }

}


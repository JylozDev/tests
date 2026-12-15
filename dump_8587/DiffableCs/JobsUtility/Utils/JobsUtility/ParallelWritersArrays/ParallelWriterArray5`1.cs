namespace Utils.JobsUtility.ParallelWritersArrays;

public struct ParallelWriterArray5 : IParallelWritersArray<T>
{
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter0; //Field offset: 0x0
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter1; //Field offset: 0x0
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter2; //Field offset: 0x0
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter3; //Field offset: 0x0
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter4; //Field offset: 0x0

	public ParallelWriterArray5`1(ParallelWriter<T> parallelWriter0, ParallelWriter<T> parallelWriter1, ParallelWriter<T> parallelWriter2, ParallelWriter<T> parallelWriter3, ParallelWriter<T> parallelWriter4) { }

	public override void AddNoResize(int id, T instance) { }

}


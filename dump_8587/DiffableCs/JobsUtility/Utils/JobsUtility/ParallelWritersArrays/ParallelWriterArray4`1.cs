namespace Utils.JobsUtility.ParallelWritersArrays;

public struct ParallelWriterArray4 : IParallelWritersArray<T>
{
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter0; //Field offset: 0x0
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter1; //Field offset: 0x0
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter2; //Field offset: 0x0
	[WriteOnly]
	public ParallelWriter<T> ParallelWriter3; //Field offset: 0x0

	public ParallelWriterArray4`1(ParallelWriter<T> parallelWriter0, ParallelWriter<T> parallelWriter1, ParallelWriter<T> parallelWriter2, ParallelWriter<T> parallelWriter3) { }

	public override void AddNoResize(int id, T instance) { }

}


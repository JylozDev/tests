namespace Utils.MeshTransformationTool;

public class MeshTransformationTool
{
	private const int _capacity = 32; //Field offset: 0x0
	private const int _invalidIndex = -1; //Field offset: 0x0
	private readonly Queue<ValueTuple`2<Int32, JobType>> _sequentialJobsQueue; //Field offset: 0x10
	private readonly DelayedCutoutJobContainer[] _cutoutJobContainers; //Field offset: 0x18
	private readonly DelayedSimplifyJobContainer[] _simplifyJobContainers; //Field offset: 0x20
	private readonly CutoutHandler _cutoutHandler; //Field offset: 0x28
	private readonly SimplifyHandler _simplifyHandler; //Field offset: 0x30
	private Nullable<JobHandle> _currentSequentialJobHandle; //Field offset: 0x38
	private int _freeJobIndex; //Field offset: 0x50

	public MeshTransformationTool() { }

	private void CheckThatAnyJobWasFreedIfQueueIsFull(ref int freeJobIndex) { }

	public void Clear() { }

	public Task<MeshResult> Cutout(Mesh originalMesh, Obb[] obb, ExecutionOptions options, CancellationToken token) { }

	public Mesh CutoutImmediately(Mesh originalMesh, Obb[] obb) { }

	private Task<MeshResult> EnqueueSequentialCutout(Mesh originalMesh, Obb[] obb, CancellationToken cancellationToken) { }

	private Task<MeshResult> EnqueueSequentialSimplification(Mesh originalMesh, float quality, CancellationToken cancellationToken) { }

	private void IncrementFreeJobIndex(ref int freeJobIndex) { }

	public Task<MeshResult> Simplify(Mesh originalMesh, float quality, ExecutionOptions options, CancellationToken token) { }

	public Mesh SimplifyImmediately(Mesh originalMesh) { }

	public void Update() { }

}


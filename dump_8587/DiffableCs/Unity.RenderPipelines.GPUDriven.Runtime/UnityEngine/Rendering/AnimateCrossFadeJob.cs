namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
internal struct AnimateCrossFadeJob : IJobParallelFor
{
	public const int k_BatchSize = 512; //Field offset: 0x0
	public const byte k_MeshLODTransitionToLowerLODBit = 128; //Field offset: 0x0
	private const byte k_LODFadeOff = 255; //Field offset: 0x0
	private const float k_CrossfadeAnimationTimeS = 0,333; //Field offset: 0x0
	[ReadOnly]
	public float deltaTime; //Field offset: 0x0
	public UnsafeList<Byte> crossFadeArray; //Field offset: 0x8

	public override void Execute(int instanceIndex) { }

}


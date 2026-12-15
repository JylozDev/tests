namespace Utils.LightProbesManager;

public class LightProbesManagerDataCustomLightProbes
{
	private readonly Dictionary<CustomLightProbesGroup, Int32> _customLightProbesGroupToArrayId; //Field offset: 0x10
	private readonly Dictionary<Int32, CustomLightProbesGroup> _arrayIdToCustomLightProbesGroup; //Field offset: 0x18
	public UnsafeList<CustomLightProbesDataRuntime> CustomLightProbesDataRuntimes; //Field offset: 0x20
	public NativeParallelHashMap<Int32, LightProbeChange> LightProbeReceiverArrayIdToLightProbeChange; //Field offset: 0x38

	public bool CustomLightProbeGroupsExistOnScene
	{
		 get { } //Length: 74
	}

	public LightProbesManagerDataCustomLightProbes(int initialLightProbesReceiversCapacity) { }

	public void Dispose(JobHandle jobHandle) { }

	public void EnsureLightProbesReceiversCapacity(int requiredCapacity) { }

	public bool get_CustomLightProbeGroupsExistOnScene() { }

	public void Register(CustomLightProbesGroup lightProbesGroup, JobHandle jobHandle) { }

	public void Unregister(CustomLightProbesGroup lightProbesGroup, JobHandle jobHandle) { }

}


namespace Utils.LightProbesManager.CustomLightProbes;

[ExecuteAlways]
public class CustomLightProbesGroup : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private LightProbeGroup <LightProbeGroup>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CustomLightProbesData <CustomLightProbesData>k__BackingField; //Field offset: 0x28
	private float3 _lastPosition; //Field offset: 0x30

	public CustomLightProbesData CustomLightProbesData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LightProbeGroup LightProbeGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CustomLightProbesGroup() { }

	[CompilerGenerated]
	public CustomLightProbesData get_CustomLightProbesData() { }

	[CompilerGenerated]
	public LightProbeGroup get_LightProbeGroup() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void set_CustomLightProbesData(CustomLightProbesData value) { }

	[CompilerGenerated]
	public void set_LightProbeGroup(LightProbeGroup value) { }

	private void Update() { }

}


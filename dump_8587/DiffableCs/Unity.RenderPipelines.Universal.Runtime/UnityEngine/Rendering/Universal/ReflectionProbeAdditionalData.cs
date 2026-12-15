namespace UnityEngine.Rendering.Universal;

[RequireComponent(typeof(ReflectionProbe))]
public class ReflectionProbeAdditionalData : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private bool <RebakeOnSceneExport>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private float4x4 <BakeTimeTRS>k__BackingField; //Field offset: 0x24
	private ReflectionProbe _reflectionProbe; //Field offset: 0x68

	public float4x4 BakeTimeTRS
	{
		[CompilerGenerated]
		 get { } //Length: 35
		[CompilerGenerated]
		 set { } //Length: 32
	}

	public bool RebakeOnSceneExport
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private ReflectionProbe ReflectionProbe
	{
		private get { } //Length: 141
	}

	public ReflectionProbeAdditionalData() { }

	[CompilerGenerated]
	public float4x4 get_BakeTimeTRS() { }

	[CompilerGenerated]
	public bool get_RebakeOnSceneExport() { }

	private ReflectionProbe get_ReflectionProbe() { }

	[CompilerGenerated]
	public void set_BakeTimeTRS(float4x4 value) { }

	[CompilerGenerated]
	public void set_RebakeOnSceneExport(bool value) { }

}


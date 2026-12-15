namespace Utils.ReflectionProbes.ReflectionProbesCullingSystem;

[RequireComponent(typeof(ReflectionProbe))]
public class ReflectionProbeCullingView : MonoBehaviour
{
	[SerializeField]
	private ReflectionProbesCullingSettings _cullingSettings; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ReflectionProbe <ReflectionProbe>k__BackingField; //Field offset: 0x28
	private ReflectionProbesCullingController _cullingController; //Field offset: 0x30

	public private ReflectionProbe ReflectionProbe
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ReflectionProbeCullingView() { }

	[CompilerGenerated]
	public ReflectionProbe get_ReflectionProbe() { }

	public float GetDisableDistanceSq(ReflectionProbesCullingSettings defaultCullingSettings) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Reset() { }

	[CompilerGenerated]
	private void set_ReflectionProbe(ReflectionProbe value) { }

}


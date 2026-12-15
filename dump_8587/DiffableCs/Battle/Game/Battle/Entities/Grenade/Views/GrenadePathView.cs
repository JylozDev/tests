namespace Game.Battle.Entities.Grenade.Views;

public class GrenadePathView : MonoBehaviour
{
	public LineRenderer lineRenderer; //Field offset: 0x20
	public int iterations; //Field offset: 0x28
	[Range(0, 0.5)]
	public float easingWidth; //Field offset: 0x2C
	[Range(0, 1)]
	[SerializeField]
	private float easingIntensity; //Field offset: 0x30
	[CompilerGenerated]
	private float <IntensityStep>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private float <RangeStep>k__BackingField; //Field offset: 0x38

	public private float IntensityStep
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float RangeStep
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public GrenadePathView() { }

	[CompilerGenerated]
	public float get_IntensityStep() { }

	[CompilerGenerated]
	public float get_RangeStep() { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_IntensityStep(float value) { }

	[CompilerGenerated]
	private void set_RangeStep(float value) { }

}


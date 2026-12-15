namespace Game.Battle.TrafficLights;

[CreateAssetMenu(fileName = "TrafficLightViewDescriptions", menuName = "ScriptableObjects/TrafficLightViewDescriptions")]
public class TrafficLightViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	public static readonly int GlowValueName; //Field offset: 0x0
	public static readonly int UseBlinkName; //Field offset: 0x4
	[CompilerGenerated]
	[SerializeField]
	private int <GreenDuration>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private int <YellowDuration>k__BackingField; //Field offset: 0x1C
	[SerializeField]
	[Tooltip("Время которое будут одновременно гореть оба красных, мс ")]
	private int _intersectionRedDuration; //Field offset: 0x20
	[CompilerGenerated]
	private int <TotalLoop>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private int <OncomingDelta>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private TrafficLightSignalParameters _vehicle; //Field offset: 0x30
	[SerializeField]
	private TrafficLightSignalParameters _pedestrian; //Field offset: 0x38

	[Tooltip("Время зеленой фазы, мс ")]
	public private int GreenDuration
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int OncomingDelta
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int TotalLoop
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[Tooltip("Время желтой фазы, мс ")]
	public private int YellowDuration
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static TrafficLightViewDescriptions() { }

	public TrafficLightViewDescriptions() { }

	[CompilerGenerated]
	public int get_GreenDuration() { }

	[CompilerGenerated]
	public int get_OncomingDelta() { }

	[CompilerGenerated]
	public int get_TotalLoop() { }

	[CompilerGenerated]
	public int get_YellowDuration() { }

	public TrafficLightSignalParameters GetTrafficLightSignalParameters(TrafficLightType trafficLightType) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_GreenDuration(int value) { }

	[CompilerGenerated]
	private void set_OncomingDelta(int value) { }

	[CompilerGenerated]
	private void set_TotalLoop(int value) { }

	[CompilerGenerated]
	private void set_YellowDuration(int value) { }

}


namespace Game.Battle.Markers.Sound;

public class SoundMarkerRadiusDescription : ISerializationCallbackReceiver
{
	internal enum Radius : int
	{
		Inner = 0,
		Outer = 1,
	}

	[HideInInspector]
	[SerializeField]
	private string _name; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Radius <RadiusType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private int <MaxCount>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private float <RadiusOffset>k__BackingField; //Field offset: 0x20

	public private int MaxCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float RadiusOffset
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Radius RadiusType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SoundMarkerRadiusDescription() { }

	[CompilerGenerated]
	public int get_MaxCount() { }

	[CompilerGenerated]
	public float get_RadiusOffset() { }

	[CompilerGenerated]
	public Radius get_RadiusType() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_MaxCount(int value) { }

	[CompilerGenerated]
	private void set_RadiusOffset(float value) { }

	[CompilerGenerated]
	private void set_RadiusType(Radius value) { }

}


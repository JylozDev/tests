namespace Game.Battle.Markers.Sound;

public class SoundMarkerDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _name; //Field offset: 0x10
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private Marker <Marker>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Radius <Radius>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private bool <HasRotatableIcon>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private float <LifeTime>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	private float <FadeOutTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <AlwaysVisibleDistance>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private float <ShowDelay>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <RepeatWindow>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[SerializeField]
	private bool <HideWhenPlayerInVehicle>k__BackingField; //Field offset: 0x38

	public private float AlwaysVisibleDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float FadeOutTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool HasRotatableIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HideWhenPlayerInVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float LifeTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Marker Marker
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Radius Radius
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float RepeatWindow
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float ShowDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public SoundMarkerDescription() { }

	[CompilerGenerated]
	public float get_AlwaysVisibleDistance() { }

	[CompilerGenerated]
	public float get_FadeOutTime() { }

	[CompilerGenerated]
	public bool get_HasRotatableIcon() { }

	[CompilerGenerated]
	public bool get_HideWhenPlayerInVehicle() { }

	[CompilerGenerated]
	public float get_LifeTime() { }

	[CompilerGenerated]
	public Marker get_Marker() { }

	[CompilerGenerated]
	public Radius get_Radius() { }

	[CompilerGenerated]
	public float get_RepeatWindow() { }

	[CompilerGenerated]
	public float get_ShowDelay() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AlwaysVisibleDistance(float value) { }

	[CompilerGenerated]
	private void set_FadeOutTime(float value) { }

	[CompilerGenerated]
	private void set_HasRotatableIcon(bool value) { }

	[CompilerGenerated]
	private void set_HideWhenPlayerInVehicle(bool value) { }

	[CompilerGenerated]
	private void set_LifeTime(float value) { }

	[CompilerGenerated]
	private void set_Marker(Marker value) { }

	[CompilerGenerated]
	private void set_Radius(Radius value) { }

	[CompilerGenerated]
	private void set_RepeatWindow(float value) { }

	[CompilerGenerated]
	private void set_ShowDelay(float value) { }

}


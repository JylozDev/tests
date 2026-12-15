namespace Game.Battle.Markers.Markers3D;

public class Marker3DViewDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _title; //Field offset: 0x10
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private MapMarkerType <Marker>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private bool <CanCreate3DMarker>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private Sprite <Sprite>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <Color>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <MinScale>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <MaxScale>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[Range(0, 100)]
	[SerializeField]
	private float <MinScaleDistance>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Range(0, 100)]
	[SerializeField]
	private float <MaxScaleDistance>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private bool <HasDynamicPosition>k__BackingField; //Field offset: 0x40
	[Min(0)]
	[SerializeField]
	[Tooltip("Максимальная дистанция с которой видно маркер.")]
	private float _visibleDistance; //Field offset: 0x44
	[CompilerGenerated]
	private float <VisibleDistanceSqr>k__BackingField; //Field offset: 0x48

	public private bool CanCreate3DMarker
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PaletteColor Color
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool HasDynamicPosition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private MapMarkerType Marker
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float MaxScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MaxScaleDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinScaleDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Sprite Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float VisibleDistanceSqr
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public Marker3DViewDescription() { }

	[CompilerGenerated]
	public bool get_CanCreate3DMarker() { }

	[CompilerGenerated]
	public PaletteColor get_Color() { }

	[CompilerGenerated]
	public bool get_HasDynamicPosition() { }

	[CompilerGenerated]
	public MapMarkerType get_Marker() { }

	[CompilerGenerated]
	public float get_MaxScale() { }

	[CompilerGenerated]
	public float get_MaxScaleDistance() { }

	[CompilerGenerated]
	public float get_MinScale() { }

	[CompilerGenerated]
	public float get_MinScaleDistance() { }

	[CompilerGenerated]
	public Sprite get_Sprite() { }

	[CompilerGenerated]
	public float get_VisibleDistanceSqr() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CanCreate3DMarker(bool value) { }

	[CompilerGenerated]
	private void set_Color(PaletteColor value) { }

	[CompilerGenerated]
	private void set_HasDynamicPosition(bool value) { }

	[CompilerGenerated]
	private void set_Marker(MapMarkerType value) { }

	[CompilerGenerated]
	private void set_MaxScale(float value) { }

	[CompilerGenerated]
	private void set_MaxScaleDistance(float value) { }

	[CompilerGenerated]
	private void set_MinScale(float value) { }

	[CompilerGenerated]
	private void set_MinScaleDistance(float value) { }

	[CompilerGenerated]
	private void set_Sprite(Sprite value) { }

	[CompilerGenerated]
	private void set_VisibleDistanceSqr(float value) { }

}


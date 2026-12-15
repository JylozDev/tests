namespace Game.Battle.Map;

public class MapMarkerViewDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	public string id; //Field offset: 0x10
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private MapMarkerType <Marker>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Sprite <Sprite>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Sprite <CustomOnBorderSprite>k__BackingField; //Field offset: 0x28
	[SerializeField]
	public PaletteColor _color; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <KeyboardMouseScale>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <KeyboardMouseMinimapScale>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private float <TouchScale>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <TouchMinimapScale>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private bool <CanCreateStaticMapMarker>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private bool <CanCreateMapInfoMarker>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	[SerializeField]
	private bool <IsTurning>k__BackingField; //Field offset: 0x4A
	[CompilerGenerated]
	[SerializeField]
	private bool <IsFar>k__BackingField; //Field offset: 0x4B
	[CompilerGenerated]
	[SerializeField]
	private bool <IsFadeAlpha>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[SerializeField]
	private bool <IsFarInRange>k__BackingField; //Field offset: 0x4D
	[CompilerGenerated]
	[SerializeField]
	private bool <IsShowingHeightDiff>k__BackingField; //Field offset: 0x4E
	[CompilerGenerated]
	[SerializeField]
	private bool <UsesPulsingAnimation>k__BackingField; //Field offset: 0x4F
	[CompilerGenerated]
	[SerializeField]
	private MapZoomLevel <VisibilityLevel>k__BackingField; //Field offset: 0x50
	[Range(0, 100)]
	[SerializeField]
	public int priority; //Field offset: 0x54
	[CompilerGenerated]
	[SerializeField]
	private Text <Title>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Text <MapInfoDescription>k__BackingField; //Field offset: 0x60

	public private bool CanCreateMapInfoMarker
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool CanCreateStaticMapMarker
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Color Color
	{
		 get { } //Length: 51
	}

	[Tooltip("Добавляем иконку если для отображения на границе миникарты должно иметь отличный от оригинальной картинки pivot")]
	public private Sprite CustomOnBorderSprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsFadeAlpha
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsFar
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsFarInRange
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsShowingHeightDiff
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsTurning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float KeyboardMouseMinimapScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float KeyboardMouseScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Text MapInfoDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MapMarkerType Marker
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Sprite Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float TouchMinimapScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float TouchScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool UsesPulsingAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private MapZoomLevel VisibilityLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MapMarkerViewDescription() { }

	[CompilerGenerated]
	public bool get_CanCreateMapInfoMarker() { }

	[CompilerGenerated]
	public bool get_CanCreateStaticMapMarker() { }

	public Color get_Color() { }

	[CompilerGenerated]
	public Sprite get_CustomOnBorderSprite() { }

	[CompilerGenerated]
	public bool get_IsFadeAlpha() { }

	[CompilerGenerated]
	public bool get_IsFar() { }

	[CompilerGenerated]
	public bool get_IsFarInRange() { }

	[CompilerGenerated]
	public bool get_IsShowingHeightDiff() { }

	[CompilerGenerated]
	public bool get_IsTurning() { }

	[CompilerGenerated]
	public float get_KeyboardMouseMinimapScale() { }

	[CompilerGenerated]
	public float get_KeyboardMouseScale() { }

	[CompilerGenerated]
	public Text get_MapInfoDescription() { }

	[CompilerGenerated]
	public MapMarkerType get_Marker() { }

	[CompilerGenerated]
	public Sprite get_Sprite() { }

	[CompilerGenerated]
	public Text get_Title() { }

	[CompilerGenerated]
	public float get_TouchMinimapScale() { }

	[CompilerGenerated]
	public float get_TouchScale() { }

	[CompilerGenerated]
	public bool get_UsesPulsingAnimation() { }

	[CompilerGenerated]
	public MapZoomLevel get_VisibilityLevel() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CanCreateMapInfoMarker(bool value) { }

	[CompilerGenerated]
	private void set_CanCreateStaticMapMarker(bool value) { }

	[CompilerGenerated]
	private void set_CustomOnBorderSprite(Sprite value) { }

	[CompilerGenerated]
	private void set_IsFadeAlpha(bool value) { }

	[CompilerGenerated]
	private void set_IsFar(bool value) { }

	[CompilerGenerated]
	private void set_IsFarInRange(bool value) { }

	[CompilerGenerated]
	private void set_IsShowingHeightDiff(bool value) { }

	[CompilerGenerated]
	private void set_IsTurning(bool value) { }

	[CompilerGenerated]
	private void set_KeyboardMouseMinimapScale(float value) { }

	[CompilerGenerated]
	private void set_KeyboardMouseScale(float value) { }

	[CompilerGenerated]
	private void set_MapInfoDescription(Text value) { }

	[CompilerGenerated]
	private void set_Marker(MapMarkerType value) { }

	[CompilerGenerated]
	private void set_Sprite(Sprite value) { }

	[CompilerGenerated]
	private void set_Title(Text value) { }

	[CompilerGenerated]
	private void set_TouchMinimapScale(float value) { }

	[CompilerGenerated]
	private void set_TouchScale(float value) { }

	[CompilerGenerated]
	private void set_UsesPulsingAnimation(bool value) { }

	[CompilerGenerated]
	private void set_VisibilityLevel(MapZoomLevel value) { }

}


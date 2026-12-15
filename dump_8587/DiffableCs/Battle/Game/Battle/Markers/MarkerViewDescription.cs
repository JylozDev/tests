namespace Game.Battle.Markers;

public class MarkerViewDescription : ISerializationCallbackReceiver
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
	private MarkerPlacementPattern <PlacementPattern>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private MarkerPlacementBehaviour <PlacementBehaviour>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private Sprite <Sprite>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <Color>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <IconScale>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private bool <IsBackground>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <BackgroundColor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <BackgroundScale>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private bool <AlwaysShowArrow>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[SerializeField]
	private bool <AlwaysOnPlacementPattern>k__BackingField; //Field offset: 0x4D
	[CompilerGenerated]
	[SerializeField]
	private bool <VisibleInScreen>k__BackingField; //Field offset: 0x4E
	[CompilerGenerated]
	[SerializeField]
	private bool <VisibleOutScreen>k__BackingField; //Field offset: 0x4F
	[CompilerGenerated]
	[SerializeField]
	private bool <IsResolveCollisions>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private float <MinVisibleDistance>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[SerializeField]
	private float <MaxVisibleDistance>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private bool <ShowDistance>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private bool <ShowDistanceOutScreen>k__BackingField; //Field offset: 0x5D
	[CompilerGenerated]
	[SerializeField]
	private bool <PlayAnimationOnAppearance>k__BackingField; //Field offset: 0x5E
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <AppearanceAnimationBackgroundColor>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private float <FirstLookMarkerMinShowTimeInSeconds>k__BackingField; //Field offset: 0x68

	public private bool AlwaysOnPlacementPattern
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool AlwaysShowArrow
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PaletteColor AppearanceAnimationBackgroundColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaletteColor BackgroundColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float BackgroundScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private PaletteColor Color
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float FirstLookMarkerMinShowTimeInSeconds
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public bool HasCustomIcon
	{
		 get { } //Length: 77
	}

	public private float IconScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool IsBackground
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsResolveCollisions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Marker Marker
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float MaxVisibleDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinVisibleDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private MarkerPlacementBehaviour PlacementBehaviour
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private MarkerPlacementPattern PlacementPattern
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool PlayAnimationOnAppearance
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool ShowDistance
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool ShowDistanceOutScreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public private bool VisibleInScreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool VisibleOutScreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MarkerViewDescription() { }

	[CompilerGenerated]
	public bool get_AlwaysOnPlacementPattern() { }

	[CompilerGenerated]
	public bool get_AlwaysShowArrow() { }

	[CompilerGenerated]
	public PaletteColor get_AppearanceAnimationBackgroundColor() { }

	[CompilerGenerated]
	public PaletteColor get_BackgroundColor() { }

	[CompilerGenerated]
	public float get_BackgroundScale() { }

	[CompilerGenerated]
	public PaletteColor get_Color() { }

	[CompilerGenerated]
	public float get_FirstLookMarkerMinShowTimeInSeconds() { }

	public bool get_HasCustomIcon() { }

	[CompilerGenerated]
	public float get_IconScale() { }

	[CompilerGenerated]
	public bool get_IsBackground() { }

	[CompilerGenerated]
	public bool get_IsResolveCollisions() { }

	[CompilerGenerated]
	public Marker get_Marker() { }

	[CompilerGenerated]
	public float get_MaxVisibleDistance() { }

	[CompilerGenerated]
	public float get_MinVisibleDistance() { }

	[CompilerGenerated]
	public MarkerPlacementBehaviour get_PlacementBehaviour() { }

	[CompilerGenerated]
	public MarkerPlacementPattern get_PlacementPattern() { }

	[CompilerGenerated]
	public bool get_PlayAnimationOnAppearance() { }

	[CompilerGenerated]
	public bool get_ShowDistance() { }

	[CompilerGenerated]
	public bool get_ShowDistanceOutScreen() { }

	[CompilerGenerated]
	public Sprite get_Sprite() { }

	[CompilerGenerated]
	public bool get_VisibleInScreen() { }

	[CompilerGenerated]
	public bool get_VisibleOutScreen() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AlwaysOnPlacementPattern(bool value) { }

	[CompilerGenerated]
	private void set_AlwaysShowArrow(bool value) { }

	[CompilerGenerated]
	private void set_AppearanceAnimationBackgroundColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_BackgroundColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_BackgroundScale(float value) { }

	[CompilerGenerated]
	private void set_Color(PaletteColor value) { }

	[CompilerGenerated]
	private void set_FirstLookMarkerMinShowTimeInSeconds(float value) { }

	[CompilerGenerated]
	private void set_IconScale(float value) { }

	[CompilerGenerated]
	private void set_IsBackground(bool value) { }

	[CompilerGenerated]
	private void set_IsResolveCollisions(bool value) { }

	[CompilerGenerated]
	private void set_Marker(Marker value) { }

	[CompilerGenerated]
	private void set_MaxVisibleDistance(float value) { }

	[CompilerGenerated]
	private void set_MinVisibleDistance(float value) { }

	[CompilerGenerated]
	private void set_PlacementBehaviour(MarkerPlacementBehaviour value) { }

	[CompilerGenerated]
	private void set_PlacementPattern(MarkerPlacementPattern value) { }

	[CompilerGenerated]
	private void set_PlayAnimationOnAppearance(bool value) { }

	[CompilerGenerated]
	private void set_ShowDistance(bool value) { }

	[CompilerGenerated]
	private void set_ShowDistanceOutScreen(bool value) { }

	[CompilerGenerated]
	private void set_Sprite(Sprite value) { }

	[CompilerGenerated]
	private void set_VisibleInScreen(bool value) { }

	[CompilerGenerated]
	private void set_VisibleOutScreen(bool value) { }

}


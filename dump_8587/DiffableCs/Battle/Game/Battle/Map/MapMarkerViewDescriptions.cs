namespace Game.Battle.Map;

[DefaultMember("Item")]
public class MapMarkerViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private float <KeyboardMouseIconScaleOnBorder>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <TouchIconScaleOnBorder>k__BackingField; //Field offset: 0x1C
	[SerializeField]
	private List<MapMarkerViewDescription> _markers; //Field offset: 0x20
	private readonly Dictionary<MapMarkerType, MapMarkerViewDescription> _dictionary; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <VisibleRange>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <ShowHeightDiffRange>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[SerializeField]
	private float <HeightDiffTolerance>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <MinZoomMarkersScaleMultiplier>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private float <MaxZoomMarkersScaleMultiplier>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private PaletteColor _clanColor; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Map selected border parameters")]
	[SerializeField]
	private Sprite <SelectedBorderSprite>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private float <KeyboardMouseScale>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private float <KeyboardMouseMinimapScale>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private float <TouchScale>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private float <TouchMinimapScale>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[Header("Map district name parameters")]
	[SerializeField]
	private float <KeyboardDistrictNameScale>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private float <KeyboardMinimapDistrictNameScale>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[SerializeField]
	private float <TouchDistrictNameScale>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private float <TouchMinimapDistrictNameScale>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[Range(0, 100)]
	[SerializeField]
	private int <DistrictNamePriority>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Header("Visibility parameters")]
	[Range(0, 1)]
	[SerializeField]
	private float <SecondZoomLevel>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <ThirdZoomLevel>k__BackingField; //Field offset: 0x80
	[SerializeField]
	public int MarkerSizeX; //Field offset: 0x84
	[SerializeField]
	public int MarkerSizeY; //Field offset: 0x88

	public Color ClanColor
	{
		 get { } //Length: 51
	}

	public private int DistrictNamePriority
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float HeightDiffTolerance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public MapMarkerViewDescription Item
	{
		 get { } //Length: 81
	}

	public private float KeyboardDistrictNameScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float KeyboardMinimapDistrictNameScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public float KeyboardMouseIconScaleOnBorder
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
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

	public private float MaxZoomMarkersScaleMultiplier
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinZoomMarkersScaleMultiplier
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SecondZoomLevel
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Sprite SelectedBorderSprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float ShowHeightDiffRange
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float ThirdZoomLevel
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float TouchDistrictNameScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public float TouchIconScaleOnBorder
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public private float TouchMinimapDistrictNameScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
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

	public private float VisibleRange
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public MapMarkerViewDescriptions() { }

	public Color get_ClanColor() { }

	[CompilerGenerated]
	public int get_DistrictNamePriority() { }

	[CompilerGenerated]
	public float get_HeightDiffTolerance() { }

	public MapMarkerViewDescription get_Item(MapMarkerType id) { }

	[CompilerGenerated]
	public float get_KeyboardDistrictNameScale() { }

	[CompilerGenerated]
	public float get_KeyboardMinimapDistrictNameScale() { }

	[CompilerGenerated]
	public float get_KeyboardMouseIconScaleOnBorder() { }

	[CompilerGenerated]
	public float get_KeyboardMouseMinimapScale() { }

	[CompilerGenerated]
	public float get_KeyboardMouseScale() { }

	[CompilerGenerated]
	public float get_MaxZoomMarkersScaleMultiplier() { }

	[CompilerGenerated]
	public float get_MinZoomMarkersScaleMultiplier() { }

	[CompilerGenerated]
	public float get_SecondZoomLevel() { }

	[CompilerGenerated]
	public Sprite get_SelectedBorderSprite() { }

	[CompilerGenerated]
	public float get_ShowHeightDiffRange() { }

	[CompilerGenerated]
	public float get_ThirdZoomLevel() { }

	[CompilerGenerated]
	public float get_TouchDistrictNameScale() { }

	[CompilerGenerated]
	public float get_TouchIconScaleOnBorder() { }

	[CompilerGenerated]
	public float get_TouchMinimapDistrictNameScale() { }

	[CompilerGenerated]
	public float get_TouchMinimapScale() { }

	[CompilerGenerated]
	public float get_TouchScale() { }

	[CompilerGenerated]
	public float get_VisibleRange() { }

	public ValueTuple<Single, Single, Single> GetScales(DeviceId deviceId) { }

	[CompilerGenerated]
	private void set_DistrictNamePriority(int value) { }

	[CompilerGenerated]
	private void set_HeightDiffTolerance(float value) { }

	[CompilerGenerated]
	private void set_KeyboardDistrictNameScale(float value) { }

	[CompilerGenerated]
	private void set_KeyboardMinimapDistrictNameScale(float value) { }

	[CompilerGenerated]
	public void set_KeyboardMouseIconScaleOnBorder(float value) { }

	[CompilerGenerated]
	private void set_KeyboardMouseMinimapScale(float value) { }

	[CompilerGenerated]
	private void set_KeyboardMouseScale(float value) { }

	[CompilerGenerated]
	private void set_MaxZoomMarkersScaleMultiplier(float value) { }

	[CompilerGenerated]
	private void set_MinZoomMarkersScaleMultiplier(float value) { }

	[CompilerGenerated]
	private void set_SecondZoomLevel(float value) { }

	[CompilerGenerated]
	private void set_SelectedBorderSprite(Sprite value) { }

	[CompilerGenerated]
	private void set_ShowHeightDiffRange(float value) { }

	[CompilerGenerated]
	private void set_ThirdZoomLevel(float value) { }

	[CompilerGenerated]
	private void set_TouchDistrictNameScale(float value) { }

	[CompilerGenerated]
	public void set_TouchIconScaleOnBorder(float value) { }

	[CompilerGenerated]
	private void set_TouchMinimapDistrictNameScale(float value) { }

	[CompilerGenerated]
	private void set_TouchMinimapScale(float value) { }

	[CompilerGenerated]
	private void set_TouchScale(float value) { }

	[CompilerGenerated]
	private void set_VisibleRange(float value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}


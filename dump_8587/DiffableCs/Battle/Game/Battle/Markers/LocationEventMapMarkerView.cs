namespace Game.Battle.Markers;

public class LocationEventMapMarkerView : MapMarkerView
{
	private enum IconType : int
	{
		CargoDeliveryTake = 0,
		CargoDeliveryPut = 1,
		TakeCargo = 2,
		UnlockContainer = 3,
		CargoDeliveryTakePreparing = 4,
		CargoDeliveryPutPreparing = 5,
		TakeCargoPreparing = 6,
		UnlockContainerPreparing = 7,
	}

	private static MaterialPropertyBlock _materialPropertyBlock; //Field offset: 0x0
	private static readonly int _currentSpriteRectProperty; //Field offset: 0x8
	private static readonly int _filledAngleProperty; //Field offset: 0xC
	[CompilerGenerated]
	[SerializeField]
	private SpriteRenderer[] <MiniMapRenderers>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private SpriteRenderer[] <MiniMapPreparingRenderers>k__BackingField; //Field offset: 0x78
	[SerializeField]
	private StateGroup _preparingState; //Field offset: 0x80
	[SerializeField]
	private SpriteRenderer _filledImage; //Field offset: 0x88
	[SerializeField]
	private StateSpriteRenderer _stateIcon; //Field offset: 0x90
	private bool _isPreparing; //Field offset: 0x98
	private bool _isFilledSpriteInit; //Field offset: 0x99

	public private SpriteRenderer[] MiniMapPreparingRenderers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SpriteRenderer[] MiniMapRenderers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static LocationEventMapMarkerView() { }

	public LocationEventMapMarkerView() { }

	[CompilerGenerated]
	public SpriteRenderer[] get_MiniMapPreparingRenderers() { }

	[CompilerGenerated]
	public SpriteRenderer[] get_MiniMapRenderers() { }

	private void InitFilledSpriteRender() { }

	[CompilerGenerated]
	private void set_MiniMapPreparingRenderers(SpriteRenderer[] value) { }

	[CompilerGenerated]
	private void set_MiniMapRenderers(SpriteRenderer[] value) { }

	public void SetIcon(MapMarkerType markerType, bool isCargoAtPosition) { }

	public void SetPreparingState(bool isPreparing) { }

	public void UpdateTimer(float fillAmount) { }

}


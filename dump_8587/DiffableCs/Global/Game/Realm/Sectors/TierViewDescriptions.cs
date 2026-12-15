namespace Game.Realm.Sectors;

public class TierViewDescriptions : ViewDescriptions<TierDescription, TierViewDescription>
{
	[Header("НАСТРОЙКИ ЦВЕТА")]
	[Header("Цвета ячейки")]
	[SerializeField]
	private PaletteColor _defaultCellColor; //Field offset: 0x28
	[SerializeField]
	private PaletteColor _buildingCellColor; //Field offset: 0x30
	[SerializeField]
	private PaletteColor _ownedCellColor; //Field offset: 0x38
	[SerializeField]
	private PaletteColor _playerOwnedCellColor; //Field offset: 0x40
	[SerializeField]
	private PaletteColor _sectorCenterCellColor; //Field offset: 0x48
	[SerializeField]
	private PaletteColor _locationCellColor; //Field offset: 0x50
	[SerializeField]
	private PaletteColor _hoverLocationCellColor; //Field offset: 0x58
	[SerializeField]
	private PaletteColor _burningCellColor; //Field offset: 0x60
	[SerializeField]
	private PaletteColor _burnedCellColor; //Field offset: 0x68
	[Header("Цвета аутлайна")]
	[SerializeField]
	private PaletteColor _defaultOutlineColor; //Field offset: 0x70
	[SerializeField]
	private PaletteColor _ownedOutlineColor; //Field offset: 0x78
	[SerializeField]
	private PaletteColor _sectorCenterOutlineColor; //Field offset: 0x80
	[SerializeField]
	private PaletteColor _hoverOutlineColor; //Field offset: 0x88
	[SerializeField]
	private PaletteColor _cameraHoverOutlineColor; //Field offset: 0x90
	[SerializeField]
	private PaletteColor _selectedOutlineColor; //Field offset: 0x98
	[SerializeField]
	private PaletteColor _hoverBuildingOutlineColor; //Field offset: 0xA0
	[SerializeField]
	private PaletteColor _selectedBuildingOutlineColor; //Field offset: 0xA8
	[SerializeField]
	private PaletteColor _burnOutlineColor; //Field offset: 0xB0
	[Header("Цвета ребер")]
	[SerializeField]
	private PaletteColor _defaultEdgesColor; //Field offset: 0xB8
	[CompilerGenerated]
	[Header("НАСТРОЙКИ ПРИ ОТДАЛЕНИИ КАМЕРЫ\nИспользует нормализованные значения [0, 1], где 1 - максимальное отдоление")]
	[Header("Аутлайн")]
	[SerializeField]
	[Space]
	private AnimationCurve <OutlineSize>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <BurnOutlineSize>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[Header("Ячейка")]
	[SerializeField]
	[Space]
	private AnimationCurve <CellColorAlphaMultiplier>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <EdgeSize>k__BackingField; //Field offset: 0xD8
	[Header("Ячейка")]
	[SerializeField]
	[Space]
	private AssetReference _defaultPopulationMaterial; //Field offset: 0xE0
	[SerializeField]
	private AssetReference _selfPopulationMaterial; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <DetailAlphaAnimation>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Material> <DefaultPopulationMaterial>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Material> <SelfPopulationMaterial>k__BackingField; //Field offset: 0x100

	public Color BuildingCellColor
	{
		 get { } //Length: 51
	}

	public Color BurnedCellColor
	{
		 get { } //Length: 51
	}

	public Color BurningCellColor
	{
		 get { } //Length: 51
	}

	public Color BurnOutlineColor
	{
		 get { } //Length: 54
	}

	public private AnimationCurve BurnOutlineSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Color CameraHoverOutlineColor
	{
		 get { } //Length: 54
	}

	public private AnimationCurve CellColorAlphaMultiplier
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Color DefaultCellColor
	{
		 get { } //Length: 51
	}

	public Color DefaultEdgesColor
	{
		 get { } //Length: 54
	}

	public Color DefaultOutlineColor
	{
		 get { } //Length: 51
	}

	public private NotInstantiateLoadedContent<Material> DefaultPopulationMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimationCurve DetailAlphaAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimationCurve EdgeSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Color HoverBuildingOutlineColor
	{
		 get { } //Length: 54
	}

	public Color HoverLocationCellColor
	{
		 get { } //Length: 51
	}

	public Color HoverOutlineColor
	{
		 get { } //Length: 54
	}

	public Color LocationCellColor
	{
		 get { } //Length: 51
	}

	public private AnimationCurve OutlineSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Color OwnedCellColor
	{
		 get { } //Length: 51
	}

	public Color OwnedOutlineColor
	{
		 get { } //Length: 51
	}

	public Color PlayerOwnedCellColor
	{
		 get { } //Length: 51
	}

	public Color SectorCenterCellColor
	{
		 get { } //Length: 51
	}

	public Color SectorCenterOutlineColor
	{
		 get { } //Length: 54
	}

	public Color SelectedBuildingOutlineColor
	{
		 get { } //Length: 54
	}

	public Color SelectedOutlineColor
	{
		 get { } //Length: 54
	}

	public private NotInstantiateLoadedContent<Material> SelfPopulationMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public TierViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	public Color get_BuildingCellColor() { }

	public Color get_BurnedCellColor() { }

	public Color get_BurningCellColor() { }

	public Color get_BurnOutlineColor() { }

	[CompilerGenerated]
	public AnimationCurve get_BurnOutlineSize() { }

	public Color get_CameraHoverOutlineColor() { }

	[CompilerGenerated]
	public AnimationCurve get_CellColorAlphaMultiplier() { }

	public Color get_DefaultCellColor() { }

	public Color get_DefaultEdgesColor() { }

	public Color get_DefaultOutlineColor() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Material> get_DefaultPopulationMaterial() { }

	[CompilerGenerated]
	public AnimationCurve get_DetailAlphaAnimation() { }

	[CompilerGenerated]
	public AnimationCurve get_EdgeSize() { }

	public Color get_HoverBuildingOutlineColor() { }

	public Color get_HoverLocationCellColor() { }

	public Color get_HoverOutlineColor() { }

	public Color get_LocationCellColor() { }

	[CompilerGenerated]
	public AnimationCurve get_OutlineSize() { }

	public Color get_OwnedCellColor() { }

	public Color get_OwnedOutlineColor() { }

	public Color get_PlayerOwnedCellColor() { }

	public Color get_SectorCenterCellColor() { }

	public Color get_SectorCenterOutlineColor() { }

	public Color get_SelectedBuildingOutlineColor() { }

	public Color get_SelectedOutlineColor() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Material> get_SelfPopulationMaterial() { }

	private void OnChanged() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_BurnOutlineSize(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_CellColorAlphaMultiplier(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_DefaultPopulationMaterial(NotInstantiateLoadedContent<Material> value) { }

	[CompilerGenerated]
	private void set_DetailAlphaAnimation(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_EdgeSize(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_OutlineSize(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_SelfPopulationMaterial(NotInstantiateLoadedContent<Material> value) { }

}


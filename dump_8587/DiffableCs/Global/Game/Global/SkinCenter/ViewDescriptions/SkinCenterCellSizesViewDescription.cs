namespace Game.Global.SkinCenter.ViewDescriptions;

public class SkinCenterCellSizesViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	internal class CellDescription
	{
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <ImageSizeDelta>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <ImagePivot>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <ImageAnchoredPosition>k__BackingField; //Field offset: 0x20

		public private Vector2 ImageAnchoredPosition
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private Vector2 ImagePivot
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private Vector2 ImageSizeDelta
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public CellDescription() { }

		[CompilerGenerated]
		public Vector2 get_ImageAnchoredPosition() { }

		[CompilerGenerated]
		public Vector2 get_ImagePivot() { }

		[CompilerGenerated]
		public Vector2 get_ImageSizeDelta() { }

		[CompilerGenerated]
		private void set_ImageAnchoredPosition(Vector2 value) { }

		[CompilerGenerated]
		private void set_ImagePivot(Vector2 value) { }

		[CompilerGenerated]
		private void set_ImageSizeDelta(Vector2 value) { }

	}

	internal class CellDescriptionPair
	{
		[CompilerGenerated]
		[SerializeField]
		private IdentifiedProperty<CharacterTabDescription> <Type>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private CellDescription <CellDescription>k__BackingField; //Field offset: 0x18

		public private CellDescription CellDescription
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private IdentifiedProperty<CharacterTabDescription> Type
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public CellDescriptionPair() { }

		[CompilerGenerated]
		public CellDescription get_CellDescription() { }

		[CompilerGenerated]
		public IdentifiedProperty<CharacterTabDescription> get_Type() { }

		[CompilerGenerated]
		private void set_CellDescription(CellDescription value) { }

		[CompilerGenerated]
		private void set_Type(IdentifiedProperty<CharacterTabDescription> value) { }

	}

	private class WeaponCellSizesPair
	{
		[CompilerGenerated]
		[SerializeField]
		private SkinCenterWeaponType <Type>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <CellSize>k__BackingField; //Field offset: 0x14

		public private Vector2 CellSize
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private SkinCenterWeaponType Type
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public WeaponCellSizesPair() { }

		[CompilerGenerated]
		public Vector2 get_CellSize() { }

		[CompilerGenerated]
		public SkinCenterWeaponType get_Type() { }

		[CompilerGenerated]
		private void set_CellSize(Vector2 value) { }

		[CompilerGenerated]
		private void set_Type(SkinCenterWeaponType value) { }

	}

	[CompilerGenerated]
	[Header("Cell Sizes")]
	[SerializeField]
	private Vector2 <CharacterCellSize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <VehicleCellSize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<WeaponCellSizesPair> <WeaponCellSize>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <CharacterNavigationCellSize>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <VehicleNavigationCellSize>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private List<WeaponCellSizesPair> <WeaponNavigationCellSize>k__BackingField; //Field offset: 0x40
	private readonly Dictionary<SkinCenterWeaponType, Vector2> _weaponCellSizes; //Field offset: 0x48
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> <WeaponCellSizes>k__BackingField; //Field offset: 0x50
	private readonly Dictionary<SkinCenterWeaponType, Vector2> _weaponNavigationCellSizes; //Field offset: 0x58
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> <WeaponNavigationCellSizes>k__BackingField; //Field offset: 0x60
	[Header("Cell Descriptions")]
	[SerializeField]
	private List<CellDescriptionPair> _cellSizes; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <EmotionsCell>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <CarCell>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <HelicopterCell>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <WeaponCell>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <WeaponHandgunCell>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <CryptoCoinsCell>k__BackingField; //Field offset: 0x98
	[Header("Navigation Cell Descriptions")]
	[SerializeField]
	private List<CellDescriptionPair> _navigationCellSizes; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <EmotionsNavigationCell>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <CarNavigationCell>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <HelicopterNavigationCell>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <WeaponNavigationCell>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <WeaponNavigationHandgunCell>k__BackingField; //Field offset: 0xC8
	private readonly Dictionary<CharacterTabDescription, CellDescription> _characterCell; //Field offset: 0xD0
	private readonly Dictionary<CharacterTabDescription, CellDescription> _navigationCharacterCell; //Field offset: 0xD8
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> <CellSizes>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> <NavigationCellSizes>k__BackingField; //Field offset: 0xE8

	public private CellDescription CarCell
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CellDescription CarNavigationCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> CellSizes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Vector2 CharacterCellSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 CharacterNavigationCellSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private CellDescription CryptoCoinsCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CellDescription EmotionsCell
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CellDescription EmotionsNavigationCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CellDescription HelicopterCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private CellDescription HelicopterNavigationCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> NavigationCellSizes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Vector2 VehicleCellSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 VehicleNavigationCellSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private CellDescription WeaponCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private List<WeaponCellSizesPair> WeaponCellSize
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> WeaponCellSizes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CellDescription WeaponHandgunCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CellDescription WeaponNavigationCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private List<WeaponCellSizesPair> WeaponNavigationCellSize
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> WeaponNavigationCellSizes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CellDescription WeaponNavigationHandgunCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public SkinCenterCellSizesViewDescription() { }

	[CompilerGenerated]
	public CellDescription get_CarCell() { }

	[CompilerGenerated]
	public CellDescription get_CarNavigationCell() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> get_CellSizes() { }

	[CompilerGenerated]
	public Vector2 get_CharacterCellSize() { }

	[CompilerGenerated]
	public Vector2 get_CharacterNavigationCellSize() { }

	[CompilerGenerated]
	public CellDescription get_CryptoCoinsCell() { }

	[CompilerGenerated]
	public CellDescription get_EmotionsCell() { }

	[CompilerGenerated]
	public CellDescription get_EmotionsNavigationCell() { }

	[CompilerGenerated]
	public CellDescription get_HelicopterCell() { }

	[CompilerGenerated]
	public CellDescription get_HelicopterNavigationCell() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> get_NavigationCellSizes() { }

	[CompilerGenerated]
	public Vector2 get_VehicleCellSize() { }

	[CompilerGenerated]
	public Vector2 get_VehicleNavigationCellSize() { }

	[CompilerGenerated]
	public CellDescription get_WeaponCell() { }

	[CompilerGenerated]
	private List<WeaponCellSizesPair> get_WeaponCellSize() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> get_WeaponCellSizes() { }

	[CompilerGenerated]
	public CellDescription get_WeaponHandgunCell() { }

	[CompilerGenerated]
	public CellDescription get_WeaponNavigationCell() { }

	[CompilerGenerated]
	private List<WeaponCellSizesPair> get_WeaponNavigationCellSize() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> get_WeaponNavigationCellSizes() { }

	[CompilerGenerated]
	public CellDescription get_WeaponNavigationHandgunCell() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CarCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_CarNavigationCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_CellSizes(ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> value) { }

	[CompilerGenerated]
	private void set_CharacterCellSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_CharacterNavigationCellSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_CryptoCoinsCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_EmotionsCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_EmotionsNavigationCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_HelicopterCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_HelicopterNavigationCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_NavigationCellSizes(ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> value) { }

	[CompilerGenerated]
	private void set_VehicleCellSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_VehicleNavigationCellSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_WeaponCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_WeaponCellSize(List<WeaponCellSizesPair> value) { }

	[CompilerGenerated]
	private void set_WeaponCellSizes(ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> value) { }

	[CompilerGenerated]
	private void set_WeaponHandgunCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_WeaponNavigationCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_WeaponNavigationCellSize(List<WeaponCellSizesPair> value) { }

	[CompilerGenerated]
	private void set_WeaponNavigationCellSizes(ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> value) { }

	[CompilerGenerated]
	private void set_WeaponNavigationHandgunCell(CellDescription value) { }

}


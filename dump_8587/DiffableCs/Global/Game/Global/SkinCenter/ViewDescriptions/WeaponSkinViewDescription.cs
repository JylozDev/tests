namespace Game.Global.SkinCenter.ViewDescriptions;

public class WeaponSkinViewDescription : ISkinCenterCellViewDescription, IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<WeaponSkinDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x28
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private WeaponSkinModificationViewDescription[] _weapons; //Field offset: 0x38

	public override bool Empty
	{
		 get { } //Length: 3
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<WeaponSkinDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override RarityItem Rare
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private NotInstantiateLoadedContent<Sprite> Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IReadOnlyList<WeaponSkinModificationViewDescription> Weapons
	{
		 get { } //Length: 5
	}

	public WeaponSkinViewDescription() { }

	public override bool CanInteractWithSkin() { }

	public override bool get_Empty() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<WeaponSkinDescription> get_Identified() { }

	[CompilerGenerated]
	public override LocalizedString get_Name() { }

	[CompilerGenerated]
	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	public IReadOnlyList<WeaponSkinModificationViewDescription> get_Weapons() { }

	public override LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<WeaponSkinDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

}


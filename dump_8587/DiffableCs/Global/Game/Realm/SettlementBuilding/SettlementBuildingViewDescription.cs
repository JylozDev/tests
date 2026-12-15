namespace Game.Realm.SettlementBuilding;

public class SettlementBuildingViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<SettlementBuildingDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SettlerBonus>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <OwnerBonus>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private AssetReferenceT<Sprite> _sprite; //Field offset: 0x30
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Icon>k__BackingField; //Field offset: 0x38

	public private NotInstantiateLoadedContent<Sprite> Icon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<SettlementBuildingDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString OwnerBonus
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString SettlerBonus
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SettlementBuildingViewDescription() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Icon() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<SettlementBuildingDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public LocalizedString get_OwnerBonus() { }

	[CompilerGenerated]
	public LocalizedString get_SettlerBonus() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Icon(NotInstantiateLoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<SettlementBuildingDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_OwnerBonus(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SettlerBonus(LocalizedString value) { }

}


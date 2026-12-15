namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "CarUpgradeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CarUpgradeItemTypeViewDescription")]
public class CarUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private List<LocalizedString> <RarityDescriptions>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private List<LocalizedString> <StatsStrength>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private List<LocalizedString> <StatNames>k__BackingField; //Field offset: 0x48

	public List<LocalizedString> RarityDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<LocalizedString> StatNames
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<LocalizedString> StatsStrength
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public CarUpgradeItemTypeViewDescription() { }

	[CompilerGenerated]
	public List<LocalizedString> get_RarityDescriptions() { }

	[CompilerGenerated]
	public List<LocalizedString> get_StatNames() { }

	[CompilerGenerated]
	public List<LocalizedString> get_StatsStrength() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	public void set_RarityDescriptions(List<LocalizedString> value) { }

	[CompilerGenerated]
	public void set_StatNames(List<LocalizedString> value) { }

	[CompilerGenerated]
	public void set_StatsStrength(List<LocalizedString> value) { }

}


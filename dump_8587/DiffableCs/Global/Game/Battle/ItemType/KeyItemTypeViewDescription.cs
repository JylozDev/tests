namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "KeyItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/KeyItemTypeViewDescription")]
public class KeyItemTypeViewDescription : InventoryItemTypeViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private RobberyRank <Rank>k__BackingField; //Field offset: 0x38

	public private RobberyRank Rank
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public virtual InventoryItemType Type
	{
		 get { } //Length: 96
	}

	public KeyItemTypeViewDescription() { }

	[CompilerGenerated]
	public RobberyRank get_Rank() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_Rank(RobberyRank value) { }

}


namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "PlotBuildingDefenseModuleItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/PlotBuildingDefenseModuleItemTypeViewDescription")]
public class PlotBuildingDefenseModuleItemTypeViewDescription : InventoryItemTypeViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private Text <DefenseStatName>k__BackingField; //Field offset: 0x38

	public private Text DefenseStatName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public PlotBuildingDefenseModuleItemTypeViewDescription() { }

	[CompilerGenerated]
	public Text get_DefenseStatName() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_DefenseStatName(Text value) { }

}


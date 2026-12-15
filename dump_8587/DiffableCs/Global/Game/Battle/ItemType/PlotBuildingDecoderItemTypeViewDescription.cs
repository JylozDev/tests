namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "PlotBuildingDecoderItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/PlotBuildingDecoderItemTypeViewDescription")]
public class PlotBuildingDecoderItemTypeViewDescription : InventoryItemTypeViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private Text <OffenseStatName>k__BackingField; //Field offset: 0x38

	public private Text OffenseStatName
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

	public PlotBuildingDecoderItemTypeViewDescription() { }

	[CompilerGenerated]
	public Text get_OffenseStatName() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_OffenseStatName(Text value) { }

}


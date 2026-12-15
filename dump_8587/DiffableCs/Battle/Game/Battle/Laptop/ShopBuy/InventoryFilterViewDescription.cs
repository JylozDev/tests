namespace Game.Battle.Laptop.ShopBuy;

[CreateAssetMenu(fileName = "InventoryFilterViewDescription", menuName = "ScriptableObjects/ViewDescription/InventoryFilterViewDescription")]
public class InventoryFilterViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Title>k__BackingField; //Field offset: 0x18
	[SerializeField]
	public InventoryItemTypeViewDescription[] ItemTypes; //Field offset: 0x20

	public private LocalizedString Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InventoryFilterViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Title() { }

	[CompilerGenerated]
	private void set_Title(LocalizedString value) { }

}


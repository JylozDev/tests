namespace Game.Battle.Entities.Grenade;

[CreateAssetMenu(fileName = "GrenadeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/GrenadeItemTypeViewDescription")]
public class GrenadeItemTypeViewDescription : InventoryItemTypeViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Damage>k__BackingField; //Field offset: 0x38

	public private LocalizedString Damage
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

	public GrenadeItemTypeViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Damage() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_Damage(LocalizedString value) { }

}


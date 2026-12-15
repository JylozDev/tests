namespace Game.Battle.Inventory;

[CreateAssetMenu(fileName = "WeaponItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/WeaponItemTypeDescription")]
public class WeaponItemTypeViewDescription : InventoryItemTypeViewDescription
{
	private enum WeaponType : int
	{
		AssaultRifle = 0,
		Handgun = 1,
		Shotgun = 2,
		Smg = 3,
	}

	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Damage>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <DamageValue>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <FireRate>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Magazine>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private string <AmmoSymbol>k__BackingField; //Field offset: 0x58
	[SerializeField]
	private WeaponType weaponType; //Field offset: 0x60

	public private string AmmoSymbol
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Damage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString DamageValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString FireRate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Magazine
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual InventoryItemType Type
	{
		 get { } //Length: 188
	}

	public WeaponItemTypeViewDescription() { }

	[CompilerGenerated]
	public string get_AmmoSymbol() { }

	[CompilerGenerated]
	public LocalizedString get_Damage() { }

	[CompilerGenerated]
	public LocalizedString get_DamageValue() { }

	[CompilerGenerated]
	public LocalizedString get_FireRate() { }

	[CompilerGenerated]
	public LocalizedString get_Magazine() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_AmmoSymbol(string value) { }

	[CompilerGenerated]
	private void set_Damage(LocalizedString value) { }

	[CompilerGenerated]
	private void set_DamageValue(LocalizedString value) { }

	[CompilerGenerated]
	private void set_FireRate(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Magazine(LocalizedString value) { }

}


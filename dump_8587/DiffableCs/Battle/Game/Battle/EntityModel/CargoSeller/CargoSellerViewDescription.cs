namespace Game.Battle.EntityModel.CargoSeller;

[CreateAssetMenu(fileName = "CargoSellViewDescription", menuName = "ScriptableObjects/ViewDescription/CargoSellViewDescription")]
public class CargoSellerViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Int32, Money> <Tip>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Int64> <TipCash>k__BackingField; //Field offset: 0x28

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnly<Int32, Money> Tip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private ReadOnly<Int64> TipCash
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public CargoSellerViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public ReadOnly<Int32, Money> get_Tip() { }

	[CompilerGenerated]
	public ReadOnly<Int64> get_TipCash() { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Tip(ReadOnly<Int32, Money> value) { }

	[CompilerGenerated]
	private void set_TipCash(ReadOnly<Int64> value) { }

}


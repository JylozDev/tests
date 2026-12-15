namespace Game.Battle.Taxes.Dialog;

public class TaxCollectionDialogModel : ScreenModel
{
	[CompilerGenerated]
	private readonly TabData<TaxType> <CurrentTab>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private TaxCollectionSettlementModel <SettlementModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private TaxCollectionClanModel <ClanModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private LocationSettlementCashDescription <LocationCashDescription>k__BackingField; //Field offset: 0x30
	public bool IsSendingRequest; //Field offset: 0x38

	public private TaxCollectionClanModel ClanModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TabData<TaxType> CurrentTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		 get { } //Length: 172
	}

	public private LocationSettlementCashDescription LocationCashDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TaxCollectionSettlementModel SettlementModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TaxCollectionDialogModel() { }

	public void Close() { }

	[CompilerGenerated]
	public TaxCollectionClanModel get_ClanModel() { }

	[CompilerGenerated]
	public TabData<TaxType> get_CurrentTab() { }

	public int get_EntityId() { }

	[CompilerGenerated]
	public LocationSettlementCashDescription get_LocationCashDescription() { }

	[CompilerGenerated]
	public TaxCollectionSettlementModel get_SettlementModel() { }

	public void Open(LocationSettlementCashDescription locationCashDescription) { }

	[CompilerGenerated]
	private void set_ClanModel(TaxCollectionClanModel value) { }

	[CompilerGenerated]
	private void set_LocationCashDescription(LocationSettlementCashDescription value) { }

	[CompilerGenerated]
	private void set_SettlementModel(TaxCollectionSettlementModel value) { }

}


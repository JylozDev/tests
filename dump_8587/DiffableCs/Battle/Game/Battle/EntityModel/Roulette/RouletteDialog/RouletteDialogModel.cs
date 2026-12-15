namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteDialogModel : ScreenModel
{
	[CompilerGenerated]
	private RouletteBetDescription <HoverBet>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"betDescription", "isAddBet"})]
	private ValueTuple<RouletteBetDescription, Boolean> <ClickedBet>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private RouletteChipDescription <SelectedChip>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private RouletteEntityModel <RouletteEntityModel>k__BackingField; //Field offset: 0x38

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"betDescription", "isAddBet"})]
	public ValueTuple<RouletteBetDescription, Boolean> ClickedBet
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public RouletteBetDescription HoverBet
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private RouletteEntityModel RouletteEntityModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[CanBeNull]
	public RouletteChipDescription SelectedChip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RouletteDialogModel() { }

	[CompilerGenerated]
	public ValueTuple<RouletteBetDescription, Boolean> get_ClickedBet() { }

	[CompilerGenerated]
	public RouletteBetDescription get_HoverBet() { }

	[CompilerGenerated]
	public RouletteEntityModel get_RouletteEntityModel() { }

	[CompilerGenerated]
	public RouletteChipDescription get_SelectedChip() { }

	public void Open(RouletteEntityModel rouletteEntityModel) { }

	[CompilerGenerated]
	public void set_ClickedBet(ValueTuple<RouletteBetDescription, Boolean> value) { }

	[CompilerGenerated]
	public void set_HoverBet(RouletteBetDescription value) { }

	[CompilerGenerated]
	private void set_RouletteEntityModel(RouletteEntityModel value) { }

	[CompilerGenerated]
	public void set_SelectedChip(RouletteChipDescription value) { }

}


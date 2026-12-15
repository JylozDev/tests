namespace Game.Battle.EntityModel.Roulette;

[DefaultMember("Item")]
public class RouletteChipsStackModel
{
	private readonly Dictionary<RouletteChipDescription, RouletteChipsStackPartModel> _stackPartsDict; //Field offset: 0x10
	[CompilerGenerated]
	private readonly RouletteBetDescription <BetDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<RouletteChipsStackPartModel> <ChipPartsOrderedByDecrease>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <HasMyBet>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <NeedDolly>k__BackingField; //Field offset: 0x29

	public RouletteBetDescription BetDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<RouletteChipsStackPartModel> ChipPartsOrderedByDecrease
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasMyBet
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RouletteChipsStackPartModel Item
	{
		 get { } //Length: 83
	}

	public bool NeedDolly
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RouletteChipsStackModel(RouletteBetDescription betDescription) { }

	[CompilerGenerated]
	public RouletteBetDescription get_BetDescription() { }

	[CompilerGenerated]
	public List<RouletteChipsStackPartModel> get_ChipPartsOrderedByDecrease() { }

	[CompilerGenerated]
	public bool get_HasMyBet() { }

	public RouletteChipsStackPartModel get_Item(RouletteChipDescription chipDescription) { }

	[CompilerGenerated]
	public bool get_NeedDolly() { }

	[CompilerGenerated]
	public void set_HasMyBet(bool value) { }

	[CompilerGenerated]
	public void set_NeedDolly(bool value) { }

}


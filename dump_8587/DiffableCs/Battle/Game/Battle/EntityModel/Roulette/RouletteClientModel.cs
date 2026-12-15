namespace Game.Battle.EntityModel.Roulette;

[DefaultMember("Item")]
public class RouletteClientModel
{
	[CompilerGenerated]
	private readonly Dictionary<RouletteBetDescription, RouletteChipsStackModel> <Stacks>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <HasMyBet>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <TotalBet>k__BackingField; //Field offset: 0x1C

	public bool HasMyBet
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RouletteChipsStackModel Item
	{
		 get { } //Length: 83
	}

	public Dictionary<RouletteBetDescription, RouletteChipsStackModel> Stacks
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int TotalBet
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RouletteClientModel() { }

	[CompilerGenerated]
	public bool get_HasMyBet() { }

	public RouletteChipsStackModel get_Item(RouletteBetDescription betDescription) { }

	[CompilerGenerated]
	public Dictionary<RouletteBetDescription, RouletteChipsStackModel> get_Stacks() { }

	[CompilerGenerated]
	public int get_TotalBet() { }

	[CompilerGenerated]
	public void set_HasMyBet(bool value) { }

	[CompilerGenerated]
	public void set_TotalBet(int value) { }

}


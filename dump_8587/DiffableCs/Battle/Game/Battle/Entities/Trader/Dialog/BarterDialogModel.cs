namespace Game.Battle.Entities.Trader.Dialog;

public class BarterDialogModel : ScreenModel
{
	public const float SoundDelay = 0,1; //Field offset: 0x0
	[CompilerGenerated]
	private LocationBarterTraderDescription <BarterTrader>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <CooldownEndTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly RecipeScrollerModel <Scroller>k__BackingField; //Field offset: 0x28

	public private LocationBarterTraderDescription BarterTrader
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public float CooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public RecipeScrollerModel Scroller
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BarterDialogModel() { }

	[CompilerGenerated]
	public LocationBarterTraderDescription get_BarterTrader() { }

	[CompilerGenerated]
	public float get_CooldownEndTs() { }

	[CompilerGenerated]
	public RecipeScrollerModel get_Scroller() { }

	public void Open(LocationBarterTraderDescription barterTraderDescription) { }

	[CompilerGenerated]
	private void set_BarterTrader(LocationBarterTraderDescription value) { }

	[CompilerGenerated]
	public void set_CooldownEndTs(float value) { }

}


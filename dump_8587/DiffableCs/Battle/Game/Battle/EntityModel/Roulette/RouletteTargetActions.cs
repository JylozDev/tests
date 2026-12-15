namespace Game.Battle.EntityModel.Roulette;

public class RouletteTargetActions
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly RouletteEntityModel _entityModel; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TargetAction <PlayAction>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <ExchangeAction>k__BackingField; //Field offset: 0x30

	public TargetAction ExchangeAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction PlayAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RouletteTargetActions(GlobalModel globalModel, BattleModel battleModel, RouletteEntityModel entityModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	private void <TriggerExchange>g__ShowDialog|5_0() { }

	[CompilerGenerated]
	private void <TriggerPlay>g__ShowDialog|4_0() { }

	[CompilerGenerated]
	public TargetAction get_ExchangeAction() { }

	[CompilerGenerated]
	public TargetAction get_PlayAction() { }

	private void TriggerExchange() { }

	private void TriggerPlay() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}


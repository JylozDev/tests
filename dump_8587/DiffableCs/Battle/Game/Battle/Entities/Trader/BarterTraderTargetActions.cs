namespace Game.Battle.Entities.Trader;

public class BarterTraderTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public BarterTraderTargetActions <>4__this; //Field offset: 0x10
		public LocalizedString invalidNotification; //Field offset: 0x18
		public PersonalNotificationActionIds id; //Field offset: 0x20

		public <>c__DisplayClass17_0() { }

		internal void <Unavailable>g__ShowNotification|0() { }

	}

	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly LocationBarterTraderDescription _barterTraderDescription; //Field offset: 0x20
	private readonly BarterTraderView _view; //Field offset: 0x28
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x30
	private readonly LocalizedString _targetName; //Field offset: 0x38
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x40
	private bool _isDisposed; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <BarterAction>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly TargetAction <TalkAction>k__BackingField; //Field offset: 0x58

	public TargetAction BarterAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction TalkAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BarterTraderTargetActions(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, LocationBarterTraderDescription barterTraderDescription, BarterTraderView view, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__14_0() { }

	[CompilerGenerated]
	private void <Barter>g__ShowDialog|16_0() { }

	private void Barter() { }

	[CompilerGenerated]
	public TargetAction get_BarterAction() { }

	[CompilerGenerated]
	public TargetAction get_TalkAction() { }

	private void Talk() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}


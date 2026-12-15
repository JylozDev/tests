namespace Game.Global.Chat;

public class ChatContextActionsViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public ChatContextActionsViewUpdater <>4__this; //Field offset: 0x10
		public ContextAction contextAction; //Field offset: 0x18
		public IDisposableContent<ButtonView> actionView; //Field offset: 0x20

		public <>c__DisplayClass22_0() { }

		internal void <AttachAction>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public ChatContextActionsViewUpdater <>4__this; //Field offset: 0x10
		public ContextButtonWithCooldownUpdater updater; //Field offset: 0x18
		public ContextAction contextAction; //Field offset: 0x20
		public IDisposableContent<ButtonView> actionView; //Field offset: 0x28

		public <>c__DisplayClass23_0() { }

		internal void <AttachAction>b__0() { }

	}

	private readonly ClickableItemsModel<ContextAction> _clickableContextActions; //Field offset: 0x10
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x18
	private readonly IComponentInstantiateContent<ButtonView> _actionViewTemplate; //Field offset: 0x20
	private readonly ChatDialogModel _chatDialogModel; //Field offset: 0x28
	private readonly ChatContextView _contextView; //Field offset: 0x30
	private readonly ContextLocalization _contextLocalization; //Field offset: 0x38
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x40
	private readonly PartyModel _partyModel; //Field offset: 0x48
	private readonly ClanModel _clanModel; //Field offset: 0x50
	private readonly RegionUserRealmModel _realmModel; //Field offset: 0x58
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x60
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x68
	private readonly BlackListModel _blackListModel; //Field offset: 0x70
	private readonly INow _now; //Field offset: 0x78
	private ChatContext _wasContext; //Field offset: 0x80
	private IRegisterDisposable _disposable; //Field offset: 0xA0
	private readonly List<IUpdater> _updaters; //Field offset: 0xA8

	public ChatContextActionsViewUpdater(GlobalModel globalModel, ChatDialogModel chatDialogModel, ChatContextView contextView, ChatViewDescription chatViewDescription, ContextLocalization contextLocalization, IComponentInstantiateContent<ButtonView> template, ClickableItemsModel<ContextAction> clickableContextActions, GeneralContextActionRules contextActionRules, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__17_0() { }

	private void AttachAction(ContextAction contextAction, IText text, IRegisterDisposable disposable) { }

	private void AttachAction(ContextAction contextAction, GeneralContextActionRules contextActionRules, IText text, ReadOnly<Int64> textWithTimer, IRegisterDisposable disposable) { }

	private bool CanInviteToClan(ChatContext context) { }

	private bool CanInviteToParty(ChatContext context) { }

	private bool CanKickFromParty(ChatContext context) { }

	public override void Update() { }

}


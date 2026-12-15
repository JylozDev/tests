namespace Game.Global.Sounds;

[CreateAssetMenu(fileName = "UISoundsViewDescription", menuName = "ScriptableObjects/ViewDescription/UISoundsViewDescription")]
public class GlobalUISoundsViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[Header("Универсальные звуки")]
	[SerializeField]
	private Event <MainClick>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <UIClick>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <WrongClick>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <HoverEvent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <SliderPointerDownEvent>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <SliderPointerUpEvent>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Header("Диалог")]
	[SerializeField]
	private Event <OpenDialog>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Event <CloseDialog>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Event <UIPopup>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenPopupNotification>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenInviteNotification>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenPartyDialog>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenSettingsDialog>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenFutureUpdatesDialog>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenCodexDialog>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Event <UITab>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[Header("Деньги")]
	[SerializeField]
	private Event <ChangeMoney>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[Header("Зарплата копа")]
	[SerializeField]
	private Event <ChangeCopSalary>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Event <ChangeCryptoMoney>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Header("Сбора налогов")]
	[SerializeField]
	private Event <TakeTaxPoint>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Event <TakeTaxNotification>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Event <TakeTaxHasBecomeAvailableForCollection>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[Header("Туториал")]
	[SerializeField]
	private Event <TutorialNew>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private Event <TutorialCompleted>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[Header("Clan Syndicate")]
	[SerializeField]
	private Event <OpenClanDialog>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private Event <ClanAppointment>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[Header("Скин центр")]
	[SerializeField]
	private Event <OpenSkinCenterDialog>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private Event <UICustomizeClick>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private Event <UIWhooshIn>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private Event <UIWhooshOut>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[Header("Прочее")]
	[SerializeField]
	private Event <UISideMenu>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private Event <PlotAlarmNotification>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private Event <ConfiscationNotification>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private Event <CloseRoomNotification>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private Event <ShutdownServer>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private Event <UnlockNewSettlements>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private Event <ConquestSector>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[Header("Chat")]
	[SerializeField]
	private Event <OpenChat>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[SerializeField]
	private Event <CloseChat>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[SerializeField]
	private Event <ChatSendMessage>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private Event <ChatReceiveMessage>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private Event <TooltipVisibilityChanged>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private Event <ClanBattlePhaseNotification>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private Event <ClanBattleBetWinNotification>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private Event <ClanBattleBetLoseNotification>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private Event <AchievementUnlocked>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private Event <DebtFinished>k__BackingField; //Field offset: 0x188

	public private Event AchievementUnlocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ChangeCopSalary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ChangeCryptoMoney
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ChangeMoney
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ChatReceiveMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ChatSendMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ClanAppointment
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ClanBattleBetLoseNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ClanBattleBetWinNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ClanBattlePhaseNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CloseChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CloseDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event CloseRoomNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ConfiscationNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ConquestSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event DebtFinished
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event HoverEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event MainClick
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event OpenClanDialog
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event OpenCodexDialog
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event OpenDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenFutureUpdatesDialog
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Event OpenInviteNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenPartyDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenPopupNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenSettingsDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenSkinCenterDialog
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event PlotAlarmNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ShutdownServer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event SliderPointerDownEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event SliderPointerUpEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event TakeTaxHasBecomeAvailableForCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event TakeTaxNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event TakeTaxPoint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event TooltipVisibilityChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event TutorialCompleted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event TutorialNew
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UIClick
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event UICustomizeClick
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UIPopup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event UISideMenu
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UITab
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UIWhooshIn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UIWhooshOut
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnlockNewSettlements
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event WrongClick
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GlobalUISoundsViewDescription() { }

	[CompilerGenerated]
	public Event get_AchievementUnlocked() { }

	[CompilerGenerated]
	public Event get_ChangeCopSalary() { }

	[CompilerGenerated]
	public Event get_ChangeCryptoMoney() { }

	[CompilerGenerated]
	public Event get_ChangeMoney() { }

	[CompilerGenerated]
	public Event get_ChatReceiveMessage() { }

	[CompilerGenerated]
	public Event get_ChatSendMessage() { }

	[CompilerGenerated]
	public Event get_ClanAppointment() { }

	[CompilerGenerated]
	public Event get_ClanBattleBetLoseNotification() { }

	[CompilerGenerated]
	public Event get_ClanBattleBetWinNotification() { }

	[CompilerGenerated]
	public Event get_ClanBattlePhaseNotification() { }

	[CompilerGenerated]
	public Event get_CloseChat() { }

	[CompilerGenerated]
	public Event get_CloseDialog() { }

	[CompilerGenerated]
	public Event get_CloseRoomNotification() { }

	[CompilerGenerated]
	public Event get_ConfiscationNotification() { }

	[CompilerGenerated]
	public Event get_ConquestSector() { }

	[CompilerGenerated]
	public Event get_DebtFinished() { }

	[CompilerGenerated]
	public Event get_HoverEvent() { }

	[CompilerGenerated]
	public Event get_MainClick() { }

	[CompilerGenerated]
	public Event get_OpenChat() { }

	[CompilerGenerated]
	public Event get_OpenClanDialog() { }

	[CompilerGenerated]
	public Event get_OpenCodexDialog() { }

	[CompilerGenerated]
	public Event get_OpenDialog() { }

	[CompilerGenerated]
	public Event get_OpenFutureUpdatesDialog() { }

	[CompilerGenerated]
	public Event get_OpenInviteNotification() { }

	[CompilerGenerated]
	public Event get_OpenPartyDialog() { }

	[CompilerGenerated]
	public Event get_OpenPopupNotification() { }

	[CompilerGenerated]
	public Event get_OpenSettingsDialog() { }

	[CompilerGenerated]
	public Event get_OpenSkinCenterDialog() { }

	[CompilerGenerated]
	public Event get_PlotAlarmNotification() { }

	[CompilerGenerated]
	public Event get_ShutdownServer() { }

	[CompilerGenerated]
	public Event get_SliderPointerDownEvent() { }

	[CompilerGenerated]
	public Event get_SliderPointerUpEvent() { }

	[CompilerGenerated]
	public Event get_TakeTaxHasBecomeAvailableForCollection() { }

	[CompilerGenerated]
	public Event get_TakeTaxNotification() { }

	[CompilerGenerated]
	public Event get_TakeTaxPoint() { }

	[CompilerGenerated]
	public Event get_TooltipVisibilityChanged() { }

	[CompilerGenerated]
	public Event get_TutorialCompleted() { }

	[CompilerGenerated]
	public Event get_TutorialNew() { }

	[CompilerGenerated]
	public Event get_UIClick() { }

	[CompilerGenerated]
	public Event get_UICustomizeClick() { }

	[CompilerGenerated]
	public Event get_UIPopup() { }

	[CompilerGenerated]
	public Event get_UISideMenu() { }

	[CompilerGenerated]
	public Event get_UITab() { }

	[CompilerGenerated]
	public Event get_UIWhooshIn() { }

	[CompilerGenerated]
	public Event get_UIWhooshOut() { }

	[CompilerGenerated]
	public Event get_UnlockNewSettlements() { }

	[CompilerGenerated]
	public Event get_WrongClick() { }

	[CompilerGenerated]
	private void set_AchievementUnlocked(Event value) { }

	[CompilerGenerated]
	private void set_ChangeCopSalary(Event value) { }

	[CompilerGenerated]
	private void set_ChangeCryptoMoney(Event value) { }

	[CompilerGenerated]
	private void set_ChangeMoney(Event value) { }

	[CompilerGenerated]
	private void set_ChatReceiveMessage(Event value) { }

	[CompilerGenerated]
	private void set_ChatSendMessage(Event value) { }

	[CompilerGenerated]
	private void set_ClanAppointment(Event value) { }

	[CompilerGenerated]
	private void set_ClanBattleBetLoseNotification(Event value) { }

	[CompilerGenerated]
	private void set_ClanBattleBetWinNotification(Event value) { }

	[CompilerGenerated]
	private void set_ClanBattlePhaseNotification(Event value) { }

	[CompilerGenerated]
	private void set_CloseChat(Event value) { }

	[CompilerGenerated]
	private void set_CloseDialog(Event value) { }

	[CompilerGenerated]
	private void set_CloseRoomNotification(Event value) { }

	[CompilerGenerated]
	private void set_ConfiscationNotification(Event value) { }

	[CompilerGenerated]
	private void set_ConquestSector(Event value) { }

	[CompilerGenerated]
	private void set_DebtFinished(Event value) { }

	[CompilerGenerated]
	private void set_HoverEvent(Event value) { }

	[CompilerGenerated]
	private void set_MainClick(Event value) { }

	[CompilerGenerated]
	private void set_OpenChat(Event value) { }

	[CompilerGenerated]
	private void set_OpenClanDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenCodexDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenFutureUpdatesDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenInviteNotification(Event value) { }

	[CompilerGenerated]
	private void set_OpenPartyDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenPopupNotification(Event value) { }

	[CompilerGenerated]
	private void set_OpenSettingsDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenSkinCenterDialog(Event value) { }

	[CompilerGenerated]
	private void set_PlotAlarmNotification(Event value) { }

	[CompilerGenerated]
	private void set_ShutdownServer(Event value) { }

	[CompilerGenerated]
	private void set_SliderPointerDownEvent(Event value) { }

	[CompilerGenerated]
	private void set_SliderPointerUpEvent(Event value) { }

	[CompilerGenerated]
	private void set_TakeTaxHasBecomeAvailableForCollection(Event value) { }

	[CompilerGenerated]
	private void set_TakeTaxNotification(Event value) { }

	[CompilerGenerated]
	private void set_TakeTaxPoint(Event value) { }

	[CompilerGenerated]
	private void set_TooltipVisibilityChanged(Event value) { }

	[CompilerGenerated]
	private void set_TutorialCompleted(Event value) { }

	[CompilerGenerated]
	private void set_TutorialNew(Event value) { }

	[CompilerGenerated]
	private void set_UIClick(Event value) { }

	[CompilerGenerated]
	private void set_UICustomizeClick(Event value) { }

	[CompilerGenerated]
	private void set_UIPopup(Event value) { }

	[CompilerGenerated]
	private void set_UISideMenu(Event value) { }

	[CompilerGenerated]
	private void set_UITab(Event value) { }

	[CompilerGenerated]
	private void set_UIWhooshIn(Event value) { }

	[CompilerGenerated]
	private void set_UIWhooshOut(Event value) { }

	[CompilerGenerated]
	private void set_UnlockNewSettlements(Event value) { }

	[CompilerGenerated]
	private void set_WrongClick(Event value) { }

}


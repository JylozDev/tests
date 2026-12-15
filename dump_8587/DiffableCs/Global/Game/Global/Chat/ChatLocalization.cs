namespace Game.Global.Chat;

public class ChatLocalization : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private Text<String, String, Int64> <SenderNickname>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text <SenderSelf>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Text<String, String> <SenderColor>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Text <LimitError>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Text <OfflineError>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Text <ValidationError>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Text <ReadonlyChatInputWarning>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Text <UnavailableChatInputWarning>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Int64> <RestrictedChatInputWarning>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Int64> <CooldownChatInputWarning>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Text <CooldownError>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Text <SpamError>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Text <NotFoundError>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Header("Names")]
	[SerializeField]
	private Text <BattleChatName>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Text <PartyChatName>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Text <PrivateChatName>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Text <ClanChatName>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Text <PoliceChatName>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Text <SystemChatName>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Header("Rules")]
	[SerializeField]
	private ReadOnly<String> <BattleChatGreetings>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Text <CopsChatGreetings>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Text <ClanChatGreetings>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private Text <PartyChatGreetings>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[Header("Battle")]
	[SerializeField]
	private Text<String, String, Int64> <CriminalFled>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private Text<String, String, Int64> <CriminalNeutralized>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private Text<String, String, Int64, Money> <CriminalWantedForArrest>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private Text<String, String, Int64> <CriminalWantedForInfo>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private Text<String, String, Int64> <RobberWasArrested>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private Text <SafeDoorIsUnlocking>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private Text <SafeDoorHaveUnlocked>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private Text<String, String, Int64> <SettlementOwnerIsGatheringTaxes>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private Text<String> <ClanOwnerIsGatheringConquestRewards>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private Text <InputUnavailableNotCop>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[Header("Clan")]
	[SerializeField]
	private Text<LocalizedString, String, Int64, Money> <AddCoins>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString, String, Int64, LocalizedString> <AddObjectBet>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString, String, Int64, LocalizedString> <RemoveObjectBet>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <ObjectBetWin>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <ObjectBetLose>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <ObjectAppointmentWin>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <ObjectAppointmentLose>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString, String, Int64> <ClanJoin>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString, String, Int64> <ClanKick>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString, String, Int64> <ClanLeave>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString, String, Int64, LocalizedString> <ClanChangeRank>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <AddOwnedClanConquestObject>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <AppointmentWinAddOwnedClanConquestObject>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <AppointmentLoseRemoveOwnedClanConquestObject>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString, String, Int64, LocalizedString> <AddSectorBet>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString, String, Int64, LocalizedString> <RemoveSectorBet>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <SectorBetWin>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <SectorBetLose>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <SectorAppointmentWin>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <SectorAppointmentLose>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <AddOwnedClanConquestSector>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <AppointmentWinAddOwnedClanConquestSector>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <AppointmentLoseRemoveOwnedClanConquestSector>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString> <AppointmentStarts>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	[SerializeField]
	private Text <SelfPlotAlarmDescription>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	[SerializeField]
	private Text<String, Int64> <UserPlotAlarmDescription>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	[SerializeField]
	private Text<LocalizedString, String, Int64, String> <MemberPlotAlarmDescription>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	[SerializeField]
	private Text <InputUnavailableNotClanMember>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	[Header("Party")]
	[SerializeField]
	private Text <PlayerJoinedParty>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	[SerializeField]
	private Text <PlayerLeftParty>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	[SerializeField]
	private Text<String, String, Int64> <CharacterJoinedParty>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	[SerializeField]
	private Text<String, String, Int64> <CharacterLeftParty>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	[SerializeField]
	private Text <InputUnavailableNotPartyMember>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	[Header("Context")]
	[SerializeField]
	private Text <WritePrivateContextAction>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	[SerializeField]
	private Text <AddToBlackListContextAction>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	[SerializeField]
	private Text <InviteToPartyContextAction>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	[SerializeField]
	private Text <InviteToClanContextAction>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	[SerializeField]
	private Text <RemoveFromBlackListContextAction>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	[SerializeField]
	private Text <KickFromPartyContextAction>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	[SerializeField]
	private Text <KickFromClanContextAction>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	[Header("Black list")]
	[SerializeField]
	private Text <UserAlreadyInBlackListWarning>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	[SerializeField]
	private Text <CantWriteToUserFromBlackListWarning>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	[SerializeField]
	private Text <CantAddToUserBecauseOfFilledBlackListWarning>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	[SerializeField]
	private Text <UserAddedYouToBlackListWarning>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	[Header("System")]
	[SerializeField]
	private Text<Int64> <Confiscation>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	[Header("Realm")]
	[SerializeField]
	private Text<LocalizedString, LocalizedString> <JoinRealmMessage>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	[Header("Prison")]
	[SerializeField]
	private Text <JoinPrisonMessage>k__BackingField; //Field offset: 0x290

	public private Text<LocalizedString, String, Int64, Money> AddCoins
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString, String, Int64, LocalizedString> AddObjectBet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> AddOwnedClanConquestObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> AddOwnedClanConquestSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString, String, Int64, LocalizedString> AddSectorBet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text AddToBlackListContextAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> AppointmentLoseRemoveOwnedClanConquestObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> AppointmentLoseRemoveOwnedClanConquestSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> AppointmentStarts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> AppointmentWinAddOwnedClanConquestObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> AppointmentWinAddOwnedClanConquestSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReadOnly<String> BattleChatGreetings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 21
	}

	public private Text BattleChatName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Text CantAddToUserBecauseOfFilledBlackListWarning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text CantWriteToUserFromBlackListWarning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<String, String, Int64> CharacterJoinedParty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<String, String, Int64> CharacterLeftParty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString, String, Int64, LocalizedString> ClanChangeRank
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ClanChatGreetings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ClanChatName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString, String, Int64> ClanJoin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString, String, Int64> ClanKick
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString, String, Int64> ClanLeave
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<String> ClanOwnerIsGatheringConquestRewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<Int64> Confiscation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReadOnly<Int64> CooldownChatInputWarning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private Text CooldownError
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text CopsChatGreetings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<String, String, Int64> CriminalFled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<String, String, Int64> CriminalNeutralized
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<String, String, Int64, Money> CriminalWantedForArrest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<String, String, Int64> CriminalWantedForInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text InputUnavailableNotClanMember
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text InputUnavailableNotCop
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text InputUnavailableNotPartyMember
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text InviteToClanContextAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text InviteToPartyContextAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text JoinPrisonMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString, LocalizedString> JoinRealmMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text KickFromClanContextAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text KickFromPartyContextAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text LimitError
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text<LocalizedString, String, Int64, String> MemberPlotAlarmDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text NotFoundError
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text<LocalizedString> ObjectAppointmentLose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> ObjectAppointmentWin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> ObjectBetLose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> ObjectBetWin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text OfflineError
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text PartyChatGreetings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text PartyChatName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text PlayerJoinedParty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text PlayerLeftParty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text PoliceChatName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text PrivateChatName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ReadonlyChatInputWarning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text RemoveFromBlackListContextAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString, String, Int64, LocalizedString> RemoveObjectBet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString, String, Int64, LocalizedString> RemoveSectorBet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReadOnly<Int64> RestrictedChatInputWarning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private Text<String, String, Int64> RobberWasArrested
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text SafeDoorHaveUnlocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text SafeDoorIsUnlocking
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> SectorAppointmentLose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> SectorAppointmentWin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> SectorBetLose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<LocalizedString> SectorBetWin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text SelfPlotAlarmDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<String, String> SenderColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text<String, String, Int64> SenderNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text SenderSelf
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text<String, String, Int64> SettlementOwnerIsGatheringTaxes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text SpamError
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text SystemChatName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text UnavailableChatInputWarning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text UserAddedYouToBlackListWarning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text UserAlreadyInBlackListWarning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text<String, Int64> UserPlotAlarmDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ValidationError
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text WritePrivateContextAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public ChatLocalization() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64, Money> get_AddCoins() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64, LocalizedString> get_AddObjectBet() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_AddOwnedClanConquestObject() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_AddOwnedClanConquestSector() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64, LocalizedString> get_AddSectorBet() { }

	[CompilerGenerated]
	public Text get_AddToBlackListContextAction() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_AppointmentLoseRemoveOwnedClanConquestObject() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_AppointmentLoseRemoveOwnedClanConquestSector() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_AppointmentStarts() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_AppointmentWinAddOwnedClanConquestObject() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_AppointmentWinAddOwnedClanConquestSector() { }

	[CompilerGenerated]
	public ReadOnly<String> get_BattleChatGreetings() { }

	[CompilerGenerated]
	public Text get_BattleChatName() { }

	[CompilerGenerated]
	public Text get_CantAddToUserBecauseOfFilledBlackListWarning() { }

	[CompilerGenerated]
	public Text get_CantWriteToUserFromBlackListWarning() { }

	[CompilerGenerated]
	public Text<String, String, Int64> get_CharacterJoinedParty() { }

	[CompilerGenerated]
	public Text<String, String, Int64> get_CharacterLeftParty() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64, LocalizedString> get_ClanChangeRank() { }

	[CompilerGenerated]
	public Text get_ClanChatGreetings() { }

	[CompilerGenerated]
	public Text get_ClanChatName() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64> get_ClanJoin() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64> get_ClanKick() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64> get_ClanLeave() { }

	[CompilerGenerated]
	public Text<String> get_ClanOwnerIsGatheringConquestRewards() { }

	[CompilerGenerated]
	public Text<Int64> get_Confiscation() { }

	[CompilerGenerated]
	public ReadOnly<Int64> get_CooldownChatInputWarning() { }

	[CompilerGenerated]
	public Text get_CooldownError() { }

	[CompilerGenerated]
	public Text get_CopsChatGreetings() { }

	[CompilerGenerated]
	public Text<String, String, Int64> get_CriminalFled() { }

	[CompilerGenerated]
	public Text<String, String, Int64> get_CriminalNeutralized() { }

	[CompilerGenerated]
	public Text<String, String, Int64, Money> get_CriminalWantedForArrest() { }

	[CompilerGenerated]
	public Text<String, String, Int64> get_CriminalWantedForInfo() { }

	[CompilerGenerated]
	public Text get_InputUnavailableNotClanMember() { }

	[CompilerGenerated]
	public Text get_InputUnavailableNotCop() { }

	[CompilerGenerated]
	public Text get_InputUnavailableNotPartyMember() { }

	[CompilerGenerated]
	public Text get_InviteToClanContextAction() { }

	[CompilerGenerated]
	public Text get_InviteToPartyContextAction() { }

	[CompilerGenerated]
	public Text get_JoinPrisonMessage() { }

	[CompilerGenerated]
	public Text<LocalizedString, LocalizedString> get_JoinRealmMessage() { }

	[CompilerGenerated]
	public Text get_KickFromClanContextAction() { }

	[CompilerGenerated]
	public Text get_KickFromPartyContextAction() { }

	[CompilerGenerated]
	public Text get_LimitError() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64, String> get_MemberPlotAlarmDescription() { }

	[CompilerGenerated]
	public Text get_NotFoundError() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_ObjectAppointmentLose() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_ObjectAppointmentWin() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_ObjectBetLose() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_ObjectBetWin() { }

	[CompilerGenerated]
	public Text get_OfflineError() { }

	[CompilerGenerated]
	public Text get_PartyChatGreetings() { }

	[CompilerGenerated]
	public Text get_PartyChatName() { }

	[CompilerGenerated]
	public Text get_PlayerJoinedParty() { }

	[CompilerGenerated]
	public Text get_PlayerLeftParty() { }

	[CompilerGenerated]
	public Text get_PoliceChatName() { }

	[CompilerGenerated]
	public Text get_PrivateChatName() { }

	[CompilerGenerated]
	public Text get_ReadonlyChatInputWarning() { }

	[CompilerGenerated]
	public Text get_RemoveFromBlackListContextAction() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64, LocalizedString> get_RemoveObjectBet() { }

	[CompilerGenerated]
	public Text<LocalizedString, String, Int64, LocalizedString> get_RemoveSectorBet() { }

	[CompilerGenerated]
	public ReadOnly<Int64> get_RestrictedChatInputWarning() { }

	[CompilerGenerated]
	public Text<String, String, Int64> get_RobberWasArrested() { }

	[CompilerGenerated]
	public Text get_SafeDoorHaveUnlocked() { }

	[CompilerGenerated]
	public Text get_SafeDoorIsUnlocking() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_SectorAppointmentLose() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_SectorAppointmentWin() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_SectorBetLose() { }

	[CompilerGenerated]
	public Text<LocalizedString> get_SectorBetWin() { }

	[CompilerGenerated]
	public Text get_SelfPlotAlarmDescription() { }

	[CompilerGenerated]
	public Text<String, String> get_SenderColor() { }

	[CompilerGenerated]
	public Text<String, String, Int64> get_SenderNickname() { }

	[CompilerGenerated]
	public Text get_SenderSelf() { }

	[CompilerGenerated]
	public Text<String, String, Int64> get_SettlementOwnerIsGatheringTaxes() { }

	[CompilerGenerated]
	public Text get_SpamError() { }

	[CompilerGenerated]
	public Text get_SystemChatName() { }

	[CompilerGenerated]
	public Text get_UnavailableChatInputWarning() { }

	[CompilerGenerated]
	public Text get_UserAddedYouToBlackListWarning() { }

	[CompilerGenerated]
	public Text get_UserAlreadyInBlackListWarning() { }

	[CompilerGenerated]
	public Text<String, Int64> get_UserPlotAlarmDescription() { }

	[CompilerGenerated]
	public Text get_ValidationError() { }

	[CompilerGenerated]
	public Text get_WritePrivateContextAction() { }

	[CompilerGenerated]
	private void set_AddCoins(Text<LocalizedString, String, Int64, Money> value) { }

	[CompilerGenerated]
	private void set_AddObjectBet(Text<LocalizedString, String, Int64, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_AddOwnedClanConquestObject(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_AddOwnedClanConquestSector(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_AddSectorBet(Text<LocalizedString, String, Int64, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_AddToBlackListContextAction(Text value) { }

	[CompilerGenerated]
	private void set_AppointmentLoseRemoveOwnedClanConquestObject(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_AppointmentLoseRemoveOwnedClanConquestSector(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_AppointmentStarts(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_AppointmentWinAddOwnedClanConquestObject(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_AppointmentWinAddOwnedClanConquestSector(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_BattleChatGreetings(ReadOnly<String> value) { }

	[CompilerGenerated]
	private void set_BattleChatName(Text value) { }

	[CompilerGenerated]
	private void set_CantAddToUserBecauseOfFilledBlackListWarning(Text value) { }

	[CompilerGenerated]
	private void set_CantWriteToUserFromBlackListWarning(Text value) { }

	[CompilerGenerated]
	private void set_CharacterJoinedParty(Text<String, String, Int64> value) { }

	[CompilerGenerated]
	private void set_CharacterLeftParty(Text<String, String, Int64> value) { }

	[CompilerGenerated]
	private void set_ClanChangeRank(Text<LocalizedString, String, Int64, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_ClanChatGreetings(Text value) { }

	[CompilerGenerated]
	private void set_ClanChatName(Text value) { }

	[CompilerGenerated]
	private void set_ClanJoin(Text<LocalizedString, String, Int64> value) { }

	[CompilerGenerated]
	private void set_ClanKick(Text<LocalizedString, String, Int64> value) { }

	[CompilerGenerated]
	private void set_ClanLeave(Text<LocalizedString, String, Int64> value) { }

	[CompilerGenerated]
	private void set_ClanOwnerIsGatheringConquestRewards(Text<String> value) { }

	[CompilerGenerated]
	private void set_Confiscation(Text<Int64> value) { }

	[CompilerGenerated]
	private void set_CooldownChatInputWarning(ReadOnly<Int64> value) { }

	[CompilerGenerated]
	private void set_CooldownError(Text value) { }

	[CompilerGenerated]
	private void set_CopsChatGreetings(Text value) { }

	[CompilerGenerated]
	private void set_CriminalFled(Text<String, String, Int64> value) { }

	[CompilerGenerated]
	private void set_CriminalNeutralized(Text<String, String, Int64> value) { }

	[CompilerGenerated]
	private void set_CriminalWantedForArrest(Text<String, String, Int64, Money> value) { }

	[CompilerGenerated]
	private void set_CriminalWantedForInfo(Text<String, String, Int64> value) { }

	[CompilerGenerated]
	private void set_InputUnavailableNotClanMember(Text value) { }

	[CompilerGenerated]
	private void set_InputUnavailableNotCop(Text value) { }

	[CompilerGenerated]
	private void set_InputUnavailableNotPartyMember(Text value) { }

	[CompilerGenerated]
	private void set_InviteToClanContextAction(Text value) { }

	[CompilerGenerated]
	private void set_InviteToPartyContextAction(Text value) { }

	[CompilerGenerated]
	private void set_JoinPrisonMessage(Text value) { }

	[CompilerGenerated]
	private void set_JoinRealmMessage(Text<LocalizedString, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_KickFromClanContextAction(Text value) { }

	[CompilerGenerated]
	private void set_KickFromPartyContextAction(Text value) { }

	[CompilerGenerated]
	private void set_LimitError(Text value) { }

	[CompilerGenerated]
	private void set_MemberPlotAlarmDescription(Text<LocalizedString, String, Int64, String> value) { }

	[CompilerGenerated]
	private void set_NotFoundError(Text value) { }

	[CompilerGenerated]
	private void set_ObjectAppointmentLose(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_ObjectAppointmentWin(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_ObjectBetLose(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_ObjectBetWin(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_OfflineError(Text value) { }

	[CompilerGenerated]
	private void set_PartyChatGreetings(Text value) { }

	[CompilerGenerated]
	private void set_PartyChatName(Text value) { }

	[CompilerGenerated]
	private void set_PlayerJoinedParty(Text value) { }

	[CompilerGenerated]
	private void set_PlayerLeftParty(Text value) { }

	[CompilerGenerated]
	private void set_PoliceChatName(Text value) { }

	[CompilerGenerated]
	private void set_PrivateChatName(Text value) { }

	[CompilerGenerated]
	private void set_ReadonlyChatInputWarning(Text value) { }

	[CompilerGenerated]
	private void set_RemoveFromBlackListContextAction(Text value) { }

	[CompilerGenerated]
	private void set_RemoveObjectBet(Text<LocalizedString, String, Int64, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_RemoveSectorBet(Text<LocalizedString, String, Int64, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_RestrictedChatInputWarning(ReadOnly<Int64> value) { }

	[CompilerGenerated]
	private void set_RobberWasArrested(Text<String, String, Int64> value) { }

	[CompilerGenerated]
	private void set_SafeDoorHaveUnlocked(Text value) { }

	[CompilerGenerated]
	private void set_SafeDoorIsUnlocking(Text value) { }

	[CompilerGenerated]
	private void set_SectorAppointmentLose(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_SectorAppointmentWin(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_SectorBetLose(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_SectorBetWin(Text<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_SelfPlotAlarmDescription(Text value) { }

	[CompilerGenerated]
	private void set_SenderColor(Text<String, String> value) { }

	[CompilerGenerated]
	private void set_SenderNickname(Text<String, String, Int64> value) { }

	[CompilerGenerated]
	private void set_SenderSelf(Text value) { }

	[CompilerGenerated]
	private void set_SettlementOwnerIsGatheringTaxes(Text<String, String, Int64> value) { }

	[CompilerGenerated]
	private void set_SpamError(Text value) { }

	[CompilerGenerated]
	private void set_SystemChatName(Text value) { }

	[CompilerGenerated]
	private void set_UnavailableChatInputWarning(Text value) { }

	[CompilerGenerated]
	private void set_UserAddedYouToBlackListWarning(Text value) { }

	[CompilerGenerated]
	private void set_UserAlreadyInBlackListWarning(Text value) { }

	[CompilerGenerated]
	private void set_UserPlotAlarmDescription(Text<String, Int64> value) { }

	[CompilerGenerated]
	private void set_ValidationError(Text value) { }

	[CompilerGenerated]
	private void set_WritePrivateContextAction(Text value) { }

}


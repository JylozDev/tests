namespace Game.Global.Clan;

public class ClanLocalization : ScriptableObject
{
	[CompilerGenerated]
	[Header("Notification & Clan Edit & Clan Create")]
	[SerializeField]
	[Tooltip("Использование более двух пробелов друг за другом")]
	private Text <NameCannotBeChangedAnymore>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text<Int32> <NameLengthValidation>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Text <NameSpacesValidation>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Text <NameNumbersOnlyValidation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Text <NameInvalidCharsValidation>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Text <TagOccupiedValidation>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Int32> <TagLengthValidation>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Text <TagInvalidCharsValidation>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Text <NameOccupiedValidation>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Money, String> <ClanCreateConfirmationButton>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Text <ClanEditConfirmationButton>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NotEnoughMoneyNotification>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <YouAreNotInClan>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <InviteInCityNotAvailable>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Недоступно приглашение по причине не подходящему по званию")]
	private LocalizedString <HasNotRightsToInvite>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("При одобрение заявки на вступление, может оказаться, что клан полностью заполнился.")]
	private LocalizedString <MembersLimitNotification>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <UserRequestsLimitNotification>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanRequestsLimitNotification>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <UserNotFoundValidation>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <UserInClanValidation>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <UserInvitesLimitValidation>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Общая ошибка, когда по какой то технической причине запрос не выполнился")]
	private LocalizedString <ClanRequestsErrorNotification>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanNotFoundNotification>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("При одобрение заявки на вступление, может оказаться, что игрок уже находится в клане / в процессе вступления в клан")]
	private LocalizedString <UserBusyNotification>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("При одобрение заявки на вступление, может оказаться, что заявка не прошла валидацию")]
	private LocalizedString <JoinErrorNotification>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("При одобрение заявки на вступление, может оказаться, что заявка не прошла валидацию")]
	private LocalizedString <EnterTypeErrorNotification>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("При отправке приглашения игроку, может оказаться, что у него кулдаун на вступление")]
	private LocalizedString <UserJoinCooldownNotification>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <KickHimselfAsLeaderNotAvailableNotification>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("При изменении звания соклановцу может оказаться, что звание соклановца выше или равно твоему званию")]
	private LocalizedString <SetRankValidationNotification>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("При исключении соклановца может оказаться, что звание соклановца выше или равно твоему званию")]
	private LocalizedString <KickByRankValidationNotification>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <BetAlreadyPlacedValidationNotification>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <BetTimeValidationNotification>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ChangeEmblemCooldownNotification>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SuccessfullyJoined>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[Header("Titles")]
	[SerializeField]
	[Tooltip("Недоступны заявки по причине не подходящему по званию")]
	private LocalizedString <ClanRequestsNotAvailable>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanRequestsIsEmpty>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[Header("Participants")]
	[SerializeField]
	private LocalizedString <NicknameHimself>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ParticipantStatusInRealm>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ParticipantIsOnClanBattle>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[Header("ModalLeaveDialog")]
	[SerializeField]
	private LocalizedString <ModalLeaveHeader>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ModalLeaveDescription>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[Header("ModalMakeLeader")]
	[SerializeField]
	private LocalizedString <ModalMakeLeaderHeader>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ModalMakeLeaderDescription>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[Header("ModalKickDialog")]
	[SerializeField]
	private LocalizedString <ModalKickHeader>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ModalKickDescription>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[Header("ModalInviteDialog")]
	[SerializeField]
	private LocalizedString <ModalInviteHeader>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ModalInviteButton>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <PublicIdLengthValidation>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <PublicIdMaxValueValidation>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <OnlyPositiveValueValidation>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <PublicIdOnlyNumbersValidation>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <InviteSentNotification>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SelfInviteValidation>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[Header("ModalTransferCoinsDialog")]
	[SerializeField]
	private LocalizedString <ModalTransferCoinsHeader>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[SerializeField]
	private Text <ModalTransferCoinsDescription>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	[SerializeField]
	private Text <ModalTransferCoinsNotEnoughMoney>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	[Header("ModalChooseTimeDialog")]
	[SerializeField]
	private LocalizedString <ModalChooseTimeHeader>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ModalChooseTimeDescription>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<TimeSpan> <AppointmentTime>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	[Header("ModalVehicleEnterDialog")]
	[SerializeField]
	private LocalizedString <ModalNoneVehicleHeader>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	[SerializeField]
	private Text <ModalNoneVehicleDescription>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	[Header("ClanBattle")]
	[SerializeField]
	private LocalizedString <ClanAppointmentRankValidation>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanBattleJoinCooldown>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanBattleJoinUnavailableByRole>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	[Header("ClanCoins")]
	[SerializeField]
	private Text <ClanTransferCoinsNotEnough>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Money> <ClanTransferCoinsNotLessMin>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	[Header("ClanProtection")]
	[SerializeField]
	[Tooltip("При исчерпании количества попыток на смену времени защиты объекта")]
	private ReadOnly<Int64> <AttemptsLimit>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	[Header("ClanBet")]
	[SerializeField]
	private LocalizedString <ModalCancelBetHeader>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	[SerializeField]
	private Text <ModalCancelBetDescription>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ModalCancelBetConfirm>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ModalCancelBetCancel>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanCancelBet>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanConquest>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanConquestShort>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanBetAlreadyHasBetValidation>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanAlreadyProtect>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ClanAlreadyProtectNotification>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <BetHasBeenMade>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	[Header("Common")]
	[SerializeField]
	private LocalizedString <NotEnoughRights>k__BackingField; //Field offset: 0x288

	public private ReadOnly<TimeSpan> AppointmentTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 21
	}

	public private ReadOnly<Int64> AttemptsLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 21
	}

	public private LocalizedString BetAlreadyPlacedValidationNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString BetHasBeenMade
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString BetTimeValidationNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ChangeEmblemCooldownNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanAlreadyProtect
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanAlreadyProtectNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanAppointmentRankValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanBattleJoinCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanBattleJoinUnavailableByRole
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanBetAlreadyHasBetValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanCancelBet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanConquest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanConquestShort
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReadOnly<Money, String> ClanCreateConfirmationButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private Text ClanEditConfirmationButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ClanNotFoundNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanRequestsErrorNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanRequestsIsEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanRequestsLimitNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ClanRequestsNotAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ClanTransferCoinsNotEnough
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReadOnly<Money> ClanTransferCoinsNotLessMin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 21
	}

	public private LocalizedString EnterTypeErrorNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString HasNotRightsToInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString InviteInCityNotAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private LocalizedString InviteSentNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString JoinErrorNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString KickByRankValidationNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString KickHimselfAsLeaderNotAvailableNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString MembersLimitNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalCancelBetCancel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalCancelBetConfirm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ModalCancelBetDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalCancelBetHeader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalChooseTimeDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalChooseTimeHeader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalInviteButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalInviteHeader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalKickDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalKickHeader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalLeaveDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalLeaveHeader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalMakeLeaderDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalMakeLeaderHeader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ModalNoneVehicleDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalNoneVehicleHeader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ModalTransferCoinsDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ModalTransferCoinsHeader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ModalTransferCoinsNotEnoughMoney
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text NameCannotBeChangedAnymore
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text NameInvalidCharsValidation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text<Int32> NameLengthValidation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text NameNumbersOnlyValidation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text NameOccupiedValidation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text NameSpacesValidation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NicknameHimself
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString NotEnoughMoneyNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NotEnoughRights
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString OnlyPositiveValueValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ParticipantIsOnClanBattle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString ParticipantStatusInRealm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString PublicIdLengthValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString PublicIdMaxValueValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString PublicIdOnlyNumbersValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString SelfInviteValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString SetRankValidationNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString SuccessfullyJoined
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text TagInvalidCharsValidation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnly<Int32> TagLengthValidation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private Text TagOccupiedValidation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString UserBusyNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString UserInClanValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString UserInvitesLimitValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString UserJoinCooldownNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString UserNotFoundValidation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString UserRequestsLimitNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString YouAreNotInClan
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanLocalization() { }

	[CompilerGenerated]
	public ReadOnly<TimeSpan> get_AppointmentTime() { }

	[CompilerGenerated]
	public ReadOnly<Int64> get_AttemptsLimit() { }

	[CompilerGenerated]
	public LocalizedString get_BetAlreadyPlacedValidationNotification() { }

	[CompilerGenerated]
	public LocalizedString get_BetHasBeenMade() { }

	[CompilerGenerated]
	public LocalizedString get_BetTimeValidationNotification() { }

	[CompilerGenerated]
	public LocalizedString get_ChangeEmblemCooldownNotification() { }

	[CompilerGenerated]
	public LocalizedString get_ClanAlreadyProtect() { }

	[CompilerGenerated]
	public LocalizedString get_ClanAlreadyProtectNotification() { }

	[CompilerGenerated]
	public LocalizedString get_ClanAppointmentRankValidation() { }

	[CompilerGenerated]
	public LocalizedString get_ClanBattleJoinCooldown() { }

	[CompilerGenerated]
	public LocalizedString get_ClanBattleJoinUnavailableByRole() { }

	[CompilerGenerated]
	public LocalizedString get_ClanBetAlreadyHasBetValidation() { }

	[CompilerGenerated]
	public LocalizedString get_ClanCancelBet() { }

	[CompilerGenerated]
	public LocalizedString get_ClanConquest() { }

	[CompilerGenerated]
	public LocalizedString get_ClanConquestShort() { }

	[CompilerGenerated]
	public ReadOnly<Money, String> get_ClanCreateConfirmationButton() { }

	[CompilerGenerated]
	public Text get_ClanEditConfirmationButton() { }

	[CompilerGenerated]
	public LocalizedString get_ClanNotFoundNotification() { }

	[CompilerGenerated]
	public LocalizedString get_ClanRequestsErrorNotification() { }

	[CompilerGenerated]
	public LocalizedString get_ClanRequestsIsEmpty() { }

	[CompilerGenerated]
	public LocalizedString get_ClanRequestsLimitNotification() { }

	[CompilerGenerated]
	public LocalizedString get_ClanRequestsNotAvailable() { }

	[CompilerGenerated]
	public Text get_ClanTransferCoinsNotEnough() { }

	[CompilerGenerated]
	public ReadOnly<Money> get_ClanTransferCoinsNotLessMin() { }

	[CompilerGenerated]
	public LocalizedString get_EnterTypeErrorNotification() { }

	[CompilerGenerated]
	public LocalizedString get_HasNotRightsToInvite() { }

	[CompilerGenerated]
	public LocalizedString get_InviteInCityNotAvailable() { }

	[CompilerGenerated]
	public LocalizedString get_InviteSentNotification() { }

	[CompilerGenerated]
	public LocalizedString get_JoinErrorNotification() { }

	[CompilerGenerated]
	public LocalizedString get_KickByRankValidationNotification() { }

	[CompilerGenerated]
	public LocalizedString get_KickHimselfAsLeaderNotAvailableNotification() { }

	[CompilerGenerated]
	public LocalizedString get_MembersLimitNotification() { }

	[CompilerGenerated]
	public LocalizedString get_ModalCancelBetCancel() { }

	[CompilerGenerated]
	public LocalizedString get_ModalCancelBetConfirm() { }

	[CompilerGenerated]
	public Text get_ModalCancelBetDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ModalCancelBetHeader() { }

	[CompilerGenerated]
	public LocalizedString get_ModalChooseTimeDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ModalChooseTimeHeader() { }

	[CompilerGenerated]
	public LocalizedString get_ModalInviteButton() { }

	[CompilerGenerated]
	public LocalizedString get_ModalInviteHeader() { }

	[CompilerGenerated]
	public LocalizedString get_ModalKickDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ModalKickHeader() { }

	[CompilerGenerated]
	public LocalizedString get_ModalLeaveDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ModalLeaveHeader() { }

	[CompilerGenerated]
	public LocalizedString get_ModalMakeLeaderDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ModalMakeLeaderHeader() { }

	[CompilerGenerated]
	public Text get_ModalNoneVehicleDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ModalNoneVehicleHeader() { }

	[CompilerGenerated]
	public Text get_ModalTransferCoinsDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ModalTransferCoinsHeader() { }

	[CompilerGenerated]
	public Text get_ModalTransferCoinsNotEnoughMoney() { }

	[CompilerGenerated]
	public Text get_NameCannotBeChangedAnymore() { }

	[CompilerGenerated]
	public Text get_NameInvalidCharsValidation() { }

	[CompilerGenerated]
	public Text<Int32> get_NameLengthValidation() { }

	[CompilerGenerated]
	public Text get_NameNumbersOnlyValidation() { }

	[CompilerGenerated]
	public Text get_NameOccupiedValidation() { }

	[CompilerGenerated]
	public Text get_NameSpacesValidation() { }

	[CompilerGenerated]
	public LocalizedString get_NicknameHimself() { }

	[CompilerGenerated]
	public LocalizedString get_NotEnoughMoneyNotification() { }

	[CompilerGenerated]
	public LocalizedString get_NotEnoughRights() { }

	[CompilerGenerated]
	public LocalizedString get_OnlyPositiveValueValidation() { }

	[CompilerGenerated]
	public LocalizedString get_ParticipantIsOnClanBattle() { }

	[CompilerGenerated]
	public LocalizedString get_ParticipantStatusInRealm() { }

	[CompilerGenerated]
	public LocalizedString get_PublicIdLengthValidation() { }

	[CompilerGenerated]
	public LocalizedString get_PublicIdMaxValueValidation() { }

	[CompilerGenerated]
	public LocalizedString get_PublicIdOnlyNumbersValidation() { }

	[CompilerGenerated]
	public LocalizedString get_SelfInviteValidation() { }

	[CompilerGenerated]
	public LocalizedString get_SetRankValidationNotification() { }

	[CompilerGenerated]
	public LocalizedString get_SuccessfullyJoined() { }

	[CompilerGenerated]
	public Text get_TagInvalidCharsValidation() { }

	[CompilerGenerated]
	public ReadOnly<Int32> get_TagLengthValidation() { }

	[CompilerGenerated]
	public Text get_TagOccupiedValidation() { }

	[CompilerGenerated]
	public LocalizedString get_UserBusyNotification() { }

	[CompilerGenerated]
	public LocalizedString get_UserInClanValidation() { }

	[CompilerGenerated]
	public LocalizedString get_UserInvitesLimitValidation() { }

	[CompilerGenerated]
	public LocalizedString get_UserJoinCooldownNotification() { }

	[CompilerGenerated]
	public LocalizedString get_UserNotFoundValidation() { }

	[CompilerGenerated]
	public LocalizedString get_UserRequestsLimitNotification() { }

	[CompilerGenerated]
	public LocalizedString get_YouAreNotInClan() { }

	public LocalizedString GetError(string resultAsLeft, string messageName) { }

	public LocalizedString GetError(string resultAsLeft) { }

	[CompilerGenerated]
	private void set_AppointmentTime(ReadOnly<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_AttemptsLimit(ReadOnly<Int64> value) { }

	[CompilerGenerated]
	private void set_BetAlreadyPlacedValidationNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_BetHasBeenMade(LocalizedString value) { }

	[CompilerGenerated]
	private void set_BetTimeValidationNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ChangeEmblemCooldownNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanAlreadyProtect(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanAlreadyProtectNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanAppointmentRankValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanBattleJoinCooldown(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanBattleJoinUnavailableByRole(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanBetAlreadyHasBetValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanCancelBet(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanConquest(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanConquestShort(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanCreateConfirmationButton(ReadOnly<Money, String> value) { }

	[CompilerGenerated]
	private void set_ClanEditConfirmationButton(Text value) { }

	[CompilerGenerated]
	private void set_ClanNotFoundNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanRequestsErrorNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanRequestsIsEmpty(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanRequestsLimitNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanRequestsNotAvailable(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ClanTransferCoinsNotEnough(Text value) { }

	[CompilerGenerated]
	private void set_ClanTransferCoinsNotLessMin(ReadOnly<Money> value) { }

	[CompilerGenerated]
	private void set_EnterTypeErrorNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_HasNotRightsToInvite(LocalizedString value) { }

	[CompilerGenerated]
	private void set_InviteInCityNotAvailable(LocalizedString value) { }

	[CompilerGenerated]
	private void set_InviteSentNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_JoinErrorNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_KickByRankValidationNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_KickHimselfAsLeaderNotAvailableNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_MembersLimitNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalCancelBetCancel(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalCancelBetConfirm(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalCancelBetDescription(Text value) { }

	[CompilerGenerated]
	private void set_ModalCancelBetHeader(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalChooseTimeDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalChooseTimeHeader(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalInviteButton(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalInviteHeader(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalKickDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalKickHeader(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalLeaveDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalLeaveHeader(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalMakeLeaderDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalMakeLeaderHeader(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalNoneVehicleDescription(Text value) { }

	[CompilerGenerated]
	private void set_ModalNoneVehicleHeader(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalTransferCoinsDescription(Text value) { }

	[CompilerGenerated]
	private void set_ModalTransferCoinsHeader(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalTransferCoinsNotEnoughMoney(Text value) { }

	[CompilerGenerated]
	private void set_NameCannotBeChangedAnymore(Text value) { }

	[CompilerGenerated]
	private void set_NameInvalidCharsValidation(Text value) { }

	[CompilerGenerated]
	private void set_NameLengthValidation(Text<Int32> value) { }

	[CompilerGenerated]
	private void set_NameNumbersOnlyValidation(Text value) { }

	[CompilerGenerated]
	private void set_NameOccupiedValidation(Text value) { }

	[CompilerGenerated]
	private void set_NameSpacesValidation(Text value) { }

	[CompilerGenerated]
	private void set_NicknameHimself(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NotEnoughMoneyNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NotEnoughRights(LocalizedString value) { }

	[CompilerGenerated]
	private void set_OnlyPositiveValueValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ParticipantIsOnClanBattle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ParticipantStatusInRealm(LocalizedString value) { }

	[CompilerGenerated]
	private void set_PublicIdLengthValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_PublicIdMaxValueValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_PublicIdOnlyNumbersValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SelfInviteValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SetRankValidationNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SuccessfullyJoined(LocalizedString value) { }

	[CompilerGenerated]
	private void set_TagInvalidCharsValidation(Text value) { }

	[CompilerGenerated]
	private void set_TagLengthValidation(ReadOnly<Int32> value) { }

	[CompilerGenerated]
	private void set_TagOccupiedValidation(Text value) { }

	[CompilerGenerated]
	private void set_UserBusyNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UserInClanValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UserInvitesLimitValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UserJoinCooldownNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UserNotFoundValidation(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UserRequestsLimitNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_YouAreNotInClan(LocalizedString value) { }

}


//Type is in global namespace

public class InputActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	internal struct BattleActions
	{
		private InputActions m_Wrapper; //Field offset: 0x0

		public InputAction Back
		{
			 get { } //Length: 29
		}

		public InputAction BecomeRobber
		{
			 get { } //Length: 29
		}

		public InputAction CarSkinZoomInOut
		{
			 get { } //Length: 29
		}

		public InputAction Chat
		{
			 get { } //Length: 29
		}

		public InputAction CheatUiVisual
		{
			 get { } //Length: 29
		}

		public InputAction Clan
		{
			 get { } //Length: 29
		}

		public InputAction ClanEdit
		{
			 get { } //Length: 29
		}

		public InputAction ClanShowdown
		{
			 get { } //Length: 29
		}

		public InputAction CloseLaptop
		{
			 get { } //Length: 29
		}

		public InputAction ClosePartyManager
		{
			 get { } //Length: 29
		}

		public InputAction Codex
		{
			 get { } //Length: 29
		}

		public InputAction DeleteHold
		{
			 get { } //Length: 29
		}

		public InputAction Emotion
		{
			 get { } //Length: 29
		}

		public bool enabled
		{
			 get { } //Length: 40
		}

		public InputAction FastMoveInventory
		{
			 get { } //Length: 29
		}

		public InputAction ForceKnockoutEnd
		{
			 get { } //Length: 29
		}

		public InputAction HintNext
		{
			 get { } //Length: 29
		}

		public InputAction HintPrev
		{
			 get { } //Length: 29
		}

		public InputAction Inventory
		{
			 get { } //Length: 29
		}

		public InputAction Look
		{
			 get { } //Length: 29
		}

		public InputAction Mail
		{
			 get { } //Length: 29
		}

		public InputAction Map
		{
			 get { } //Length: 29
		}

		public InputAction OfferBribe
		{
			 get { } //Length: 29
		}

		public InputAction OpenBuff
		{
			 get { } //Length: 29
		}

		public InputAction PartyManager
		{
			 get { } //Length: 29
		}

		public InputAction PointerPosition
		{
			 get { } //Length: 29
		}

		public InputAction PopupConfirm
		{
			 get { } //Length: 29
		}

		public InputAction PopupDecline
		{
			 get { } //Length: 29
		}

		public InputAction ResetSettings
		{
			 get { } //Length: 29
		}

		public InputAction RevokeAllBets
		{
			 get { } //Length: 29
		}

		public InputAction Scroll
		{
			 get { } //Length: 29
		}

		public InputAction ShowCursor
		{
			 get { } //Length: 29
		}

		public InputAction SideMenu
		{
			 get { } //Length: 29
		}

		public InputAction Slot1
		{
			 get { } //Length: 29
		}

		public InputAction Slot2
		{
			 get { } //Length: 29
		}

		public InputAction Slot3
		{
			 get { } //Length: 29
		}

		public InputAction Slot4
		{
			 get { } //Length: 29
		}

		public InputAction Slot5
		{
			 get { } //Length: 29
		}

		public InputAction Slot6
		{
			 get { } //Length: 29
		}

		public InputAction Slot7
		{
			 get { } //Length: 29
		}

		public InputAction Slot8
		{
			 get { } //Length: 29
		}

		public InputAction SplitOnDrop
		{
			 get { } //Length: 29
		}

		public InputAction Submit
		{
			 get { } //Length: 29
		}

		public InputAction SurrenderArresting
		{
			 get { } //Length: 29
		}

		public InputAction SurrenderOrder
		{
			 get { } //Length: 29
		}

		public InputAction TalkDown
		{
			 get { } //Length: 29
		}

		public InputAction TalkSkip
		{
			 get { } //Length: 29
		}

		public InputAction TalkUp
		{
			 get { } //Length: 29
		}

		public InputAction TouchFirstPosition
		{
			 get { } //Length: 29
		}

		public InputAction TouchSecondContactPress
		{
			 get { } //Length: 29
		}

		public InputAction TouchSecondContactRelease
		{
			 get { } //Length: 29
		}

		public InputAction TouchSecondPosition
		{
			 get { } //Length: 29
		}

		public InputAction TransferHold
		{
			 get { } //Length: 29
		}

		public InputAction Use
		{
			 get { } //Length: 29
		}

		public InputAction UseHold
		{
			 get { } //Length: 29
		}

		public InputAction VendorTree
		{
			 get { } //Length: 29
		}

		public InputAction VoiceChat
		{
			 get { } //Length: 29
		}

		public InputAction ZoomIn
		{
			 get { } //Length: 29
		}

		public InputAction ZoomOut
		{
			 get { } //Length: 29
		}

		public BattleActions(InputActions wrapper) { }

		public void AddCallbacks(IBattleActions instance) { }

		public void Disable() { }

		public void Enable() { }

		public InputActionMap Get() { }

		public InputAction get_Back() { }

		public InputAction get_BecomeRobber() { }

		public InputAction get_CarSkinZoomInOut() { }

		public InputAction get_Chat() { }

		public InputAction get_CheatUiVisual() { }

		public InputAction get_Clan() { }

		public InputAction get_ClanEdit() { }

		public InputAction get_ClanShowdown() { }

		public InputAction get_CloseLaptop() { }

		public InputAction get_ClosePartyManager() { }

		public InputAction get_Codex() { }

		public InputAction get_DeleteHold() { }

		public InputAction get_Emotion() { }

		public bool get_enabled() { }

		public InputAction get_FastMoveInventory() { }

		public InputAction get_ForceKnockoutEnd() { }

		public InputAction get_HintNext() { }

		public InputAction get_HintPrev() { }

		public InputAction get_Inventory() { }

		public InputAction get_Look() { }

		public InputAction get_Mail() { }

		public InputAction get_Map() { }

		public InputAction get_OfferBribe() { }

		public InputAction get_OpenBuff() { }

		public InputAction get_PartyManager() { }

		public InputAction get_PointerPosition() { }

		public InputAction get_PopupConfirm() { }

		public InputAction get_PopupDecline() { }

		public InputAction get_ResetSettings() { }

		public InputAction get_RevokeAllBets() { }

		public InputAction get_Scroll() { }

		public InputAction get_ShowCursor() { }

		public InputAction get_SideMenu() { }

		public InputAction get_Slot1() { }

		public InputAction get_Slot2() { }

		public InputAction get_Slot3() { }

		public InputAction get_Slot4() { }

		public InputAction get_Slot5() { }

		public InputAction get_Slot6() { }

		public InputAction get_Slot7() { }

		public InputAction get_Slot8() { }

		public InputAction get_SplitOnDrop() { }

		public InputAction get_Submit() { }

		public InputAction get_SurrenderArresting() { }

		public InputAction get_SurrenderOrder() { }

		public InputAction get_TalkDown() { }

		public InputAction get_TalkSkip() { }

		public InputAction get_TalkUp() { }

		public InputAction get_TouchFirstPosition() { }

		public InputAction get_TouchSecondContactPress() { }

		public InputAction get_TouchSecondContactRelease() { }

		public InputAction get_TouchSecondPosition() { }

		public InputAction get_TransferHold() { }

		public InputAction get_Use() { }

		public InputAction get_UseHold() { }

		public InputAction get_VendorTree() { }

		public InputAction get_VoiceChat() { }

		public InputAction get_ZoomIn() { }

		public InputAction get_ZoomOut() { }

		public static InputActionMap op_Implicit(BattleActions set) { }

		public void RemoveCallbacks(IBattleActions instance) { }

		public void SetCallbacks(IBattleActions instance) { }

		private void UnregisterCallbacks(IBattleActions instance) { }

	}

	internal struct CharacterControlActions
	{
		private InputActions m_Wrapper; //Field offset: 0x0

		public InputAction ActiveBollard
		{
			 get { } //Length: 29
		}

		public InputAction Aim
		{
			 get { } //Length: 29
		}

		public InputAction CarBurnout
		{
			 get { } //Length: 29
		}

		public InputAction CarHandBrake
		{
			 get { } //Length: 29
		}

		public InputAction CarHorn
		{
			 get { } //Length: 29
		}

		public InputAction CarMove
		{
			 get { } //Length: 29
		}

		public InputAction Crouch
		{
			 get { } //Length: 29
		}

		public InputAction DropCargo
		{
			 get { } //Length: 29
		}

		public bool enabled
		{
			 get { } //Length: 40
		}

		public InputAction HelicopterDeltaMouse
		{
			 get { } //Length: 29
		}

		public InputAction HelicopterPitchRollCod
		{
			 get { } //Length: 29
		}

		public InputAction HelicopterPitchRollGTA
		{
			 get { } //Length: 29
		}

		public InputAction HelicopterRMBCoD
		{
			 get { } //Length: 29
		}

		public InputAction HelicopterRMBGTA
		{
			 get { } //Length: 29
		}

		public InputAction HelicopterThrustCoD
		{
			 get { } //Length: 29
		}

		public InputAction HelicopterThrustGTA
		{
			 get { } //Length: 29
		}

		public InputAction HelicopterYawGTA
		{
			 get { } //Length: 29
		}

		public InputAction Jump
		{
			 get { } //Length: 29
		}

		public InputAction MeleeAttack
		{
			 get { } //Length: 29
		}

		public InputAction Move
		{
			 get { } //Length: 29
		}

		public InputAction NextItem
		{
			 get { } //Length: 29
		}

		public InputAction PingMark
		{
			 get { } //Length: 29
		}

		public InputAction PocketQuickSlot0
		{
			 get { } //Length: 29
		}

		public InputAction PocketQuickSlot1
		{
			 get { } //Length: 29
		}

		public InputAction PocketQuickSlot2
		{
			 get { } //Length: 29
		}

		public InputAction PocketQuickSlot3
		{
			 get { } //Length: 29
		}

		public InputAction PrevItem
		{
			 get { } //Length: 29
		}

		public InputAction RadioNextStation
		{
			 get { } //Length: 29
		}

		public InputAction Shot
		{
			 get { } //Length: 29
		}

		public InputAction Siren
		{
			 get { } //Length: 29
		}

		public InputAction Sprint
		{
			 get { } //Length: 29
		}

		public InputAction Surrender
		{
			 get { } //Length: 29
		}

		public InputAction SwitchAimShoulder
		{
			 get { } //Length: 29
		}

		public InputAction ToggleSelectedItem
		{
			 get { } //Length: 29
		}

		public InputAction TurnAimMode
		{
			 get { } //Length: 29
		}

		public InputAction WeaponQuickSlot0
		{
			 get { } //Length: 29
		}

		public InputAction WeaponQuickSlot1
		{
			 get { } //Length: 29
		}

		public InputAction WeaponReload
		{
			 get { } //Length: 29
		}

		public CharacterControlActions(InputActions wrapper) { }

		public void AddCallbacks(ICharacterControlActions instance) { }

		public void Disable() { }

		public void Enable() { }

		public InputActionMap Get() { }

		public InputAction get_ActiveBollard() { }

		public InputAction get_Aim() { }

		public InputAction get_CarBurnout() { }

		public InputAction get_CarHandBrake() { }

		public InputAction get_CarHorn() { }

		public InputAction get_CarMove() { }

		public InputAction get_Crouch() { }

		public InputAction get_DropCargo() { }

		public bool get_enabled() { }

		public InputAction get_HelicopterDeltaMouse() { }

		public InputAction get_HelicopterPitchRollCod() { }

		public InputAction get_HelicopterPitchRollGTA() { }

		public InputAction get_HelicopterRMBCoD() { }

		public InputAction get_HelicopterRMBGTA() { }

		public InputAction get_HelicopterThrustCoD() { }

		public InputAction get_HelicopterThrustGTA() { }

		public InputAction get_HelicopterYawGTA() { }

		public InputAction get_Jump() { }

		public InputAction get_MeleeAttack() { }

		public InputAction get_Move() { }

		public InputAction get_NextItem() { }

		public InputAction get_PingMark() { }

		public InputAction get_PocketQuickSlot0() { }

		public InputAction get_PocketQuickSlot1() { }

		public InputAction get_PocketQuickSlot2() { }

		public InputAction get_PocketQuickSlot3() { }

		public InputAction get_PrevItem() { }

		public InputAction get_RadioNextStation() { }

		public InputAction get_Shot() { }

		public InputAction get_Siren() { }

		public InputAction get_Sprint() { }

		public InputAction get_Surrender() { }

		public InputAction get_SwitchAimShoulder() { }

		public InputAction get_ToggleSelectedItem() { }

		public InputAction get_TurnAimMode() { }

		public InputAction get_WeaponQuickSlot0() { }

		public InputAction get_WeaponQuickSlot1() { }

		public InputAction get_WeaponReload() { }

		public static InputActionMap op_Implicit(CharacterControlActions set) { }

		public void RemoveCallbacks(ICharacterControlActions instance) { }

		public void SetCallbacks(ICharacterControlActions instance) { }

		private void UnregisterCallbacks(ICharacterControlActions instance) { }

	}

	internal interface IBattleActions
	{

		public void OnBack(CallbackContext context) { }

		public void OnBecomeRobber(CallbackContext context) { }

		public void OnCarSkinZoomInOut(CallbackContext context) { }

		public void OnChat(CallbackContext context) { }

		public void OnCheatUiVisual(CallbackContext context) { }

		public void OnClan(CallbackContext context) { }

		public void OnClanEdit(CallbackContext context) { }

		public void OnClanShowdown(CallbackContext context) { }

		public void OnCloseLaptop(CallbackContext context) { }

		public void OnClosePartyManager(CallbackContext context) { }

		public void OnCodex(CallbackContext context) { }

		public void OnDeleteHold(CallbackContext context) { }

		public void OnEmotion(CallbackContext context) { }

		public void OnFastMoveInventory(CallbackContext context) { }

		public void OnForceKnockoutEnd(CallbackContext context) { }

		public void OnHintNext(CallbackContext context) { }

		public void OnHintPrev(CallbackContext context) { }

		public void OnInventory(CallbackContext context) { }

		public void OnLook(CallbackContext context) { }

		public void OnMail(CallbackContext context) { }

		public void OnMap(CallbackContext context) { }

		public void OnOfferBribe(CallbackContext context) { }

		public void OnOpenBuff(CallbackContext context) { }

		public void OnPartyManager(CallbackContext context) { }

		public void OnPointerPosition(CallbackContext context) { }

		public void OnPopupConfirm(CallbackContext context) { }

		public void OnPopupDecline(CallbackContext context) { }

		public void OnResetSettings(CallbackContext context) { }

		public void OnRevokeAllBets(CallbackContext context) { }

		public void OnScroll(CallbackContext context) { }

		public void OnShowCursor(CallbackContext context) { }

		public void OnSideMenu(CallbackContext context) { }

		public void OnSlot1(CallbackContext context) { }

		public void OnSlot2(CallbackContext context) { }

		public void OnSlot3(CallbackContext context) { }

		public void OnSlot4(CallbackContext context) { }

		public void OnSlot5(CallbackContext context) { }

		public void OnSlot6(CallbackContext context) { }

		public void OnSlot7(CallbackContext context) { }

		public void OnSlot8(CallbackContext context) { }

		public void OnSplitOnDrop(CallbackContext context) { }

		public void OnSubmit(CallbackContext context) { }

		public void OnSurrenderArresting(CallbackContext context) { }

		public void OnSurrenderOrder(CallbackContext context) { }

		public void OnTalkDown(CallbackContext context) { }

		public void OnTalkSkip(CallbackContext context) { }

		public void OnTalkUp(CallbackContext context) { }

		public void OnTouchFirstPosition(CallbackContext context) { }

		public void OnTouchSecondContactPress(CallbackContext context) { }

		public void OnTouchSecondContactRelease(CallbackContext context) { }

		public void OnTouchSecondPosition(CallbackContext context) { }

		public void OnTransferHold(CallbackContext context) { }

		public void OnUse(CallbackContext context) { }

		public void OnUseHold(CallbackContext context) { }

		public void OnVendorTree(CallbackContext context) { }

		public void OnVoiceChat(CallbackContext context) { }

		public void OnZoomIn(CallbackContext context) { }

		public void OnZoomOut(CallbackContext context) { }

	}

	internal interface ICharacterControlActions
	{

		public void OnActiveBollard(CallbackContext context) { }

		public void OnAim(CallbackContext context) { }

		public void OnCarBurnout(CallbackContext context) { }

		public void OnCarHandBrake(CallbackContext context) { }

		public void OnCarHorn(CallbackContext context) { }

		public void OnCarMove(CallbackContext context) { }

		public void OnCrouch(CallbackContext context) { }

		public void OnDropCargo(CallbackContext context) { }

		public void OnHelicopterDeltaMouse(CallbackContext context) { }

		public void OnHelicopterPitchRollCod(CallbackContext context) { }

		public void OnHelicopterPitchRollGTA(CallbackContext context) { }

		public void OnHelicopterRMBCoD(CallbackContext context) { }

		public void OnHelicopterRMBGTA(CallbackContext context) { }

		public void OnHelicopterThrustCoD(CallbackContext context) { }

		public void OnHelicopterThrustGTA(CallbackContext context) { }

		public void OnHelicopterYawGTA(CallbackContext context) { }

		public void OnJump(CallbackContext context) { }

		public void OnMeleeAttack(CallbackContext context) { }

		public void OnMove(CallbackContext context) { }

		public void OnNextItem(CallbackContext context) { }

		public void OnPingMark(CallbackContext context) { }

		public void OnPocketQuickSlot0(CallbackContext context) { }

		public void OnPocketQuickSlot1(CallbackContext context) { }

		public void OnPocketQuickSlot2(CallbackContext context) { }

		public void OnPocketQuickSlot3(CallbackContext context) { }

		public void OnPrevItem(CallbackContext context) { }

		public void OnRadioNextStation(CallbackContext context) { }

		public void OnShot(CallbackContext context) { }

		public void OnSiren(CallbackContext context) { }

		public void OnSprint(CallbackContext context) { }

		public void OnSurrender(CallbackContext context) { }

		public void OnSwitchAimShoulder(CallbackContext context) { }

		public void OnToggleSelectedItem(CallbackContext context) { }

		public void OnTurnAimMode(CallbackContext context) { }

		public void OnWeaponQuickSlot0(CallbackContext context) { }

		public void OnWeaponQuickSlot1(CallbackContext context) { }

		public void OnWeaponReload(CallbackContext context) { }

	}

	internal interface IObserverActions
	{

		public void OnFovAccelerationDown(CallbackContext context) { }

		public void OnFovAccelerationUp(CallbackContext context) { }

		public void OnFovDown(CallbackContext context) { }

		public void OnFovUp(CallbackContext context) { }

		public void OnLook(CallbackContext context) { }

		public void OnMouseVisibleToggle(CallbackContext context) { }

		public void OnMove(CallbackContext context) { }

		public void OnMoveAcceleration(CallbackContext context) { }

		public void OnMoveAccelerationDown(CallbackContext context) { }

		public void OnMoveAccelerationUp(CallbackContext context) { }

		public void OnMoveDown(CallbackContext context) { }

		public void OnMoveSpeedDown(CallbackContext context) { }

		public void OnMoveSpeedUp(CallbackContext context) { }

		public void OnMoveUp(CallbackContext context) { }

		public void OnMoveXZToggle(CallbackContext context) { }

		public void OnRotateAccelerationDown(CallbackContext context) { }

		public void OnRotateAccelerationUp(CallbackContext context) { }

		public void OnRotateSpeedDown(CallbackContext context) { }

		public void OnRotateSpeedUp(CallbackContext context) { }

	}

	internal interface IUIActions
	{

		public void OnAnyAction(CallbackContext context) { }

		public void OnAnyKey(CallbackContext context) { }

		public void OnCancel(CallbackContext context) { }

		public void OnClick(CallbackContext context) { }

		public void OnClickRelease(CallbackContext context) { }

		public void OnClientBuildInspector(CallbackContext context) { }

		public void OnMiddleClick(CallbackContext context) { }

		public void OnNavigate(CallbackContext context) { }

		public void OnNextTab(CallbackContext context) { }

		public void OnPoint(CallbackContext context) { }

		public void OnRightClick(CallbackContext context) { }

		public void OnScrollWheel(CallbackContext context) { }

		public void OnShiftModifier(CallbackContext context) { }

		public void OnSubmit(CallbackContext context) { }

		public void OnSubmitHold(CallbackContext context) { }

		public void OnTap(CallbackContext context) { }

		public void OnTrackedDeviceOrientation(CallbackContext context) { }

		public void OnTrackedDevicePosition(CallbackContext context) { }

	}

	internal struct ObserverActions
	{
		private InputActions m_Wrapper; //Field offset: 0x0

		public bool enabled
		{
			 get { } //Length: 40
		}

		public InputAction FovAccelerationDown
		{
			 get { } //Length: 29
		}

		public InputAction FovAccelerationUp
		{
			 get { } //Length: 29
		}

		public InputAction FovDown
		{
			 get { } //Length: 29
		}

		public InputAction FovUp
		{
			 get { } //Length: 29
		}

		public InputAction Look
		{
			 get { } //Length: 29
		}

		public InputAction MouseVisibleToggle
		{
			 get { } //Length: 29
		}

		public InputAction Move
		{
			 get { } //Length: 29
		}

		public InputAction MoveAcceleration
		{
			 get { } //Length: 29
		}

		public InputAction MoveAccelerationDown
		{
			 get { } //Length: 29
		}

		public InputAction MoveAccelerationUp
		{
			 get { } //Length: 29
		}

		public InputAction MoveDown
		{
			 get { } //Length: 29
		}

		public InputAction MoveSpeedDown
		{
			 get { } //Length: 29
		}

		public InputAction MoveSpeedUp
		{
			 get { } //Length: 29
		}

		public InputAction MoveUp
		{
			 get { } //Length: 29
		}

		public InputAction MoveXZToggle
		{
			 get { } //Length: 29
		}

		public InputAction RotateAccelerationDown
		{
			 get { } //Length: 29
		}

		public InputAction RotateAccelerationUp
		{
			 get { } //Length: 29
		}

		public InputAction RotateSpeedDown
		{
			 get { } //Length: 29
		}

		public InputAction RotateSpeedUp
		{
			 get { } //Length: 29
		}

		public ObserverActions(InputActions wrapper) { }

		public void AddCallbacks(IObserverActions instance) { }

		public void Disable() { }

		public void Enable() { }

		public InputActionMap Get() { }

		public bool get_enabled() { }

		public InputAction get_FovAccelerationDown() { }

		public InputAction get_FovAccelerationUp() { }

		public InputAction get_FovDown() { }

		public InputAction get_FovUp() { }

		public InputAction get_Look() { }

		public InputAction get_MouseVisibleToggle() { }

		public InputAction get_Move() { }

		public InputAction get_MoveAcceleration() { }

		public InputAction get_MoveAccelerationDown() { }

		public InputAction get_MoveAccelerationUp() { }

		public InputAction get_MoveDown() { }

		public InputAction get_MoveSpeedDown() { }

		public InputAction get_MoveSpeedUp() { }

		public InputAction get_MoveUp() { }

		public InputAction get_MoveXZToggle() { }

		public InputAction get_RotateAccelerationDown() { }

		public InputAction get_RotateAccelerationUp() { }

		public InputAction get_RotateSpeedDown() { }

		public InputAction get_RotateSpeedUp() { }

		public static InputActionMap op_Implicit(ObserverActions set) { }

		public void RemoveCallbacks(IObserverActions instance) { }

		public void SetCallbacks(IObserverActions instance) { }

		private void UnregisterCallbacks(IObserverActions instance) { }

	}

	internal struct UIActions
	{
		private InputActions m_Wrapper; //Field offset: 0x0

		public InputAction AnyAction
		{
			 get { } //Length: 29
		}

		public InputAction AnyKey
		{
			 get { } //Length: 29
		}

		public InputAction Cancel
		{
			 get { } //Length: 26
		}

		public InputAction Click
		{
			 get { } //Length: 26
		}

		public InputAction ClickRelease
		{
			 get { } //Length: 26
		}

		public InputAction ClientBuildInspector
		{
			 get { } //Length: 29
		}

		public bool enabled
		{
			 get { } //Length: 37
		}

		public InputAction MiddleClick
		{
			 get { } //Length: 26
		}

		public InputAction Navigate
		{
			 get { } //Length: 26
		}

		public InputAction NextTab
		{
			 get { } //Length: 29
		}

		public InputAction Point
		{
			 get { } //Length: 26
		}

		public InputAction RightClick
		{
			 get { } //Length: 26
		}

		public InputAction ScrollWheel
		{
			 get { } //Length: 26
		}

		public InputAction ShiftModifier
		{
			 get { } //Length: 29
		}

		public InputAction Submit
		{
			 get { } //Length: 26
		}

		public InputAction SubmitHold
		{
			 get { } //Length: 26
		}

		public InputAction Tap
		{
			 get { } //Length: 29
		}

		public InputAction TrackedDeviceOrientation
		{
			 get { } //Length: 29
		}

		public InputAction TrackedDevicePosition
		{
			 get { } //Length: 26
		}

		public UIActions(InputActions wrapper) { }

		public void AddCallbacks(IUIActions instance) { }

		public void Disable() { }

		public void Enable() { }

		public InputActionMap Get() { }

		public InputAction get_AnyAction() { }

		public InputAction get_AnyKey() { }

		public InputAction get_Cancel() { }

		public InputAction get_Click() { }

		public InputAction get_ClickRelease() { }

		public InputAction get_ClientBuildInspector() { }

		public bool get_enabled() { }

		public InputAction get_MiddleClick() { }

		public InputAction get_Navigate() { }

		public InputAction get_NextTab() { }

		public InputAction get_Point() { }

		public InputAction get_RightClick() { }

		public InputAction get_ScrollWheel() { }

		public InputAction get_ShiftModifier() { }

		public InputAction get_Submit() { }

		public InputAction get_SubmitHold() { }

		public InputAction get_Tap() { }

		public InputAction get_TrackedDeviceOrientation() { }

		public InputAction get_TrackedDevicePosition() { }

		public static InputActionMap op_Implicit(UIActions set) { }

		public void RemoveCallbacks(IUIActions instance) { }

		public void SetCallbacks(IUIActions instance) { }

		private void UnregisterCallbacks(IUIActions instance) { }

	}

	[CompilerGenerated]
	private readonly InputActionAsset <asset>k__BackingField; //Field offset: 0x10
	private readonly InputActionMap m_UI; //Field offset: 0x18
	private List<IUIActions> m_UIActionsCallbackInterfaces; //Field offset: 0x20
	private readonly InputAction m_UI_Navigate; //Field offset: 0x28
	private readonly InputAction m_UI_Submit; //Field offset: 0x30
	private readonly InputAction m_UI_SubmitHold; //Field offset: 0x38
	private readonly InputAction m_UI_Cancel; //Field offset: 0x40
	private readonly InputAction m_UI_Point; //Field offset: 0x48
	private readonly InputAction m_UI_Click; //Field offset: 0x50
	private readonly InputAction m_UI_ClickRelease; //Field offset: 0x58
	private readonly InputAction m_UI_ScrollWheel; //Field offset: 0x60
	private readonly InputAction m_UI_MiddleClick; //Field offset: 0x68
	private readonly InputAction m_UI_RightClick; //Field offset: 0x70
	private readonly InputAction m_UI_TrackedDevicePosition; //Field offset: 0x78
	private readonly InputAction m_UI_TrackedDeviceOrientation; //Field offset: 0x80
	private readonly InputAction m_UI_AnyKey; //Field offset: 0x88
	private readonly InputAction m_UI_NextTab; //Field offset: 0x90
	private readonly InputAction m_UI_ShiftModifier; //Field offset: 0x98
	private readonly InputAction m_UI_AnyAction; //Field offset: 0xA0
	private readonly InputAction m_UI_Tap; //Field offset: 0xA8
	private readonly InputAction m_UI_ClientBuildInspector; //Field offset: 0xB0
	private readonly InputActionMap m_Battle; //Field offset: 0xB8
	private List<IBattleActions> m_BattleActionsCallbackInterfaces; //Field offset: 0xC0
	private readonly InputAction m_Battle_Back; //Field offset: 0xC8
	private readonly InputAction m_Battle_BecomeRobber; //Field offset: 0xD0
	private readonly InputAction m_Battle_CarSkinZoomInOut; //Field offset: 0xD8
	private readonly InputAction m_Battle_Clan; //Field offset: 0xE0
	private readonly InputAction m_Battle_RevokeAllBets; //Field offset: 0xE8
	private readonly InputAction m_Battle_ClanShowdown; //Field offset: 0xF0
	private readonly InputAction m_Battle_Chat; //Field offset: 0xF8
	private readonly InputAction m_Battle_VoiceChat; //Field offset: 0x100
	private readonly InputAction m_Battle_CheatUiVisual; //Field offset: 0x108
	private readonly InputAction m_Battle_ClanEdit; //Field offset: 0x110
	private readonly InputAction m_Battle_CloseLaptop; //Field offset: 0x118
	private readonly InputAction m_Battle_ClosePartyManager; //Field offset: 0x120
	private readonly InputAction m_Battle_Codex; //Field offset: 0x128
	private readonly InputAction m_Battle_OpenBuff; //Field offset: 0x130
	private readonly InputAction m_Battle_Mail; //Field offset: 0x138
	private readonly InputAction m_Battle_VendorTree; //Field offset: 0x140
	private readonly InputAction m_Battle_FastMoveInventory; //Field offset: 0x148
	private readonly InputAction m_Battle_Emotion; //Field offset: 0x150
	private readonly InputAction m_Battle_ForceKnockoutEnd; //Field offset: 0x158
	private readonly InputAction m_Battle_HintNext; //Field offset: 0x160
	private readonly InputAction m_Battle_HintPrev; //Field offset: 0x168
	private readonly InputAction m_Battle_Inventory; //Field offset: 0x170
	private readonly InputAction m_Battle_Look; //Field offset: 0x178
	private readonly InputAction m_Battle_Map; //Field offset: 0x180
	private readonly InputAction m_Battle_PartyManager; //Field offset: 0x188
	private readonly InputAction m_Battle_PointerPosition; //Field offset: 0x190
	private readonly InputAction m_Battle_PopupConfirm; //Field offset: 0x198
	private readonly InputAction m_Battle_PopupDecline; //Field offset: 0x1A0
	private readonly InputAction m_Battle_ResetSettings; //Field offset: 0x1A8
	private readonly InputAction m_Battle_Scroll; //Field offset: 0x1B0
	private readonly InputAction m_Battle_SideMenu; //Field offset: 0x1B8
	private readonly InputAction m_Battle_Slot1; //Field offset: 0x1C0
	private readonly InputAction m_Battle_Slot2; //Field offset: 0x1C8
	private readonly InputAction m_Battle_Slot3; //Field offset: 0x1D0
	private readonly InputAction m_Battle_Slot4; //Field offset: 0x1D8
	private readonly InputAction m_Battle_Slot5; //Field offset: 0x1E0
	private readonly InputAction m_Battle_Slot6; //Field offset: 0x1E8
	private readonly InputAction m_Battle_Slot7; //Field offset: 0x1F0
	private readonly InputAction m_Battle_Slot8; //Field offset: 0x1F8
	private readonly InputAction m_Battle_SplitOnDrop; //Field offset: 0x200
	private readonly InputAction m_Battle_ShowCursor; //Field offset: 0x208
	private readonly InputAction m_Battle_Submit; //Field offset: 0x210
	private readonly InputAction m_Battle_OfferBribe; //Field offset: 0x218
	private readonly InputAction m_Battle_DeleteHold; //Field offset: 0x220
	private readonly InputAction m_Battle_TransferHold; //Field offset: 0x228
	private readonly InputAction m_Battle_SurrenderArresting; //Field offset: 0x230
	private readonly InputAction m_Battle_SurrenderOrder; //Field offset: 0x238
	private readonly InputAction m_Battle_TalkDown; //Field offset: 0x240
	private readonly InputAction m_Battle_TalkSkip; //Field offset: 0x248
	private readonly InputAction m_Battle_TalkUp; //Field offset: 0x250
	private readonly InputAction m_Battle_TouchFirstPosition; //Field offset: 0x258
	private readonly InputAction m_Battle_TouchSecondContactPress; //Field offset: 0x260
	private readonly InputAction m_Battle_TouchSecondContactRelease; //Field offset: 0x268
	private readonly InputAction m_Battle_TouchSecondPosition; //Field offset: 0x270
	private readonly InputAction m_Battle_UseHold; //Field offset: 0x278
	private readonly InputAction m_Battle_Use; //Field offset: 0x280
	private readonly InputAction m_Battle_ZoomIn; //Field offset: 0x288
	private readonly InputAction m_Battle_ZoomOut; //Field offset: 0x290
	private readonly InputActionMap m_Observer; //Field offset: 0x298
	private List<IObserverActions> m_ObserverActionsCallbackInterfaces; //Field offset: 0x2A0
	private readonly InputAction m_Observer_Move; //Field offset: 0x2A8
	private readonly InputAction m_Observer_Look; //Field offset: 0x2B0
	private readonly InputAction m_Observer_MoveDown; //Field offset: 0x2B8
	private readonly InputAction m_Observer_MoveUp; //Field offset: 0x2C0
	private readonly InputAction m_Observer_MoveXZToggle; //Field offset: 0x2C8
	private readonly InputAction m_Observer_MoveAcceleration; //Field offset: 0x2D0
	private readonly InputAction m_Observer_MouseVisibleToggle; //Field offset: 0x2D8
	private readonly InputAction m_Observer_MoveSpeedUp; //Field offset: 0x2E0
	private readonly InputAction m_Observer_MoveSpeedDown; //Field offset: 0x2E8
	private readonly InputAction m_Observer_MoveAccelerationUp; //Field offset: 0x2F0
	private readonly InputAction m_Observer_MoveAccelerationDown; //Field offset: 0x2F8
	private readonly InputAction m_Observer_RotateSpeedUp; //Field offset: 0x300
	private readonly InputAction m_Observer_RotateSpeedDown; //Field offset: 0x308
	private readonly InputAction m_Observer_RotateAccelerationUp; //Field offset: 0x310
	private readonly InputAction m_Observer_RotateAccelerationDown; //Field offset: 0x318
	private readonly InputAction m_Observer_FovUp; //Field offset: 0x320
	private readonly InputAction m_Observer_FovDown; //Field offset: 0x328
	private readonly InputAction m_Observer_FovAccelerationUp; //Field offset: 0x330
	private readonly InputAction m_Observer_FovAccelerationDown; //Field offset: 0x338
	private readonly InputActionMap m_CharacterControl; //Field offset: 0x340
	private List<ICharacterControlActions> m_CharacterControlActionsCallbackInterfaces; //Field offset: 0x348
	private readonly InputAction m_CharacterControl_ActiveBollard; //Field offset: 0x350
	private readonly InputAction m_CharacterControl_Aim; //Field offset: 0x358
	private readonly InputAction m_CharacterControl_CarBurnout; //Field offset: 0x360
	private readonly InputAction m_CharacterControl_CarHandBrake; //Field offset: 0x368
	private readonly InputAction m_CharacterControl_CarHorn; //Field offset: 0x370
	private readonly InputAction m_CharacterControl_CarMove; //Field offset: 0x378
	private readonly InputAction m_CharacterControl_Crouch; //Field offset: 0x380
	private readonly InputAction m_CharacterControl_DropCargo; //Field offset: 0x388
	private readonly InputAction m_CharacterControl_HelicopterPitchRollCod; //Field offset: 0x390
	private readonly InputAction m_CharacterControl_HelicopterThrustCoD; //Field offset: 0x398
	private readonly InputAction m_CharacterControl_HelicopterPitchRollGTA; //Field offset: 0x3A0
	private readonly InputAction m_CharacterControl_HelicopterRMBCoD; //Field offset: 0x3A8
	private readonly InputAction m_CharacterControl_HelicopterThrustGTA; //Field offset: 0x3B0
	private readonly InputAction m_CharacterControl_HelicopterYawGTA; //Field offset: 0x3B8
	private readonly InputAction m_CharacterControl_HelicopterRMBGTA; //Field offset: 0x3C0
	private readonly InputAction m_CharacterControl_HelicopterDeltaMouse; //Field offset: 0x3C8
	private readonly InputAction m_CharacterControl_Jump; //Field offset: 0x3D0
	private readonly InputAction m_CharacterControl_Move; //Field offset: 0x3D8
	private readonly InputAction m_CharacterControl_MeleeAttack; //Field offset: 0x3E0
	private readonly InputAction m_CharacterControl_PingMark; //Field offset: 0x3E8
	private readonly InputAction m_CharacterControl_PocketQuickSlot0; //Field offset: 0x3F0
	private readonly InputAction m_CharacterControl_PocketQuickSlot1; //Field offset: 0x3F8
	private readonly InputAction m_CharacterControl_PocketQuickSlot2; //Field offset: 0x400
	private readonly InputAction m_CharacterControl_PocketQuickSlot3; //Field offset: 0x408
	private readonly InputAction m_CharacterControl_RadioNextStation; //Field offset: 0x410
	private readonly InputAction m_CharacterControl_Siren; //Field offset: 0x418
	private readonly InputAction m_CharacterControl_Sprint; //Field offset: 0x420
	private readonly InputAction m_CharacterControl_Shot; //Field offset: 0x428
	private readonly InputAction m_CharacterControl_Surrender; //Field offset: 0x430
	private readonly InputAction m_CharacterControl_SwitchAimShoulder; //Field offset: 0x438
	private readonly InputAction m_CharacterControl_TurnAimMode; //Field offset: 0x440
	private readonly InputAction m_CharacterControl_WeaponReload; //Field offset: 0x448
	private readonly InputAction m_CharacterControl_WeaponQuickSlot0; //Field offset: 0x450
	private readonly InputAction m_CharacterControl_WeaponQuickSlot1; //Field offset: 0x458
	private readonly InputAction m_CharacterControl_ToggleSelectedItem; //Field offset: 0x460
	private readonly InputAction m_CharacterControl_NextItem; //Field offset: 0x468
	private readonly InputAction m_CharacterControl_PrevItem; //Field offset: 0x470
	private int m_KeyboardMouseSchemeIndex; //Field offset: 0x478
	private int m_TouchSchemeIndex; //Field offset: 0x47C
	private int m_EditorTouchSchemeIndex; //Field offset: 0x480

	public InputActionAsset asset
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleActions Battle
	{
		 get { } //Length: 32
	}

	public override Nullable<InputBinding> bindingMask
	{
		 get { } //Length: 76
		 set { } //Length: 91
	}

	public override IEnumerable<InputBinding> bindings
	{
		 get { } //Length: 29
	}

	public CharacterControlActions CharacterControl
	{
		 get { } //Length: 32
	}

	public override ReadOnlyArray<InputControlScheme> controlSchemes
	{
		 get { } //Length: 51
	}

	public override Nullable<ReadOnlyArray`1<InputDevice>> devices
	{
		 get { } //Length: 61
		 set { } //Length: 55
	}

	public InputControlScheme EditorTouchScheme
	{
		 get { } //Length: 200
	}

	public InputControlScheme KeyboardMouseScheme
	{
		 get { } //Length: 200
	}

	public ObserverActions Observer
	{
		 get { } //Length: 32
	}

	public InputControlScheme TouchScheme
	{
		 get { } //Length: 200
	}

	public UIActions UI
	{
		 get { } //Length: 32
	}

	public InputActions() { }

	public override bool Contains(InputAction action) { }

	public override void Disable() { }

	public override void Dispose() { }

	public override void Enable() { }

	protected virtual void Finalize() { }

	public override InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false) { }

	public override int FindBinding(InputBinding bindingMask, out InputAction action) { }

	[CompilerGenerated]
	public InputActionAsset get_asset() { }

	public BattleActions get_Battle() { }

	public override Nullable<InputBinding> get_bindingMask() { }

	public override IEnumerable<InputBinding> get_bindings() { }

	public CharacterControlActions get_CharacterControl() { }

	public override ReadOnlyArray<InputControlScheme> get_controlSchemes() { }

	public override Nullable<ReadOnlyArray`1<InputDevice>> get_devices() { }

	public InputControlScheme get_EditorTouchScheme() { }

	public InputControlScheme get_KeyboardMouseScheme() { }

	public ObserverActions get_Observer() { }

	public InputControlScheme get_TouchScheme() { }

	public UIActions get_UI() { }

	public override IEnumerator<InputAction> GetEnumerator() { }

	public override void set_bindingMask(Nullable<InputBinding> value) { }

	public override void set_devices(Nullable<ReadOnlyArray`1<InputDevice>> value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}


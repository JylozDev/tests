namespace Game.Battle.Entities.Shared;

public static class AnimatorId
{
	internal enum Event : byte
	{
		Enter = 1,
		Exit = 2,
		Update = 3,
		Punch = 10,
		ReloadIKAnimation = 11,
		ReloadPostCastSound = 12,
	}

	internal enum KnockdownDirection : int
	{
		Forward = 0,
		Backward = 1,
	}

	internal enum Layer : int
	{
		Movement = 0,
		Arms = 1,
		Action = 2,
		ActionUpperBody = 3,
	}

	internal enum State : int
	{
		HideUsableItemInHands = 0,
		Emotion = 1,
		Empty = 2,
		Reload = 3,
		HideWeaponInHands = 4,
		GroundedStatePostCast = 5,
		SuspendGrenadeAffliction = 6,
		HideCargoInHands = 7,
		BreakCollider = 8,
		StartStopMovement = 9,
		MeleeAttack = 10,
	}

	public static readonly int Ground; //Field offset: 0x0
	public static readonly int FreeFall; //Field offset: 0x4
	public static readonly int Jump; //Field offset: 0x8
	public static readonly int Death; //Field offset: 0xC
	public static readonly int IsDead; //Field offset: 0x10
	public static readonly int Resurrect; //Field offset: 0x14
	public static readonly int Reload; //Field offset: 0x18
	public static readonly int IsReloading; //Field offset: 0x1C
	public static readonly int ProgressReload; //Field offset: 0x20
	public static readonly int Crouch; //Field offset: 0x24
	public static readonly int RightTurn; //Field offset: 0x28
	public static readonly int LeftTurn; //Field offset: 0x2C
	public static readonly int ProgressTurn; //Field offset: 0x30
	public static readonly int ExitStateTurn; //Field offset: 0x34
	public static readonly int IsTurning; //Field offset: 0x38
	public static readonly int TakeItem; //Field offset: 0x3C
	public static readonly int ProgressTakeItem; //Field offset: 0x40
	public static readonly int IsTakingItem; //Field offset: 0x44
	public static readonly int ProgressUseItem; //Field offset: 0x48
	public static readonly int IsUsingItem; //Field offset: 0x4C
	public static readonly int GrenadeWasThrown; //Field offset: 0x50
	public static readonly int ThrowGrenade; //Field offset: 0x54
	public static readonly int Driving; //Field offset: 0x58
	public static readonly int CarDrive; //Field offset: 0x5C
	public static readonly int ExitStateDriving; //Field offset: 0x60
	public static readonly int CarSitIndex; //Field offset: 0x64
	public static readonly int CarSkipCloseDoor; //Field offset: 0x68
	public static readonly int CarIsDriving; //Field offset: 0x6C
	public static readonly int IsStartingCarEngine; //Field offset: 0x70
	public static readonly int VehicleInputX; //Field offset: 0x74
	public static readonly int VehicleInputY; //Field offset: 0x78
	public static readonly int VehicleInputZ; //Field offset: 0x7C
	public static readonly int MeleeAttack; //Field offset: 0x80
	public static readonly int MeleeAttackType; //Field offset: 0x84
	public static readonly int IsBreakCollider; //Field offset: 0x88
	public static readonly int ProgressMeleeAttack; //Field offset: 0x8C
	public static readonly int ExitStateMeleeAttack; //Field offset: 0x90
	public static readonly int IsBoxing; //Field offset: 0x94
	public static readonly int Boxing; //Field offset: 0x98
	public static readonly int IsArmed; //Field offset: 0x9C
	public static readonly int Armed; //Field offset: 0xA0
	public static readonly int AimY; //Field offset: 0xA4
	public static readonly int IsFiring; //Field offset: 0xA8
	public static readonly int Sprint; //Field offset: 0xAC
	public static readonly int SprintTurn; //Field offset: 0xB0
	public static readonly int SprintTurnSpeed; //Field offset: 0xB4
	public static readonly int SupportsSprintTurn; //Field offset: 0xB8
	public static readonly int IsSprinting; //Field offset: 0xBC
	public static readonly int GrenadeSwing; //Field offset: 0xC0
	public static readonly int IsSwimming; //Field offset: 0xC4
	public static readonly int ItemIndex; //Field offset: 0xC8
	public static readonly int MoveModeX; //Field offset: 0xCC
	public static readonly int MoveModeY; //Field offset: 0xD0
	public static readonly int MoveSpeed; //Field offset: 0xD4
	public static readonly int MoveAnimationSpeed; //Field offset: 0xD8
	public static readonly int VelocityX; //Field offset: 0xDC
	public static readonly int VelocityY; //Field offset: 0xE0
	public static readonly int LastVelocityX; //Field offset: 0xE4
	public static readonly int LastVelocityY; //Field offset: 0xE8
	public static readonly int CustomizeAction; //Field offset: 0xEC
	public static readonly int CustomizeActionIndex; //Field offset: 0xF0
	public static readonly int Surrender; //Field offset: 0xF4
	public static readonly int IsSurrendering; //Field offset: 0xF8
	public static readonly int SurrenderState; //Field offset: 0xFC
	public static readonly int ProgressGettingArrested; //Field offset: 0x100
	public static readonly int ProgressLiberation; //Field offset: 0x104
	public static readonly int Arrest; //Field offset: 0x108
	public static readonly int ArrestFromKnockout; //Field offset: 0x10C
	public static readonly int ArrestAnimation; //Field offset: 0x110
	public static readonly int IsArrested; //Field offset: 0x114
	public static readonly int IsGettingArrested; //Field offset: 0x118
	public static readonly int IsGettingLiberated; //Field offset: 0x11C
	public static readonly int MaskPutOnStart; //Field offset: 0x120
	public static readonly int MaskPutOnProgress; //Field offset: 0x124
	public static readonly int MaskPutOnPhase; //Field offset: 0x128
	public static readonly int Loot; //Field offset: 0x12C
	public static readonly int ProgressLoot; //Field offset: 0x130
	public static readonly int IsLooting; //Field offset: 0x134
	public static readonly int InKnockout; //Field offset: 0x138
	public static readonly int Knockout; //Field offset: 0x13C
	public static readonly int ProgressKnockoutGetDown; //Field offset: 0x140
	public static readonly int ProgressKnockoutGetUp; //Field offset: 0x144
	public static readonly int Knockdown; //Field offset: 0x148
	public static readonly int KnockdownProgress; //Field offset: 0x14C
	public static readonly int ExitKnockdown; //Field offset: 0x150
	public static readonly int KnockdownDirectionIndex; //Field offset: 0x154
	public static readonly int CargoCarrying; //Field offset: 0x158
	public static readonly int CargoIndex; //Field offset: 0x15C
	public static readonly int Cargo; //Field offset: 0x160
	public static readonly int Emotion; //Field offset: 0x164
	public static readonly int EmotionIndex; //Field offset: 0x168
	public static readonly int InEmotion; //Field offset: 0x16C
	public static readonly int ProgressEmotion; //Field offset: 0x170
	public static readonly int EmptyState; //Field offset: 0x174
	public static readonly int IsPolice; //Field offset: 0x178
	public static readonly int IsUnlocking; //Field offset: 0x17C
	public static readonly int IsCharging; //Field offset: 0x180
	public static readonly int IsReviving; //Field offset: 0x184
	public static readonly int IsArrest; //Field offset: 0x188
	public static readonly int IsInterruptArresting; //Field offset: 0x18C
	public static readonly int ProgressArresting; //Field offset: 0x190
	public static readonly int KnockoutX; //Field offset: 0x194
	public static readonly int KnockoutY; //Field offset: 0x198
	public static readonly int IsAfflicted; //Field offset: 0x19C
	public static readonly int AfflictionIsSuspended; //Field offset: 0x1A0
	public static readonly int RifleInHands; //Field offset: 0x1A4
	public static readonly int PistolInHands; //Field offset: 0x1A8
	public static readonly int RightFootUp; //Field offset: 0x1AC
	public static readonly int MovementInputActive; //Field offset: 0x1B0
	public static readonly int StopPhase; //Field offset: 0x1B4
	public static readonly int Start; //Field offset: 0x1B8
	public static readonly int StopRU; //Field offset: 0x1BC
	public static readonly int StopLU; //Field offset: 0x1C0
	public static readonly int StopSprintRU; //Field offset: 0x1C4
	public static readonly int StopSprintLU; //Field offset: 0x1C8
	public static readonly int Movement; //Field offset: 0x1CC
	public static readonly int Idle; //Field offset: 0x1D0
	public static readonly int MovementHandsUp; //Field offset: 0x1D4
	public static readonly int IdleHandsUp; //Field offset: 0x1D8
	public static readonly int StopHandsUpRU; //Field offset: 0x1DC
	public static readonly int StopHandsUpLU; //Field offset: 0x1E0
	public static readonly int StartStopMode; //Field offset: 0x1E4
	public static readonly int KnockoutToArrested; //Field offset: 0x1E8
	public static readonly int KnockoutGetUp; //Field offset: 0x1EC
	public static readonly int Crouch_KnockoutIn; //Field offset: 0x1F0
	public static readonly int KnockoutIn; //Field offset: 0x1F4
	public static readonly int IsSearchingTrash; //Field offset: 0x1F8
	public static readonly int Falling; //Field offset: 0x1FC

	private static AnimatorId() { }

}


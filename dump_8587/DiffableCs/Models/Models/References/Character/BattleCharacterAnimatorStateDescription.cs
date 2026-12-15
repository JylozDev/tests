namespace Models.References.Character;

public class BattleCharacterAnimatorStateDescription : EnumItem
{
	private static readonly Enum<BattleCharacterAnimatorStateDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <Idle>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <Movement>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <Jump>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <Falling>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <GroundedIdle>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <JumpInMotion>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <FallingInMotion>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <JumpInSprint>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <FallingInSprint>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <GroundedInMotion>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <GroundedInSprint>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <InsideCarDriver>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <InsideCarPassenger>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <InsideCarStartingEngine>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <InsideHelicopterDriver>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <InsideHelicopterPassenger>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <InsideSportCarDriver>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <InsideSportCarPassenger>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <InsideSportCarStartingEngine>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <UseMedKit>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <UseMedKitFinish>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockdownInKnockout>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockoutInMale>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockoutInFemale>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockoutInCrouchMale>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockoutInCrouchFemale>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockoutOut>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <Arresting>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <ArrestingInterrupt>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <ArrestedIdle>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <ArrestedIn>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <ArrestedOut>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockdownForward>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockdownBackward>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockdownArrestedForward>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <KnockdownArrestedBackward>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <SurrenderMovement>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <BecomeRobberStandPreCast>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <BecomeRobberStandPostCast>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <BecomeRobberCrouchPreCast>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <BecomeRobberCrouchPostCast>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <BecomeRobberCast>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <Unlocking>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <Reviving>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <SwimmingIdle>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <SwimmingMovement>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <SwimmingKnockdown>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <SwimmingFallToWater>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <EmotionPreCast>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <EmotionCast>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <ForceArresting>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <ArrestedInKnockout>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private static readonly BattleCharacterAnimatorStateDescription <DiggingInTrashCan>k__BackingField; //Field offset: 0x1A8
	private readonly Lazy<IReadOnlyDictionary`2<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationState>> _skeletonAnimationStates; //Field offset: 0x20

	public static BattleCharacterAnimatorStateDescription ArrestedIdle
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription ArrestedIn
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription ArrestedInKnockout
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription ArrestedOut
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription Arresting
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription ArrestingInterrupt
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription BecomeRobberCast
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription BecomeRobberCrouchPostCast
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription BecomeRobberCrouchPreCast
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription BecomeRobberStandPostCast
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription BecomeRobberStandPreCast
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription DiggingInTrashCan
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription EmotionCast
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription EmotionPreCast
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static ReadOnlyEnum<BattleCharacterAnimatorStateDescription> Enum
	{
		 get { } //Length: 78
	}

	public static BattleCharacterAnimatorStateDescription Falling
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription FallingInMotion
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription FallingInSprint
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription ForceArresting
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription GroundedIdle
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription GroundedInMotion
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription GroundedInSprint
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription Idle
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription InsideCarDriver
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription InsideCarPassenger
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription InsideCarStartingEngine
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription InsideHelicopterDriver
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription InsideHelicopterPassenger
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription InsideSportCarDriver
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription InsideSportCarPassenger
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription InsideSportCarStartingEngine
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription Jump
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription JumpInMotion
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription JumpInSprint
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription KnockdownArrestedBackward
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription KnockdownArrestedForward
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription KnockdownBackward
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription KnockdownForward
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription KnockdownInKnockout
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription KnockoutInCrouchFemale
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription KnockoutInCrouchMale
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription KnockoutInFemale
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription KnockoutInMale
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription KnockoutOut
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription Movement
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattleCharacterAnimatorStateDescription Reviving
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription SurrenderMovement
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription SwimmingFallToWater
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription SwimmingIdle
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription SwimmingKnockdown
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription SwimmingMovement
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription Unlocking
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription UseMedKit
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	public static BattleCharacterAnimatorStateDescription UseMedKitFinish
	{
		[CompilerGenerated]
		 get { } //Length: 82
	}

	private static BattleCharacterAnimatorStateDescription() { }

	private BattleCharacterAnimatorStateDescription(string id, IReadOnlyDictionary<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationState> skeletonAnimationStates) { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_ArrestedIdle() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_ArrestedIn() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_ArrestedInKnockout() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_ArrestedOut() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_Arresting() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_ArrestingInterrupt() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_BecomeRobberCast() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_BecomeRobberCrouchPostCast() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_BecomeRobberCrouchPreCast() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_BecomeRobberStandPostCast() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_BecomeRobberStandPreCast() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_DiggingInTrashCan() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_EmotionCast() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_EmotionPreCast() { }

	public static ReadOnlyEnum<BattleCharacterAnimatorStateDescription> get_Enum() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_Falling() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_FallingInMotion() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_FallingInSprint() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_ForceArresting() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_GroundedIdle() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_GroundedInMotion() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_GroundedInSprint() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_Idle() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_InsideCarDriver() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_InsideCarPassenger() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_InsideCarStartingEngine() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_InsideHelicopterDriver() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_InsideHelicopterPassenger() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_InsideSportCarDriver() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_InsideSportCarPassenger() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_InsideSportCarStartingEngine() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_Jump() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_JumpInMotion() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_JumpInSprint() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockdownArrestedBackward() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockdownArrestedForward() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockdownBackward() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockdownForward() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockdownInKnockout() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockoutInCrouchFemale() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockoutInCrouchMale() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockoutInFemale() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockoutInMale() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_KnockoutOut() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_Movement() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_Reviving() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_SurrenderMovement() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_SwimmingFallToWater() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_SwimmingIdle() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_SwimmingKnockdown() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_SwimmingMovement() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_Unlocking() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_UseMedKit() { }

	[CompilerGenerated]
	public static BattleCharacterAnimatorStateDescription get_UseMedKitFinish() { }

	public ISkeletonAnimationState GetSkeletonAnimationState(BattleCharacterAnimatorLayerDescription layer) { }

}


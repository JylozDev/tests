namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	private const int _toServerTime = 1000; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private Event <StartFire>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <StopFire>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <StopImmediately>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <ReloadCast>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <ReloadPostCast>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <Unlock>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Event <RepairBreach>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Event <Hide>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Event <UseItem>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Event <Dead>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Event <Kill>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Event <BlankWeapon>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Event <AttentionUp>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Event <TakeLoot>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Event <TakingArrestBag>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Event <ArrestBag>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Event <CopScream>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Event <Bollard>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Event <BollardUnavailable>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Event <HandcuffsArrest>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Event <FindRareLoot>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Event <HandcuffsBreak>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private Event <HandsUp>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private Event <BecomeRobber>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private Event <CinematicRobberMusic>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private Event <RobberReady>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private Event <ThreatenSound>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private Event <LootingNodeSound>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private Event <FinishLootingNodeSound>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private Event <SearchingTrashSound>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private Event <FinishSearchingTrashSound>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private Event <DestroyArmor>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private Event <TakeItemInHands>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private Event <TakeAwayItemFromHands>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private Event <AimEnter>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private Event <AimExit>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private Event <BulletWhistle>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private Event <Jump>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[SerializeField]
	private List<DistanceEvent> <Grounded>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[SerializeField]
	private Event <Crouch>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private Event <ReceiveDamageFromEnvironment>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private Event <ReceiveDamageDropArmor>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private Event <KnockoutSound>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private Event <KnockdownGrounded>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private Event <ReviveSound>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private Event <DistantUseKinematic>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private Event <RaidDefenseBlock>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[SerializeField]
	private Event <RepairDefenseBlock>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[SerializeField]
	private Event <FirstAidCabinetUseSound>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private Event <FirstAidCabinetFinishUseSound>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[SerializeField]
	private Event <ChargedWorkbenchCabinetUseSound>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[SerializeField]
	private Event <ChargedWorkbenchCabinetFinishUseSound>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[SerializeField]
	private Event <MeleeAttack>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[SerializeField]
	private Event <HitMarkerArmour>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[SerializeField]
	private Event <HitMarkerArmourCritical>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	[SerializeField]
	private Event <HitMarkerFlesh>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	[SerializeField]
	private Event <HitMarkerFleshCritical>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	[SerializeField]
	private Switch <FootstepWalk>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	[SerializeField]
	private Switch <FootstepCrouch>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	[SerializeField]
	private Switch <FootstepSprint>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	[SerializeField]
	private Switch <FootstepKnocked>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	[SerializeField]
	private Event <FootstepWhenTurning>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	[SerializeField]
	private Event <LowStamina>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	[SerializeField]
	private Event <ZeroStamina>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	[SerializeField]
	private Switch <BelongingSelf>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	[SerializeField]
	private Switch <BelongingOther>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	[SerializeField]
	private Event <BodyCarCollision>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	[SerializeField]
	private Event <WaterDeath>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	[SerializeField]
	private Switch <Indoor>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	[SerializeField]
	private Switch <Outdoor>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	[SerializeField]
	private RTPC <Velocity>k__BackingField; //Field offset: 0x248
	[Range(0.1, 1000)]
	[SerializeField]
	private float _firstFootstepCooldown; //Field offset: 0x250
	[CompilerGenerated]
	[SerializeField]
	private Event <BecomeCop>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	[Header("Battle mode")]
	[SerializeField]
	private Event <ExtendBattleMode>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	[SerializeField]
	private Event <StopBattleMode>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	[SerializeField]
	private Event <BattleMode>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private long <FirstFootstepCooldown>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	[Range(0.01, 15)]
	[SerializeField]
	private float <JogToKnockoutSpeedRatio>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	[SerializeField]
	private RTPC <PlayerHp>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	[SerializeField]
	private float <FarLODDistance>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	[SerializeField]
	private float <MidLODDistance>k__BackingField; //Field offset: 0x294
	[CompilerGenerated]
	[SerializeField]
	private float <CloseLODDistance>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	[SerializeField]
	private Switch <SoundSource3d>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	[SerializeField]
	private Switch <SoundSourceUI>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	[SerializeField]
	private CharacterAnimatorControllerViewDescriptions <AnimatorControllers>k__BackingField; //Field offset: 0x2B0

	public private Event AimEnter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event AimExit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CharacterAnimatorControllerViewDescriptions AnimatorControllers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ArrestBag
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event AttentionUp
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event BattleMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event BecomeCop
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event BecomeRobber
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch BelongingOther
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch BelongingSelf
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event BlankWeapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event BodyCarCollision
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event Bollard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event BollardUnavailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event BulletWhistle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ChargedWorkbenchCabinetFinishUseSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ChargedWorkbenchCabinetUseSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CinematicRobberMusic
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float CloseLODDistance
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event CopScream
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event Crouch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event Dead
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event DestroyArmor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event DistantUseKinematic
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ExtendBattleMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float FarLODDistance
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event FindRareLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event FinishLootingNodeSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event FinishSearchingTrashSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event FirstAidCabinetFinishUseSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event FirstAidCabinetUseSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private long FirstFootstepCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private Switch FootstepCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch FootstepKnocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch FootstepSprint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch FootstepWalk
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event FootstepWhenTurning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<DistanceEvent> Grounded
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event HandcuffsArrest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event HandcuffsBreak
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event HandsUp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event Hide
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event HitMarkerArmour
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event HitMarkerArmourCritical
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event HitMarkerFlesh
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event HitMarkerFleshCritical
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch Indoor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float JogToKnockoutSpeedRatio
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event Jump
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event Kill
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event KnockdownGrounded
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event KnockoutSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event LootingNodeSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event LowStamina
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event MeleeAttack
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float MidLODDistance
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Switch Outdoor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC PlayerHp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RaidDefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ReceiveDamageDropArmor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ReceiveDamageFromEnvironment
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ReloadCast
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event ReloadPostCast
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event RepairBreach
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event RepairDefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ReviveSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RobberReady
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event SearchingTrashSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch SoundSource3d
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch SoundSourceUI
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event StartFire
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event StopBattleMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event StopFire
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event StopImmediately
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event TakeAwayItemFromHands
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event TakeItemInHands
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event TakeLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Event TakingArrestBag
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ThreatenSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event Unlock
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event UseItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RTPC Velocity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event WaterDeath
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ZeroStamina
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public BattleCharacterViewDescription() { }

	[CompilerGenerated]
	public Event get_AimEnter() { }

	[CompilerGenerated]
	public Event get_AimExit() { }

	[CompilerGenerated]
	public CharacterAnimatorControllerViewDescriptions get_AnimatorControllers() { }

	[CompilerGenerated]
	public Event get_ArrestBag() { }

	[CompilerGenerated]
	public Event get_AttentionUp() { }

	[CompilerGenerated]
	public Event get_BattleMode() { }

	[CompilerGenerated]
	public Event get_BecomeCop() { }

	[CompilerGenerated]
	public Event get_BecomeRobber() { }

	[CompilerGenerated]
	public Switch get_BelongingOther() { }

	[CompilerGenerated]
	public Switch get_BelongingSelf() { }

	[CompilerGenerated]
	public Event get_BlankWeapon() { }

	[CompilerGenerated]
	public Event get_BodyCarCollision() { }

	[CompilerGenerated]
	public Event get_Bollard() { }

	[CompilerGenerated]
	public Event get_BollardUnavailable() { }

	[CompilerGenerated]
	public Event get_BulletWhistle() { }

	[CompilerGenerated]
	public Event get_ChargedWorkbenchCabinetFinishUseSound() { }

	[CompilerGenerated]
	public Event get_ChargedWorkbenchCabinetUseSound() { }

	[CompilerGenerated]
	public Event get_CinematicRobberMusic() { }

	[CompilerGenerated]
	public float get_CloseLODDistance() { }

	[CompilerGenerated]
	public Event get_CopScream() { }

	[CompilerGenerated]
	public Event get_Crouch() { }

	[CompilerGenerated]
	public Event get_Dead() { }

	[CompilerGenerated]
	public Event get_DestroyArmor() { }

	[CompilerGenerated]
	public Event get_DistantUseKinematic() { }

	[CompilerGenerated]
	public Event get_ExtendBattleMode() { }

	[CompilerGenerated]
	public float get_FarLODDistance() { }

	[CompilerGenerated]
	public Event get_FindRareLoot() { }

	[CompilerGenerated]
	public Event get_FinishLootingNodeSound() { }

	[CompilerGenerated]
	public Event get_FinishSearchingTrashSound() { }

	[CompilerGenerated]
	public Event get_FirstAidCabinetFinishUseSound() { }

	[CompilerGenerated]
	public Event get_FirstAidCabinetUseSound() { }

	[CompilerGenerated]
	public long get_FirstFootstepCooldown() { }

	[CompilerGenerated]
	public Switch get_FootstepCrouch() { }

	[CompilerGenerated]
	public Switch get_FootstepKnocked() { }

	[CompilerGenerated]
	public Switch get_FootstepSprint() { }

	[CompilerGenerated]
	public Switch get_FootstepWalk() { }

	[CompilerGenerated]
	public Event get_FootstepWhenTurning() { }

	[CompilerGenerated]
	public List<DistanceEvent> get_Grounded() { }

	[CompilerGenerated]
	public Event get_HandcuffsArrest() { }

	[CompilerGenerated]
	public Event get_HandcuffsBreak() { }

	[CompilerGenerated]
	public Event get_HandsUp() { }

	[CompilerGenerated]
	public Event get_Hide() { }

	[CompilerGenerated]
	public Event get_HitMarkerArmour() { }

	[CompilerGenerated]
	public Event get_HitMarkerArmourCritical() { }

	[CompilerGenerated]
	public Event get_HitMarkerFlesh() { }

	[CompilerGenerated]
	public Event get_HitMarkerFleshCritical() { }

	[CompilerGenerated]
	public Switch get_Indoor() { }

	[CompilerGenerated]
	public float get_JogToKnockoutSpeedRatio() { }

	[CompilerGenerated]
	public Event get_Jump() { }

	[CompilerGenerated]
	public Event get_Kill() { }

	[CompilerGenerated]
	public Event get_KnockdownGrounded() { }

	[CompilerGenerated]
	public Event get_KnockoutSound() { }

	[CompilerGenerated]
	public Event get_LootingNodeSound() { }

	[CompilerGenerated]
	public Event get_LowStamina() { }

	[CompilerGenerated]
	public Event get_MeleeAttack() { }

	[CompilerGenerated]
	public float get_MidLODDistance() { }

	[CompilerGenerated]
	public Switch get_Outdoor() { }

	[CompilerGenerated]
	public RTPC get_PlayerHp() { }

	[CompilerGenerated]
	public Event get_RaidDefenseBlock() { }

	[CompilerGenerated]
	public Event get_ReceiveDamageDropArmor() { }

	[CompilerGenerated]
	public Event get_ReceiveDamageFromEnvironment() { }

	[CompilerGenerated]
	public Event get_ReloadCast() { }

	[CompilerGenerated]
	public Event get_ReloadPostCast() { }

	[CompilerGenerated]
	public Event get_RepairBreach() { }

	[CompilerGenerated]
	public Event get_RepairDefenseBlock() { }

	[CompilerGenerated]
	public Event get_ReviveSound() { }

	[CompilerGenerated]
	public Event get_RobberReady() { }

	[CompilerGenerated]
	public Event get_SearchingTrashSound() { }

	[CompilerGenerated]
	public Switch get_SoundSource3d() { }

	[CompilerGenerated]
	public Switch get_SoundSourceUI() { }

	[CompilerGenerated]
	public Event get_StartFire() { }

	[CompilerGenerated]
	public Event get_StopBattleMode() { }

	[CompilerGenerated]
	public Event get_StopFire() { }

	[CompilerGenerated]
	public Event get_StopImmediately() { }

	[CompilerGenerated]
	public Event get_TakeAwayItemFromHands() { }

	[CompilerGenerated]
	public Event get_TakeItemInHands() { }

	[CompilerGenerated]
	public Event get_TakeLoot() { }

	[CompilerGenerated]
	public Event get_TakingArrestBag() { }

	[CompilerGenerated]
	public Event get_ThreatenSound() { }

	[CompilerGenerated]
	public Event get_Unlock() { }

	[CompilerGenerated]
	public Event get_UseItem() { }

	[CompilerGenerated]
	public RTPC get_Velocity() { }

	[CompilerGenerated]
	public Event get_WaterDeath() { }

	[CompilerGenerated]
	public Event get_ZeroStamina() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AimEnter(Event value) { }

	[CompilerGenerated]
	private void set_AimExit(Event value) { }

	[CompilerGenerated]
	private void set_AnimatorControllers(CharacterAnimatorControllerViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ArrestBag(Event value) { }

	[CompilerGenerated]
	private void set_AttentionUp(Event value) { }

	[CompilerGenerated]
	private void set_BattleMode(Event value) { }

	[CompilerGenerated]
	private void set_BecomeCop(Event value) { }

	[CompilerGenerated]
	private void set_BecomeRobber(Event value) { }

	[CompilerGenerated]
	private void set_BelongingOther(Switch value) { }

	[CompilerGenerated]
	private void set_BelongingSelf(Switch value) { }

	[CompilerGenerated]
	private void set_BlankWeapon(Event value) { }

	[CompilerGenerated]
	private void set_BodyCarCollision(Event value) { }

	[CompilerGenerated]
	private void set_Bollard(Event value) { }

	[CompilerGenerated]
	private void set_BollardUnavailable(Event value) { }

	[CompilerGenerated]
	private void set_BulletWhistle(Event value) { }

	[CompilerGenerated]
	private void set_ChargedWorkbenchCabinetFinishUseSound(Event value) { }

	[CompilerGenerated]
	private void set_ChargedWorkbenchCabinetUseSound(Event value) { }

	[CompilerGenerated]
	private void set_CinematicRobberMusic(Event value) { }

	[CompilerGenerated]
	private void set_CloseLODDistance(float value) { }

	[CompilerGenerated]
	private void set_CopScream(Event value) { }

	[CompilerGenerated]
	private void set_Crouch(Event value) { }

	[CompilerGenerated]
	private void set_Dead(Event value) { }

	[CompilerGenerated]
	private void set_DestroyArmor(Event value) { }

	[CompilerGenerated]
	private void set_DistantUseKinematic(Event value) { }

	[CompilerGenerated]
	private void set_ExtendBattleMode(Event value) { }

	[CompilerGenerated]
	private void set_FarLODDistance(float value) { }

	[CompilerGenerated]
	private void set_FindRareLoot(Event value) { }

	[CompilerGenerated]
	private void set_FinishLootingNodeSound(Event value) { }

	[CompilerGenerated]
	private void set_FinishSearchingTrashSound(Event value) { }

	[CompilerGenerated]
	private void set_FirstAidCabinetFinishUseSound(Event value) { }

	[CompilerGenerated]
	private void set_FirstAidCabinetUseSound(Event value) { }

	[CompilerGenerated]
	private void set_FirstFootstepCooldown(long value) { }

	[CompilerGenerated]
	private void set_FootstepCrouch(Switch value) { }

	[CompilerGenerated]
	private void set_FootstepKnocked(Switch value) { }

	[CompilerGenerated]
	private void set_FootstepSprint(Switch value) { }

	[CompilerGenerated]
	private void set_FootstepWalk(Switch value) { }

	[CompilerGenerated]
	private void set_FootstepWhenTurning(Event value) { }

	[CompilerGenerated]
	private void set_Grounded(List<DistanceEvent> value) { }

	[CompilerGenerated]
	private void set_HandcuffsArrest(Event value) { }

	[CompilerGenerated]
	private void set_HandcuffsBreak(Event value) { }

	[CompilerGenerated]
	private void set_HandsUp(Event value) { }

	[CompilerGenerated]
	private void set_Hide(Event value) { }

	[CompilerGenerated]
	private void set_HitMarkerArmour(Event value) { }

	[CompilerGenerated]
	private void set_HitMarkerArmourCritical(Event value) { }

	[CompilerGenerated]
	private void set_HitMarkerFlesh(Event value) { }

	[CompilerGenerated]
	private void set_HitMarkerFleshCritical(Event value) { }

	[CompilerGenerated]
	private void set_Indoor(Switch value) { }

	[CompilerGenerated]
	private void set_JogToKnockoutSpeedRatio(float value) { }

	[CompilerGenerated]
	private void set_Jump(Event value) { }

	[CompilerGenerated]
	private void set_Kill(Event value) { }

	[CompilerGenerated]
	private void set_KnockdownGrounded(Event value) { }

	[CompilerGenerated]
	private void set_KnockoutSound(Event value) { }

	[CompilerGenerated]
	private void set_LootingNodeSound(Event value) { }

	[CompilerGenerated]
	private void set_LowStamina(Event value) { }

	[CompilerGenerated]
	private void set_MeleeAttack(Event value) { }

	[CompilerGenerated]
	private void set_MidLODDistance(float value) { }

	[CompilerGenerated]
	private void set_Outdoor(Switch value) { }

	[CompilerGenerated]
	private void set_PlayerHp(RTPC value) { }

	[CompilerGenerated]
	private void set_RaidDefenseBlock(Event value) { }

	[CompilerGenerated]
	private void set_ReceiveDamageDropArmor(Event value) { }

	[CompilerGenerated]
	private void set_ReceiveDamageFromEnvironment(Event value) { }

	[CompilerGenerated]
	private void set_ReloadCast(Event value) { }

	[CompilerGenerated]
	private void set_ReloadPostCast(Event value) { }

	[CompilerGenerated]
	private void set_RepairBreach(Event value) { }

	[CompilerGenerated]
	private void set_RepairDefenseBlock(Event value) { }

	[CompilerGenerated]
	private void set_ReviveSound(Event value) { }

	[CompilerGenerated]
	private void set_RobberReady(Event value) { }

	[CompilerGenerated]
	private void set_SearchingTrashSound(Event value) { }

	[CompilerGenerated]
	private void set_SoundSource3d(Switch value) { }

	[CompilerGenerated]
	private void set_SoundSourceUI(Switch value) { }

	[CompilerGenerated]
	private void set_StartFire(Event value) { }

	[CompilerGenerated]
	private void set_StopBattleMode(Event value) { }

	[CompilerGenerated]
	private void set_StopFire(Event value) { }

	[CompilerGenerated]
	private void set_StopImmediately(Event value) { }

	[CompilerGenerated]
	private void set_TakeAwayItemFromHands(Event value) { }

	[CompilerGenerated]
	private void set_TakeItemInHands(Event value) { }

	[CompilerGenerated]
	private void set_TakeLoot(Event value) { }

	[CompilerGenerated]
	private void set_TakingArrestBag(Event value) { }

	[CompilerGenerated]
	private void set_ThreatenSound(Event value) { }

	[CompilerGenerated]
	private void set_Unlock(Event value) { }

	[CompilerGenerated]
	private void set_UseItem(Event value) { }

	[CompilerGenerated]
	private void set_Velocity(RTPC value) { }

	[CompilerGenerated]
	private void set_WaterDeath(Event value) { }

	[CompilerGenerated]
	private void set_ZeroStamina(Event value) { }

}


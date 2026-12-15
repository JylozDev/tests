namespace Models.References.Inventory;

[BinarySerializable]
public class UsableItemDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<UsableItemTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <TakeInTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <CastTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <PostCastTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <CanUseInMove>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <CanUseAutoRepeat>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	private readonly bool <AllowToChangeCrouchState>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	private readonly bool <IsInterruptByJumpInput>k__BackingField; //Field offset: 0x43
	[CompilerGenerated]
	private readonly CharacterSpeed <CharacterSpeed>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<BattleCharacterAnimatorLayerDescription> <CharacterAnimatorLayerFunc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Func<BattleCharacterAnimatorStateDescription> <CastSpecialCharacterAnimatorStateFunc>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Func<BattleCharacterAnimatorStateDescription> <PostCastSpecialCharacterAnimatorStateFunc>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Func<HealItemDescription> <HealItemFunc>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Func<TimeEffectDescription> <TimeEffectFunc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Func<RestoreArmorDescription> <RestoreArmorFunc>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly bool <IsNotFullHealthRequired>k__BackingField; //Field offset: 0x80

	public bool AllowToChangeCrouchState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanUseAutoRepeat
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanUseInMove
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterAnimatorStateDescription CastSpecialCharacterAnimatorState
	{
		 get { } //Length: 37
	}

	public Func<BattleCharacterAnimatorStateDescription> CastSpecialCharacterAnimatorStateFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long CastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterAnimatorLayerDescription CharacterAnimatorLayer
	{
		 get { } //Length: 37
	}

	public Func<BattleCharacterAnimatorLayerDescription> CharacterAnimatorLayerFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterSpeed CharacterSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HealItemDescription HealItem
	{
		 get { } //Length: 37
	}

	public Func<HealItemDescription> HealItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHealItem
	{
		 get { } //Length: 49
	}

	public bool IsInterruptByJumpInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsNotFullHealthRequired
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsRestoreArmor
	{
		 get { } //Length: 49
	}

	public bool IsTimeEffectItem
	{
		 get { } //Length: 49
	}

	public BattleCharacterAnimatorStateDescription PostCastSpecialCharacterAnimatorState
	{
		 get { } //Length: 37
	}

	public Func<BattleCharacterAnimatorStateDescription> PostCastSpecialCharacterAnimatorStateFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long PostCastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RestoreArmorDescription RestoreArmor
	{
		 get { } //Length: 37
	}

	public Func<RestoreArmorDescription> RestoreArmorFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long TakeInTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeEffectDescription TimeEffect
	{
		 get { } //Length: 37
	}

	public Func<TimeEffectDescription> TimeEffectFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UsableItemTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<UsableItemTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UsableItemDescription(string id, int index, Func<UsableItemTypeDescription> typeFunc, long takeInTime, long castTime, long postCastTime, bool canUseInMove, bool canUseAutoRepeat, bool isNotFullHealthRequired, bool allowToChangeCrouchState, bool isInterruptByJumpInput, CharacterSpeed characterSpeed, Func<BattleCharacterAnimatorLayerDescription> characterAnimatorLayerFunc, Func<BattleCharacterAnimatorStateDescription> castSpecialCharacterAnimatorStateFunc, Func<BattleCharacterAnimatorStateDescription> postCastSpecialCharacterAnimatorStateFunc, Func<HealItemDescription> healItemFunc = null, Func<TimeEffectDescription> timeEffectFunc = null, Func<RestoreArmorDescription> restoreArmorFunc = null) { }

	[CompilerGenerated]
	public bool get_AllowToChangeCrouchState() { }

	[CompilerGenerated]
	public bool get_CanUseAutoRepeat() { }

	[CompilerGenerated]
	public bool get_CanUseInMove() { }

	public BattleCharacterAnimatorStateDescription get_CastSpecialCharacterAnimatorState() { }

	[CompilerGenerated]
	public Func<BattleCharacterAnimatorStateDescription> get_CastSpecialCharacterAnimatorStateFunc() { }

	[CompilerGenerated]
	public long get_CastTime() { }

	public BattleCharacterAnimatorLayerDescription get_CharacterAnimatorLayer() { }

	[CompilerGenerated]
	public Func<BattleCharacterAnimatorLayerDescription> get_CharacterAnimatorLayerFunc() { }

	[CompilerGenerated]
	public CharacterSpeed get_CharacterSpeed() { }

	public HealItemDescription get_HealItem() { }

	[CompilerGenerated]
	public Func<HealItemDescription> get_HealItemFunc() { }

	public bool get_IsHealItem() { }

	[CompilerGenerated]
	public bool get_IsInterruptByJumpInput() { }

	[CompilerGenerated]
	public bool get_IsNotFullHealthRequired() { }

	public bool get_IsRestoreArmor() { }

	public bool get_IsTimeEffectItem() { }

	public BattleCharacterAnimatorStateDescription get_PostCastSpecialCharacterAnimatorState() { }

	[CompilerGenerated]
	public Func<BattleCharacterAnimatorStateDescription> get_PostCastSpecialCharacterAnimatorStateFunc() { }

	[CompilerGenerated]
	public long get_PostCastTime() { }

	public RestoreArmorDescription get_RestoreArmor() { }

	[CompilerGenerated]
	public Func<RestoreArmorDescription> get_RestoreArmorFunc() { }

	[CompilerGenerated]
	public long get_TakeInTime() { }

	public TimeEffectDescription get_TimeEffect() { }

	[CompilerGenerated]
	public Func<TimeEffectDescription> get_TimeEffectFunc() { }

	public UsableItemTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<UsableItemTypeDescription> get_TypeFunc() { }

}


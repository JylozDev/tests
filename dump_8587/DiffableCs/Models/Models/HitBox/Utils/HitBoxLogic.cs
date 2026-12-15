namespace Models.HitBox.Utils;

public static class HitBoxLogic
{
	private const int _charactersDataCharacterSize = 7; //Field offset: 0x0
	private static Single[] _bonesParentData; //Field offset: 0x0
	private static Single[] _hitBoxesBonesData; //Field offset: 0x8
	private static readonly Single[] _unitYData; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"AnimationClip", "Weight"})]
	private static readonly List<ValueTuple`2<AnimationClip, Single>> _animationClips; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"AnimationClipFrame", "Weight"})]
	private static readonly List<ValueTuple`2<AnimationClipFrame, Single>> _animationClipFrames; //Field offset: 0x20

	private static HitBoxLogic() { }

	private static void AddBonesDataItem(Span<Single> bonesData, int characterIndex, SkeletonModel skeletonModel) { }

	private static void AddCharactersBodyDataItem(PhysicsBodyId[] charactersBodyData, int characterIndex, PhysicsBodyId bodyId) { }

	private static void AddCharactersDataItem(Single[] charactersData, int characterIndex, ITransformModel transformModel, SkeletonAnimationModel skeletonAnimationModel) { }

	private static void AddCharactersPreviousHitBoxIdDataItem(Int32[] charactersHitBoxIdData, int characterIndex, int previousHitBoxId) { }

	public static void AddHitBoxCharacterItem(HitBoxCharactersData hitBoxCharactersData, int characterIndex, PhysicsBodyId bodyId, int previousHitBoxId, SkeletonModel skeletonModel, ITransformModel transformModel, SkeletonAnimationModel skeletonAnimationModel) { }

	private static void ApplyMask(SkeletonConfig skeletonDescription, byte mask, ReadOnlySpan<Single> maskBonesData, Span<Single> bonesData) { }

	public static void CalculateBattleCharacterSkeleton(BattleCharacterModel character, SkeletonConfig skeletonDescription, WorldEntitiesModel worldEntitiesModel, ContentCacheModel contentCacheModel, long now, float dt) { }

	public static void CalculateCharacterHitBoxes(HitBoxCharactersData hitBoxCharactersData, int charactersCount, SkeletonConfig skeletonDescription, SkeletonHitBoxConfig hitBoxDescription, HitBoxesData hitBoxesData) { }

	private static void CalculatePoseByAnimationClips(List<ValueTuple`2<AnimationClip, Single>> animationClips, float normalizedTime, SkeletonConfig skeletonDescription, Span<Single> bonesData) { }

	private static int GetBonesDataCapacity(int charactersCount, SkeletonConfig skeletonDescription) { }

	private static int GetCharactersBodyDataCapacity(int charactersCount) { }

	private static int GetCharactersDataCapacity(int charactersCount) { }

	private static void UpdateCapacity(ref T[] container, int capacity) { }

	public static void UpdateHitBoxCharactersDataCapacity(HitBoxCharactersData hitBoxCharactersData, int charactersCount, SkeletonConfig skeletonDescription) { }

}


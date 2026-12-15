namespace Models.HitBox.MotionTime;

public static class BlendTreeMotionTimeExtensions
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"AnimationClip", "Weight"})]
	private static readonly List<ValueTuple`2<AnimationClip, Single>> _animationClips; //Field offset: 0x0

	private static BlendTreeMotionTimeExtensions() { }

	public static float CalculateAnimationClip(long now, BattleCharacterModel character) { }

	public static float CalculateAnimationClipLoop(long now, BattleCharacterModel character) { }

	private static float CalculateAnimationClipNormalizedTimeNotClamped(long now, BattleCharacterModel character) { }

	public static float CalculateArrestedIn(long now, BattleCharacterModel character) { }

	public static float CalculateArrestedInKnockout(long now, BattleCharacterModel character) { }

	public static float CalculateArrestedOut(long now, BattleCharacterModel character) { }

	public static float CalculateArresting(long now, BattleCharacterModel character) { }

	public static float CalculateArrestingInterrupt(long now, BattleCharacterModel character) { }

	public static float CalculateAverageFrame(long now, BattleCharacterModel character) { }

	public static float CalculateBecomeRobberPostCast(long now, BattleCharacterModel character) { }

	public static float CalculateBecomeRobberPostCast(long now, BecomeRobberModel becomeRobberModel) { }

	public static float CalculateBecomeRobberPreCast(long now, BecomeRobberModel becomeRobberModel) { }

	public static float CalculateBecomeRobberPreCast(long now, BattleCharacterModel character) { }

	public static long CalculateDurationForAnimationClips(List<ValueTuple`2<AnimationClip, Single>> animationClips) { }

	public static long CalculateDurationForBlendTree(IBlendTreeNode blendTreeNode) { }

	public static long CalculateDurationForBlendTree(IBlendTreeNode blendTreeNode, ReadOnlySpan<Single> blendTreeArgs) { }

	public static float CalculateEmotionCast(long now, BattleCharacterModel character) { }

	public static float CalculateEmotionPreCast(long now, BattleCharacterModel character) { }

	public static float CalculateForceArrest(long now, BattleCharacterModel character) { }

	public static float CalculateKnockdown(long now, BattleCharacterModel character) { }

	public static float CalculateKnockoutIn(long now, BattleCharacterModel character) { }

	public static float CalculateKnockoutIn(long now, KnockoutModel knockout) { }

	public static float CalculateKnockoutOut(long now, BattleCharacterModel character) { }

	public static float CalculateReviving(long now, BattleCharacterModel character) { }

	public static float CalculateUseItemPostCast(long now, BattleCharacterModel character) { }

	public static float CalculateUseItemPreCast(long now, BattleCharacterModel character) { }

	public static bool IsNativeMotionTime(BlendTreeMotionTime motionTime) { }

}


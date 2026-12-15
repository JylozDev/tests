namespace Models.HitBox.Animation;

public class AnimationClip
{
	[CompilerGenerated]
	private readonly AnimationClipFrame[] <Frames>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Single[] <NormalizedTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Single[] <IntervalInvLengths>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <Duration>k__BackingField; //Field offset: 0x28

	public long Duration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AnimationClipFrame[] Frames
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Single[] IntervalInvLengths
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Single[] NormalizedTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AnimationClip(AnimationClipFrame[] frames, Single[] normalizedTime, Single[] intervalInvLengths, long duration) { }

	public void CollectAnimationClipFrames(float normalizedTime, float animationClipWeight, List<ValueTuple`2<AnimationClipFrame, Single>> result) { }

	[CompilerGenerated]
	public long get_Duration() { }

	[CompilerGenerated]
	public AnimationClipFrame[] get_Frames() { }

	[CompilerGenerated]
	public Single[] get_IntervalInvLengths() { }

	[CompilerGenerated]
	public Single[] get_NormalizedTime() { }

}


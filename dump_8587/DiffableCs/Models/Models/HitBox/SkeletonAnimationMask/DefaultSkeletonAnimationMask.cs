namespace Models.HitBox.SkeletonAnimationMask;

public class DefaultSkeletonAnimationMask : ISkeletonAnimationMask
{
	private readonly BlendTreeDescription _blendTree; //Field offset: 0x10
	private readonly byte _mask; //Field offset: 0x18

	public DefaultSkeletonAnimationMask(BlendTreeDescription blendTree, byte mask) { }

	public override void Calculate(out BlendTreeDescription blendTree, out byte mask) { }

}


namespace Models.HitBox.SkeletonAnimationMask;

public class EmptySkeletonAnimationMask : ISkeletonAnimationMask
{

	public EmptySkeletonAnimationMask() { }

	public override void Calculate(out BlendTreeDescription blendTree, out byte mask) { }

}


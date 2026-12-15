namespace Models.HitBox.BlendTreeNode;

public interface IBlendTreeNode
{

	public void CollectAnimationClips(ReadOnlySpan<Single> args, float nodeWeight, List<ValueTuple`2<AnimationClip, Single>> result) { }

}


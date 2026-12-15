namespace Models.HitBox.Interpolation.Collection;

public interface IInterpolatedHitBoxes
{

	public void Clear() { }

	public HitBoxesData Get(long ts) { }

	public void Resize(int requiredCount) { }

	public bool TryGet(long ts, out HitBoxesData hitBoxesData) { }

}


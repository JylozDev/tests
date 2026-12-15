namespace Models.HitBox.Interpolation.Collection;

public class InterpolatedHitBoxes : IInterpolatedHitBoxes
{
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x10
	private HitBoxesData[] _pool; //Field offset: 0x18
	private readonly Dictionary<Int64, Int32> _cache; //Field offset: 0x20

	public InterpolatedHitBoxes(HitBoxesModel hitBoxesModel, int startCount = 5) { }

	public override void Clear() { }

	public override HitBoxesData Get(long ts) { }

	private static void InitializePool(HitBoxesData[] pool, int from, int to, HitBoxesModel hitBoxesModel) { }

	public override void Resize(int requiredCount) { }

	public override bool TryGet(long ts, out HitBoxesData hitBoxesData) { }

}


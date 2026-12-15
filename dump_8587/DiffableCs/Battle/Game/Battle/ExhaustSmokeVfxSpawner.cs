namespace Game.Battle;

public class ExhaustSmokeVfxSpawner : MonoBehaviour
{
	private readonly HashSet<IDisposableContent`1<ExhaustSmokeVfx>> _current; //Field offset: 0x20

	public ExhaustSmokeVfxSpawner() { }

	public void Clear() { }

	private void DisposeVfx(IDisposableContent<ExhaustSmokeVfx> vfxContent) { }

	public void PlayVfx(IDisposableContent<ExhaustSmokeVfx> vfx) { }

	public void StopVfx(IDisposableContent<ExhaustSmokeVfx> vfx) { }

}


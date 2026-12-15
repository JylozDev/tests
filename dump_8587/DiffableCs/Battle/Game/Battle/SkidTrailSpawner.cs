namespace Game.Battle;

public class SkidTrailSpawner : MonoBehaviour
{
	private readonly HashSet<IDisposableContent`1<SkidTrail>> _trails; //Field offset: 0x20
	private readonly Queue<IDisposableContent`1<SkidTrail>> _toDestroy; //Field offset: 0x28

	public SkidTrailSpawner() { }

	public void Clear() { }

	private void DestroyTrail() { }

	private void DisposeTrail(IDisposableContent<SkidTrail> trailContent) { }

	public void EndTrailAndStartDestroyTimer(IDisposableContent<SkidTrail> trail, float time) { }

	private void StartDestroyTimer(float time) { }

	public void StartTrail(IDisposableContent<SkidTrail> trail) { }

}


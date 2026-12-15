namespace Tripolygon.UModelerX.Runtime;

internal class UModelerXCurveCache : MonoBehaviour
{
	public UModelerXCurveMesh[] items; //Field offset: 0x20

	public UModelerXCurveCache() { }

	public void Backup(HashSet<UModelerXCurveMesh> objs) { }

	public static UModelerXCurveCache Create() { }

	public void Dispose() { }

	public void Restore(HashSet<UModelerXCurveMesh> objs) { }

}


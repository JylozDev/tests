namespace CinemachineTPSO;

internal static class SphereCastCameraExtension
{
	internal class SphereCastResult
	{
		public int HitCount; //Field offset: 0x10
		public RaycastHit[] Hits; //Field offset: 0x18
		public Boolean[] HitOverlaps; //Field offset: 0x20

		public SphereCastResult(int capacity = 8) { }

		public void UpdateCapacity(int newCapacity) { }

	}

	private static RaycastHit[] _sphereCastResults; //Field offset: 0x0

	private static SphereCastCameraExtension() { }

	public static void CameraLineSphereCast(in Vector3 from, in Vector3 direction, float length, float radius, int layerMask, in string ignoreTag, SphereCastResult result) { }

}


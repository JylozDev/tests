namespace Game.Rendering.SDFEffects;

public class EmitterRuntimeData
{
	internal struct MotionData
	{
		public Transform RelativeTransform; //Field offset: 0x0
		public Vector3 LocalCenter; //Field offset: 0x8
		public Vector3 LastPosition; //Field offset: 0x14
		public int LastUpdatedFrame; //Field offset: 0x20
		public float EmissionIntensity; //Field offset: 0x24

	}

	public MotionData OwnerMotion; //Field offset: 0x10
	public MotionData[] Spheres; //Field offset: 0x38
	public MotionData[] Capsules; //Field offset: 0x40
	public MotionData[] Cylinders; //Field offset: 0x48
	public MotionData[] Boxes; //Field offset: 0x50

	public EmitterRuntimeData(Vector3 lastPosition) { }

}


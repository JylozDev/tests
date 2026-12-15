namespace Game.Rendering.SDFEffects;

[ExecuteInEditMode]
public class SDFEffectView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private List<SphereSdf> <Spheres>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<CapsuleSdf> <Capsules>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private List<CylinderSdf> <Cylinders>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private List<BoxSdf> <Boxes>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private bool <RenderWhenNotMoving>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <RenderWhenNotMovingEmissionIntensity>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private SDFEffectType <Type>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Water emitters only. Unregister after one water simulation update; box effect type overrides are ignored.")]
	private bool <RenderOnlyOneFrame>k__BackingField; //Field offset: 0x4C

	public private List<BoxSdf> Boxes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<CapsuleSdf> Capsules
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<CylinderSdf> Cylinders
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsOneShotWaterEmitter
	{
		 get { } //Length: 17
	}

	public private bool RenderOnlyOneFrame
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool RenderWhenNotMoving
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float RenderWhenNotMovingEmissionIntensity
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private List<SphereSdf> Spheres
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SDFEffectType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SDFEffectView() { }

	private static void DrawWireCylinder(Vector3 center, Vector3 axis, float halfHeight, float radius) { }

	[CompilerGenerated]
	public List<BoxSdf> get_Boxes() { }

	[CompilerGenerated]
	public List<CapsuleSdf> get_Capsules() { }

	[CompilerGenerated]
	public List<CylinderSdf> get_Cylinders() { }

	public bool get_IsOneShotWaterEmitter() { }

	[CompilerGenerated]
	public bool get_RenderOnlyOneFrame() { }

	[CompilerGenerated]
	public bool get_RenderWhenNotMoving() { }

	[CompilerGenerated]
	public float get_RenderWhenNotMovingEmissionIntensity() { }

	[CompilerGenerated]
	public List<SphereSdf> get_Spheres() { }

	[CompilerGenerated]
	public SDFEffectType get_Type() { }

	private Matrix4x4 GetShapeMatrix(Transform relativeTransform, Vector3 localCenter, Vector3 localRotation, Vector3 localScale, out Quaternion rotation) { }

	public void GetWorldBox(BoxSdf box, out Vector3 center, out Vector3 halfExtents, out Quaternion rotation, out Vector3 boundsExtent) { }

	public void GetWorldCapsule(CapsuleSdf capsule, out Vector3 center, out Vector3 axis, out float halfSegment, out float radius) { }

	public void GetWorldCylinder(CylinderSdf cylinder, out Vector3 center, out Vector3 axis, out float halfHeight, out float radius) { }

	public void GetWorldSphere(SphereSdf sphere, out Vector3 center, out float radius) { }

	private void OnDisable() { }

	private void OnDrawGizmosSelected() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_Boxes(List<BoxSdf> value) { }

	[CompilerGenerated]
	private void set_Capsules(List<CapsuleSdf> value) { }

	[CompilerGenerated]
	private void set_Cylinders(List<CylinderSdf> value) { }

	[CompilerGenerated]
	private void set_RenderOnlyOneFrame(bool value) { }

	[CompilerGenerated]
	private void set_RenderWhenNotMoving(bool value) { }

	[CompilerGenerated]
	private void set_RenderWhenNotMovingEmissionIntensity(float value) { }

	[CompilerGenerated]
	private void set_Spheres(List<SphereSdf> value) { }

	[CompilerGenerated]
	private void set_Type(SDFEffectType value) { }

}


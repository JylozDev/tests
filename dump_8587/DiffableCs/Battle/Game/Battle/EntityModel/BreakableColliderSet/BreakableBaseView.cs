namespace Game.Battle.EntityModel.BreakableColliderSet;

public abstract class BreakableBaseView : MonoBehaviour, IComponentContent
{
	private static int _startTimeProperty; //Field offset: 0x0
	private static int _centerProperty; //Field offset: 0x4
	private static int _frameBoxProperty; //Field offset: 0x8
	private static int _hitDirectionProperty; //Field offset: 0xC
	private static int _hitVectorProperty; //Field offset: 0x10
	private static int _spreadPowerProperty; //Field offset: 0x14
	private static int _spreadRadius; //Field offset: 0x18
	private static int _pushPower; //Field offset: 0x1C
	private static int _pushPowerRadius; //Field offset: 0x20
	private static int _additionalPushPower; //Field offset: 0x24
	private static int _additionalPushPowerRadius; //Field offset: 0x28
	private static int _gradientPush; //Field offset: 0x2C
	private static int _gradientPushRandomMin; //Field offset: 0x30
	private static int _gradientPushRandomMax; //Field offset: 0x34
	private static int _minRotation; //Field offset: 0x38
	private static int _maxRotation; //Field offset: 0x3C
	private static int _gradientPushRotation; //Field offset: 0x40
	private static int _gradientPushRotationFalloff; //Field offset: 0x44
	private static int _pushFalloff; //Field offset: 0x48
	private static int _gradientPushAxisRotation; //Field offset: 0x4C
	private static int _slowMotionWidth; //Field offset: 0x50
	private static int _slowMotionOffset; //Field offset: 0x54
	private static int _slowMotionAmplitude; //Field offset: 0x58
	private static int _animationIndex; //Field offset: 0x5C
	private Vector3 _center; //Field offset: 0x20
	private float _direction; //Field offset: 0x2C

	protected abstract Material Material
	{
		 get { } //Length: 0
	}

	private static BreakableBaseView() { }

	protected BreakableBaseView() { }

	protected abstract Material get_Material() { }

	public abstract void ResetOnDisposeContent() { }

	public void SetAnimationIndex(BreakableColliderHitTypeViewDescription breakableHitTypeDescription) { }

	public abstract void SetEnabledMeshRenderer(bool isEnabled) { }

	public void SetFrameBox(Vector3 frame) { }

	public void SetHit(Vector3 center, float direction, BreakableColliderHitTypeViewDescription breakableHitTypeDescription) { }

	private void SetHitInShader(Vector3 point, float direction) { }

	private void SetHitSettings(BreakableColliderHitTypeViewDescription breakableHitTypeDescription) { }

	public void SetHitVector(Vector3 normal) { }

	public abstract void SetLocalBounds(float size) { }

	public abstract void SetProbeUsage(MeshRenderer[] viewRenderers) { }

	public void SetTime(float time) { }

	protected static void UpdateMeshRendererParams(MeshRenderer meshRenderer, int index, MeshRenderer[] viewRenderers) { }

}


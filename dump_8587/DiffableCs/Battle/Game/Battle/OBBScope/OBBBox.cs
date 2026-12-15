namespace Game.Battle.OBBScope;

public class OBBBox
{
	[SerializeField]
	public Vector3 Center; //Field offset: 0x10
	[SerializeField]
	public Vector3 Size; //Field offset: 0x1C
	[SerializeField]
	public Vector3 Rotation; //Field offset: 0x28
	[SerializeField]
	public bool DisabledShots; //Field offset: 0x34
	[SerializeField]
	public bool DisabledGrenadeCollisions; //Field offset: 0x35
	[SerializeField]
	public SurfaceTypeValue SurfaceType; //Field offset: 0x38
	[SerializeField]
	public HitTypeValue HitType; //Field offset: 0x40

	public OBBBox() { }

	public ValueTuple<Vector3, Quaternion, Vector3> ToGlobal(Transform transform) { }

	public OBB ToGlobalObb(Transform transform) { }

	public OBB ToLocalObb() { }

}


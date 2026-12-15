namespace Models.Physics.Manifolds.Data.Input;

public class PhysicsManifoldInputData
{
	public readonly PhysicsManifoldTestsInputData<BoxBoxManifoldTestInput> BoxBox; //Field offset: 0x10
	public readonly PhysicsManifoldTestsInputData<BoxCapsuleManifoldTestInput> BoxCapsule; //Field offset: 0x18
	public readonly PhysicsManifoldTestsInputData<BoxTerrainManifoldTestInput> BoxTerrain; //Field offset: 0x20
	public readonly PhysicsManifoldTestsInputData<BoxTriangleManifoldTestInput> BoxTriangle; //Field offset: 0x28
	public readonly PhysicsManifoldTestsInputData<CapsuleCapsuleManifoldTestInput> CapsuleCapsule; //Field offset: 0x30
	public readonly PhysicsManifoldTestsInputData<CapsuleHullManifoldTestInput> CapsuleHull; //Field offset: 0x38
	public readonly PhysicsManifoldTestsInputData<HullBoxManifoldTestInput> HullBox; //Field offset: 0x40
	public readonly PhysicsManifoldTestsInputData<HullHullManifoldTestInput> HullHull; //Field offset: 0x48
	public readonly PhysicsManifoldTestsInputData<HullTerrainManifoldTestInput> HullTerrain; //Field offset: 0x50
	public readonly PhysicsManifoldTestsInputData<HullTriangleManifoldTestInput> HullTriangle; //Field offset: 0x58
	public readonly PhysicsManifoldTestsInputData<PlayerBoxManifoldTestInput> PlayerBox; //Field offset: 0x60
	public readonly PhysicsManifoldTestsInputData<PlayerHullManifoldTestInput> PlayerHull; //Field offset: 0x68
	public readonly PhysicsManifoldTestsInputData<PlayerPlayerManifoldTestInput> PlayerPlayer; //Field offset: 0x70
	public readonly PhysicsManifoldTestsInputData<PlayerTerrainManifoldTestInput> PlayerTerrain; //Field offset: 0x78
	public readonly PhysicsManifoldTestsInputData<PlayerTriangleManifoldTestInput> PlayerTriangle; //Field offset: 0x80
	public readonly PhysicsManifoldTestsInputData<RoundedBoxBoxManifoldTestInput> RoundedBoxBox; //Field offset: 0x88
	public readonly PhysicsManifoldTestsInputData<RoundedBoxCapsuleManifoldTestInput> RoundedBoxCapsule; //Field offset: 0x90
	public readonly PhysicsManifoldTestsInputData<RoundedBoxHullManifoldTestInput> RoundedBoxHull; //Field offset: 0x98
	public readonly PhysicsManifoldTestsInputData<RoundedBoxTerrainManifoldTestInput> RoundedBoxTerrain; //Field offset: 0xA0
	public readonly PhysicsManifoldTestsInputData<RoundedBoxTriangleManifoldTestInput> RoundedBoxTriangle; //Field offset: 0xA8
	public readonly PhysicsManifoldTestsInputData<SphereHullManifoldTestInput> SphereHull; //Field offset: 0xB0
	public readonly PhysicsManifoldTestsInputData<SphereSphereManifoldTestInput> SphereSphere; //Field offset: 0xB8
	public readonly PhysicsManifoldTestsInputData<SphereTriangleManifoldTestInput> SphereTriangle; //Field offset: 0xC0

	public PhysicsManifoldInputData() { }

}


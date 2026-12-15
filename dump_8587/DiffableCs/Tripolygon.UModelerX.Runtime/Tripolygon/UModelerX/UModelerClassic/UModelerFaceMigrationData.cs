namespace Tripolygon.UModelerX.UModelerClassic;

public class UModelerFaceMigrationData
{
	public LoopMigration triangulationDatas; //Field offset: 0x10
	public LoopMigration outLoop; //Field offset: 0x18
	public LoopMigration[] innerLoops; //Field offset: 0x20
	public int faceMaterialIDs; //Field offset: 0x28
	public bool faceOpen; //Field offset: 0x2C
	public bool faceUnwrappeds; //Field offset: 0x2D
	public int faceSmoothingGroupIDs; //Field offset: 0x30

	public UModelerFaceMigrationData() { }

}


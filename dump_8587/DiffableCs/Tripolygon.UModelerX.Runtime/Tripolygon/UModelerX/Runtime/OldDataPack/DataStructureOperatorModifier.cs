namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public abstract class DataStructureOperatorModifier : ScriptableObject
{
	[SerializeField]
	public bool isEnabled; //Field offset: 0x18
	[SerializeField]
	public bool isObjectMode; //Field offset: 0x19
	[SerializeField]
	public string modifierID; //Field offset: 0x20
	[SerializeField]
	public EdBuildVersion buildVersion; //Field offset: 0x28
	[SerializeField]
	public EdBuildVersion inBuildVersion; //Field offset: 0x50

	protected DataStructureOperatorModifier() { }

	public abstract void Deserialize(UMXModifier modifier) { }

}


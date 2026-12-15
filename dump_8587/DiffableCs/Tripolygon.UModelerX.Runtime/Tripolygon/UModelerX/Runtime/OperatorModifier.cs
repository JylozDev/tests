namespace Tripolygon.UModelerX.Runtime;

public abstract class OperatorModifier : UMXModifier
{
	protected EdMesh modifierMesh; //Field offset: 0x80
	[SerializeField]
	protected EdBuildVersion buildVersion; //Field offset: 0x88
	[SerializeField]
	protected EdBuildVersion inBuildVersion; //Field offset: 0xB0

	public EdBuildVersion BuildVersion
	{
		 get { } //Length: 8
	}

	public EdBuildVersion InBuildVersion
	{
		 get { } //Length: 8
	}

	public virtual EdBuildVersion ModifierBuildVersion
	{
		 get { } //Length: 38
	}

	public EdMesh ModifierMesh
	{
		 get { } //Length: 8
	}

	protected OperatorModifier() { }

	protected override void AdditionalCheck(ref EdBuildHint hint) { }

	private EdBuildVersion BuildNextVersion(EdBuildVersion inBuildVersion, ref EdBuildHint hint) { }

	public EdBuildVersion get_BuildVersion() { }

	public EdBuildVersion get_InBuildVersion() { }

	public virtual EdBuildVersion get_ModifierBuildVersion() { }

	public EdMesh get_ModifierMesh() { }

	protected virtual void OnInitialize() { }

	public abstract EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public abstract EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public void OperateSource(ref EdBuildHint hint, SourceMesh inSourceMesh) { }

	public override void ResetCache() { }

}


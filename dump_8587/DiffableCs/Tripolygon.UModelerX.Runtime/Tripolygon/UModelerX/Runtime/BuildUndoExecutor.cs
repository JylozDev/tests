namespace Tripolygon.UModelerX.Runtime;

internal sealed class BuildUndoExecutor : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private UModelerXEditableMesh <modelerMesh>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private EdBuildHint <buildHint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EdBuildVersion <backupBuildVersion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <isUndo>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EdBuildVersion <redoBuildVersion>k__BackingField; //Field offset: 0x58

	private EdBuildVersion backupBuildVersion
	{
		[CompilerGenerated]
		private get { } //Length: 29
		[CompilerGenerated]
		private set { } //Length: 36
	}

	private EdBuildHint buildHint
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private bool isUndo
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private UModelerXEditableMesh modelerMesh
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private EdBuildVersion redoBuildVersion
	{
		[CompilerGenerated]
		private get { } //Length: 29
		[CompilerGenerated]
		private set { } //Length: 36
	}

	public BuildUndoExecutor() { }

	public static void Build(UModelerXEditableMesh inModelerMesh, EdBuildHint inBuildHint, bool topologyChanged = false) { }

	[CompilerGenerated]
	private EdBuildVersion get_backupBuildVersion() { }

	[CompilerGenerated]
	private EdBuildHint get_buildHint() { }

	[CompilerGenerated]
	private bool get_isUndo() { }

	[CompilerGenerated]
	private UModelerXEditableMesh get_modelerMesh() { }

	[CompilerGenerated]
	private EdBuildVersion get_redoBuildVersion() { }

	[CompilerGenerated]
	private void set_backupBuildVersion(EdBuildVersion value) { }

	[CompilerGenerated]
	private void set_buildHint(EdBuildHint value) { }

	[CompilerGenerated]
	private void set_isUndo(bool value) { }

	[CompilerGenerated]
	private void set_modelerMesh(UModelerXEditableMesh value) { }

	[CompilerGenerated]
	private void set_redoBuildVersion(EdBuildVersion value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}


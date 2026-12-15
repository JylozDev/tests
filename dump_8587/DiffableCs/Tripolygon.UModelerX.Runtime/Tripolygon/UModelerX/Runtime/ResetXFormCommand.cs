namespace Tripolygon.UModelerX.Runtime;

public class ResetXFormCommand : UMXModelerCommandBase
{
	internal enum Type : int
	{
		All = 0,
		Position = 1,
		Rotate = 2,
		Scale = 3,
	}

	[SerializeField]
	private Vector3 originalPos; //Field offset: 0x58
	[SerializeField]
	private Quaternion originalRot; //Field offset: 0x64
	[SerializeField]
	private Vector3 originalScale; //Field offset: 0x74
	[SerializeField]
	private Matrix4x4 resetTM; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Type <ResetType>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private bool <ScaleFlip>k__BackingField; //Field offset: 0xC4

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	private Type ResetType
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool ScaleFlip
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ResetXFormCommand() { }

	public ResetXFormCommand(Type inResetType) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	private Type get_ResetType() { }

	[CompilerGenerated]
	public bool get_ScaleFlip() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_ResetType(Type value) { }

	[CompilerGenerated]
	public void set_ScaleFlip(bool value) { }

	private void TransformEdMesh(Matrix4x4 tm) { }

}


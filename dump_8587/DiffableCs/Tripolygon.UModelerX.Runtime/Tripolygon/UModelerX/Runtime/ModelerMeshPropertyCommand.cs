namespace Tripolygon.UModelerX.Runtime;

public sealed class ModelerMeshPropertyCommand : PropertyCommand
{
	[SerializeField]
	private UModelerXEditableMesh modelerMesh; //Field offset: 0x70
	[SerializeField]
	private int modelerMeshInstanceID; //Field offset: 0x78

	[ValidationNotNull]
	public UModelerXEditableMesh ModelerMesh
	{
		 get { } //Length: 187
		 set { } //Length: 76
	}

	private PropertyInfo PropertyInfo
	{
		private get { } //Length: 67
	}

	public ModelerMeshPropertyCommand() { }

	public UModelerXEditableMesh get_ModelerMesh() { }

	private PropertyInfo get_PropertyInfo() { }

	protected virtual object GetValue() { }

	public void set_ModelerMesh(UModelerXEditableMesh value) { }

	protected virtual void SetValue(object value) { }

}


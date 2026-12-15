namespace Tripolygon.UModelerX.Runtime;

public class TranslateTransformsCommand : UMXModelerCommandBase
{
	[SerializeField]
	private UMXTRS[] umxBackUpTRS; //Field offset: 0x58
	[SerializeField]
	public Transform[] Transforms; //Field offset: 0x60
	[SerializeField]
	private UMXTRS[] umxTranslateTRS; //Field offset: 0x68

	public virtual UMXCommandModificationType ModificationType
	{
		 get { } //Length: 3
	}

	public TranslateTransformsCommand(Transform[] inTransforms) { }

	public virtual UMXCommandModificationType get_ModificationType() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public void UpdateTransform(Transform inTransform, Vector3 pos, Quaternion rot) { }

	private void UpdateTransform() { }

}


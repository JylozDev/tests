namespace Tripolygon.UModelerX.Runtime;

[Priority(70)]
[UMPropertyGroup]
[UMXModifier(DocumentUrl = "modeling/push-modifier")]
public class PushModifier : OperatorModifier
{
	[SerializeField]
	private float pushSize; //Field offset: 0xD8

	[UMProperty(DefaultValue = 0.001)]
	[ValidationRange(-100, 100)]
	public float PushSize
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	public PushModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	public float get_PushSize() { }

	[OnPropertyChanged("PushSize")]
	private void OnPushSizeChanged() { }

	public virtual EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public virtual EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public void set_PushSize(float value) { }

	internal void SetModifierData(float pushSize) { }

	public void SetPushSize(float pushSize) { }

}


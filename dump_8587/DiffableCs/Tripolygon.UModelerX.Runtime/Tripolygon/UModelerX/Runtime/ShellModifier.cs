namespace Tripolygon.UModelerX.Runtime;

[Priority(80)]
[UMPropertyGroup]
[UMXModifier(DocumentUrl = "modeling/shell-modifier")]
public class ShellModifier : OperatorModifier
{
	[SerializeField]
	public float innerAmount; //Field offset: 0xD8
	[SerializeField]
	public float outerAmount; //Field offset: 0xDC
	[SerializeField]
	public int segments; //Field offset: 0xE0
	[SerializeField]
	public bool evenThickness; //Field offset: 0xE4
	[SerializeField]
	public bool previewOverlay; //Field offset: 0xE5
	private ShellModifierCache shellCache; //Field offset: 0xE8

	[UMProperty(DefaultValue = False)]
	public bool EvenThickness
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	public float InnerSize
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = 0)]
	[ValidationRange(-1, 1)]
	public float Offset
	{
		 get { } //Length: 45
		 set { } //Length: 355
	}

	public float OuterSize
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = False)]
	public bool PreviewOverlay
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = 1)]
	[ValidationRange(1, 128)]
	public int Segments
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	public ShellModifierCache ShellCache
	{
		 get { } //Length: 8
	}

	[UMProperty(DefaultValue = 0.002)]
	[ValidationRange(0.001, 200)]
	public float Thickness
	{
		 get { } //Length: 17
		 set { } //Length: 349
	}

	public ShellModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	public bool get_EvenThickness() { }

	public float get_InnerSize() { }

	public float get_Offset() { }

	public float get_OuterSize() { }

	public bool get_PreviewOverlay() { }

	public int get_Segments() { }

	public ShellModifierCache get_ShellCache() { }

	public float get_Thickness() { }

	[OnPropertyChanged("Segments")]
	[OnPropertyChanged("PreviewOverlay")]
	private void InvokeAllBuild() { }

	[OnPropertyChanged("OuterSize")]
	[OnPropertyChanged("InnerSize")]
	[OnPropertyChanged("EvenThickness")]
	private void InvokePositionBuild() { }

	public virtual EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public virtual EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public void set_EvenThickness(bool value) { }

	public void set_InnerSize(float value) { }

	public void set_Offset(float value) { }

	public void set_OuterSize(float value) { }

	public void set_PreviewOverlay(bool value) { }

	public void set_Segments(int value) { }

	public void set_Thickness(float value) { }

}


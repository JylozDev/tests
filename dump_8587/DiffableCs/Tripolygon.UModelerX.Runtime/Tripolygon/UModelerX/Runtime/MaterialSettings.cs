namespace Tripolygon.UModelerX.Runtime;

[Priority(50)]
[UMPropertyGroup("UModelerX", Category = "Material")]
[UMSettings]
public static class MaterialSettings
{
	internal enum UnityRenderpipeMode : int
	{
		BuiltIn = 0,
		URP = 1,
		HDRP = 2,
	}

	private static readonly PropertiesObject obj; //Field offset: 0x0
	private static Texture2D materialTexture; //Field offset: 0x8
	private static float materialSmoothness; //Field offset: 0x10
	private static Vector2 materialTiling; //Field offset: 0x14
	private static Color materialColor; //Field offset: 0x1C
	private static Material defaultMaterial; //Field offset: 0x30
	[CompilerGenerated]
	private static PropertyChangedEventHandler PropertyChanged; //Field offset: 0x38

	public static event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	[UMProperty(DescriptorTypeName = "Tripolygon.UModelerX.Editor.Models.UMPropertyDescriptorDefaultMaterial, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	[UMPropertyEditor("Tripolygon.UModelerX.Editor.Models.UMPropertyEditorDefaultMaterial, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	public static Material DefaultMaterial
	{
		 get { } //Length: 835
		 set { } //Length: 149
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Color", Category = "Material", DefaultValue = "#999999FF")]
	public static Color MaterialColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Smoothness", Category = "Material", DefaultValue = 0.49)]
	[ValidationRange(0, 1)]
	public static float MaterialSmoothness
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Texture", Category = "Material", DefaultValue = "Materials/UModelerX_grid_texture")]
	public static Texture2D MaterialTexture
	{
		 get { } //Length: 79
		 set { } //Length: 149
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Tiling", Category = "Material", DefaultValue = "1.0, 1.0")]
	public static Vector2 MaterialTiling
	{
		 get { } //Length: 93
		 set { } //Length: 160
	}

	private static MaterialSettings() { }

	[CompilerGenerated]
	public static void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public static Material get_DefaultMaterial() { }

	public static Color get_MaterialColor() { }

	public static float get_MaterialSmoothness() { }

	public static Texture2D get_MaterialTexture() { }

	public static Vector2 get_MaterialTiling() { }

	public static UnityRenderpipeMode GetRenderpipeMode() { }

	private static void InvokePropertyChangedEvent(string propertyName) { }

	private static bool IsChangableMaterial(Material material) { }

	[OnPropertyChanged("MaterialColor", SupressWarning = True)]
	[OnPropertyChanged("DefaultMaterial", SupressWarning = True)]
	private static void OnMaterialColorChanged() { }

	[OnPropertyChanged("MaterialSmoothness", SupressWarning = True)]
	[OnPropertyChanged("DefaultMaterial", SupressWarning = True)]
	private static void OnMaterialSmoothness() { }

	[OnPropertyChanged("MaterialTexture", SupressWarning = True)]
	[OnPropertyChanged("DefaultMaterial", SupressWarning = True)]
	private static void OnMaterialTextureChanged() { }

	[OnPropertyChanged("MaterialTiling", SupressWarning = True)]
	[OnPropertyChanged("DefaultMaterial", SupressWarning = True)]
	private static void OnMaterialTilingChanged() { }

	[CompilerGenerated]
	public static void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public static void set_DefaultMaterial(Material value) { }

	public static void set_MaterialColor(Color value) { }

	public static void set_MaterialSmoothness(float value) { }

	public static void set_MaterialTexture(Texture2D value) { }

	public static void set_MaterialTiling(Vector2 value) { }

}


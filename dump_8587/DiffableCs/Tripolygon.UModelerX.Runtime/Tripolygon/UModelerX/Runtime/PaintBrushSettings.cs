namespace Tripolygon.UModelerX.Runtime;

[UMPropertyGroup]
[UMSettings]
public static class PaintBrushSettings
{
	private static readonly PropertiesObject obj; //Field offset: 0x0
	private static bool brushScreenSpace; //Field offset: 0x8
	private static bool enableOpacity; //Field offset: 0x9
	private static float minOpacity; //Field offset: 0xC
	private static float maxOpacity; //Field offset: 0x10
	private static bool enableBrushSize; //Field offset: 0x14
	private static float minBrushSize; //Field offset: 0x18
	private static float maxBrushSize; //Field offset: 0x1C
	private static int size; //Field offset: 0x20
	private static float worldSize; //Field offset: 0x24
	private static bool fillCameraBased; //Field offset: 0x28
	private static bool eraseMode; //Field offset: 0x29
	private static bool triangleMode; //Field offset: 0x2A
	private static bool sd_projectiononly; //Field offset: 0x2B
	private static string sd_address; //Field offset: 0x30
	private static string sd_prompt; //Field offset: 0x38
	private static string sd_negative_prompt; //Field offset: 0x40
	private static long sd_seed; //Field offset: 0x48
	private static float sd_cfgscale; //Field offset: 0x50
	private static string sd_sampler; //Field offset: 0x58
	private static string sd_model; //Field offset: 0x60
	private static int sd_samplingstep; //Field offset: 0x68
	private static int sd_batchcount; //Field offset: 0x6C
	private static int sd_imagesize; //Field offset: 0x70
	private static bool sd_tiling; //Field offset: 0x74
	private static bool sd_restoreface; //Field offset: 0x75
	private static bool sd_usedepth; //Field offset: 0x76
	private static bool sd_repeat_generation; //Field offset: 0x77
	private static float sd_depthnear; //Field offset: 0x78
	private static float sd_depthfar; //Field offset: 0x7C
	private static float sd_controlweight0; //Field offset: 0x80
	private static string sd_controlmode0; //Field offset: 0x88
	private static bool sd_img2img; //Field offset: 0x90
	private static bool sd_custominput; //Field offset: 0x91
	private static Texture2D sd_customtexture; //Field offset: 0x98
	private static bool sd_inpaint; //Field offset: 0xA0
	private static string sd_controlnet1; //Field offset: 0xA8
	private static string sd_controlmodel1; //Field offset: 0xB0
	private static string sd_controlinput1; //Field offset: 0xB8
	private static float sd_controlweight1; //Field offset: 0xC0
	private static string sd_controlmode1; //Field offset: 0xC8
	private static float sd_controlstylefidelity1; //Field offset: 0xD0
	private static int sd_controlcannylowthreshold1; //Field offset: 0xD4
	private static int sd_controlcannyhighthreshold1; //Field offset: 0xD8
	private static Texture2D sd_controlinputtex1; //Field offset: 0xE0
	private static string sd_controlnet2; //Field offset: 0xE8
	private static string sd_controlmodel2; //Field offset: 0xF0
	private static string sd_controlinput2; //Field offset: 0xF8
	private static float sd_controlweight2; //Field offset: 0x100
	private static string sd_controlmode2; //Field offset: 0x108
	private static float sd_controlstylefidelity2; //Field offset: 0x110
	private static int sd_controlcannylowthreshold2; //Field offset: 0x114
	private static int sd_controlcannyhighthreshold2; //Field offset: 0x118
	private static Texture2D sd_controlinputtex2; //Field offset: 0x120
	private static string sd_maskedcontent; //Field offset: 0x128
	private static string sd_controlnet_model; //Field offset: 0x130
	private static float sd_denoising; //Field offset: 0x138
	private static string sd_prompt_history; //Field offset: 0x140
	private static string sd_recent_export_path; //Field offset: 0x148
	private static bool sd_hires; //Field offset: 0x150
	private static string sd_upscaler; //Field offset: 0x158
	private static float sd_upscaler_denoise_strength; //Field offset: 0x160
	private static float sd_upscale; //Field offset: 0x164
	private static int sd_hires_steps; //Field offset: 0x168
	private static int opacity; //Field offset: 0x16C
	private static int hardness; //Field offset: 0x170
	private static int jittering; //Field offset: 0x174
	private static float spacing; //Field offset: 0x178
	private static float maskValue; //Field offset: 0x17C
	private static float brushRotation; //Field offset: 0x180
	private static BrushShape brushShape; //Field offset: 0x184
	private static ProjectionType projectionType; //Field offset: 0x188
	private static float penPressure; //Field offset: 0x18C
	private static bool penConnected; //Field offset: 0x190
	private static bool isUsingPen; //Field offset: 0x191
	public static List<String> Samplers; //Field offset: 0x198
	public static List<String> Models; //Field offset: 0x1A0
	public static List<String> ControlnetModelList; //Field offset: 0x1A8
	public static List<String> ControlnetModulelList; //Field offset: 0x1B0
	public static List<String> UpscalerList; //Field offset: 0x1B8
	[CompilerGenerated]
	private static string <SelectedChannel>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private static string <LayerFilter>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private static PropertyChangedEventHandler PropertyChanged; //Field offset: 0x1D0

	public static event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 245
		[CompilerGenerated]
		 remove { } //Length: 245
	}

	public static float ActualOpacity
	{
		 get { } //Length: 287
	}

	[UMProperty(DefaultValue = "http://localhost:7860", DisplayName = "Address", Category = "AI")]
	public static string Address
	{
		 get { } //Length: 79
		 set { } //Length: 149
	}

	[UMProperty(DefaultValue = 1, DisplayName = "Batch Count", Category = "AI")]
	[ValidationSet(new IL2CPP_TYPE_OBJECT[] {1, 2, 3, 4})]
	public static int BatchCount
	{
		 get { } //Length: 78
		 set { } //Length: 148
	}

	[UMProperty]
	public static float BrushRotation
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = True, DisplayName = "ScreenSizeBrush", Category = "BrushPaint")]
	public static bool BrushScreenSpace
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(Category = "BrushPaint")]
	public static BrushShape BrushShape
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	[UMProperty(DefaultValue = 7, DisplayName = "CFG Scale", Category = "AI")]
	[ValidationRange(1, 30)]
	public static float CFGScale
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[GenAIControlnetModelValidationSet]
	[UMProperty(DefaultValue = "control_sd15_depth [fef5e48e]", DisplayName = "  Controlnet Model", Category = "DepthMap")]
	[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	public static string ControlnetModel
	{
		 get { } //Length: 108
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = False, DisplayName = "  Use Custom Texture For Input", Category = "Img2Img")]
	public static bool CustomInput
	{
		 get { } //Length: 82
		 set { } //Length: 153
	}

	[UMProperty(DisplayName = "    Custom Texture", Category = "Img2ImgCustomTexture")]
	public static Texture2D CustomTexture
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = 0.4, DisplayName = "  Denoising strength", Category = "Img2Img")]
	[ValidationRange(0, 1)]
	public static float Denoising
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = 0, DisplayName = "  Far Distance Margin", Category = "DepthMap2")]
	public static float DepthFarPlane
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[UMProperty(DefaultValue = True, DisplayName = "Use Depth Control Net", Category = "AI")]
	public static bool DepthMap
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(DefaultValue = 0, DisplayName = "  Near Distance Margin", Category = "DepthMap2")]
	public static float DepthNearPlane
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[ImageToggleEditor]
	[UMProperty(DefaultValue = True, Category = "Pen")]
	public static bool EnableBrushSize
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[ImageToggleEditor]
	[UMProperty(DefaultValue = True, Category = "Pen")]
	public static bool EnableOpacity
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(DefaultValue = False, DisplayName = "Erase", Category = "NoMask")]
	public static bool EraseMode
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(DefaultValue = 200, DisplayName = "  Canny High Threshold", Category = "UseExtraControlnetCanny1")]
	[ValidationRange(1, 255)]
	public static int ExtraControlnetCannyHighThreshold1
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	[UMProperty(DefaultValue = 200, DisplayName = "  Canny High Threshold", Category = "UseExtraControlnetCanny2")]
	[ValidationRange(1, 255)]
	public static int ExtraControlnetCannyHighThreshold2
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	[UMProperty(DefaultValue = 100, DisplayName = "  Canny Low Threshold", Category = "UseExtraControlnetCanny1")]
	[ValidationRange(1, 255)]
	public static int ExtraControlnetCannyLowThreshold1
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	[UMProperty(DefaultValue = 100, DisplayName = "  Canny Low Threshold", Category = "UseExtraControlnetCanny2")]
	[ValidationRange(1, 255)]
	public static int ExtraControlnetCannyLowThreshold2
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	[UMProperty(DefaultValue = "SceneMap", DisplayName = "  Input", Category = "UseExtraControlnet1")]
	[ValidationSet(new IL2CPP_TYPE_OBJECT[] {"SceneMap", "SceneMap_NoAlbedo", "DepthMap", "CustomTexture"})]
	public static string ExtraControlnetInput1
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = "SceneMap", DisplayName = "  Input", Category = "UseExtraControlnet2")]
	[ValidationSet(new IL2CPP_TYPE_OBJECT[] {"SceneMap", "SceneMap_NoAlbedo", "DepthMap", "CustomTexture"})]
	public static string ExtraControlnetInput2
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = "Balanced", DisplayName = "  Mode", Category = "DepthMap")]
	[ValidationSet(new IL2CPP_TYPE_OBJECT[] {"Balanced", "My prompt is more important", "ControlnNet is more important"})]
	public static string ExtraControlnetMode0
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = "Balanced", DisplayName = "  Mode", Category = "UseExtraControlnet1")]
	[ValidationSet(new IL2CPP_TYPE_OBJECT[] {"Balanced", "My prompt is more important", "ControlnNet is more important"})]
	public static string ExtraControlnetMode1
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = "Balanced", DisplayName = "  Mode", Category = "UseExtraControlnet2")]
	[ValidationSet(new IL2CPP_TYPE_OBJECT[] {"Balanced", "My prompt is more important", "ControlnNet is more important"})]
	public static string ExtraControlnetMode2
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[GenAIControlnetModelValidationSet]
	[UMProperty(DefaultValue = "control_sd15_canny [fef5e48e]", DisplayName = "  Controlnet Model", Category = "UseExtraControlnetModel1")]
	[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	public static string ExtraControlnetModel1
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[GenAIControlnetModelValidationSet]
	[UMProperty(DefaultValue = "control_sd15_canny [fef5e48e]", DisplayName = "  Controlnet Model", Category = "UseExtraControlnetModel2")]
	[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	public static string ExtraControlnetModel2
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = 0.5, DisplayName = "  Style Fidelity", Category = "UseExtraControlnetStyleFidelity1")]
	[ValidationRange(0, 1)]
	public static float ExtraControlnetStyleFidelity1
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = 0.5, DisplayName = "  Style Fidelity", Category = "UseExtraControlnetStyleFidelity2")]
	[ValidationRange(0, 1)]
	public static float ExtraControlnetStyleFidelity2
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DisplayName = "  Custom Texture", Category = "UseExtraControlnetCustomTexture1")]
	public static Texture2D ExtraControlnetTex1
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DisplayName = "  Custom Texture", Category = "UseExtraControlnetCustomTexture2")]
	public static Texture2D ExtraControlnetTex2
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = 1, DisplayName = "  Weight", Category = "DepthMap")]
	[ValidationRange(0, 2)]
	public static float ExtraControlnetWeight0
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = 1, DisplayName = "  Weight", Category = "UseExtraControlnet1")]
	[ValidationRange(0, 2)]
	public static float ExtraControlnetWeight1
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = 1, DisplayName = "  Weight", Category = "UseExtraControlnet2")]
	[ValidationRange(0, 2)]
	public static float ExtraControlnetWeight2
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = True, DisplayName = "Camera Based Select")]
	public static bool FillCameraBased
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(DisplayName = "Hardness", Category = "BrushPaint")]
	[ValidationRange(0, 100)]
	public static int Hardness
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	[UMProperty(DefaultValue = False, DisplayName = "Hires.fix", Category = "Txt2Img")]
	public static bool HiresFix
	{
		 get { } //Length: 82
		 set { } //Length: 153
	}

	[UMProperty(DefaultValue = 1, DisplayName = "  Hires steps", Category = "Hires")]
	[ValidationRange(0, 150)]
	public static int HiresSteps
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	[UMProperty(DefaultValue = 512, DisplayName = "Image Max Size")]
	[ValidationRange(64, 2048)]
	public static int ImageSize
	{
		 get { } //Length: 78
		 set { } //Length: 148
	}

	[UMProperty(DefaultValue = False, DisplayName = "Use SceneMap (Img2Img)", Category = "AI")]
	public static bool Img2Img
	{
		 get { } //Length: 82
		 set { } //Length: 153
	}

	[UMProperty(DefaultValue = "none", DisplayName = "  Layer as Inpaint Mask", Category = "Img2Img")]
	[ValidationSet(new IL2CPP_TYPE_OBJECT[] {"none", "Fill", "Original", "LatentNoise", "LatentNothing"})]
	public static string InpaintMaskedContent
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	public static bool IsUsingPen
	{
		 get { } //Length: 82
		 set { } //Length: 87
	}

	[UMProperty(DisplayName = "Jittering", Category = "BrushPaint")]
	[ValidationRange(0, 100)]
	public static int Jittering
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	public static string LayerFilter
	{
		[CompilerGenerated]
		 get { } //Length: 82
		[CompilerGenerated]
		 set { } //Length: 116
	}

	[UMProperty(DefaultValue = True, DisplayName = "Make DepthMap", Category = "ProjectionOnly")]
	public static bool MakeDepthMap
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[ColorIntensityEditor]
	[UMProperty(DisplayName = "Mask Value", DefaultValue = 1, Category = "Mask")]
	[ValidationRange(0, 1)]
	public static float MaskValue
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = 1, Category = "Pen")]
	[ValidationRange(0.01, 1)]
	public static float MaxBrushSize
	{
		 get { } //Length: 80
		 set { } //Length: 231
	}

	[UMProperty(DefaultValue = 1, Category = "Pen")]
	[ValidationRange(0.01, 1)]
	public static float MaxOpacity
	{
		 get { } //Length: 80
		 set { } //Length: 231
	}

	[UMProperty(DefaultValue = 0.01, Category = "Pen")]
	[ValidationRange(0.01, 1)]
	public static float MinBrushSize
	{
		 get { } //Length: 80
		 set { } //Length: 432
	}

	[UMProperty(DefaultValue = 0.01, Category = "Pen")]
	[ValidationRange(0.01, 1)]
	public static float MinOpacity
	{
		 get { } //Length: 80
		 set { } //Length: 432
	}

	[UMMetadata("LineCount", 3)]
	[UMProperty(DefaultValue = null, DisplayName = "Negative Prompt", Category = "AI")]
	public static string NegativePrompt
	{
		 get { } //Length: 79
		 set { } //Length: 149
	}

	[UMProperty(DisplayName = "Opacity", DefaultValue = 100, Category = "BrushPaint")]
	[ValidationRange(0, 100)]
	public static int Opacity
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	[Browsable(False)]
	[UMProperty(DefaultValue = False)]
	public static bool PenConnected
	{
		 get { } //Length: 82
		 set { } //Length: 153
	}

	public static float PenPressure
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = False, DisplayName = "Projection Only")]
	public static bool ProjectionOnly
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(Category = "Sticker")]
	public static ProjectionType ProjectionType
	{
		 get { } //Length: 81
		 set { } //Length: 151
	}

	[UMMetadata("LineCount", 3)]
	[UMProperty(DefaultValue = null, DisplayName = "Prompt", Category = "AI")]
	public static string Prompt
	{
		 get { } //Length: 79
		 set { } //Length: 149
	}

	[UMProperty(DefaultValue = null, DisplayName = "Prompt History", Category = "AI")]
	public static string PromptHistory
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = "Assets/")]
	public static string RecentExportPath
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = False, DisplayName = "Generate Repeat")]
	public static bool RepeatGeneration
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(DefaultValue = False, DisplayName = "Restore Faces", Category = "AI")]
	public static bool RestoreFaces
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[GenAISamplerValidationSet]
	[UMProperty(DefaultValue = "Euler a", DisplayName = "Sampler", Category = "AI")]
	[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	public static string Sampler
	{
		 get { } //Length: 79
		 set { } //Length: 149
	}

	[UMProperty(DefaultValue = 30, DisplayName = "Sampling Step", Category = "AI")]
	[ValidationRange(1, 150)]
	public static int SamplingStep
	{
		 get { } //Length: 78
		 set { } //Length: 148
	}

	[GenAIModelValidationSet]
	[UMProperty(DefaultValue = null, DisplayName = "Checkpoint", Category = "AI")]
	[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	public static string SDModel
	{
		 get { } //Length: 79
		 set { } //Length: 149
	}

	[UMProperty(DefaultValue = -1, DisplayName = "Seed", Category = "AI")]
	public static long Seed
	{
		 get { } //Length: 79
		 set { } //Length: 149
	}

	public static string SelectedChannel
	{
		[CompilerGenerated]
		 get { } //Length: 82
		[CompilerGenerated]
		 set { } //Length: 116
	}

	[UMProperty(DefaultValue = 81, Category = "Normal")]
	[ValidationRange(10, 500)]
	public static int Size
	{
		 get { } //Length: 78
		 set { } //Length: 148
	}

	[UMProperty(DisplayName = "Spacing", DefaultValue = 0.4, Category = "BrushPaint")]
	[ValidationRange(0.1, 10)]
	public static float Spacing
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = False, DisplayName = "Tiling", Category = "AI")]
	public static bool Tiling
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(DefaultValue = False, DisplayName = "Triangle Mode")]
	public static bool TriangleMode
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(DefaultValue = 2, DisplayName = "  Upscale by", Category = "Hires")]
	[ValidationRange(1, 5)]
	public static float UpscaleBy
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[GenAIUpscalerValidationSet]
	[UMProperty(DefaultValue = "ESRGAN_4x", DisplayName = "  Upscaler", Category = "Hires")]
	[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	public static string Upscaler
	{
		 get { } //Length: 82
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = 0.3, DisplayName = "  Denoising Strength", Category = "Hires")]
	[ValidationRange(0, 1)]
	public static float UpscalerDenoisingStrength
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[GenAIControlnetModuleValidationSet]
	[UMProperty(DefaultValue = "none", DisplayName = "Extra Control Net1", Category = "AI")]
	[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	public static string UseExtraControlnet1
	{
		 get { } //Length: 108
		 set { } //Length: 152
	}

	[GenAIControlnetModuleValidationSet]
	[UMProperty(DefaultValue = "none", DisplayName = "Extra Control Net2", Category = "UseExtraControlnet1")]
	[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
	public static string UseExtraControlnet2
	{
		 get { } //Length: 108
		 set { } //Length: 152
	}

	[UMProperty(DefaultValue = 0.1, DisplayName = "Size", Category = "World")]
	[ValidationRange(0, 1)]
	public static float WorldSize
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	private static PaintBrushSettings() { }

	[CompilerGenerated]
	public static void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public static float get_ActualOpacity() { }

	public static string get_Address() { }

	public static int get_BatchCount() { }

	public static float get_BrushRotation() { }

	public static bool get_BrushScreenSpace() { }

	public static BrushShape get_BrushShape() { }

	public static float get_CFGScale() { }

	public static string get_ControlnetModel() { }

	public static bool get_CustomInput() { }

	public static Texture2D get_CustomTexture() { }

	public static float get_Denoising() { }

	public static float get_DepthFarPlane() { }

	public static bool get_DepthMap() { }

	public static float get_DepthNearPlane() { }

	public static bool get_EnableBrushSize() { }

	public static bool get_EnableOpacity() { }

	public static bool get_EraseMode() { }

	public static int get_ExtraControlnetCannyHighThreshold1() { }

	public static int get_ExtraControlnetCannyHighThreshold2() { }

	public static int get_ExtraControlnetCannyLowThreshold1() { }

	public static int get_ExtraControlnetCannyLowThreshold2() { }

	public static string get_ExtraControlnetInput1() { }

	public static string get_ExtraControlnetInput2() { }

	public static string get_ExtraControlnetMode0() { }

	public static string get_ExtraControlnetMode1() { }

	public static string get_ExtraControlnetMode2() { }

	public static string get_ExtraControlnetModel1() { }

	public static string get_ExtraControlnetModel2() { }

	public static float get_ExtraControlnetStyleFidelity1() { }

	public static float get_ExtraControlnetStyleFidelity2() { }

	public static Texture2D get_ExtraControlnetTex1() { }

	public static Texture2D get_ExtraControlnetTex2() { }

	public static float get_ExtraControlnetWeight0() { }

	public static float get_ExtraControlnetWeight1() { }

	public static float get_ExtraControlnetWeight2() { }

	public static bool get_FillCameraBased() { }

	public static int get_Hardness() { }

	public static bool get_HiresFix() { }

	public static int get_HiresSteps() { }

	public static int get_ImageSize() { }

	public static bool get_Img2Img() { }

	public static string get_InpaintMaskedContent() { }

	public static bool get_IsUsingPen() { }

	public static int get_Jittering() { }

	[CompilerGenerated]
	public static string get_LayerFilter() { }

	public static bool get_MakeDepthMap() { }

	public static float get_MaskValue() { }

	public static float get_MaxBrushSize() { }

	public static float get_MaxOpacity() { }

	public static float get_MinBrushSize() { }

	public static float get_MinOpacity() { }

	public static string get_NegativePrompt() { }

	public static int get_Opacity() { }

	public static bool get_PenConnected() { }

	public static float get_PenPressure() { }

	public static bool get_ProjectionOnly() { }

	public static ProjectionType get_ProjectionType() { }

	public static string get_Prompt() { }

	public static string get_PromptHistory() { }

	public static string get_RecentExportPath() { }

	public static bool get_RepeatGeneration() { }

	public static bool get_RestoreFaces() { }

	public static string get_Sampler() { }

	public static int get_SamplingStep() { }

	public static string get_SDModel() { }

	public static long get_Seed() { }

	[CompilerGenerated]
	public static string get_SelectedChannel() { }

	public static int get_Size() { }

	public static float get_Spacing() { }

	public static bool get_Tiling() { }

	public static bool get_TriangleMode() { }

	public static float get_UpscaleBy() { }

	public static string get_Upscaler() { }

	public static float get_UpscalerDenoisingStrength() { }

	public static string get_UseExtraControlnet1() { }

	public static string get_UseExtraControlnet2() { }

	public static float get_WorldSize() { }

	private static void InvokePropertyChangedEvent(string propertyName) { }

	public static bool IsModelFree(string controlnet) { }

	[CompilerGenerated]
	public static void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public static void set_Address(string value) { }

	public static void set_BatchCount(int value) { }

	public static void set_BrushRotation(float value) { }

	public static void set_BrushScreenSpace(bool value) { }

	public static void set_BrushShape(BrushShape value) { }

	public static void set_CFGScale(float value) { }

	public static void set_ControlnetModel(string value) { }

	public static void set_CustomInput(bool value) { }

	public static void set_CustomTexture(Texture2D value) { }

	public static void set_Denoising(float value) { }

	public static void set_DepthFarPlane(float value) { }

	public static void set_DepthMap(bool value) { }

	public static void set_DepthNearPlane(float value) { }

	public static void set_EnableBrushSize(bool value) { }

	public static void set_EnableOpacity(bool value) { }

	public static void set_EraseMode(bool value) { }

	public static void set_ExtraControlnetCannyHighThreshold1(int value) { }

	public static void set_ExtraControlnetCannyHighThreshold2(int value) { }

	public static void set_ExtraControlnetCannyLowThreshold1(int value) { }

	public static void set_ExtraControlnetCannyLowThreshold2(int value) { }

	public static void set_ExtraControlnetInput1(string value) { }

	public static void set_ExtraControlnetInput2(string value) { }

	public static void set_ExtraControlnetMode0(string value) { }

	public static void set_ExtraControlnetMode1(string value) { }

	public static void set_ExtraControlnetMode2(string value) { }

	public static void set_ExtraControlnetModel1(string value) { }

	public static void set_ExtraControlnetModel2(string value) { }

	public static void set_ExtraControlnetStyleFidelity1(float value) { }

	public static void set_ExtraControlnetStyleFidelity2(float value) { }

	public static void set_ExtraControlnetTex1(Texture2D value) { }

	public static void set_ExtraControlnetTex2(Texture2D value) { }

	public static void set_ExtraControlnetWeight0(float value) { }

	public static void set_ExtraControlnetWeight1(float value) { }

	public static void set_ExtraControlnetWeight2(float value) { }

	public static void set_FillCameraBased(bool value) { }

	public static void set_Hardness(int value) { }

	public static void set_HiresFix(bool value) { }

	public static void set_HiresSteps(int value) { }

	public static void set_ImageSize(int value) { }

	public static void set_Img2Img(bool value) { }

	public static void set_InpaintMaskedContent(string value) { }

	public static void set_IsUsingPen(bool value) { }

	public static void set_Jittering(int value) { }

	[CompilerGenerated]
	public static void set_LayerFilter(string value) { }

	public static void set_MakeDepthMap(bool value) { }

	public static void set_MaskValue(float value) { }

	public static void set_MaxBrushSize(float value) { }

	public static void set_MaxOpacity(float value) { }

	public static void set_MinBrushSize(float value) { }

	public static void set_MinOpacity(float value) { }

	public static void set_NegativePrompt(string value) { }

	public static void set_Opacity(int value) { }

	public static void set_PenConnected(bool value) { }

	public static void set_PenPressure(float value) { }

	public static void set_ProjectionOnly(bool value) { }

	public static void set_ProjectionType(ProjectionType value) { }

	public static void set_Prompt(string value) { }

	public static void set_PromptHistory(string value) { }

	public static void set_RecentExportPath(string value) { }

	public static void set_RepeatGeneration(bool value) { }

	public static void set_RestoreFaces(bool value) { }

	public static void set_Sampler(string value) { }

	public static void set_SamplingStep(int value) { }

	public static void set_SDModel(string value) { }

	public static void set_Seed(long value) { }

	[CompilerGenerated]
	public static void set_SelectedChannel(string value) { }

	public static void set_Size(int value) { }

	public static void set_Spacing(float value) { }

	public static void set_Tiling(bool value) { }

	public static void set_TriangleMode(bool value) { }

	public static void set_UpscaleBy(float value) { }

	public static void set_Upscaler(string value) { }

	public static void set_UpscalerDenoisingStrength(float value) { }

	public static void set_UseExtraControlnet1(string value) { }

	public static void set_UseExtraControlnet2(string value) { }

	public static void set_WorldSize(float value) { }

}


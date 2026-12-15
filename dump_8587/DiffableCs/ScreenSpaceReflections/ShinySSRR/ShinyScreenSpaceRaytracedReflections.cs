namespace ShinySSRR;

[ExecuteInEditMode]
[VolumeComponentMenu("Kronnect/Shiny SSR")]
public class ShinyScreenSpaceRaytracedReflections : VolumeComponent, IPostProcessComponent
{
	internal sealed class CompareFunctionParameter : VolumeParameter<CompareFunction>
	{

		public CompareFunctionParameter() { }

	}

	internal sealed class DebugViewParameter : VolumeParameter<DebugView>
	{

		public DebugViewParameter() { }

	}

	internal sealed class DepthPrecisionParameter : VolumeParameter<DepthPrecision>
	{

		public DepthPrecisionParameter() { }

	}

	internal sealed class ReflectionStyleParameter : VolumeParameter<ReflectionStyle>
	{

		public ReflectionStyleParameter() { }

	}

	internal sealed class ReflectionsWorkflowParameter : VolumeParameter<ReflectionsWorkflow>
	{

		public ReflectionsWorkflowParameter() { }

	}

	internal sealed class SkyboxContributionPassParameter : VolumeParameter<SkyboxContributionPass>
	{

		public SkyboxContributionPassParameter() { }

	}

	internal sealed class SkyboxReflectionModeParameter : VolumeParameter<SkyboxReflectionMode>
	{

		public SkyboxReflectionModeParameter() { }

	}

	internal sealed class SkyboxResolutionParameter : VolumeParameter<SkyboxResolution>
	{

		public SkyboxResolutionParameter() { }

	}

	internal sealed class SkyboxUpdateModeParameter : VolumeParameter<SkyboxUpdateMode>
	{

		public SkyboxUpdateModeParameter() { }

	}

	internal sealed class VignetteModeParameter : VolumeParameter<VignetteMode>
	{

		public VignetteModeParameter() { }

	}

	public static float metallicGradientCachedId; //Field offset: 0x0
	public static float smoothnessGradientCachedId; //Field offset: 0x4
	public ReflectionStyleParameter reflectionStyle; //Field offset: 0x38
	[Tooltip("Reflection multiplier")]
	public ClampedFloatParameter reflectionsMultiplier; //Field offset: 0x40
	[Tooltip("Show reflections in SceneView window")]
	public BoolParameter showInSceneView; //Field offset: 0x48
	[Tooltip("The 'Smoothness Only' workflow only takes into account a single value for both reflections intensity and roughness. The 'Metallic And Smoothness' workflow uses full physically based material properties where the metallic property defines the intensity of the reflection and the smoothness property its roughness.")]
	public ReflectionsWorkflowParameter reflectionsWorkflow; //Field offset: 0x50
	[Tooltip("Max number of samples used during the raymarch loop")]
	public ClampedIntParameter sampleCount; //Field offset: 0x58
	[Tooltip("Maximum reflection distance")]
	public FloatParameter maxRayLength; //Field offset: 0x60
	[Tooltip("Assumed thickness of geometry in the depth buffer before binary search")]
	public FloatParameter thickness; //Field offset: 0x68
	[Tooltip("Number of refinements steps when a reflection hit is found")]
	public ClampedIntParameter binarySearchIterations; //Field offset: 0x70
	[Tooltip("Increase accuracy of reflection hit after binary search by discarding points farther than a reduced thickness.")]
	public BoolParameter refineThickness; //Field offset: 0x78
	[Tooltip("Assumed thickness of geometry in the depth buffer after binary search")]
	public ClampedFloatParameter thicknessFine; //Field offset: 0x80
	[Tooltip("Jitter helps smoothing edges")]
	public ClampedFloatParameter jitter; //Field offset: 0x88
	[Tooltip("Animates jitter every frame")]
	public BoolParameter animatedJitter; //Field offset: 0x90
	[Tooltip("Performs a depth pre-pass to compute true thickness instead of assuming a fixed thickness for all geometry. This option can be expensive since it requires drawing the back depth of all opaque objects in the view frustum. You may need to increase the sample count as well.")]
	public BoolParameter computeBackFaces; //Field offset: 0x98
	[Tooltip("Minimum allowed thickness for any geometry.")]
	public ClampedFloatParameter thicknessMinimum; //Field offset: 0xA0
	[Tooltip("Which objects should be included in the back-faces depth pass.")]
	public LayerMaskParameter computeBackFacesLayerMask; //Field offset: 0xA8
	[Tooltip("Downsampling multiplier applied to the final blurred reflections")]
	public ClampedIntParameter downsampling; //Field offset: 0xB0
	[Tooltip("Bias applied to depth checking. Increase if reflections desappear at the distance")]
	public FloatParameter depthBias; //Field offset: 0xB8
	[Tooltip("Enables temporal filter which reduces flickering")]
	public BoolParameter temporalFilter; //Field offset: 0xC0
	[Tooltip("Temporal filter response speed determines how fast the history buffer is discarded")]
	public FloatParameter temporalFilterResponseSpeed; //Field offset: 0xC8
	[Tooltip("Minimum smoothness to receive reflections")]
	public ClampedFloatParameter smoothnessThreshold; //Field offset: 0xD0
	[Tooltip("Reflection min intensity")]
	public ClampedFloatParameter reflectionsMinIntensity; //Field offset: 0xD8
	[Tooltip("Reflection max intensity")]
	public ClampedFloatParameter reflectionsMaxIntensity; //Field offset: 0xE0
	[Tooltip("Clamps HDR reflection values to prevent overly bright spots.")]
	public ClampedFloatParameter hdrClamp; //Field offset: 0xE8
	[Tooltip("Reflection intensity mapping curve.")]
	public AnimationCurveParameter reflectionsIntensityCurve; //Field offset: 0xF0
	[Tooltip("Reflection smooothness mapping curve.")]
	public AnimationCurveParameter reflectionsSmoothnessCurve; //Field offset: 0xF8
	[Tooltip("Reduces reflection based on view angle")]
	public ClampedFloatParameter fresnel; //Field offset: 0x100
	[Tooltip("Reflection decay with distance to reflective point")]
	public FloatParameter decay; //Field offset: 0x108
	[Tooltip("Improves appearance of metallic surfaces in deferred.")]
	public ClampedFloatParameter metallicBoost; //Field offset: 0x110
	[Tooltip("Metallic threshold.")]
	public ClampedFloatParameter metallicBoostThreshold; //Field offset: 0x118
	[Tooltip("Reduces intensity of specular reflections")]
	public BoolParameter specularControl; //Field offset: 0x120
	[Min(0)]
	[Tooltip("Power of the specular filter")]
	public FloatParameter specularSoftenPower; //Field offset: 0x128
	[Tooltip("Controls how skybox reflections are rendered. 'Disabled' turns off skybox reflections. 'Visible Sky Only' reflects the skybox only when sky is visible on screen at the ray endpoint. '3D Cubemap' uses a captured cubemap for fallback reflections.")]
	public SkyboxReflectionModeParameter skyboxReflectionMode; //Field offset: 0x130
	[Tooltip("Skybox reflection intensity. Use only if you wish the sky or camera background to be reflected on the surfaces.")]
	public ClampedFloatParameter skyboxIntensity; //Field offset: 0x138
	[Tooltip("Resolution of the skybox snapshot cubemap. Usual values are 1024 or 2048.")]
	public SkyboxResolutionParameter skyboxResolution; //Field offset: 0x140
	[Tooltip("How often the skybox should be baked")]
	public SkyboxUpdateModeParameter skyboxUpdateMode; //Field offset: 0x148
	[Tooltip("Time in seconds between each skybox snapshot. 0 = continuous.")]
	public FloatParameter skyboxUpdateInterval; //Field offset: 0x150
	[Tooltip("Specify if skybox contribution should be added to deferred reflections, forward reflections (objects with reflections scripts) or both. Note that in deferred, skybox contribution could be visible through transparent objects so you may also want to uncomment the [ImageEffectOpaque] line in ShinySSRR.cs to ensure reflections are rendered before transparent objects.")]
	public SkyboxContributionPassParameter skyboxContributionPass; //Field offset: 0x158
	[Tooltip("User defined cubemap for skybox reflections")]
	public TextureParameter skyboxCustomCubemap; //Field offset: 0x160
	[Tooltip("If enabled, the skybox cubemap will be created with DefaultHDR color format")]
	public BoolParameter skyboxHDR; //Field offset: 0x168
	[Tooltip("Culling Mask used while baking the skybox cubemap. 0 captures only the default skybox set in Render Settings")]
	public LayerMaskParameter skyboxCullingMask; //Field offset: 0x170
	[Tooltip("Attenuates reflections near camera (attenuation start in meters)")]
	public FloatParameter nearCameraAttenuationStart; //Field offset: 0x178
	[Tooltip("Attenuates reflections near camera (range in meter)")]
	public FloatParameter nearCameraAttenuationRange; //Field offset: 0x180
	[Tooltip("Attenuates reflections far from camera (distance in meters)")]
	public FloatParameter farCameraAttenuationStart; //Field offset: 0x188
	[Tooltip("Attenuates reflections far from camera (range in meters)")]
	public FloatParameter farCameraAttenuationRange; //Field offset: 0x190
	[Tooltip("Specify a volume where reflections can be rendered.")]
	public BoolParameter useCustomBounds; //Field offset: 0x198
	public Vector3Parameter boundsMin; //Field offset: 0x1A0
	public Vector3Parameter boundsMax; //Field offset: 0x1A8
	[Tooltip("Controls the attenuation range of effect on screen borders")]
	public ClampedFloatParameter vignetteSize; //Field offset: 0x1B0
	[Tooltip("Controls the attenuation gradient of effect on screen borders")]
	public ClampedFloatParameter vignettePower; //Field offset: 0x1B8
	[Tooltip("Vignette falloff shape: Edge uses max distance to edges, Radial uses distance from center.")]
	public VignetteModeParameter vignetteMode; //Field offset: 0x1C0
	[Tooltip("Ray dispersion with distance")]
	public FloatParameter fuzzyness; //Field offset: 0x1C8
	[Tooltip("Makes sharpen reflections near objects")]
	public FloatParameter contactHardening; //Field offset: 0x1D0
	[Tooltip("Minimum blur to be applied")]
	public ClampedFloatParameter minimumBlur; //Field offset: 0x1D8
	[Tooltip("Downsampling multiplier applied to the blur")]
	public ClampedIntParameter blurDownsampling; //Field offset: 0x1E0
	[Tooltip("Custom directional blur strength")]
	public Vector2Parameter blurStrength; //Field offset: 0x1E8
	[Tooltip("Reduce blur across geometry edges (edge-aware weighting)")]
	public BoolParameter edgeAwareBlur; //Field offset: 0x1F0
	[Tooltip("Show final result / debug view or compare view")]
	public DebugViewParameter debugView; //Field offset: 0x1F8
	[Tooltip("Depth multiplier for debug view")]
	public MinFloatParameter debugDepthMultiplier; //Field offset: 0x200
	[Tooltip("Depth precision of the downscaled depth buffer. Full precision provides better accuracy but uses more memory.")]
	public DepthPrecisionParameter depthPrecision; //Field offset: 0x208
	[Tooltip("Position of the dividing line")]
	public ClampedFloatParameter separationPos; //Field offset: 0x210
	[Tooltip("HDR reflections")]
	public BoolParameter lowPrecision; //Field offset: 0x218
	[Tooltip("Prevents out of range colors when composing reflections in the destination buffer. This operation performs a ping-pong copy of the frame buffer which can be expensive. Use only if required.")]
	public BoolParameter stopNaN; //Field offset: 0x220
	[Tooltip("Enables stencil check during GI composition. This option let you exclude GI over certain objects that also use stencil buffer.")]
	public BoolParameter stencilCheck; //Field offset: 0x228
	public IntParameter stencilValue; //Field offset: 0x230
	public CompareFunctionParameter stencilCompareFunction; //Field offset: 0x238
	[Tooltip("Uses any reflection script when rendering in deferred rendering path. Usually, when rendering in deferred, you don't need to add Reflections scripts to gameobjects to get reflections. However, some effects can be achieved on transparent objects like puddles by adding a Reflections script on them.")]
	public BoolParameter useReflectionsScripts; //Field offset: 0x240
	[Tooltip("Which reflections scripts can be used when in deferred.")]
	public LayerMaskParameter reflectionsScriptsLayerMask; //Field offset: 0x248
	[Tooltip("In deferred, skips full screen deferred pass. This way you can just compute reflections on surfaces with Reflections scripts.")]
	public BoolParameter skipDeferredPass; //Field offset: 0x250
	[Tooltip("In deferred and when also using reflections script, improve reflections blending. This option can be useful to combine opaque reflections with reflections over transparent objects.")]
	public ClampedFloatParameter opaqueReflectionsBlending; //Field offset: 0x258
	[Tooltip("Enables support for transparent objects which will also be reflected. Choose by layers or add a Shiny Transparent Support script to the desired transparent objects.")]
	public BoolParameter transparencySupport; //Field offset: 0x260
	[Tooltip("Which layers are considered transparent.")]
	public LayerMaskParameter transparentLayerMask; //Field offset: 0x268
	public ShinyScreenSpaceRaytracedReflectionsExtension ShinyScreenSpaceRaytracedReflectionsExtension; //Field offset: 0x270

	public ShinyScreenSpaceRaytracedReflections() { }

	public void ApplyRaytracingPreset(RaytracingPreset preset) { }

	public override bool IsActive() { }

	public override bool IsTileCompatible() { }

	private void OnValidate() { }

}


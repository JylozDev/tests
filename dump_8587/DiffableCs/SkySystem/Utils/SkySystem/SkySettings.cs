namespace Utils.SkySystem;

[CreateAssetMenu(fileName = "SkySettings", menuName = "ScriptableObjects/Sky/Settings")]
public class SkySettings : ScriptableObject
{
	public const float MaxSkyboxSunScale = 50; //Field offset: 0x0
	[Header("Небо")]
	public bool EnableSkybox; //Field offset: 0x18
	public Material SkyboxMaterial; //Field offset: 0x20
	public bool EnableDynamicSkybox; //Field offset: 0x28
	public float WindSpeed; //Field offset: 0x2C
	[Range(0, 360)]
	public float WindDirection; //Field offset: 0x30
	[Range(0, 360)]
	public float SkyboxRotation; //Field offset: 0x34
	[Range(0, 1)]
	public float SkyboxScrollDistance; //Field offset: 0x38
	public Texture SkyboxTexture; //Field offset: 0x40
	[ColorUsage(True, True)]
	public Color SkyboxColor; //Field offset: 0x48
	public Color SkyboxLowerHemisphereColor; //Field offset: 0x58
	[Space]
	public Texture2D SkyboxSunTexture; //Field offset: 0x68
	[ColorUsage(False, True)]
	public Color SkyboxSunColor; //Field offset: 0x70
	[Range(0, 50)]
	public float SkyboxSunScale; //Field offset: 0x80
	public bool EnableAdditionalGlowAroundSun; //Field offset: 0x84
	[Range(0, 1)]
	public float SkyboxSunGlowSize; //Field offset: 0x88
	public Gradient SunGlowColorGradient; //Field offset: 0x90
	[Range(0, 5)]
	public float SkyboxSunGlowIntensity; //Field offset: 0x98
	[Header("Облака от главного света")]
	public bool EnableMainLightCookie; //Field offset: 0x9C
	public Texture2D MainLightCookie; //Field offset: 0xA0
	public Vector2 MainLightCookieScale; //Field offset: 0xA8
	public float MainLightCookieSpeedCoeff; //Field offset: 0xB0
	[Header("Освещение")]
	public AmbientMode AmbientMode; //Field offset: 0xB4
	[ColorUsage(False, True)]
	public Color AmbientGroundColor; //Field offset: 0xB8
	[ColorUsage(False, True)]
	public Color AmbientEquatorColor; //Field offset: 0xC8
	[ColorUsage(False, True)]
	public Color AmbientSkyColor; //Field offset: 0xD8
	public SphericalHarmonicsL2 BaseAmbientProbeForCustomMode; //Field offset: 0xE8
	[Range(0, 2)]
	public float AmbientIntensity; //Field offset: 0x154
	[Header("Запеченое освещение")]
	public AmbientMode BakedAmbientMode; //Field offset: 0x158
	[ColorUsage(False, True)]
	public Color BakedAmbientGroundColor; //Field offset: 0x15C
	[ColorUsage(False, True)]
	public Color BakedAmbientEquatorColor; //Field offset: 0x16C
	[ColorUsage(False, True)]
	public Color BakedAmbientSkyColor; //Field offset: 0x17C
	public SphericalHarmonicsL2 BakedBaseAmbientProbeForCustomMode; //Field offset: 0x18C
	[Range(0, 2)]
	public float BakedAmbientIntensity; //Field offset: 0x1F8
	[Header("Отражения")]
	public bool EnableReflections; //Field offset: 0x1FC
	public Cubemap ReflectionCubemap; //Field offset: 0x200
	[Range(0, 1)]
	public float ReflectionIntensityMultiplier; //Field offset: 0x208
	public Cubemap VehicleReflectionCubemap; //Field offset: 0x210
	[Range(0, 1)]
	public float VehicleReflectionIntensityMultiplier; //Field offset: 0x218
	[Header("Дополнительный свет для персонажа")]
	public Vector4 CharacterSecondLightDirection; //Field offset: 0x21C
	public float CharacterSecondLightIntensity; //Field offset: 0x22C
	public Color CharacterSecondLightColor; //Field offset: 0x230
	[Header("Туман")]
	public bool EnableFog; //Field offset: 0x240
	public int FogLayer; //Field offset: 0x244
	public float FogHorizon; //Field offset: 0x248
	public Material FogMaterial; //Field offset: 0x250
	public Color FogColor; //Field offset: 0x258
	public Color FogColorObjects; //Field offset: 0x268
	public Color FogColorNearSun; //Field offset: 0x278
	public Color FogColorNearSunObjects; //Field offset: 0x288
	public bool OverrideFogSkyboxSunDirection; //Field offset: 0x298
	public Vector3 OverridingFogSkyboxSunAngle; //Field offset: 0x29C
	[Range(0, 1)]
	public float FogNearSunFactor; //Field offset: 0x2A8
	[Range(0.0001, 1)]
	public float FogNearSunFactorBlend; //Field offset: 0x2AC
	public Texture FogSkyboxTexture; //Field offset: 0x2B0
	[Range(0, 10)]
	public float FogSkyboxTextureMinMip; //Field offset: 0x2B8
	[Range(0, 20)]
	public float FogSkyboxTextureMipMapSelectionBias; //Field offset: 0x2BC
	public bool FogOverrideSkyboxRotation; //Field offset: 0x2C0
	public float FogSkyboxRotation; //Field offset: 0x2C4
	[Range(0, 1)]
	public float FogSkyBlend; //Field offset: 0x2C8
	[Header("Туман Слой 1(Используйте как слабенький туман который\nначинается на небольшом удалении от игрока)")]
	[Range(0, 1)]
	[Tooltip("Толщина тумана")]
	public float FogDensity1; //Field offset: 0x2CC
	[Range(0.001, 0.1)]
	[Tooltip("Изменение толщины туманы от высоты(чем меньше значение тем медленнее туман уменьшается и соответственно тем он шире по высоте")]
	public float FogHeightFalloff1; //Field offset: 0x2D0
	[Tooltip("Изменение реальной высоты объектов(чем больше значение - тем гуще туман)")]
	public float FogHeightOffset1; //Field offset: 0x2D4
	[Range(0, 2000)]
	[Tooltip("Расстояние от камеры на котором начинается расчет плотности тумана")]
	public float FogStartDistance1; //Field offset: 0x2D8
	[Range(0, 1)]
	[Tooltip("Максимальная непрозрачность слоя тумана")]
	public float FogMaxOpacity1; //Field offset: 0x2DC
	[Header("Туман Слой два(Используйте с большей StartDistance чем\nу первого слоя для создания густого тумана в дали)")]
	public bool EnableSecondFogLayer; //Field offset: 0x2E0
	[Range(0, 1)]
	public float FogDensity2; //Field offset: 0x2E4
	[Range(0.001, 0.1)]
	public float FogHeightFalloff2; //Field offset: 0x2E8
	public float FogHeightOffset2; //Field offset: 0x2EC
	[Range(0, 2000)]
	public float FogStartDistance2; //Field offset: 0x2F0
	[Range(0, 1)]
	public float FogMaxOpacity2; //Field offset: 0x2F4
	[Header("Изменение параметров тумана от позиции камеры по Y")]
	public bool ChangeFogSettingsWithCameraPositionY; //Field offset: 0x2F8
	[Header("Туман Слой 1")]
	[Range(0, 1)]
	public float HighFogDensity1; //Field offset: 0x2FC
	[Range(0.001, 0.1)]
	public float HighFogHeightFalloff1; //Field offset: 0x300
	public float HighFogHeightOffset1; //Field offset: 0x304
	[Range(0, 2000)]
	public float HighFogStartDistance1; //Field offset: 0x308
	[Header("Туман Слой 2")]
	[Range(0, 1)]
	public float HighFogDensity2; //Field offset: 0x30C
	[Range(0.001, 0.1)]
	public float HighFogHeightFalloff2; //Field offset: 0x310
	public float HighFogHeightOffset2; //Field offset: 0x314
	[Range(0, 2000)]
	public float HighFogStartDistance2; //Field offset: 0x318
	[Tooltip("Позиция Y камеры когда используются обычные настройки тумана, они постепенно меняются к настройкам High тумана, с высотой камеры")]
	public float TransitionToHighFogStartY; //Field offset: 0x31C
	[Tooltip("Позиция Y камеры когда используются только High настройки тумана")]
	public float TransitionToHighFogEndY; //Field offset: 0x320
	[Header("Дальний туман(для маскировки границы вода/небо)")]
	public bool EnableFarFog; //Field offset: 0x324
	[Tooltip("Минимальное расстояние от камеры - дальний туман начинает появляться")]
	public float FarFogDistanceStart; //Field offset: 0x328
	[Tooltip("Максимальное расстояние от камеры - дальний туман становится полностью не прозрачным")]
	public float FarFogDistanceEnd; //Field offset: 0x32C
	[Tooltip("Дальний туман плавно уменьшается по высоте(Start - полностью не прозрачный туман, End - полностью прозрачный)")]
	public float FarFogVerticalStart; //Field offset: 0x330
	public float FarFogVerticalEnd; //Field offset: 0x334
	[Tooltip("Настройки плавного уменьшения дальнего тумана по высоте(когда камера высоко)")]
	public float FarFogHighVerticalStart; //Field offset: 0x338
	public float FarFogHighVerticalEnd; //Field offset: 0x33C
	[Tooltip("Позиция Y камеры когда используются обычные настройки дальнего тумана, они постепенно меняются к настройкам High тумана, с высотой камеры")]
	public float FarFogTransitionToHighSettingsStartY; //Field offset: 0x340
	[Tooltip("Позиция Y камеры когда используются только High настройки дальнего тумана")]
	public float FarFogTransitionToHighSettingsEndY; //Field offset: 0x344

	public SkySettings() { }

}


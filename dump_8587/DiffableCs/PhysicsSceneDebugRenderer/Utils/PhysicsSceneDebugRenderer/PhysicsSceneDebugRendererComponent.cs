namespace Utils.PhysicsSceneDebugRenderer;

public class PhysicsSceneDebugRendererComponent : MonoBehaviour
{
	internal struct PhysicsSceneDebugRendererSurfaceColorData
	{
		public byte SurfaceType; //Field offset: 0x0
		public Color Color; //Field offset: 0x4

	}

	private readonly IPhysicsSceneDebugRenderer _physicsSceneDebugRenderer; //Field offset: 0x20
	private PhysicsSceneModel _scene; //Field offset: 0x28
	private Func<PhysicsBodyId> _getPointOfViewBodyId; //Field offset: 0x30
	[Space]
	public bool Enable; //Field offset: 0x38
	public PhysicsSceneDebugColorMode DebugColorMode; //Field offset: 0x3C
	[Header("COMMON SETTINGS")]
	[Space]
	[Space]
	[Space]
	[Tooltip("WARNING: чем больше значение, тем больше коллайдеров захватывает отрисовка и тем больше времени потратится на эту отрисовку. FPS может очень быстро упасть. Оптимальное значение около 30")]
	public float DrawRadius; //Field offset: 0x40
	[Space]
	[Tooltip("отрисовывать AABB тел вместо их коллайдеров (ограничивающий прямоугольник параллельный осям координат)")]
	public bool DrawOnlyAABB; //Field offset: 0x44
	[Tooltip("отрисовывать коллайдеры как есть, но с отладкой состояния сна, которая в виде цвета коллайдера покажет спит он или бодрствует (эта опция может перекрывать какие-то другие опции)")]
	public bool DrawOnlySleepState; //Field offset: 0x45
	[Space]
	[Tooltip("true == рисовать тела с Enabled=false; false == не рисовать тела с Enabled=false")]
	public bool DrawDisabled; //Field offset: 0x46
	[FormerlySerializedAs("DrawStaticBodyType")]
	[Header("TYPE SETTINGS")]
	[Space]
	[Space]
	[Space]
	[Tooltip("отрисовка запекаемой статичной геометрии, которая генерируется через редактор")]
	public bool DrawBakedBodyType; //Field offset: 0x47
	[Tooltip("отрисовка статичной геометрии, которая создается в рантайме")]
	public bool DrawStaticType; //Field offset: 0x48
	[Tooltip("отрисовка коллайдеров игроков")]
	public bool DrawPlayerType; //Field offset: 0x49
	[Tooltip("отрисовка коллайдеров динамических тел; скорее всего это будет только транспорт")]
	public bool DrawDynamicType; //Field offset: 0x4A
	[Tooltip("отрисовка кинематики; выдвижные двери, открывающиеся по кнопки гаражные двери, столбики")]
	public bool DrawKinematicType; //Field offset: 0x4B
	[Tooltip("отрисовка возможности простреливания коллайдера; работает со статикой, если та включена. перекрывает текущее цветовыделение других коллайдеров")]
	public bool DrawDisabledShotsType; //Field offset: 0x4C
	[Tooltip("отрисовка возможности пролета гранаты через коллайдер; работает со статикой, если та включена. перекрывает текущее цветовыделение других коллайдеров; если включено несколько подобных опций, то отдается приоритет тем, что выше (DrawDisabledShotsType)")]
	public bool DrawDisabledGrenadeCollisionsType; //Field offset: 0x4D
	[Header("TERRAIN SETTINGS")]
	[Space]
	[Space]
	[Space]
	[Tooltip("цвета для различных типов поверхности на террейне; если тут указать цвета для определенных SurfaceType, то они будут подсвечиваться при отрисовке террейна")]
	public PhysicsSceneDebugRendererSurfaceColorData[] TerrainSurfaceTypesColorsArray; //Field offset: 0x50
	private readonly Dictionary<Byte, Color> _terrainSurfaceTypesColors; //Field offset: 0x58
	[Space]
	[Tooltip("альфа, котороая будет выставлена для всех отметок SurfaceType на террейне")]
	public float TerrainSurfaceTypeColorAlpha; //Field offset: 0x60
	[HideInInspector]
	[Range(0, 1)]
	public float TerrainSurfaceFillAlpha; //Field offset: 0x64

	public PhysicsSceneDebugRendererComponent() { }

	public void Init(PhysicsSceneModel scene, Func<PhysicsBodyId> getPointOfViewBodyId) { }

}


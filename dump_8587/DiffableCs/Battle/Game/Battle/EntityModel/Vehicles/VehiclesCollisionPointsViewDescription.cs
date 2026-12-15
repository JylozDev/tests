namespace Game.Battle.EntityModel.Vehicles;

[CreateAssetMenu(fileName = "VehiclesCollisionPointsViewDescription", menuName = "ScriptableObjects/VehiclesCollisionPointsViewDescription")]
public class VehiclesCollisionPointsViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[Header("Search Settings")]
	[SerializeField]
	[Tooltip("Радиус поиска транспорта от игрока. Если транспорт находится за пределами радиуса, то точки коллизий для него искаться не будут.")]
	private float <SearchRadius>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Максимально возможное количество транспорта при поиске точек коллизий. Если в радиусе находится транспорта больше, чем это значение, то выбираются ближайшие в приоритете.")]
	private int <MaxVehiclesCount>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[Header("Advanced Search Settings")]
	[SerializeField]
	[Tooltip("Максимальный косинус угла между глобальным вектором вверх и вертикальным базис вектором автомобиля при котором будет учитываться террейн в поиске. Может принимать значения в диапазоне [-1, 1], где 1 = автомобиль стоит так, что его вертикальный вектор направлен идеально вверх, а -1 = направлен идеально вниз (перевернут)")]
	private float <TerrainFilterCos>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Switch <BreakableWwiseSwitch>k__BackingField; //Field offset: 0x28

	public private Switch BreakableWwiseSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int MaxVehiclesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float SearchRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float TerrainFilterCos
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public VehiclesCollisionPointsViewDescription() { }

	[CompilerGenerated]
	public Switch get_BreakableWwiseSwitch() { }

	[CompilerGenerated]
	public int get_MaxVehiclesCount() { }

	[CompilerGenerated]
	public float get_SearchRadius() { }

	[CompilerGenerated]
	public float get_TerrainFilterCos() { }

	[CompilerGenerated]
	private void set_BreakableWwiseSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_MaxVehiclesCount(int value) { }

	[CompilerGenerated]
	private void set_SearchRadius(float value) { }

	[CompilerGenerated]
	private void set_TerrainFilterCos(float value) { }

}


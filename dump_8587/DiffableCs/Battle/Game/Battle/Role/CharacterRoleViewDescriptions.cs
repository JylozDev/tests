namespace Game.Battle.Role;

public class CharacterRoleViewDescriptions : ViewDescriptions<PlayerRoleDescription, CharacterRoleViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Дистанция (по плоскости XZ), в пределах которой машины копов отображаются на карте (метры)")]
	private float <CopCarsAtMapVisibilityDistanceXZ>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Приоритет отрисовки машин копов на радаре (чем выше — тем поверх остальных маркеров)")]
	private float <RadarShowingCopCarsPriority>k__BackingField; //Field offset: 0x2C
	[SerializeField]
	[Tooltip("Дистанции, на которых никнейм появляется и скрывается в метрах")]
	private DistanceRange _characterNicknameVisibleRange; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Дистанции, на которых персонаж в транспорте появляется и скрывается в метрах")]
	private DistanceRange _characterInVehicleNicknameVisibleRange; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Дистанции, на которых над головой соклана появляется и скрывается индикатор в мирных локациях (поселение/сектор-центр/хаб) в метрах")]
	private DistanceRange _clanMemberIndicatorVisibleRange; //Field offset: 0x40
	[CompilerGenerated]
	private float <CopCarsAtMapVisibilityDistanceXZSqr>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <RadarShowingCopCarsXyScale>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private DistanceRange <CharacterNicknameVisibleSqrRange>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private DistanceRange <CharacterInVehicleNicknameVisibleSqrRange>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private DistanceRange <ClanMemberIndicatorVisibleSqrRange>k__BackingField; //Field offset: 0x60

	public private DistanceRange CharacterInVehicleNicknameVisibleSqrRange
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private DistanceRange CharacterNicknameVisibleSqrRange
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private DistanceRange ClanMemberIndicatorVisibleSqrRange
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private float CopCarsAtMapVisibilityDistanceXZ
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CopCarsAtMapVisibilityDistanceXZSqr
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float RadarShowingCopCarsPriority
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float RadarShowingCopCarsXyScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CharacterRoleViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public DistanceRange get_CharacterInVehicleNicknameVisibleSqrRange() { }

	[CompilerGenerated]
	public DistanceRange get_CharacterNicknameVisibleSqrRange() { }

	[CompilerGenerated]
	public DistanceRange get_ClanMemberIndicatorVisibleSqrRange() { }

	[CompilerGenerated]
	public float get_CopCarsAtMapVisibilityDistanceXZ() { }

	[CompilerGenerated]
	public float get_CopCarsAtMapVisibilityDistanceXZSqr() { }

	[CompilerGenerated]
	public float get_RadarShowingCopCarsPriority() { }

	[CompilerGenerated]
	public float get_RadarShowingCopCarsXyScale() { }

	[CompilerGenerated]
	private void set_CharacterInVehicleNicknameVisibleSqrRange(DistanceRange value) { }

	[CompilerGenerated]
	private void set_CharacterNicknameVisibleSqrRange(DistanceRange value) { }

	[CompilerGenerated]
	private void set_ClanMemberIndicatorVisibleSqrRange(DistanceRange value) { }

	[CompilerGenerated]
	private void set_CopCarsAtMapVisibilityDistanceXZ(float value) { }

	[CompilerGenerated]
	private void set_CopCarsAtMapVisibilityDistanceXZSqr(float value) { }

	[CompilerGenerated]
	private void set_RadarShowingCopCarsPriority(float value) { }

	[CompilerGenerated]
	private void set_RadarShowingCopCarsXyScale(float value) { }

}


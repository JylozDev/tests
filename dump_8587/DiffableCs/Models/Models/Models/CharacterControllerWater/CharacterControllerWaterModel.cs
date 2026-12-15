namespace Models.Models.CharacterControllerWater;

public class CharacterControllerWaterModel
{
	private readonly BattleEntityIdData _waterZoneEntityIdByCollision; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Found>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <WaterZoneSurfacePlaneDistance>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <WaterZoneEntityIdBySphereCast>k__BackingField; //Field offset: 0x20

	public private bool Found
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool FoundByCollision
	{
		 get { } //Length: 64
	}

	public bool FoundBySphereCast
	{
		 get { } //Length: 8
	}

	public int WaterZoneEntityIdByCollision
	{
		 get { } //Length: 60
	}

	public private int WaterZoneEntityIdBySphereCast
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float WaterZoneSurfacePlaneDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CharacterControllerWaterModel(BattleEntityIdData waterZoneEntityIdByCollision) { }

	public void Clear() { }

	public void ClearByCollision() { }

	public void ClearBySphereCast() { }

	[CompilerGenerated]
	public bool get_Found() { }

	public bool get_FoundByCollision() { }

	public bool get_FoundBySphereCast() { }

	public int get_WaterZoneEntityIdByCollision() { }

	[CompilerGenerated]
	public int get_WaterZoneEntityIdBySphereCast() { }

	[CompilerGenerated]
	public float get_WaterZoneSurfacePlaneDistance() { }

	public void Set(float waterZoneSurfacePlaneDistance) { }

	[CompilerGenerated]
	private void set_Found(bool value) { }

	[CompilerGenerated]
	private void set_WaterZoneEntityIdBySphereCast(int value) { }

	[CompilerGenerated]
	private void set_WaterZoneSurfacePlaneDistance(float value) { }

	public void SetByCollision(int waterZoneEntityId) { }

	public void SetBySphereCast(int waterZoneEntityId) { }

}


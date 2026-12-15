namespace Game.Battle.EntityModel.Helicopter;

public class HelicopterViewDescriptions : ViewDescriptions<HelicopterDescription, HelicopterViewDescription>
{
	[CompilerGenerated]
	[Range(-90, 0)]
	[SerializeField]
	private float <UpLookPitchThreshold>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Range(0, 90)]
	[SerializeField]
	private float <DownLookPitchThreshold>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[Range(0, 180)]
	[SerializeField]
	private float <LookRollThreshold>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private RTPC <Speed>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RTPC <Power>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Event <HelicopterEngineEvent>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private RTPC <DopplerRtpc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Header("Laptop")]
	[SerializeField]
	private float <MinZoom>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private float <MaxZoom>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private Event <HelicopterStartEngineEvent>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Event <SpawnEvent>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Event <DoorSound>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Event <DropCargoSound>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Event <TrunkOpenedSound>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Event <VehicleSuspension>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Event <AttemptToOpenClosedDoor>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Switch <TrunkOpenedSwitch>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Switch <TrunkClosedSwitch>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[Header("Mouse Control")]
	[Range(0, 180)]
	[SerializeField]
	[Tooltip("Насколько быстро будет поворот замедляться при приближении к углу камеры (angle / MouseYawClamp)^MouseYawPow . Результат в диапазоне от 0 до 1")]
	private float <MouseYawClamp>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Range(0.5, 10)]
	[SerializeField]
	private float <MouseYawPow>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	[Header("Helicopter blades vfx parameters")]
	[SerializeField]
	private float <BladeVfxMaxHeight>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <BladeVfxLerpWeight>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <AlphaByHelicopterHeight>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <AlphaByBladeSpeed>k__BackingField; //Field offset: 0xC0
	[SerializeField]
	private AssetReference _vehicleParking; //Field offset: 0xC8
	[CompilerGenerated]
	private PooledLoadedComponentContent<GarageVehicleParkingView> <GarageParking>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private float <GarageParkingVisibleDistance>k__BackingField; //Field offset: 0xD8

	public private AnimationCurve AlphaByBladeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimationCurve AlphaByHelicopterHeight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event AttemptToOpenClosedDoor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float BladeVfxLerpWeight
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float BladeVfxMaxHeight
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event DoorSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RTPC DopplerRtpc
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float DownLookPitchThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Event DropCargoSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<GarageVehicleParkingView> GarageParking
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float GarageParkingVisibleDistance
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event HelicopterEngineEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event HelicopterStartEngineEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float LookRollThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MaxZoom
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinZoom
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MouseYawClamp
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float MouseYawPow
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private RTPC Power
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event SpawnEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RTPC Speed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Switch TrunkClosedSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event TrunkOpenedSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Switch TrunkOpenedSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float UpLookPitchThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Event VehicleSuspension
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public HelicopterViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public AnimationCurve get_AlphaByBladeSpeed() { }

	[CompilerGenerated]
	public AnimationCurve get_AlphaByHelicopterHeight() { }

	[CompilerGenerated]
	public Event get_AttemptToOpenClosedDoor() { }

	[CompilerGenerated]
	public float get_BladeVfxLerpWeight() { }

	[CompilerGenerated]
	public float get_BladeVfxMaxHeight() { }

	[CompilerGenerated]
	public Event get_DoorSound() { }

	[CompilerGenerated]
	public RTPC get_DopplerRtpc() { }

	[CompilerGenerated]
	public float get_DownLookPitchThreshold() { }

	[CompilerGenerated]
	public Event get_DropCargoSound() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<GarageVehicleParkingView> get_GarageParking() { }

	[CompilerGenerated]
	public float get_GarageParkingVisibleDistance() { }

	[CompilerGenerated]
	public Event get_HelicopterEngineEvent() { }

	[CompilerGenerated]
	public Event get_HelicopterStartEngineEvent() { }

	[CompilerGenerated]
	public float get_LookRollThreshold() { }

	[CompilerGenerated]
	public float get_MaxZoom() { }

	[CompilerGenerated]
	public float get_MinZoom() { }

	[CompilerGenerated]
	public float get_MouseYawClamp() { }

	[CompilerGenerated]
	public float get_MouseYawPow() { }

	[CompilerGenerated]
	public RTPC get_Power() { }

	[CompilerGenerated]
	public Event get_SpawnEvent() { }

	[CompilerGenerated]
	public RTPC get_Speed() { }

	[CompilerGenerated]
	public Switch get_TrunkClosedSwitch() { }

	[CompilerGenerated]
	public Event get_TrunkOpenedSound() { }

	[CompilerGenerated]
	public Switch get_TrunkOpenedSwitch() { }

	[CompilerGenerated]
	public float get_UpLookPitchThreshold() { }

	[CompilerGenerated]
	public Event get_VehicleSuspension() { }

	[CompilerGenerated]
	private void set_AlphaByBladeSpeed(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_AlphaByHelicopterHeight(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_AttemptToOpenClosedDoor(Event value) { }

	[CompilerGenerated]
	private void set_BladeVfxLerpWeight(float value) { }

	[CompilerGenerated]
	private void set_BladeVfxMaxHeight(float value) { }

	[CompilerGenerated]
	private void set_DoorSound(Event value) { }

	[CompilerGenerated]
	private void set_DopplerRtpc(RTPC value) { }

	[CompilerGenerated]
	private void set_DownLookPitchThreshold(float value) { }

	[CompilerGenerated]
	private void set_DropCargoSound(Event value) { }

	[CompilerGenerated]
	private void set_GarageParking(PooledLoadedComponentContent<GarageVehicleParkingView> value) { }

	[CompilerGenerated]
	private void set_GarageParkingVisibleDistance(float value) { }

	[CompilerGenerated]
	private void set_HelicopterEngineEvent(Event value) { }

	[CompilerGenerated]
	private void set_HelicopterStartEngineEvent(Event value) { }

	[CompilerGenerated]
	private void set_LookRollThreshold(float value) { }

	[CompilerGenerated]
	private void set_MaxZoom(float value) { }

	[CompilerGenerated]
	private void set_MinZoom(float value) { }

	[CompilerGenerated]
	private void set_MouseYawClamp(float value) { }

	[CompilerGenerated]
	private void set_MouseYawPow(float value) { }

	[CompilerGenerated]
	private void set_Power(RTPC value) { }

	[CompilerGenerated]
	private void set_SpawnEvent(Event value) { }

	[CompilerGenerated]
	private void set_Speed(RTPC value) { }

	[CompilerGenerated]
	private void set_TrunkClosedSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_TrunkOpenedSound(Event value) { }

	[CompilerGenerated]
	private void set_TrunkOpenedSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_UpLookPitchThreshold(float value) { }

	[CompilerGenerated]
	private void set_VehicleSuspension(Event value) { }

}


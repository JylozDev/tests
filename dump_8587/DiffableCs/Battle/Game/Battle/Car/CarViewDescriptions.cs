namespace Game.Battle.Car;

public class CarViewDescriptions : ViewDescriptions<CarDescription, CarViewDescription>
{
	[CompilerGenerated]
	[Header("In-game camera control")]
	[Range(-20, 0)]
	[SerializeField]
	private float <UpLookPitchThreshold>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Range(0, 90)]
	[SerializeField]
	private float <DownLookPitchThreshold>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[Header("Wwise")]
	[SerializeField]
	private RTPC <RPM>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private RTPC <Power>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RTPC <Speed>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private RTPC <Skidding>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private RTPC <DopplerEffect>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Event <EngineEvent>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Event <GearEvent>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Event <CutoffEvent>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Event <CarTrunkEvent>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Event <CarHoodEvent>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Event <SkidRight>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Event <SkidLeft>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Event <SkidCenter>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Event <DoorSound>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Event <FlashlightSound>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Event <HonkingTheCarHornSound>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Event <AttemptToOpenClosedCarDoor>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Event <RefillEquipEvent>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Event <SpawnEvent>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private Switch <IsCarOnGroundSwitch>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private Switch <IsCarInAirSwitch>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private Switch <IsCarTrunkOpenSwitch>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private Switch <IsCarTrunkClosedSwitch>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private Switch <IsCarHoodOpenSwitch>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private Switch <IsCarHoodClosedSwitch>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private Switch <PlayerIsInsideCarSwitch>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private Switch <PlayerIsNotInsideCarSwitch>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private Event <DropCargoToTrunk>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private Event <CarEngineStart>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private Event <CarEngineStop>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private Event <CarEngineHeatedStop>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Сколько ms надо чтобы двигатель был нагрет")]
	private int <TimeForHeat>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private Event <LeftWheel>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private Event <RightWheel>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private Event <BothWheels>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[SerializeField]
	private Event <VehicleSuspension>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[SerializeField]
	private float <OpenCarSpoilerByMoreSpeed>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private float <CloseCarSpoilerByLowSpeed>k__BackingField; //Field offset: 0x154
	[CompilerGenerated]
	[SerializeField]
	private float <CharacteristicMaxTrunk>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private float <BreakLightSpeed>k__BackingField; //Field offset: 0x15C
	[CompilerGenerated]
	[SerializeField]
	private int <MaxTrunkCargoCapacity>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private float <AccelerationEffectDistanceIncrease>k__BackingField; //Field offset: 0x164
	[CompilerGenerated]
	[SerializeField]
	private float <AccelerationEffectFovIncrease>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private float <AccelerationEffectCameraHandIncrease>k__BackingField; //Field offset: 0x16C
	[CompilerGenerated]
	[SerializeField]
	private float <AccelerationEffectCameraNoiseAmplitudeGainIncrease>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private float <AccelerationEffectCameraNoiseFrequencyGainIncrease>k__BackingField; //Field offset: 0x174
	[CompilerGenerated]
	[Range(0, 10)]
	[SerializeField]
	private float <NoiseAmplitudeChangeSpeed>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <NoiseFrequencyBySpeed>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("X Обороты, Y время за которое обороты опустятся до 0, после того как водитель покинул машину")]
	private AnimationCurve <RPMFade>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[Header("Garage")]
	[SerializeField]
	private float <MinZoom>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[SerializeField]
	private float <MaxZoom>k__BackingField; //Field offset: 0x194
	[CompilerGenerated]
	[Range(-90, 0)]
	[SerializeField]
	private float <UpLookPitchThresholdLaptopView>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[Range(0, 90)]
	[SerializeField]
	private float <DownLookPitchThresholdLaptopView>k__BackingField; //Field offset: 0x19C
	[SerializeField]
	private AssetReference _vehicleParking; //Field offset: 0x1A0
	[CompilerGenerated]
	private PooledLoadedComponentContent<GarageVehicleParkingView> <GarageParking>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[SerializeField]
	private float <GarageParkingVisibleDistance>k__BackingField; //Field offset: 0x1B0
	[SerializeField]
	private AssetReference _garageSlotTarget; //Field offset: 0x1B8
	[CompilerGenerated]
	private PooledLoadedComponentContent<GarageVehicleSlotTargetView> <GarageSlotTarget>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[Header("Other")]
	[SerializeField]
	[Tooltip("Время жизни эффекта дыма из-под колёс, при прекращении его действия (например если сменился тип поверхности)")]
	private float <BurnoutDelayedTs>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Пороговое значение velocity по оси Y, при котором сработает Spring или Shake")]
	private CarCameraSettings <CollisionCarCameraSettings>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Пороговое значение velocity по оси Y, при котором сработает Spring или Shake")]
	private CarCameraSettings <LandingCarCameraSettings>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Пороговое значение velocity по оси Y, при котором сработает Spring или Shake")]
	private float <LandingThreshold>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Коэффициент смещения добавочного растяжения пружины колеса при реагировании на рельеф локации (0 - колеса проваливаются в землю, 1 - колеса отскакивают вверх")]
	private float <CoefExtraSpringLength>k__BackingField; //Field offset: 0x1E4

	public private float AccelerationEffectCameraHandIncrease
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float AccelerationEffectCameraNoiseAmplitudeGainIncrease
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float AccelerationEffectCameraNoiseFrequencyGainIncrease
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float AccelerationEffectDistanceIncrease
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float AccelerationEffectFovIncrease
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event AttemptToOpenClosedCarDoor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event BothWheels
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public float BreakLightSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public private float BurnoutDelayedTs
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event CarEngineHeatedStop
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CarEngineStart
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CarEngineStop
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CarHoodEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event CarTrunkEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float CharacteristicMaxTrunk
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float CloseCarSpoilerByLowSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float CoefExtraSpringLength
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private CarCameraSettings CollisionCarCameraSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CutoffEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event DoorSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC DopplerEffect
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

	public private float DownLookPitchThresholdLaptopView
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event DropCargoToTrunk
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event EngineEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event FlashlightSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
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

	public private PooledLoadedComponentContent<GarageVehicleSlotTargetView> GarageSlotTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event GearEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event HonkingTheCarHornSound
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch IsCarHoodClosedSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch IsCarHoodOpenSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch IsCarInAirSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch IsCarOnGroundSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch IsCarTrunkClosedSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch IsCarTrunkOpenSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarCameraSettings LandingCarCameraSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float LandingThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event LeftWheel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private int MaxTrunkCargoCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private float MaxZoom
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float MinZoom
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float NoiseAmplitudeChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private AnimationCurve NoiseFrequencyBySpeed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float OpenCarSpoilerByMoreSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Switch PlayerIsInsideCarSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch PlayerIsNotInsideCarSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC Power
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event RefillEquipEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RightWheel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC RPM
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationCurve RPMFade
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event SkidCenter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC Skidding
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event SkidLeft
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event SkidRight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Event SpawnEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC Speed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int TimeForHeat
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private float UpLookPitchThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float UpLookPitchThresholdLaptopView
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Event VehicleSuspension
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public CarViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public float get_AccelerationEffectCameraHandIncrease() { }

	[CompilerGenerated]
	public float get_AccelerationEffectCameraNoiseAmplitudeGainIncrease() { }

	[CompilerGenerated]
	public float get_AccelerationEffectCameraNoiseFrequencyGainIncrease() { }

	[CompilerGenerated]
	public float get_AccelerationEffectDistanceIncrease() { }

	[CompilerGenerated]
	public float get_AccelerationEffectFovIncrease() { }

	[CompilerGenerated]
	public Event get_AttemptToOpenClosedCarDoor() { }

	[CompilerGenerated]
	public Event get_BothWheels() { }

	[CompilerGenerated]
	public float get_BreakLightSpeed() { }

	[CompilerGenerated]
	public float get_BurnoutDelayedTs() { }

	[CompilerGenerated]
	public Event get_CarEngineHeatedStop() { }

	[CompilerGenerated]
	public Event get_CarEngineStart() { }

	[CompilerGenerated]
	public Event get_CarEngineStop() { }

	[CompilerGenerated]
	public Event get_CarHoodEvent() { }

	[CompilerGenerated]
	public Event get_CarTrunkEvent() { }

	[CompilerGenerated]
	public float get_CharacteristicMaxTrunk() { }

	[CompilerGenerated]
	public float get_CloseCarSpoilerByLowSpeed() { }

	[CompilerGenerated]
	public float get_CoefExtraSpringLength() { }

	[CompilerGenerated]
	public CarCameraSettings get_CollisionCarCameraSettings() { }

	[CompilerGenerated]
	public Event get_CutoffEvent() { }

	[CompilerGenerated]
	public Event get_DoorSound() { }

	[CompilerGenerated]
	public RTPC get_DopplerEffect() { }

	[CompilerGenerated]
	public float get_DownLookPitchThreshold() { }

	[CompilerGenerated]
	public float get_DownLookPitchThresholdLaptopView() { }

	[CompilerGenerated]
	public Event get_DropCargoToTrunk() { }

	[CompilerGenerated]
	public Event get_EngineEvent() { }

	[CompilerGenerated]
	public Event get_FlashlightSound() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<GarageVehicleParkingView> get_GarageParking() { }

	[CompilerGenerated]
	public float get_GarageParkingVisibleDistance() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<GarageVehicleSlotTargetView> get_GarageSlotTarget() { }

	[CompilerGenerated]
	public Event get_GearEvent() { }

	[CompilerGenerated]
	public Event get_HonkingTheCarHornSound() { }

	[CompilerGenerated]
	public Switch get_IsCarHoodClosedSwitch() { }

	[CompilerGenerated]
	public Switch get_IsCarHoodOpenSwitch() { }

	[CompilerGenerated]
	public Switch get_IsCarInAirSwitch() { }

	[CompilerGenerated]
	public Switch get_IsCarOnGroundSwitch() { }

	[CompilerGenerated]
	public Switch get_IsCarTrunkClosedSwitch() { }

	[CompilerGenerated]
	public Switch get_IsCarTrunkOpenSwitch() { }

	[CompilerGenerated]
	public CarCameraSettings get_LandingCarCameraSettings() { }

	[CompilerGenerated]
	public float get_LandingThreshold() { }

	[CompilerGenerated]
	public Event get_LeftWheel() { }

	[CompilerGenerated]
	public int get_MaxTrunkCargoCapacity() { }

	[CompilerGenerated]
	public float get_MaxZoom() { }

	[CompilerGenerated]
	public float get_MinZoom() { }

	[CompilerGenerated]
	public float get_NoiseAmplitudeChangeSpeed() { }

	[CompilerGenerated]
	public AnimationCurve get_NoiseFrequencyBySpeed() { }

	[CompilerGenerated]
	public float get_OpenCarSpoilerByMoreSpeed() { }

	[CompilerGenerated]
	public Switch get_PlayerIsInsideCarSwitch() { }

	[CompilerGenerated]
	public Switch get_PlayerIsNotInsideCarSwitch() { }

	[CompilerGenerated]
	public RTPC get_Power() { }

	[CompilerGenerated]
	public Event get_RefillEquipEvent() { }

	[CompilerGenerated]
	public Event get_RightWheel() { }

	[CompilerGenerated]
	public RTPC get_RPM() { }

	[CompilerGenerated]
	public AnimationCurve get_RPMFade() { }

	[CompilerGenerated]
	public Event get_SkidCenter() { }

	[CompilerGenerated]
	public RTPC get_Skidding() { }

	[CompilerGenerated]
	public Event get_SkidLeft() { }

	[CompilerGenerated]
	public Event get_SkidRight() { }

	[CompilerGenerated]
	public Event get_SpawnEvent() { }

	[CompilerGenerated]
	public RTPC get_Speed() { }

	[CompilerGenerated]
	public int get_TimeForHeat() { }

	[CompilerGenerated]
	public float get_UpLookPitchThreshold() { }

	[CompilerGenerated]
	public float get_UpLookPitchThresholdLaptopView() { }

	[CompilerGenerated]
	public Event get_VehicleSuspension() { }

	[CompilerGenerated]
	private void set_AccelerationEffectCameraHandIncrease(float value) { }

	[CompilerGenerated]
	private void set_AccelerationEffectCameraNoiseAmplitudeGainIncrease(float value) { }

	[CompilerGenerated]
	private void set_AccelerationEffectCameraNoiseFrequencyGainIncrease(float value) { }

	[CompilerGenerated]
	private void set_AccelerationEffectDistanceIncrease(float value) { }

	[CompilerGenerated]
	private void set_AccelerationEffectFovIncrease(float value) { }

	[CompilerGenerated]
	private void set_AttemptToOpenClosedCarDoor(Event value) { }

	[CompilerGenerated]
	private void set_BothWheels(Event value) { }

	[CompilerGenerated]
	public void set_BreakLightSpeed(float value) { }

	[CompilerGenerated]
	private void set_BurnoutDelayedTs(float value) { }

	[CompilerGenerated]
	private void set_CarEngineHeatedStop(Event value) { }

	[CompilerGenerated]
	private void set_CarEngineStart(Event value) { }

	[CompilerGenerated]
	private void set_CarEngineStop(Event value) { }

	[CompilerGenerated]
	private void set_CarHoodEvent(Event value) { }

	[CompilerGenerated]
	private void set_CarTrunkEvent(Event value) { }

	[CompilerGenerated]
	private void set_CharacteristicMaxTrunk(float value) { }

	[CompilerGenerated]
	private void set_CloseCarSpoilerByLowSpeed(float value) { }

	[CompilerGenerated]
	private void set_CoefExtraSpringLength(float value) { }

	[CompilerGenerated]
	private void set_CollisionCarCameraSettings(CarCameraSettings value) { }

	[CompilerGenerated]
	private void set_CutoffEvent(Event value) { }

	[CompilerGenerated]
	private void set_DoorSound(Event value) { }

	[CompilerGenerated]
	private void set_DopplerEffect(RTPC value) { }

	[CompilerGenerated]
	private void set_DownLookPitchThreshold(float value) { }

	[CompilerGenerated]
	private void set_DownLookPitchThresholdLaptopView(float value) { }

	[CompilerGenerated]
	private void set_DropCargoToTrunk(Event value) { }

	[CompilerGenerated]
	private void set_EngineEvent(Event value) { }

	[CompilerGenerated]
	private void set_FlashlightSound(Event value) { }

	[CompilerGenerated]
	private void set_GarageParking(PooledLoadedComponentContent<GarageVehicleParkingView> value) { }

	[CompilerGenerated]
	private void set_GarageParkingVisibleDistance(float value) { }

	[CompilerGenerated]
	private void set_GarageSlotTarget(PooledLoadedComponentContent<GarageVehicleSlotTargetView> value) { }

	[CompilerGenerated]
	private void set_GearEvent(Event value) { }

	[CompilerGenerated]
	private void set_HonkingTheCarHornSound(Event value) { }

	[CompilerGenerated]
	private void set_IsCarHoodClosedSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_IsCarHoodOpenSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_IsCarInAirSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_IsCarOnGroundSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_IsCarTrunkClosedSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_IsCarTrunkOpenSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_LandingCarCameraSettings(CarCameraSettings value) { }

	[CompilerGenerated]
	private void set_LandingThreshold(float value) { }

	[CompilerGenerated]
	private void set_LeftWheel(Event value) { }

	[CompilerGenerated]
	private void set_MaxTrunkCargoCapacity(int value) { }

	[CompilerGenerated]
	private void set_MaxZoom(float value) { }

	[CompilerGenerated]
	private void set_MinZoom(float value) { }

	[CompilerGenerated]
	private void set_NoiseAmplitudeChangeSpeed(float value) { }

	[CompilerGenerated]
	private void set_NoiseFrequencyBySpeed(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_OpenCarSpoilerByMoreSpeed(float value) { }

	[CompilerGenerated]
	private void set_PlayerIsInsideCarSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_PlayerIsNotInsideCarSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_Power(RTPC value) { }

	[CompilerGenerated]
	private void set_RefillEquipEvent(Event value) { }

	[CompilerGenerated]
	private void set_RightWheel(Event value) { }

	[CompilerGenerated]
	private void set_RPM(RTPC value) { }

	[CompilerGenerated]
	private void set_RPMFade(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_SkidCenter(Event value) { }

	[CompilerGenerated]
	private void set_Skidding(RTPC value) { }

	[CompilerGenerated]
	private void set_SkidLeft(Event value) { }

	[CompilerGenerated]
	private void set_SkidRight(Event value) { }

	[CompilerGenerated]
	private void set_SpawnEvent(Event value) { }

	[CompilerGenerated]
	private void set_Speed(RTPC value) { }

	[CompilerGenerated]
	private void set_TimeForHeat(int value) { }

	[CompilerGenerated]
	private void set_UpLookPitchThreshold(float value) { }

	[CompilerGenerated]
	private void set_UpLookPitchThresholdLaptopView(float value) { }

	[CompilerGenerated]
	private void set_VehicleSuspension(Event value) { }

}


namespace Game.Battle.Entities.Car;

public class CarWheelSkiddingSoundUpdater : LODUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public CarClientModel clientModel; //Field offset: 0x10
		public CarWheelSkiddingSoundUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass16_0() { }

		internal ValueTuple<CarWheelClientData, CarWheelSkiddingModel, Int32> <.ctor>b__0(int wheelIndex) { }

		internal void <.ctor>b__1() { }

	}

	private const float _defaultSlip = 0; //Field offset: 0x0
	private const float _toRtpc = 500; //Field offset: 0x0
	private static readonly Quaternion _frontBurnoutRotation; //Field offset: 0x0
	private static readonly Quaternion _defaultBurnoutRotation; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"carWheelClientData", "skiddingModel", "wheelIndex"})]
	private readonly ValueTuple<CarWheelClientData, CarWheelSkiddingModel, Int32>[] _wheelItems; //Field offset: 0x18
	private readonly SurfaceTypeViewDescriptions _surfaceTypes; //Field offset: 0x20
	private readonly CarClientModel _clientModel; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly float _maxSlipRatio; //Field offset: 0x38
	private readonly WheelDrive _wheelDrive; //Field offset: 0x3C
	private readonly WorldWaterZonesClientModel _waterZonesModel; //Field offset: 0x40
	private readonly bool _hasWaterZones; //Field offset: 0x48
	private readonly RTPC _skiddingRtpc; //Field offset: 0x50
	private byte _surface; //Field offset: 0x58
	private float _slip; //Field offset: 0x5C
	private bool _isBurnoutSkidding; //Field offset: 0x60

	private static CarWheelSkiddingSoundUpdater() { }

	public CarWheelSkiddingSoundUpdater(CarClientModel clientModel, GameObject soundEmitter, SurfaceTypeViewDescriptions surfaceTypes, RTPC skiddingRtpc, float maxSlipRatio, WheelDrive wheelDrive, WorldWaterZonesClientModel waterZonesModel, bool hasWaterZones, IRegisterDisposable registerDisposable, Int32[] wheelIndices) { }

	private ValueTuple<CarWheelClientData, CarWheelSkiddingModel, Int32> GetMostSlippedWheelItem() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void SetSurfaceSwitch(byte surfaceType) { }

}


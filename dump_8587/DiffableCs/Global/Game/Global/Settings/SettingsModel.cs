namespace Game.Global.Settings;

public class SettingsModel : SerializedModel<SettingsData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SettingsData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal SettingsData <.ctor>b__0_0() { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <SoundVolume>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <SoundOutputDevice>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <GameMusicVolume>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveModel<SettingsQualityDescription> <SettingsQuality>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <LocaleSettings>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveModel<SoundLocalizationDescription> <SoundLocalization>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <KeyMarker3DInHudSettings>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <RadioVolume>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <VoicesVolume>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <EffectsVolume>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <KeepAudioPlayingOnFocusLoss>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <SensitivityVolume>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <SensitivityAimVolume>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HoldSprint>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HoldAim>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <UseAutoRepeat>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HoldCrouch>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <InvertMouseY>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <CloseInfoDialogOnCameraMove>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <HelicopterInputSetting>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <SoundIndications>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IPrimitiveModel<AntialiasingDescription> <AntiAliasingModeSetting>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <RenderScaleSetting>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveModel<ShadowQualityPresetDescription> <CastShadowsSetting>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AdditionalLightsSetting>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AdditionalCastShadowsSetting>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <PostProcessingSetting>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <VSyncSetting>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <FrameRateSetting>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <DepthOfField>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <LODBiasSetting>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <LODCrossFade>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HDRSetting>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HbaoSetting>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly IPrimitiveModel<GrassQualityPresetDescription> <GrassSetting>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IPrimitiveModel<GrassVisibleDistanceDescription> <GrassVisibleDistanceFactorSetting>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly IPrimitiveModel<WaterQualityPresetDescription> <WaterSetting>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <ScreenSpaceReflectionSetting>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AutoExposureSetting>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <MotionBlurSetting>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <UIBlurSetting>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly IPrimitiveModel<RenderersCullingPresetDescription> <RenderersCullingPreset>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <AnisotropicFiltering>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <StreamingMipmapsMemoryBudget>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <GlobalTextureMipmapLimit>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <FullScreen>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <Resolution>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <GeneralChatDuplicationOption>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <SystemDuplication>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <ClanDuplication>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <PartyDuplication>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <BattleDuplication>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <BadWordFilter>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <ShowMiniChat>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <PlaySoundWhenNewMessageArrived>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <ShowHudNotificationWhenNewMessageArrived>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <StreamerModeSettings>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <StreamerSoftware>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <StreamerSoftwareIp>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <StreamerSoftwarePort>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <StreamerSoftwareSecret>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <StreamerSoftwareSourceName>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <StreamerBlockRealmMap>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <StreamerBlockBattleMap>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <StreamerBlockClan>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <StreamerBlockSwitchRealm>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <StreamerBlockLandOwnership>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <VoiceChatMode>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <VoiceChatOutputVolume>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <VoiceChatInputVolume>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <VoiceChatInputDevice>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <VoiceChatEchoCancellation>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <VoiceChatNoiseSuppression>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <VoiceChatAutoGain>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AutoApplyEnterToLocationInvite>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AutoApplyBecomeRobberInvite>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AutoApplyPoliceReinforcementInvite>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <PrivateChatAvailable>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <FriendRequests>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <InvitationsToTheGroup>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <InvitationsToTheClan>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <ShowKillLogs>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <PerformanceInfoSettings>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <PerformanceInfoFps>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <PerformanceInfoPing>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <PerformanceInfoPacketLoss>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <PerformanceNetStats>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <PerformanceNetGraph>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <TutorialInfoHints>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <TutorialPresentationDialog>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AimAssistEnabled>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <BattleAssistanceLawless>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AutoFireEnabled>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AutoAimEnabled>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <Controls>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <VehicleAimPointEnabled>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AimPointKickEnabled>k__BackingField; //Field offset: 0x330

	public IPrimitiveModel<Boolean> AdditionalCastShadowsSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> AdditionalLightsSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> AimAssistEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> AimPointKickEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> AnisotropicFiltering
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<AntialiasingDescription> AntiAliasingModeSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> AutoAimEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> AutoApplyBecomeRobberInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> AutoApplyEnterToLocationInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> AutoApplyPoliceReinforcementInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> AutoExposureSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> AutoFireEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> BadWordFilter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> BattleAssistanceLawless
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> BattleDuplication
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<ShadowQualityPresetDescription> CastShadowsSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> ClanDuplication
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> CloseInfoDialogOnCameraMove
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<String> Controls
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> DepthOfField
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Single> EffectsVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> FrameRateSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> FriendRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> FullScreen
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Single> GameMusicVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> GeneralChatDuplicationOption
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> GlobalTextureMipmapLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<GrassQualityPresetDescription> GrassSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> HbaoSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> HDRSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> HelicopterInputSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> HoldAim
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> HoldCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> HoldSprint
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> InvertMouseY
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> InvitationsToTheClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> InvitationsToTheGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> KeepAudioPlayingOnFocusLoss
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> KeyMarker3DInHudSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<String> LocaleSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Single> LODBiasSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> LODCrossFade
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> MotionBlurSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> PartyDuplication
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> PerformanceInfoFps
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> PerformanceInfoPacketLoss
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> PerformanceInfoPing
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> PerformanceInfoSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> PerformanceNetGraph
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> PerformanceNetStats
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> PlaySoundWhenNewMessageArrived
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> PostProcessingSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> PrivateChatAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Single> RadioVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<RenderersCullingPresetDescription> RenderersCullingPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Single> RenderScaleSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<String> Resolution
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> ScreenSpaceReflectionSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Single> SensitivityAimVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Single> SensitivityVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<SettingsQualityDescription> SettingsQuality
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> ShowHudNotificationWhenNewMessageArrived
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> ShowKillLogs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> ShowMiniChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> SoundIndications
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<SoundLocalizationDescription> SoundLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<String> SoundOutputDevice
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Single> SoundVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> StreamerBlockBattleMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> StreamerBlockClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> StreamerBlockLandOwnership
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> StreamerBlockRealmMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> StreamerBlockSwitchRealm
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> StreamerModeSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> StreamerSoftware
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<String> StreamerSoftwareIp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<String> StreamerSoftwarePort
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<String> StreamerSoftwareSecret
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<String> StreamerSoftwareSourceName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> StreamingMipmapsMemoryBudget
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> SystemDuplication
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> TutorialInfoHints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> TutorialPresentationDialog
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> UIBlurSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> UseAutoRepeat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> VehicleAimPointEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> VoiceChatAutoGain
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> VoiceChatEchoCancellation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<String> VoiceChatInputDevice
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Single> VoiceChatInputVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> VoiceChatMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> VoiceChatNoiseSuppression
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Single> VoiceChatOutputVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Single> VoicesVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> VSyncSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<WaterQualityPresetDescription> WaterSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private SettingsModel() { }

	public SettingsModel(SettingsQualityDescription defaultQuality, SettingsPreset settingsPreset, ResolutionViewDescription resolutionViewDescription) { }

	public SettingsModel(SettingsQualityDescription defaultQuality, string defaultLocale, SoundLocalizationDescription defaultSoundLocalization, SettingsPreset settingsPreset, ResolutionViewDescription resolutionViewDescription) { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AdditionalCastShadowsSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AdditionalLightsSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AimAssistEnabled() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AimPointKickEnabled() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_AnisotropicFiltering() { }

	[CompilerGenerated]
	public IPrimitiveModel<AntialiasingDescription> get_AntiAliasingModeSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AutoAimEnabled() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AutoApplyBecomeRobberInvite() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AutoApplyEnterToLocationInvite() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AutoApplyPoliceReinforcementInvite() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AutoExposureSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AutoFireEnabled() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_BadWordFilter() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_BattleAssistanceLawless() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_BattleDuplication() { }

	[CompilerGenerated]
	public IPrimitiveModel<ShadowQualityPresetDescription> get_CastShadowsSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_ClanDuplication() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_CloseInfoDialogOnCameraMove() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_Controls() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_DepthOfField() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_EffectsVolume() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_FrameRateSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_FriendRequests() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_FullScreen() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_GameMusicVolume() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_GeneralChatDuplicationOption() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_GlobalTextureMipmapLimit() { }

	[CompilerGenerated]
	public IPrimitiveModel<GrassQualityPresetDescription> get_GrassSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<GrassVisibleDistanceDescription> get_GrassVisibleDistanceFactorSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HbaoSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HDRSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_HelicopterInputSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HoldAim() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HoldCrouch() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HoldSprint() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_InvertMouseY() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_InvitationsToTheClan() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_InvitationsToTheGroup() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_KeepAudioPlayingOnFocusLoss() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_KeyMarker3DInHudSettings() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_LocaleSettings() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_LODBiasSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_LODCrossFade() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_MotionBlurSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_PartyDuplication() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_PerformanceInfoFps() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_PerformanceInfoPacketLoss() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_PerformanceInfoPing() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_PerformanceInfoSettings() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_PerformanceNetGraph() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_PerformanceNetStats() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_PlaySoundWhenNewMessageArrived() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_PostProcessingSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_PrivateChatAvailable() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_RadioVolume() { }

	[CompilerGenerated]
	public IPrimitiveModel<RenderersCullingPresetDescription> get_RenderersCullingPreset() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_RenderScaleSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_Resolution() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_ScreenSpaceReflectionSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_SensitivityAimVolume() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_SensitivityVolume() { }

	[CompilerGenerated]
	public IPrimitiveModel<SettingsQualityDescription> get_SettingsQuality() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_ShowHudNotificationWhenNewMessageArrived() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_ShowKillLogs() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_ShowMiniChat() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_SoundIndications() { }

	[CompilerGenerated]
	public IPrimitiveModel<SoundLocalizationDescription> get_SoundLocalization() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_SoundOutputDevice() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_SoundVolume() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_StreamerBlockBattleMap() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_StreamerBlockClan() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_StreamerBlockLandOwnership() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_StreamerBlockRealmMap() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_StreamerBlockSwitchRealm() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_StreamerModeSettings() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_StreamerSoftware() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_StreamerSoftwareIp() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_StreamerSoftwarePort() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_StreamerSoftwareSecret() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_StreamerSoftwareSourceName() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_StreamingMipmapsMemoryBudget() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_SystemDuplication() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_TutorialInfoHints() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_TutorialPresentationDialog() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_UIBlurSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_UseAutoRepeat() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_VehicleAimPointEnabled() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_VoiceChatAutoGain() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_VoiceChatEchoCancellation() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_VoiceChatInputDevice() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_VoiceChatInputVolume() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_VoiceChatMode() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_VoiceChatNoiseSuppression() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_VoiceChatOutputVolume() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_VoicesVolume() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_VSyncSetting() { }

	[CompilerGenerated]
	public IPrimitiveModel<WaterQualityPresetDescription> get_WaterSetting() { }

	private void InitializeBattleAssistanceSettings(BattleAssistanceSettingsPreset battleAssistanceSettingsPreset) { }

	private void InitializeChatSettings(ChatSettingsPreset chatPreset) { }

	private void InitializeControlSettings() { }

	private void InitializeGameSettings(GameSettingsPreset gameSettingsPreset, string defaultLocale, SoundLocalizationDescription defaultSoundLocalization) { }

	private void InitializeGraphicsSettings(SettingsQualityDescription settingQuality, SettingsPreset settingsPreset, ResolutionViewDescription resolutionViewDescription) { }

	private void InitializePerformanceInfoSettings(PerformanceInfoSettingsPreset performanceInfoSettings) { }

	private void InitializeTutorialSettings(TutorialSettingsPreset tutorialPreset) { }

	private void InitializeVoiceChatSettings(VoiceChatSettingsPreset voiceChatPreset) { }

}


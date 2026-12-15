using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x0200005F RID: 95
	public struct GamePadCapabilities
	{
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0002271E File Offset: 0x0002091E
		// (set) Token: 0x06000FEE RID: 4078 RVA: 0x00022726 File Offset: 0x00020926
		public bool IsConnected { get; internal set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0002272F File Offset: 0x0002092F
		// (set) Token: 0x06000FF0 RID: 4080 RVA: 0x00022737 File Offset: 0x00020937
		public bool HasAButton { get; internal set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x00022740 File Offset: 0x00020940
		// (set) Token: 0x06000FF2 RID: 4082 RVA: 0x00022748 File Offset: 0x00020948
		public bool HasBackButton { get; internal set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x00022751 File Offset: 0x00020951
		// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x00022759 File Offset: 0x00020959
		public bool HasBButton { get; internal set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x00022762 File Offset: 0x00020962
		// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x0002276A File Offset: 0x0002096A
		public bool HasDPadDownButton { get; internal set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x00022773 File Offset: 0x00020973
		// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x0002277B File Offset: 0x0002097B
		public bool HasDPadLeftButton { get; internal set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x00022784 File Offset: 0x00020984
		// (set) Token: 0x06000FFA RID: 4090 RVA: 0x0002278C File Offset: 0x0002098C
		public bool HasDPadRightButton { get; internal set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x00022795 File Offset: 0x00020995
		// (set) Token: 0x06000FFC RID: 4092 RVA: 0x0002279D File Offset: 0x0002099D
		public bool HasDPadUpButton { get; internal set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000FFD RID: 4093 RVA: 0x000227A6 File Offset: 0x000209A6
		// (set) Token: 0x06000FFE RID: 4094 RVA: 0x000227AE File Offset: 0x000209AE
		public bool HasLeftShoulderButton { get; internal set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x000227B7 File Offset: 0x000209B7
		// (set) Token: 0x06001000 RID: 4096 RVA: 0x000227BF File Offset: 0x000209BF
		public bool HasLeftStickButton { get; internal set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x000227C8 File Offset: 0x000209C8
		// (set) Token: 0x06001002 RID: 4098 RVA: 0x000227D0 File Offset: 0x000209D0
		public bool HasRightShoulderButton { get; internal set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x000227D9 File Offset: 0x000209D9
		// (set) Token: 0x06001004 RID: 4100 RVA: 0x000227E1 File Offset: 0x000209E1
		public bool HasRightStickButton { get; internal set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x000227EA File Offset: 0x000209EA
		// (set) Token: 0x06001006 RID: 4102 RVA: 0x000227F2 File Offset: 0x000209F2
		public bool HasStartButton { get; internal set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x000227FB File Offset: 0x000209FB
		// (set) Token: 0x06001008 RID: 4104 RVA: 0x00022803 File Offset: 0x00020A03
		public bool HasXButton { get; internal set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x0002280C File Offset: 0x00020A0C
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x00022814 File Offset: 0x00020A14
		public bool HasYButton { get; internal set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x0002281D File Offset: 0x00020A1D
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x00022825 File Offset: 0x00020A25
		public bool HasBigButton { get; internal set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x0002282E File Offset: 0x00020A2E
		// (set) Token: 0x0600100E RID: 4110 RVA: 0x00022836 File Offset: 0x00020A36
		public bool HasLeftXThumbStick { get; internal set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x0002283F File Offset: 0x00020A3F
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x00022847 File Offset: 0x00020A47
		public bool HasLeftYThumbStick { get; internal set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x00022850 File Offset: 0x00020A50
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x00022858 File Offset: 0x00020A58
		public bool HasRightXThumbStick { get; internal set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x00022861 File Offset: 0x00020A61
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x00022869 File Offset: 0x00020A69
		public bool HasRightYThumbStick { get; internal set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x00022872 File Offset: 0x00020A72
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x0002287A File Offset: 0x00020A7A
		public bool HasLeftTrigger { get; internal set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x00022883 File Offset: 0x00020A83
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x0002288B File Offset: 0x00020A8B
		public bool HasRightTrigger { get; internal set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x00022894 File Offset: 0x00020A94
		// (set) Token: 0x0600101A RID: 4122 RVA: 0x0002289C File Offset: 0x00020A9C
		public bool HasLeftVibrationMotor { get; internal set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x000228A5 File Offset: 0x00020AA5
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x000228AD File Offset: 0x00020AAD
		public bool HasRightVibrationMotor { get; internal set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x000228B6 File Offset: 0x00020AB6
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x000228BE File Offset: 0x00020ABE
		public bool HasVoiceSupport { get; internal set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x000228C7 File Offset: 0x00020AC7
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x000228CF File Offset: 0x00020ACF
		public GamePadType GamePadType { get; internal set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x000228D8 File Offset: 0x00020AD8
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x000228E0 File Offset: 0x00020AE0
		public bool HasLightBarEXT { get; internal set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x000228E9 File Offset: 0x00020AE9
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x000228F1 File Offset: 0x00020AF1
		public bool HasTriggerVibrationMotorsEXT { get; internal set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x000228FA File Offset: 0x00020AFA
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x00022902 File Offset: 0x00020B02
		public bool HasMisc1EXT { get; internal set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0002290B File Offset: 0x00020B0B
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x00022913 File Offset: 0x00020B13
		public bool HasPaddle1EXT { get; internal set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0002291C File Offset: 0x00020B1C
		// (set) Token: 0x0600102A RID: 4138 RVA: 0x00022924 File Offset: 0x00020B24
		public bool HasPaddle2EXT { get; internal set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0002292D File Offset: 0x00020B2D
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x00022935 File Offset: 0x00020B35
		public bool HasPaddle3EXT { get; internal set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x0002293E File Offset: 0x00020B3E
		// (set) Token: 0x0600102E RID: 4142 RVA: 0x00022946 File Offset: 0x00020B46
		public bool HasPaddle4EXT { get; internal set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x0002294F File Offset: 0x00020B4F
		// (set) Token: 0x06001030 RID: 4144 RVA: 0x00022957 File Offset: 0x00020B57
		public bool HasTouchPadEXT { get; internal set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x00022960 File Offset: 0x00020B60
		// (set) Token: 0x06001032 RID: 4146 RVA: 0x00022968 File Offset: 0x00020B68
		public bool HasGyroEXT { get; internal set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x00022971 File Offset: 0x00020B71
		// (set) Token: 0x06001034 RID: 4148 RVA: 0x00022979 File Offset: 0x00020B79
		public bool HasAccelerometerEXT { get; internal set; }
	}
}

using System;

namespace Open.Nat
{
	// Token: 0x02000015 RID: 21
	internal static class PmpConstants
	{
		// Token: 0x0400002F RID: 47
		public const byte Version = 0;

		// Token: 0x04000030 RID: 48
		public const byte OperationExternalAddressRequest = 0;

		// Token: 0x04000031 RID: 49
		public const byte OperationCodeUdp = 1;

		// Token: 0x04000032 RID: 50
		public const byte OperationCodeTcp = 2;

		// Token: 0x04000033 RID: 51
		public const byte ServerNoop = 128;

		// Token: 0x04000034 RID: 52
		public const int ClientPort = 5350;

		// Token: 0x04000035 RID: 53
		public const int ServerPort = 5351;

		// Token: 0x04000036 RID: 54
		public const int RetryDelay = 250;

		// Token: 0x04000037 RID: 55
		public const int RetryAttempts = 9;

		// Token: 0x04000038 RID: 56
		public const int RecommendedLeaseTime = 3600;

		// Token: 0x04000039 RID: 57
		public const int DefaultLeaseTime = 3600;

		// Token: 0x0400003A RID: 58
		public const short ResultCodeSuccess = 0;

		// Token: 0x0400003B RID: 59
		public const short ResultCodeUnsupportedVersion = 1;

		// Token: 0x0400003C RID: 60
		public const short ResultCodeNotAuthorized = 2;

		// Token: 0x0400003D RID: 61
		public const short ResultCodeNetworkFailure = 3;

		// Token: 0x0400003E RID: 62
		public const short ResultCodeOutOfResources = 4;

		// Token: 0x0400003F RID: 63
		public const short ResultCodeUnsupportedOperationCode = 5;
	}
}

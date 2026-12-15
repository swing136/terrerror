using System;

// Token: 0x0200000F RID: 15
public struct PlatformUser
{
	// Token: 0x0600004C RID: 76 RVA: 0x00002EEC File Offset: 0x000010EC
	public PlatformUser(string id, PlatformUser.Platform platform, string platformName, bool host)
	{
		this.PlayerId = id;
		this.PlatformId = platform;
		this.PlatformName = platformName;
		this.IsHost = host;
	}

	// Token: 0x04000018 RID: 24
	public string PlayerId;

	// Token: 0x04000019 RID: 25
	public string PlatformName;

	// Token: 0x0400001A RID: 26
	public PlatformUser.Platform PlatformId;

	// Token: 0x0400001B RID: 27
	public bool IsHost;

	// Token: 0x02000010 RID: 16
	public enum Platform
	{
		// Token: 0x0400001D RID: 29
		None,
		// Token: 0x0400001E RID: 30
		Stadia,
		// Token: 0x0400001F RID: 31
		XBOX,
		// Token: 0x04000020 RID: 32
		PSN,
		// Token: 0x04000021 RID: 33
		Editor,
		// Token: 0x04000022 RID: 34
		Nintendo,
		// Token: 0x04000023 RID: 35
		Steam,
		// Token: 0x04000024 RID: 36
		GameCenter,
		// Token: 0x04000025 RID: 37
		Google,
		// Token: 0x04000026 RID: 38
		Unknown_PC,
		// Token: 0x04000027 RID: 39
		Unknown_Mobile,
		// Token: 0x04000028 RID: 40
		Unknown_Console,
		// Token: 0x04000029 RID: 41
		Count
	}
}

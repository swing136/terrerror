using System;

namespace Terraria.Utilities
{
	// Token: 0x0200020E RID: 526
	public static class PlatformUtilities
	{
		// Token: 0x06001EF3 RID: 7923 RVA: 0x0052DA7E File Offset: 0x0052BC7E
		public static void SavePng(string path, int width, int height, byte[] data)
		{
			throw new NotSupportedException("Use Bitmap to save png images on windows");
		}
	}
}

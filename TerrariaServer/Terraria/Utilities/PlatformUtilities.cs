using System;

namespace Terraria.Utilities
{
	// Token: 0x020001B3 RID: 435
	public static class PlatformUtilities
	{
		// Token: 0x06001AC5 RID: 6853 RVA: 0x004F9954 File Offset: 0x004F7B54
		public static void SavePng(string path, int width, int height, byte[] data)
		{
			throw new NotSupportedException("Use Bitmap to save png images on windows");
		}
	}
}

using System;

namespace Terraria.Utilities.FileBrowser
{
	// Token: 0x02000221 RID: 545
	public class FileBrowser
	{
		// Token: 0x06001F6A RID: 8042 RVA: 0x0052F8E4 File Offset: 0x0052DAE4
		public static string OpenFilePanel(string title, string extension)
		{
			ExtensionFilter[] array;
			if (!string.IsNullOrEmpty(extension))
			{
				(array = new ExtensionFilter[1])[0] = new ExtensionFilter("", new string[]
				{
					extension
				});
			}
			else
			{
				array = null;
			}
			ExtensionFilter[] extensions = array;
			return FileBrowser.OpenFilePanel(title, extensions);
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x0052F925 File Offset: 0x0052DB25
		public static string OpenFilePanel(string title, ExtensionFilter[] extensions)
		{
			return FileBrowser._platformWrapper.OpenFilePanel(title, extensions);
		}

		// Token: 0x0400198A RID: 6538
		private static IFileBrowser _platformWrapper = new NativeFileDialog();
	}
}

using System;

namespace Terraria.Utilities.FileBrowser
{
	// Token: 0x020001C1 RID: 449
	public class FileBrowser
	{
		// Token: 0x06001B1F RID: 6943 RVA: 0x004FB1DC File Offset: 0x004F93DC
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

		// Token: 0x06001B20 RID: 6944 RVA: 0x004FB21D File Offset: 0x004F941D
		public static string OpenFilePanel(string title, ExtensionFilter[] extensions)
		{
			return FileBrowser._platformWrapper.OpenFilePanel(title, extensions);
		}

		// Token: 0x040016AE RID: 5806
		private static IFileBrowser _platformWrapper = new NativeFileDialog();
	}
}

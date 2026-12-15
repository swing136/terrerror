using System;
using System.Linq;

namespace Terraria.Utilities.FileBrowser
{
	// Token: 0x020001BD RID: 445
	public class NativeFileDialog : IFileBrowser
	{
		// Token: 0x06001B17 RID: 6935 RVA: 0x004FB158 File Offset: 0x004F9358
		public string OpenFilePanel(string title, ExtensionFilter[] extensions)
		{
			string[] value = extensions.SelectMany((ExtensionFilter x) => x.Extensions).ToArray<string>();
			string result;
			if (nativefiledialog.NFD_OpenDialog(string.Join(",", value), null, out result) == nativefiledialog.nfdresult_t.NFD_OKAY)
			{
				return result;
			}
			return null;
		}
	}
}

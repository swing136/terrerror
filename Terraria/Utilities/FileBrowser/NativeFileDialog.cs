using System;
using System.Linq;

namespace Terraria.Utilities.FileBrowser
{
	// Token: 0x0200021D RID: 541
	public class NativeFileDialog : IFileBrowser
	{
		// Token: 0x06001F62 RID: 8034 RVA: 0x0052F860 File Offset: 0x0052DA60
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

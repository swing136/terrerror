using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ReLogic.Content;
using Terraria.Utilities;

namespace Terraria.UI
{
	// Token: 0x020001E0 RID: 480
	public class FancyErrorPrinter
	{
		// Token: 0x06001C40 RID: 7232 RVA: 0x0050E52C File Offset: 0x0050C72C
		public static void ShowFailedToLoadAssetError(Exception exception, string filePath)
		{
			bool flag = false;
			if (exception is UnauthorizedAccessException)
			{
				flag = true;
			}
			if (exception is FileNotFoundException)
			{
				flag = true;
			}
			if (exception is DirectoryNotFoundException)
			{
				flag = true;
			}
			if (exception is AssetLoadException)
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Failed to load asset: \"" + filePath.Replace("/", "\\") + "\"!");
			List<string> list = new List<string>();
			list.Add("Try verifying integrity of game files via Steam, the asset may be missing.");
			list.Add("If you are using an Anti-virus, please make sure it does not block Terraria in any way.");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("Suggestions:");
			FancyErrorPrinter.AppendSuggestions(stringBuilder, list);
			stringBuilder.AppendLine();
			FancyErrorPrinter.IncludeOriginalMessage(stringBuilder, exception);
			FancyErrorPrinter.ShowTheBox(stringBuilder.ToString());
			Console.WriteLine(stringBuilder.ToString());
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x0050E5EC File Offset: 0x0050C7EC
		public static void ShowFileSavingFailError(Exception exception, string filePath)
		{
			bool flag = false;
			if (exception is UnauthorizedAccessException)
			{
				flag = true;
			}
			if (exception is FileNotFoundException)
			{
				flag = true;
			}
			if (exception is DirectoryNotFoundException)
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Failed to create the file: \"" + filePath.Replace("/", "\\") + "\"!");
			List<string> list = new List<string>();
			list.Add("If you are using an Anti-virus, please make sure it does not block Terraria in any way.");
			list.Add("Try making sure your `Documents/My Games/Terraria` folder is not set to 'read-only'.");
			list.Add("Try verifying integrity of game files via Steam.");
			if (filePath.ToLower().Contains("onedrive"))
			{
				list.Add("Try updating OneDrive.");
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("Suggestions:");
			FancyErrorPrinter.AppendSuggestions(stringBuilder, list);
			stringBuilder.AppendLine();
			FancyErrorPrinter.IncludeOriginalMessage(stringBuilder, exception);
			FancyErrorPrinter.ShowTheBox(stringBuilder.ToString());
			Console.WriteLine(stringBuilder.ToString());
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x0050E6CC File Offset: 0x0050C8CC
		public static void ShowDirectoryCreationFailError(Exception exception, string folderPath)
		{
			bool flag = false;
			if (exception is UnauthorizedAccessException)
			{
				flag = true;
			}
			if (exception is FileNotFoundException)
			{
				flag = true;
			}
			if (exception is DirectoryNotFoundException)
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Failed to create the folder: \"" + folderPath.Replace("/", "\\") + "\"!");
			List<string> list = new List<string>();
			list.Add("If you are using an Anti-virus, please make sure it does not block Terraria in any way.");
			list.Add("Try making sure your `Documents/My Games/Terraria` folder is not set to 'read-only'.");
			list.Add("Try verifying integrity of game files via Steam.");
			if (folderPath.ToLower().Contains("onedrive"))
			{
				list.Add("Try updating OneDrive.");
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("Suggestions:");
			FancyErrorPrinter.AppendSuggestions(stringBuilder, list);
			stringBuilder.AppendLine();
			FancyErrorPrinter.IncludeOriginalMessage(stringBuilder, exception);
			FancyErrorPrinter.ShowTheBox(stringBuilder.ToString());
			Console.WriteLine(exception);
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x0050E7A4 File Offset: 0x0050C9A4
		private static void IncludeOriginalMessage(StringBuilder text, Exception exception)
		{
			text.AppendLine("The original Error below");
			text.Append(exception);
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x0050E7BC File Offset: 0x0050C9BC
		private static void AppendSuggestions(StringBuilder text, List<string> suggestions)
		{
			for (int i = 0; i < suggestions.Count; i++)
			{
				string str = suggestions[i];
				text.AppendLine((i + 1).ToString() + ". " + str);
			}
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x0050E7FF File Offset: 0x0050C9FF
		private static void ShowTheBox(string preparedMessage)
		{
			if (!Main.dedServ)
			{
				MessageBox.Show(preparedMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}

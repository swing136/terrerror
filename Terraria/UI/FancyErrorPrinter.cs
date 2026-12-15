using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ReLogic.Content;
using Terraria.Utilities;

namespace Terraria.UI
{
	// Token: 0x02000231 RID: 561
	public class FancyErrorPrinter
	{
		// Token: 0x06001FCB RID: 8139 RVA: 0x00532E84 File Offset: 0x00531084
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

		// Token: 0x06001FCC RID: 8140 RVA: 0x00532F44 File Offset: 0x00531144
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

		// Token: 0x06001FCD RID: 8141 RVA: 0x00533024 File Offset: 0x00531224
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

		// Token: 0x06001FCE RID: 8142 RVA: 0x005330FC File Offset: 0x005312FC
		private static void IncludeOriginalMessage(StringBuilder text, Exception exception)
		{
			text.AppendLine("The original Error below");
			text.Append(exception);
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x00533114 File Offset: 0x00531314
		private static void AppendSuggestions(StringBuilder text, List<string> suggestions)
		{
			for (int i = 0; i < suggestions.Count; i++)
			{
				string str = suggestions[i];
				text.AppendLine((i + 1).ToString() + ". " + str);
			}
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x00533157 File Offset: 0x00531357
		private static void ShowTheBox(string preparedMessage)
		{
			if (!Main.dedServ)
			{
				MessageBox.Show(preparedMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}

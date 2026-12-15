using System;
using System.Diagnostics;

namespace ReLogic.OS
{
	// Token: 0x0200002F RID: 47
	internal class OsxPlatform : FnaPlatform
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x00004B0A File Offset: 0x00002D0A
		public OsxPlatform() : base(PlatformType.OSX)
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00004B14 File Offset: 0x00002D14
		protected override string GetClipboard()
		{
			string result;
			try
			{
				string text;
				using (Process process = new Process())
				{
					process.StartInfo = new ProcessStartInfo("pbpaste", "-pboard general")
					{
						UseShellExecute = false,
						RedirectStandardOutput = true
					};
					process.Start();
					text = process.StandardOutput.ReadToEnd();
					process.WaitForExit();
				}
				result = text;
			}
			catch (Exception)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00004B9C File Offset: 0x00002D9C
		protected override void SetClipboard(string text)
		{
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo = new ProcessStartInfo("pbcopy", "-pboard general -Prefer txt")
					{
						UseShellExecute = false,
						RedirectStandardOutput = false,
						RedirectStandardInput = true
					};
					process.Start();
					process.StandardInput.Write(text);
					process.StandardInput.Close();
					process.WaitForExit();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00004C2C File Offset: 0x00002E2C
		public override string GetStoragePath()
		{
			string environmentVariable = Environment.GetEnvironmentVariable("HOME");
			if (string.IsNullOrEmpty(environmentVariable))
			{
				return ".";
			}
			return environmentVariable + "/Library/Application Support";
		}
	}
}

using System;
using System.Diagnostics;

namespace ReLogic.OS
{
	// Token: 0x0200002D RID: 45
	internal class LinuxPlatform : FnaPlatform
	{
		// Token: 0x060000EF RID: 239 RVA: 0x00004912 File Offset: 0x00002B12
		public LinuxPlatform() : base(PlatformType.Linux)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000491C File Offset: 0x00002B1C
		protected override string GetClipboard()
		{
			string result;
			try
			{
				string text;
				using (Process process = new Process())
				{
					process.StartInfo = new ProcessStartInfo("xsel", "-o")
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

		// Token: 0x060000F1 RID: 241 RVA: 0x000049A4 File Offset: 0x00002BA4
		private void ClearClipboard()
		{
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo = new ProcessStartInfo("xsel", "-c")
					{
						UseShellExecute = false,
						RedirectStandardOutput = false,
						RedirectStandardInput = true
					};
					process.Start();
					process.WaitForExit();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00004A20 File Offset: 0x00002C20
		protected override void SetClipboard(string text)
		{
			if (text == "")
			{
				this.ClearClipboard();
				return;
			}
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo = new ProcessStartInfo("xsel", "-i")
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

		// Token: 0x060000F3 RID: 243 RVA: 0x00004AC4 File Offset: 0x00002CC4
		public override string GetStoragePath()
		{
			string text = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
			if (string.IsNullOrEmpty(text))
			{
				text = Environment.GetEnvironmentVariable("HOME");
				if (string.IsNullOrEmpty(text))
				{
					return ".";
				}
				text += "/.local/share";
			}
			return text;
		}
	}
}

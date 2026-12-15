using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using Terraria.Utilities;

namespace Terraria.Testing
{
	// Token: 0x02000266 RID: 614
	public static class GitStatus
	{
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001F7F RID: 8063 RVA: 0x00524E98 File Offset: 0x00523098
		public static string GitSHA
		{
			get
			{
				GitStatus.Init();
				return GitStatus._gitSHA;
			}
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x00524EA4 File Offset: 0x005230A4
		private static void Init()
		{
			if (GitStatus._init)
			{
				return;
			}
			GitStatus._init = true;
			if (!GitStatus.HasGitFolder())
			{
				return;
			}
			try
			{
				GitStatus._gitSHA = GitStatus.GitRevParse();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "git command failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x00524EFC File Offset: 0x005230FC
		private static string GitRevParse()
		{
			string result;
			using (Process process = new Process())
			{
				process.StartInfo = new ProcessStartInfo("git", "rev-parse HEAD")
				{
					UseShellExecute = false,
					RedirectStandardOutput = true,
					CreateNoWindow = true
				};
				process.Start();
				string text = process.StandardOutput.ReadToEnd().Trim();
				if (!Regex.IsMatch(text, "^[0-9a-f]+$"))
				{
					throw new Exception(text);
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x00524F84 File Offset: 0x00523184
		private static bool HasGitFolder()
		{
			try
			{
				string directoryName = Path.GetDirectoryName(Path.GetFullPath("."));
				while (!Directory.Exists(Path.Combine(directoryName, ".git")))
				{
					if ((directoryName = Path.GetDirectoryName(directoryName)) == null)
					{
						return false;
					}
				}
				return true;
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x04001AD8 RID: 6872
		private static string _gitSHA = "";

		// Token: 0x04001AD9 RID: 6873
		private static bool _init = true;
	}
}

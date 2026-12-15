using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using Terraria.Utilities;

namespace Terraria.Testing
{
	// Token: 0x020002C9 RID: 713
	public static class GitStatus
	{
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x0600240B RID: 9227 RVA: 0x0054E988 File Offset: 0x0054CB88
		public static string GitSHA
		{
			get
			{
				GitStatus.Init();
				return GitStatus._gitSHA;
			}
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x0054E994 File Offset: 0x0054CB94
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

		// Token: 0x0600240D RID: 9229 RVA: 0x0054E9EC File Offset: 0x0054CBEC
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

		// Token: 0x0600240E RID: 9230 RVA: 0x0054EA74 File Offset: 0x0054CC74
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

		// Token: 0x04001DD8 RID: 7640
		private static string _gitSHA = "";

		// Token: 0x04001DD9 RID: 7641
		private static bool _init = true;
	}
}

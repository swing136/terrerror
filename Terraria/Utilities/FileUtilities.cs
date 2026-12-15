using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using ReLogic.OS;
using Terraria.Social;

namespace Terraria.Utilities
{
	// Token: 0x0200021B RID: 539
	public static class FileUtilities
	{
		// Token: 0x06001F48 RID: 8008 RVA: 0x0052F32A File Offset: 0x0052D52A
		public static bool Exists(string path, bool cloud)
		{
			if (cloud && SocialAPI.Cloud != null)
			{
				return SocialAPI.Cloud.HasFile(path);
			}
			return File.Exists(path);
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x0052F348 File Offset: 0x0052D548
		public static void Delete(string path, bool cloud, bool forceDeleteFile = false)
		{
			if (cloud && SocialAPI.Cloud != null)
			{
				SocialAPI.Cloud.Delete(path);
				return;
			}
			if (forceDeleteFile)
			{
				File.Delete(path);
				return;
			}
			Platform.Get<IPathService>().MoveToRecycleBin(path);
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x0052F376 File Offset: 0x0052D576
		public static string GetFullPath(string path, bool cloud)
		{
			if (!cloud)
			{
				return Path.GetFullPath(path);
			}
			return path;
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x0052F384 File Offset: 0x0052D584
		public static void Copy(string source, string destination, bool cloud)
		{
			if (!cloud)
			{
				try
				{
					File.Copy(source, destination, true);
				}
				catch (IOException ex)
				{
					if (ex.GetType() != typeof(IOException))
					{
						throw;
					}
					using (FileStream fileStream = File.OpenRead(source))
					{
						using (FileStream fileStream2 = File.Create(destination))
						{
							fileStream.CopyTo(fileStream2);
						}
					}
				}
				return;
			}
			if (SocialAPI.Cloud == null)
			{
				return;
			}
			SocialAPI.Cloud.Write(destination, SocialAPI.Cloud.Read(source));
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x0052F430 File Offset: 0x0052D630
		public static void Move(string source, string destination, bool cloud)
		{
			if (!cloud)
			{
				try
				{
					if (File.Exists(destination))
					{
						File.Delete(destination);
					}
					File.Move(source, destination);
					return;
				}
				catch (IOException)
				{
				}
			}
			FileUtilities.Copy(source, destination, cloud);
			FileUtilities.Delete(source, cloud, true);
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x0052F47C File Offset: 0x0052D67C
		public static int GetFileSize(string path, bool cloud)
		{
			if (cloud && SocialAPI.Cloud != null)
			{
				return SocialAPI.Cloud.GetFileSize(path);
			}
			return (int)new FileInfo(path).Length;
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x0052F4A0 File Offset: 0x0052D6A0
		public static void Read(string path, byte[] buffer, int length, bool cloud)
		{
			if (cloud && SocialAPI.Cloud != null)
			{
				SocialAPI.Cloud.Read(path, buffer, length);
				return;
			}
			using (FileStream fileStream = File.OpenRead(path))
			{
				fileStream.Read(buffer, 0, length);
			}
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x0052F4F4 File Offset: 0x0052D6F4
		public static byte[] ReadAllBytes(string path, bool cloud)
		{
			if (cloud && SocialAPI.Cloud != null)
			{
				return SocialAPI.Cloud.Read(path);
			}
			return File.ReadAllBytes(path);
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x0052F512 File Offset: 0x0052D712
		public static bool WriteAllBytes(string path, byte[] data, bool cloud)
		{
			return FileUtilities.Write(path, data, data.Length, cloud);
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x0052F520 File Offset: 0x0052D720
		public static bool Write(string path, byte[] data, int length, bool cloud)
		{
			if (cloud)
			{
				return SocialAPI.Cloud != null && SocialAPI.Cloud.Write(path, data, length);
			}
			string parentFolderPath = FileUtilities.GetParentFolderPath(path, true);
			if (parentFolderPath != "")
			{
				Utils.TryCreatingDirectory(parentFolderPath);
			}
			FileUtilities.RemoveReadOnlyAttribute(path);
			using (FileStream fileStream = File.Open(path, FileMode.Create))
			{
				FileStream fileStream2 = fileStream;
				fileStream2.Write(data, 0, length);
				fileStream2.Flush(true);
			}
			return true;
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x0052F5A0 File Offset: 0x0052D7A0
		public static void RemoveReadOnlyAttribute(string path)
		{
			if (!File.Exists(path))
			{
				return;
			}
			try
			{
				FileAttributes fileAttributes = File.GetAttributes(path);
				if ((fileAttributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
				{
					fileAttributes &= ~FileAttributes.ReadOnly;
					File.SetAttributes(path, fileAttributes);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x0052F5E8 File Offset: 0x0052D7E8
		public static bool MoveToCloud(string localPath, string cloudPath)
		{
			if (SocialAPI.Cloud == null)
			{
				return false;
			}
			bool flag = FileUtilities.WriteAllBytes(cloudPath, FileUtilities.ReadAllBytes(localPath, false), true);
			if (flag)
			{
				FileUtilities.Delete(localPath, false, false);
			}
			return flag;
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x0052F60C File Offset: 0x0052D80C
		public static bool MoveToLocal(string cloudPath, string localPath)
		{
			if (SocialAPI.Cloud == null)
			{
				return false;
			}
			if (FileUtilities.WriteAllBytes(localPath, FileUtilities.ReadAllBytes(cloudPath, true), false))
			{
				FileUtilities.Delete(cloudPath, true, false);
			}
			return true;
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x0052F630 File Offset: 0x0052D830
		public static bool CopyToLocal(string cloudPath, string localPath)
		{
			if (SocialAPI.Cloud == null)
			{
				return false;
			}
			FileUtilities.WriteAllBytes(localPath, FileUtilities.ReadAllBytes(cloudPath, true), false);
			return true;
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x0052F64C File Offset: 0x0052D84C
		public static string GetFileName(string path, bool includeExtension = true)
		{
			Match match = FileUtilities.FileNameRegex.Match(path);
			if (match == null || match.Groups["fileName"] == null)
			{
				return "";
			}
			includeExtension &= (match.Groups["extension"] != null);
			return match.Groups["fileName"].Value + (includeExtension ? match.Groups["extension"].Value : "");
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x0052F6D0 File Offset: 0x0052D8D0
		public static string GetParentFolderPath(string path, bool includeExtension = true)
		{
			Match match = FileUtilities.FileNameRegex.Match(path);
			if (match == null || match.Groups["path"] == null)
			{
				return "";
			}
			return match.Groups["path"].Value;
		}

		// Token: 0x06001F58 RID: 8024 RVA: 0x0052F71C File Offset: 0x0052D91C
		public static void CopyFolder(string sourcePath, string destinationPath)
		{
			Directory.CreateDirectory(destinationPath);
			string[] array = Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories);
			for (int i = 0; i < array.Length; i++)
			{
				Directory.CreateDirectory(array[i].Replace(sourcePath, destinationPath));
			}
			foreach (string text in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
			{
				File.Copy(text, text.Replace(sourcePath, destinationPath), true);
			}
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x0052F788 File Offset: 0x0052D988
		public static void ProtectedInvoke(Action action)
		{
			bool isBackground = Thread.CurrentThread.IsBackground;
			try
			{
				Thread.CurrentThread.IsBackground = false;
				action();
			}
			finally
			{
				Thread.CurrentThread.IsBackground = isBackground;
			}
		}

		// Token: 0x04001983 RID: 6531
		private static Regex FileNameRegex = new Regex("^(?<path>.*[\\\\\\/])?(?:$|(?<fileName>.+?)(?:(?<extension>\\.[^.]*$)|$))", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}

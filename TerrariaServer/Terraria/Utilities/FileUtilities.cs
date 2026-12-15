using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using ReLogic.OS;
using Terraria.Social;

namespace Terraria.Utilities
{
	// Token: 0x020001A1 RID: 417
	public static class FileUtilities
	{
		// Token: 0x06001A77 RID: 6775 RVA: 0x004F8B9E File Offset: 0x004F6D9E
		public static bool Exists(string path, bool cloud)
		{
			if (cloud && SocialAPI.Cloud != null)
			{
				return SocialAPI.Cloud.HasFile(path);
			}
			return File.Exists(path);
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x004F8BBC File Offset: 0x004F6DBC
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

		// Token: 0x06001A79 RID: 6777 RVA: 0x004F8BEA File Offset: 0x004F6DEA
		public static string GetFullPath(string path, bool cloud)
		{
			if (!cloud)
			{
				return Path.GetFullPath(path);
			}
			return path;
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x004F8BF8 File Offset: 0x004F6DF8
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

		// Token: 0x06001A7B RID: 6779 RVA: 0x004F8CA4 File Offset: 0x004F6EA4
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

		// Token: 0x06001A7C RID: 6780 RVA: 0x004F8CF0 File Offset: 0x004F6EF0
		public static int GetFileSize(string path, bool cloud)
		{
			if (cloud && SocialAPI.Cloud != null)
			{
				return SocialAPI.Cloud.GetFileSize(path);
			}
			return (int)new FileInfo(path).Length;
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x004F8D14 File Offset: 0x004F6F14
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

		// Token: 0x06001A7E RID: 6782 RVA: 0x004F8D68 File Offset: 0x004F6F68
		public static byte[] ReadAllBytes(string path, bool cloud)
		{
			if (cloud && SocialAPI.Cloud != null)
			{
				return SocialAPI.Cloud.Read(path);
			}
			return File.ReadAllBytes(path);
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x004F8D86 File Offset: 0x004F6F86
		public static bool WriteAllBytes(string path, byte[] data, bool cloud)
		{
			return FileUtilities.Write(path, data, data.Length, cloud);
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x004F8D94 File Offset: 0x004F6F94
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

		// Token: 0x06001A81 RID: 6785 RVA: 0x004F8E14 File Offset: 0x004F7014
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

		// Token: 0x06001A82 RID: 6786 RVA: 0x004F8E5C File Offset: 0x004F705C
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

		// Token: 0x06001A83 RID: 6787 RVA: 0x004F8E80 File Offset: 0x004F7080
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

		// Token: 0x06001A84 RID: 6788 RVA: 0x004F8EA4 File Offset: 0x004F70A4
		public static bool CopyToLocal(string cloudPath, string localPath)
		{
			if (SocialAPI.Cloud == null)
			{
				return false;
			}
			FileUtilities.WriteAllBytes(localPath, FileUtilities.ReadAllBytes(cloudPath, true), false);
			return true;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x004F8EC0 File Offset: 0x004F70C0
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

		// Token: 0x06001A86 RID: 6790 RVA: 0x004F8F44 File Offset: 0x004F7144
		public static string GetParentFolderPath(string path, bool includeExtension = true)
		{
			Match match = FileUtilities.FileNameRegex.Match(path);
			if (match == null || match.Groups["path"] == null)
			{
				return "";
			}
			return match.Groups["path"].Value;
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x004F8F90 File Offset: 0x004F7190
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

		// Token: 0x06001A88 RID: 6792 RVA: 0x004F8FFC File Offset: 0x004F71FC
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

		// Token: 0x04001653 RID: 5715
		private static Regex FileNameRegex = new Regex("^(?<path>.*[\\\\\\/])?(?:$|(?<fileName>.+?)(?:(?<extension>\\.[^.]*$)|$))", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}

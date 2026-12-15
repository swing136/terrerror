using System;
using System.Collections.Generic;
using System.IO;
using Steamworks;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x02000347 RID: 839
	public class CloudSocialModule : CloudSocialModule
	{
		// Token: 0x0600276D RID: 10093 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Initialize()
		{
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Shutdown()
		{
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x00559D88 File Offset: 0x00557F88
		public override IEnumerable<string> GetFiles()
		{
			object obj = this.ioLock;
			IEnumerable<string> result;
			lock (obj)
			{
				int fileCount = SteamRemoteStorage.GetFileCount();
				List<string> list = new List<string>(fileCount);
				for (int i = 0; i < fileCount; i++)
				{
					int num;
					list.Add(SteamRemoteStorage.GetFileNameAndSize(i, ref num));
				}
				result = list;
			}
			return result;
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x00559DF4 File Offset: 0x00557FF4
		public override bool Write(string path, byte[] data, int length)
		{
			object obj = this.ioLock;
			bool result;
			lock (obj)
			{
				UGCFileWriteStreamHandle_t ugcfileWriteStreamHandle_t = SteamRemoteStorage.FileWriteStreamOpen(path);
				bool flag2 = false;
				uint num = 0U;
				while ((ulong)num < (ulong)((long)length))
				{
					int num2 = (int)Math.Min(1024L, (long)length - (long)((ulong)num));
					Array.Copy(data, (long)((ulong)num), this.writeBuffer, 0L, (long)num2);
					if (!SteamRemoteStorage.FileWriteStreamWriteChunk(ugcfileWriteStreamHandle_t, this.writeBuffer, num2))
					{
						flag2 = true;
						break;
					}
					num += 1024U;
				}
				if (flag2)
				{
					SteamRemoteStorage.FileWriteStreamCancel(ugcfileWriteStreamHandle_t);
					result = false;
				}
				else
				{
					result = SteamRemoteStorage.FileWriteStreamClose(ugcfileWriteStreamHandle_t);
				}
			}
			return result;
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x00559EA4 File Offset: 0x005580A4
		public override int GetFileSize(string path)
		{
			object obj = this.ioLock;
			int fileSize;
			lock (obj)
			{
				fileSize = SteamRemoteStorage.GetFileSize(path);
			}
			return fileSize;
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x00559EE8 File Offset: 0x005580E8
		public override void Read(string path, byte[] buffer, int size)
		{
			object obj = this.ioLock;
			lock (obj)
			{
				SteamRemoteStorage.FileRead(path, buffer, size);
			}
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x00559F2C File Offset: 0x0055812C
		public override Stream OpenRead(string path)
		{
			return new SteamFileReadStream(path);
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x00559F34 File Offset: 0x00558134
		public override bool HasFile(string path)
		{
			object obj = this.ioLock;
			bool result;
			lock (obj)
			{
				result = SteamRemoteStorage.FileExists(path);
			}
			return result;
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x00559F78 File Offset: 0x00558178
		public override bool Delete(string path)
		{
			object obj = this.ioLock;
			bool result;
			lock (obj)
			{
				result = SteamRemoteStorage.FileDelete(path);
			}
			return result;
		}

		// Token: 0x06002776 RID: 10102 RVA: 0x00559FBC File Offset: 0x005581BC
		public override bool Forget(string path)
		{
			object obj = this.ioLock;
			bool result;
			lock (obj)
			{
				result = SteamRemoteStorage.FileForget(path);
			}
			return result;
		}

		// Token: 0x04001FA7 RID: 8103
		private const uint WRITE_CHUNK_SIZE = 1024U;

		// Token: 0x04001FA8 RID: 8104
		private object ioLock = new object();

		// Token: 0x04001FA9 RID: 8105
		private byte[] writeBuffer = new byte[1024];
	}
}

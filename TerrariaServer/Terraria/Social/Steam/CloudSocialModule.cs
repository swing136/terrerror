using System;
using System.Collections.Generic;
using System.IO;
using Steamworks;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x020002F2 RID: 754
	public class CloudSocialModule : CloudSocialModule
	{
		// Token: 0x060023AA RID: 9130 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Initialize()
		{
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Shutdown()
		{
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x00532458 File Offset: 0x00530658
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

		// Token: 0x060023AD RID: 9133 RVA: 0x005324C4 File Offset: 0x005306C4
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

		// Token: 0x060023AE RID: 9134 RVA: 0x00532574 File Offset: 0x00530774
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

		// Token: 0x060023AF RID: 9135 RVA: 0x005325B8 File Offset: 0x005307B8
		public override void Read(string path, byte[] buffer, int size)
		{
			object obj = this.ioLock;
			lock (obj)
			{
				SteamRemoteStorage.FileRead(path, buffer, size);
			}
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x005325FC File Offset: 0x005307FC
		public override Stream OpenRead(string path)
		{
			return new SteamFileReadStream(path);
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x00532604 File Offset: 0x00530804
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

		// Token: 0x060023B2 RID: 9138 RVA: 0x00532648 File Offset: 0x00530848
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

		// Token: 0x060023B3 RID: 9139 RVA: 0x0053268C File Offset: 0x0053088C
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

		// Token: 0x04001D2E RID: 7470
		private const uint WRITE_CHUNK_SIZE = 1024U;

		// Token: 0x04001D2F RID: 7471
		private object ioLock = new object();

		// Token: 0x04001D30 RID: 7472
		private byte[] writeBuffer = new byte[1024];
	}
}

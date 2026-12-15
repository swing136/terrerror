using System;
using System.Collections.Generic;
using System.IO;
using rail;
using Terraria.Social.Base;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002BF RID: 703
	public class CloudSocialModule : CloudSocialModule
	{
		// Token: 0x0600223C RID: 8764 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Initialize()
		{
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Shutdown()
		{
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x0052D864 File Offset: 0x0052BA64
		public override IEnumerable<string> GetFiles()
		{
			object obj = this.ioLock;
			IEnumerable<string> result;
			lock (obj)
			{
				uint fileCount = rail_api.RailFactory().RailStorageHelper().GetFileCount();
				List<string> list = new List<string>((int)fileCount);
				ulong num = 0UL;
				for (uint num2 = 0U; num2 < fileCount; num2 += 1U)
				{
					string item;
					rail_api.RailFactory().RailStorageHelper().GetFileNameAndSize(num2, ref item, ref num);
					list.Add(item);
				}
				result = list;
			}
			return result;
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x0052D8EC File Offset: 0x0052BAEC
		public override bool Write(string path, byte[] data, int length)
		{
			object obj = this.ioLock;
			bool result;
			lock (obj)
			{
				bool flag2 = true;
				IRailFile railFile;
				if (rail_api.RailFactory().RailStorageHelper().IsFileExist(path))
				{
					railFile = rail_api.RailFactory().RailStorageHelper().OpenFile(path);
				}
				else
				{
					railFile = rail_api.RailFactory().RailStorageHelper().CreateFile(path);
				}
				if (railFile != null)
				{
					railFile.Write(data, (uint)length);
					railFile.Close();
				}
				else
				{
					flag2 = false;
				}
				result = flag2;
			}
			return result;
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x0052D97C File Offset: 0x0052BB7C
		public override int GetFileSize(string path)
		{
			object obj = this.ioLock;
			int result;
			lock (obj)
			{
				IRailFile railFile = rail_api.RailFactory().RailStorageHelper().OpenFile(path);
				if (railFile != null)
				{
					int size = (int)railFile.GetSize();
					railFile.Close();
					result = size;
				}
				else
				{
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x0052D9E4 File Offset: 0x0052BBE4
		public override void Read(string path, byte[] buffer, int size)
		{
			object obj = this.ioLock;
			lock (obj)
			{
				IRailFile railFile = rail_api.RailFactory().RailStorageHelper().OpenFile(path);
				if (railFile != null)
				{
					railFile.Read(buffer, (uint)size);
					railFile.Close();
				}
			}
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x0052DA44 File Offset: 0x0052BC44
		public override Stream OpenRead(string file)
		{
			return new MemoryStream(base.Read(file));
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x0052DA54 File Offset: 0x0052BC54
		public override bool HasFile(string path)
		{
			object obj = this.ioLock;
			bool result;
			lock (obj)
			{
				result = rail_api.RailFactory().RailStorageHelper().IsFileExist(path);
			}
			return result;
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x0052DAA0 File Offset: 0x0052BCA0
		public override bool Delete(string path)
		{
			object obj = this.ioLock;
			bool result;
			lock (obj)
			{
				RailResult railResult = rail_api.RailFactory().RailStorageHelper().RemoveFile(path);
				result = (railResult == 0);
			}
			return result;
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x0052DAF4 File Offset: 0x0052BCF4
		public override bool Forget(string path)
		{
			return this.Delete(path);
		}

		// Token: 0x04001C9F RID: 7327
		private object ioLock = new object();
	}
}

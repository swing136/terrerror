using System;
using System.Collections.Generic;
using System.IO;
using rail;
using Terraria.Social.Base;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000311 RID: 785
	public class CloudSocialModule : CloudSocialModule
	{
		// Token: 0x060025DD RID: 9693 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Initialize()
		{
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Shutdown()
		{
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x00554BCC File Offset: 0x00552DCC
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

		// Token: 0x060025E0 RID: 9696 RVA: 0x00554C54 File Offset: 0x00552E54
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

		// Token: 0x060025E1 RID: 9697 RVA: 0x00554CE4 File Offset: 0x00552EE4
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

		// Token: 0x060025E2 RID: 9698 RVA: 0x00554D4C File Offset: 0x00552F4C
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

		// Token: 0x060025E3 RID: 9699 RVA: 0x00554DAC File Offset: 0x00552FAC
		public override Stream OpenRead(string file)
		{
			return new MemoryStream(base.Read(file));
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x00554DBC File Offset: 0x00552FBC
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

		// Token: 0x060025E5 RID: 9701 RVA: 0x00554E08 File Offset: 0x00553008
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

		// Token: 0x060025E6 RID: 9702 RVA: 0x00554E5C File Offset: 0x0055305C
		public override bool Forget(string path)
		{
			return this.Delete(path);
		}

		// Token: 0x04001F0C RID: 7948
		private object ioLock = new object();
	}
}

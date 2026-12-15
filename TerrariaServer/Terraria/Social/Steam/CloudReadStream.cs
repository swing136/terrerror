using System;
using System.IO;
using System.Threading;
using Steamworks;

namespace Terraria.Social.Steam
{
	// Token: 0x02000BAB RID: 2987
	internal class CloudReadStream : Stream
	{
		// Token: 0x0600536D RID: 21357 RVA: 0x006FFFF8 File Offset: 0x006FE1F8
		internal static BufferedStream Create(string file)
		{
			return new BufferedStream(new CloudReadStream
			{
				file = file
			});
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x0600536E RID: 21358 RVA: 0x0012871C File Offset: 0x0012691C
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x0600536F RID: 21359 RVA: 0x0012871C File Offset: 0x0012691C
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06005370 RID: 21360 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06005371 RID: 21361 RVA: 0x001419A0 File Offset: 0x0013FBA0
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06005372 RID: 21362 RVA: 0x001419A0 File Offset: 0x0013FBA0
		// (set) Token: 0x06005373 RID: 21363 RVA: 0x0070000B File Offset: 0x006FE20B
		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				this.position = (int)value;
			}
		}

		// Token: 0x06005374 RID: 21364 RVA: 0x00700018 File Offset: 0x006FE218
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (offset != 0)
			{
				throw new NotImplementedException();
			}
			SteamAPICall_t steamAPICall_t = SteamRemoteStorage.FileReadAsync(this.file, (uint)this.position, (uint)count);
			new CallResult<RemoteStorageFileReadAsyncComplete_t>(null).Set(steamAPICall_t, delegate(RemoteStorageFileReadAsyncComplete_t param, bool bIOFailure)
			{
				SteamRemoteStorage.FileReadAsyncComplete(param.m_hFileReadAsync, buffer, param.m_cubRead);
				offset = (int)param.m_cubRead;
			});
			for (;;)
			{
				SteamAPI.RunCallbacks();
				if (offset != 0)
				{
					break;
				}
				Thread.Sleep(0);
			}
			this.position += offset;
			return offset;
		}

		// Token: 0x06005375 RID: 21365 RVA: 0x007000A0 File Offset: 0x006FE2A0
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (origin == SeekOrigin.Begin)
			{
				this.position = (int)offset;
			}
			else
			{
				if (origin != SeekOrigin.Current)
				{
					throw new NotSupportedException();
				}
				this.position += (int)offset;
			}
			return (long)this.position;
		}

		// Token: 0x06005376 RID: 21366 RVA: 0x001419A0 File Offset: 0x0013FBA0
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005377 RID: 21367 RVA: 0x001419A0 File Offset: 0x0013FBA0
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005378 RID: 21368 RVA: 0x001419A0 File Offset: 0x0013FBA0
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04007EBC RID: 32444
		private string file;

		// Token: 0x04007EBD RID: 32445
		private int position;
	}
}

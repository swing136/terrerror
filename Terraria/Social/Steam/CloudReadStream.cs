using System;
using System.IO;
using System.Threading;
using Steamworks;

namespace Terraria.Social.Steam
{
	// Token: 0x02000BDC RID: 3036
	internal class CloudReadStream : Stream
	{
		// Token: 0x06005382 RID: 21378 RVA: 0x00702034 File Offset: 0x00700234
		internal static BufferedStream Create(string file)
		{
			return new BufferedStream(new CloudReadStream
			{
				file = file
			});
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06005383 RID: 21379 RVA: 0x0003AE5D File Offset: 0x0003905D
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06005384 RID: 21380 RVA: 0x0003AE5D File Offset: 0x0003905D
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06005385 RID: 21381 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06005386 RID: 21382 RVA: 0x00425504 File Offset: 0x00423704
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06005387 RID: 21383 RVA: 0x00425504 File Offset: 0x00423704
		// (set) Token: 0x06005388 RID: 21384 RVA: 0x00702047 File Offset: 0x00700247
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

		// Token: 0x06005389 RID: 21385 RVA: 0x00702054 File Offset: 0x00700254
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

		// Token: 0x0600538A RID: 21386 RVA: 0x007020DC File Offset: 0x007002DC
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

		// Token: 0x0600538B RID: 21387 RVA: 0x00425504 File Offset: 0x00423704
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600538C RID: 21388 RVA: 0x00425504 File Offset: 0x00423704
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600538D RID: 21389 RVA: 0x00425504 File Offset: 0x00423704
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04007F1D RID: 32541
		private string file;

		// Token: 0x04007F1E RID: 32542
		private int position;
	}
}

using System;
using System.IO;
using System.Threading;
using Steamworks;

namespace Terraria.Social.Steam
{
	// Token: 0x02000335 RID: 821
	public class SteamFileReadStream : Stream
	{
		// Token: 0x06002702 RID: 9986 RVA: 0x00558821 File Offset: 0x00556A21
		public SteamFileReadStream(string path)
		{
			this._path = path;
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06002703 RID: 9987 RVA: 0x0003AE5D File Offset: 0x0003905D
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06002704 RID: 9988 RVA: 0x0003AE5D File Offset: 0x0003905D
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06002705 RID: 9989 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06002706 RID: 9990 RVA: 0x0055883C File Offset: 0x00556A3C
		public override long Length
		{
			get
			{
				if (this._length == null)
				{
					this._length = new int?(SteamRemoteStorage.GetFileSize(this._path));
				}
				return (long)this._length.Value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06002707 RID: 9991 RVA: 0x0055886D File Offset: 0x00556A6D
		// (set) Token: 0x06002708 RID: 9992 RVA: 0x00558876 File Offset: 0x00556A76
		public override long Position
		{
			get
			{
				return (long)((ulong)this._position);
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x00558884 File Offset: 0x00556A84
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset != 0)
			{
				throw new NotSupportedException("offset != 0");
			}
			if (count < 0 || count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count == 0)
			{
				return 0;
			}
			if ((ulong)this._position >= (ulong)this.Length)
			{
				return 0;
			}
			SteamAPICall_t steamAPICall_t = SteamRemoteStorage.FileReadAsync(this._path, this._position, (uint)count);
			if (steamAPICall_t == SteamAPICall_t.Invalid)
			{
				throw new IOException("FileReadAsync call invalid");
			}
			Tuple<int, Exception> ret = null;
			this._callback.Set(steamAPICall_t, delegate(RemoteStorageFileReadAsyncComplete_t result, bool bIOFailure)
			{
				try
				{
					if (bIOFailure)
					{
						throw new IOException("Steam IO Failure");
					}
					if (result.m_eResult != 1)
					{
						throw new IOException("Steam IO Failure: " + result.m_eResult);
					}
					if (!SteamRemoteStorage.FileReadAsyncComplete(result.m_hFileReadAsync, buffer, result.m_cubRead))
					{
						throw new IOException("FileReadAsyncComplete failed");
					}
					ret = new Tuple<int, Exception>((int)result.m_cubRead, null);
				}
				catch (Exception item)
				{
					ret = new Tuple<int, Exception>(0, item);
				}
			});
			while (ret == null)
			{
				CoreSocialModule.Pulse();
				Thread.Sleep(0);
			}
			if (ret.Item2 != null)
			{
				throw new IOException("Exception in Read", ret.Item2);
			}
			this._position += (uint)ret.Item1;
			return ret.Item1;
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x00558994 File Offset: 0x00556B94
		public override long Seek(long offset, SeekOrigin origin)
		{
			long num;
			if (origin == SeekOrigin.Begin)
			{
				num = offset;
			}
			else if (origin == SeekOrigin.Current)
			{
				num = (long)((ulong)this._position + (ulong)offset);
			}
			else
			{
				num = this.Length - offset;
			}
			if (num < 0L || num > (long)((ulong)-1))
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			this._position = (uint)num;
			return (long)((ulong)this._position);
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x00425504 File Offset: 0x00423704
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x00425504 File Offset: 0x00423704
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x00425504 File Offset: 0x00423704
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x005589E5 File Offset: 0x00556BE5
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._callback.Dispose();
			}
		}

		// Token: 0x04001F7B RID: 8059
		private readonly string _path;

		// Token: 0x04001F7C RID: 8060
		private int? _length;

		// Token: 0x04001F7D RID: 8061
		private uint _position;

		// Token: 0x04001F7E RID: 8062
		private CallResult<RemoteStorageFileReadAsyncComplete_t> _callback = new CallResult<RemoteStorageFileReadAsyncComplete_t>(null);
	}
}

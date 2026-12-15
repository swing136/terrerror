using System;
using System.IO;
using System.Threading;
using Steamworks;

namespace Terraria.Social.Steam
{
	// Token: 0x020002FF RID: 767
	public class SteamFileReadStream : Stream
	{
		// Token: 0x06002412 RID: 9234 RVA: 0x00533CE2 File Offset: 0x00531EE2
		public SteamFileReadStream(string path)
		{
			this._path = path;
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06002413 RID: 9235 RVA: 0x0012871C File Offset: 0x0012691C
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06002414 RID: 9236 RVA: 0x0012871C File Offset: 0x0012691C
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06002415 RID: 9237 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06002416 RID: 9238 RVA: 0x00533CFD File Offset: 0x00531EFD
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

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06002417 RID: 9239 RVA: 0x00533D2E File Offset: 0x00531F2E
		// (set) Token: 0x06002418 RID: 9240 RVA: 0x00533D37 File Offset: 0x00531F37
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

		// Token: 0x06002419 RID: 9241 RVA: 0x00533D44 File Offset: 0x00531F44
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

		// Token: 0x0600241A RID: 9242 RVA: 0x00533E54 File Offset: 0x00532054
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

		// Token: 0x0600241B RID: 9243 RVA: 0x001419A0 File Offset: 0x0013FBA0
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x001419A0 File Offset: 0x0013FBA0
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x001419A0 File Offset: 0x0013FBA0
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x00533EA5 File Offset: 0x005320A5
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._callback.Dispose();
			}
		}

		// Token: 0x04001D6B RID: 7531
		private readonly string _path;

		// Token: 0x04001D6C RID: 7532
		private int? _length;

		// Token: 0x04001D6D RID: 7533
		private uint _position;

		// Token: 0x04001D6E RID: 7534
		private CallResult<RemoteStorageFileReadAsyncComplete_t> _callback = new CallResult<RemoteStorageFileReadAsyncComplete_t>(null);
	}
}

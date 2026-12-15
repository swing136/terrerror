using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000005 RID: 5
	public sealed class VideoPlayer : IDisposable
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002239 File Offset: 0x00000439
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002248 File Offset: 0x00000448
		public bool IsDisposed
		{
			get
			{
				return this.disposed;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002250 File Offset: 0x00000450
		private void Dispose(bool disposing)
		{
			lock (this.decoderHandleLock)
			{
				if (!this.IsDisposed)
				{
					this.disposed = true;
					this.DestroyDecoder();
					if (this.frameTextures[0] != null)
					{
						this.frameTextures[0].Dispose();
						this.frameTextures[0] = null;
					}
					if (this.frameTextures[1] != null)
					{
						this.frameTextures[1].Dispose();
						this.frameTextures[1] = null;
					}
				}
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022E0 File Offset: 0x000004E0
		public VideoPlayer()
		{
			this.activeVideo = null;
			this.looping = false;
			this.muted = false;
			this.volume = 1f;
			this.position = TimeSpan.Zero;
			this.frameTextures = new Texture2D[2];
			this.currentTextureId = 0;
			Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_Create(ref this.decoderHandle));
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002354 File Offset: 0x00000554
		~VideoPlayer()
		{
			this.Dispose(false);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002384 File Offset: 0x00000584
		private void DestroyDecoder()
		{
			lock (this.decoderHandleLock)
			{
				if (this.IsValidDecoder)
				{
					UnsafeNativeMethods.VideoDecoder_Release(this.decoderHandle);
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000023D4 File Offset: 0x000005D4
		private bool IsValidDecoder
		{
			get
			{
				return this.decoderHandle != uint.MaxValue;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000023E2 File Offset: 0x000005E2
		private void ThrowIfDisposed()
		{
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException(base.GetType().Name, FrameworkResources.ObjectDisposedException);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002404 File Offset: 0x00000604
		private void AllocateTextures(Video video)
		{
			for (int i = 0; i < 2; i++)
			{
				if (this.frameTextures[i] == null || this.frameTextures[i].Width != video.Width || this.frameTextures[i].Height != video.Height)
				{
					if (this.frameTextures[i] != null)
					{
						this.frameTextures[i].Dispose();
					}
					this.frameTextures[i] = new Texture2D(video.GraphicsDevice, video.Width, video.Height, false, SurfaceFormat.Color, true);
				}
			}
			this.currentTextureId = 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002494 File Offset: 0x00000694
		public void Play(Video video)
		{
			lock (this.decoderHandleLock)
			{
				this.ThrowIfDisposed();
				if (video == null)
				{
					throw new ArgumentNullException("video");
				}
				if (this.activeVideo != null && this.activeVideo == video)
				{
					Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_Start(this.decoderHandle));
				}
				else
				{
					this.activeVideo = null;
					this.AllocateTextures(video);
					Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_Play(this.decoderHandle, video.Filename, (uint)video.Filename.Length, (uint)video.Width, (uint)video.Height, this.looping));
					Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_SetMute(this.decoderHandle, this.muted));
					Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_SetVolume(this.decoderHandle, this.volume));
					this.activeVideo = video;
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000257C File Offset: 0x0000077C
		public void Pause()
		{
			lock (this.decoderHandleLock)
			{
				this.ThrowIfDisposed();
				if (this.IsValidDecoder && this.activeVideo != null)
				{
					Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_Pause(this.decoderHandle));
				}
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000025E0 File Offset: 0x000007E0
		public void Resume()
		{
			lock (this.decoderHandleLock)
			{
				this.ThrowIfDisposed();
				if (this.IsValidDecoder && this.activeVideo != null)
				{
					Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_Resume(this.decoderHandle));
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002644 File Offset: 0x00000844
		public void Stop()
		{
			lock (this.decoderHandleLock)
			{
				this.ThrowIfDisposed();
				if (this.IsValidDecoder && this.activeVideo != null)
				{
					Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_Stop(this.decoderHandle));
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000026A8 File Offset: 0x000008A8
		public unsafe Texture2D GetTexture()
		{
			Texture2D result;
			lock (this.decoderHandleLock)
			{
				this.ThrowIfDisposed();
				if (!this.IsValidDecoder || this.activeVideo == null)
				{
					throw new InvalidOperationException();
				}
				IntPtr value = (IntPtr)((void*)this.frameTextures[this.currentTextureId].pComPtr);
				Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_GetTexture(this.decoderHandle, (IntPtr)((void*)this.frameTextures[0].pComPtr), (IntPtr)((void*)this.frameTextures[1].pComPtr), ref value));
				if (value == (IntPtr)((void*)this.frameTextures[0].pComPtr))
				{
					this.currentTextureId = 0;
				}
				else
				{
					this.currentTextureId = 1;
				}
				result = this.frameTextures[this.currentTextureId];
			}
			return result;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002788 File Offset: 0x00000988
		public Video Video
		{
			get
			{
				return this.activeVideo;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002790 File Offset: 0x00000990
		public MediaState State
		{
			get
			{
				MediaState result;
				lock (this.decoderHandleLock)
				{
					this.ThrowIfDisposed();
					MediaState mediaState = MediaState.Stopped;
					if (this.IsValidDecoder)
					{
						Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_GetState(this.decoderHandle, ref mediaState));
					}
					result = mediaState;
				}
				return result;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000027F0 File Offset: 0x000009F0
		// (set) Token: 0x0600001C RID: 28 RVA: 0x000027F8 File Offset: 0x000009F8
		public bool IsLooped
		{
			get
			{
				return this.looping;
			}
			set
			{
				lock (this.decoderHandleLock)
				{
					this.ThrowIfDisposed();
					if (value != this.looping)
					{
						if (this.IsValidDecoder)
						{
							Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_SetLooping(this.decoderHandle, value));
						}
						this.looping = value;
					}
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002864 File Offset: 0x00000A64
		// (set) Token: 0x0600001E RID: 30 RVA: 0x0000286C File Offset: 0x00000A6C
		public bool IsMuted
		{
			get
			{
				return this.muted;
			}
			set
			{
				lock (this.decoderHandleLock)
				{
					this.ThrowIfDisposed();
					if (value != this.muted)
					{
						if (this.IsValidDecoder)
						{
							Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_SetMute(this.decoderHandle, value));
						}
						this.muted = value;
					}
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000028D8 File Offset: 0x00000AD8
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000028E0 File Offset: 0x00000AE0
		public float Volume
		{
			get
			{
				return this.volume;
			}
			set
			{
				lock (this.decoderHandleLock)
				{
					this.ThrowIfDisposed();
					if (value != this.volume)
					{
						if (value < 0f || value > 1f)
						{
							throw new ArgumentOutOfRangeException("value");
						}
						if (this.IsValidDecoder)
						{
							Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_SetVolume(this.decoderHandle, value));
						}
						this.volume = value;
					}
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002964 File Offset: 0x00000B64
		public TimeSpan PlayPosition
		{
			get
			{
				TimeSpan result;
				lock (this.decoderHandleLock)
				{
					this.ThrowIfDisposed();
					if (!this.IsValidDecoder || this.activeVideo == null)
					{
						result = TimeSpan.Zero;
					}
					else
					{
						int num = 0;
						Helpers.ThrowExceptionFromErrorCode(UnsafeNativeMethods.VideoDecoder_GetPlayPosition(this.decoderHandle, ref num));
						result = TimeSpan.FromMilliseconds((double)num);
					}
				}
				return result;
			}
		}

		// Token: 0x0400000C RID: 12
		private bool disposed;

		// Token: 0x0400000D RID: 13
		private Video activeVideo;

		// Token: 0x0400000E RID: 14
		private uint decoderHandle = uint.MaxValue;

		// Token: 0x0400000F RID: 15
		private object decoderHandleLock = new object();

		// Token: 0x04000010 RID: 16
		private bool looping;

		// Token: 0x04000011 RID: 17
		private bool muted;

		// Token: 0x04000012 RID: 18
		private float volume;

		// Token: 0x04000013 RID: 19
		private TimeSpan position;

		// Token: 0x04000014 RID: 20
		private Texture2D[] frameTextures;

		// Token: 0x04000015 RID: 21
		private int currentTextureId;
	}
}

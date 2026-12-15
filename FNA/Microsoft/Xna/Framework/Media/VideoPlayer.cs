using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000058 RID: 88
	public sealed class VideoPlayer : IDisposable
	{
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x0002108C File Offset: 0x0001F28C
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x00021094 File Offset: 0x0001F294
		public bool IsDisposed { get; private set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x0002109D File Offset: 0x0001F29D
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x000210A5 File Offset: 0x0001F2A5
		public bool IsLooped
		{
			get
			{
				return this.backing_islooped;
			}
			set
			{
				this.backing_islooped = value;
				if (this.impl != null)
				{
					this.impl.IsLooped = value;
				}
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x000210C2 File Offset: 0x0001F2C2
		// (set) Token: 0x06000F8E RID: 3982 RVA: 0x000210CA File Offset: 0x0001F2CA
		public bool IsMuted
		{
			get
			{
				return this.backing_ismuted;
			}
			set
			{
				this.backing_ismuted = value;
				if (this.impl != null)
				{
					this.impl.IsMuted = value;
				}
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x000210E7 File Offset: 0x0001F2E7
		public TimeSpan PlayPosition
		{
			get
			{
				if (this.impl == null)
				{
					return TimeSpan.Zero;
				}
				return this.impl.PlayPosition;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00021102 File Offset: 0x0001F302
		public MediaState State
		{
			get
			{
				if (this.impl == null)
				{
					return MediaState.Stopped;
				}
				return this.impl.State;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x00021119 File Offset: 0x0001F319
		public Video Video
		{
			get
			{
				if (this.impl == null)
				{
					return null;
				}
				return this.impl.Video;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x00021130 File Offset: 0x0001F330
		// (set) Token: 0x06000F93 RID: 3987 RVA: 0x00021138 File Offset: 0x0001F338
		public float Volume
		{
			get
			{
				return this.backing_volume;
			}
			set
			{
				if (value > 1f)
				{
					this.backing_volume = 1f;
				}
				else if (value < 0f)
				{
					this.backing_volume = 0f;
				}
				else
				{
					this.backing_volume = value;
				}
				if (this.impl != null)
				{
					this.impl.Volume = this.backing_volume;
				}
			}
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0002118F File Offset: 0x0001F38F
		private void checkDisposed()
		{
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException("VideoPlayer");
			}
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x000211A4 File Offset: 0x0001F3A4
		public VideoPlayer()
		{
			this.IsDisposed = false;
			this.IsLooped = false;
			this.IsMuted = false;
			this.Volume = 1f;
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x000211CC File Offset: 0x0001F3CC
		public void Dispose()
		{
			this.checkDisposed();
			if (this.impl != null)
			{
				this.impl.Dispose();
			}
			this.impl = null;
			this.IsDisposed = true;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000211F5 File Offset: 0x0001F3F5
		public Texture2D GetTexture()
		{
			this.checkDisposed();
			return this.impl.GetTexture();
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x00021208 File Offset: 0x0001F408
		public void Play(Video video)
		{
			this.checkDisposed();
			if (this.impl != null)
			{
				this.impl.Dispose();
				this.impl = null;
			}
			this.impl = VideoPlayer.codecPlayers[video.Codec]();
			this.impl.IsLooped = this.IsLooped;
			this.impl.IsMuted = this.IsMuted;
			this.impl.Volume = this.Volume;
			this.impl.Play(video);
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0002128F File Offset: 0x0001F48F
		public void Stop()
		{
			this.checkDisposed();
			if (this.impl != null)
			{
				this.impl.Stop();
			}
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x000212AA File Offset: 0x0001F4AA
		public void Pause()
		{
			this.checkDisposed();
			if (this.impl != null)
			{
				this.impl.Pause();
			}
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x000212C5 File Offset: 0x0001F4C5
		public void Resume()
		{
			this.checkDisposed();
			if (this.impl != null)
			{
				this.impl.Resume();
			}
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x000212E0 File Offset: 0x0001F4E0
		public void SetAudioTrackEXT(int track)
		{
			if (this.impl != null)
			{
				this.impl.SetAudioTrackEXT(track);
			}
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x000212F6 File Offset: 0x0001F4F6
		public void SetVideoTrackEXT(int track)
		{
			if (this.impl != null)
			{
				this.impl.SetVideoTrackEXT(track);
			}
		}

		// Token: 0x0400062A RID: 1578
		private bool backing_islooped;

		// Token: 0x0400062B RID: 1579
		private bool backing_ismuted;

		// Token: 0x0400062C RID: 1580
		private float backing_volume;

		// Token: 0x0400062D RID: 1581
		private IVideoPlayerCodec impl;

		// Token: 0x0400062E RID: 1582
		internal static Dictionary<string, string> codecExtensions = new Dictionary<string, string>
		{
			{
				"obu",
				"AV1"
			},
			{
				"av1",
				"AV1"
			},
			{
				"ogv",
				"Theora"
			}
		};

		// Token: 0x0400062F RID: 1583
		internal static Dictionary<string, Func<string, VideoPlayer.VideoInfo>> codecInfoReaders = new Dictionary<string, Func<string, VideoPlayer.VideoInfo>>
		{
			{
				"AV1",
				new Func<string, VideoPlayer.VideoInfo>(VideoPlayerAV1.ReadInfo)
			},
			{
				"Theora",
				new Func<string, VideoPlayer.VideoInfo>(VideoPlayerTheora.ReadInfo)
			}
		};

		// Token: 0x04000630 RID: 1584
		internal static Dictionary<string, Func<IVideoPlayerCodec>> codecPlayers = new Dictionary<string, Func<IVideoPlayerCodec>>
		{
			{
				"AV1",
				() => new VideoPlayerAV1()
			},
			{
				"Theora",
				() => new VideoPlayerTheora()
			}
		};

		// Token: 0x020003A1 RID: 929
		public struct VideoInfo
		{
			// Token: 0x04001C40 RID: 7232
			public int width;

			// Token: 0x04001C41 RID: 7233
			public int height;

			// Token: 0x04001C42 RID: 7234
			public double fps;
		}
	}
}

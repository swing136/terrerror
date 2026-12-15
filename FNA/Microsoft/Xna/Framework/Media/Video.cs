using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000057 RID: 87
	public sealed class Video
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x00020DF4 File Offset: 0x0001EFF4
		// (set) Token: 0x06000F75 RID: 3957 RVA: 0x00020DFC File Offset: 0x0001EFFC
		public int Width { get; private set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x00020E05 File Offset: 0x0001F005
		// (set) Token: 0x06000F77 RID: 3959 RVA: 0x00020E0D File Offset: 0x0001F00D
		public int Height { get; private set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x00020E16 File Offset: 0x0001F016
		// (set) Token: 0x06000F79 RID: 3961 RVA: 0x00020E1E File Offset: 0x0001F01E
		public float FramesPerSecond { get; private set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x00020E27 File Offset: 0x0001F027
		// (set) Token: 0x06000F7B RID: 3963 RVA: 0x00020E2F File Offset: 0x0001F02F
		public VideoSoundtrackType VideoSoundtrackType { get; private set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x00020E38 File Offset: 0x0001F038
		// (set) Token: 0x06000F7D RID: 3965 RVA: 0x00020E40 File Offset: 0x0001F040
		public TimeSpan Duration { get; internal set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x00020E49 File Offset: 0x0001F049
		// (set) Token: 0x06000F7F RID: 3967 RVA: 0x00020E51 File Offset: 0x0001F051
		internal GraphicsDevice GraphicsDevice { get; private set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x00020E5A File Offset: 0x0001F05A
		// (set) Token: 0x06000F81 RID: 3969 RVA: 0x00020E62 File Offset: 0x0001F062
		internal string Codec { get; private set; }

		// Token: 0x06000F82 RID: 3970 RVA: 0x00020E6C File Offset: 0x0001F06C
		internal Video(string fileName, GraphicsDevice device)
		{
			this.handle = fileName;
			this.GraphicsDevice = device;
			if (!File.Exists(fileName))
			{
				throw new FileNotFoundException(fileName);
			}
			this.Codec = Video.GuessCodec(fileName);
			VideoPlayer.VideoInfo videoInfo = VideoPlayer.codecInfoReaders[this.Codec](fileName);
			this.Width = videoInfo.width;
			this.Height = videoInfo.height;
			this.FramesPerSecond = (float)videoInfo.fps;
			this.Duration = TimeSpan.MaxValue;
			this.needsDurationHack = true;
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x00020F04 File Offset: 0x0001F104
		internal Video(string fileName, GraphicsDevice device, int durationMS, int width, int height, float framesPerSecond, VideoSoundtrackType soundtrackType) : this(fileName, device, durationMS, width, height, framesPerSecond, soundtrackType, Video.GuessCodec(fileName))
		{
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00020F28 File Offset: 0x0001F128
		internal Video(string fileName, GraphicsDevice device, int durationMS, int width, int height, float framesPerSecond, VideoSoundtrackType soundtrackType, string codec)
		{
			this.handle = fileName;
			this.GraphicsDevice = device;
			this.Width = width;
			this.Height = height;
			this.FramesPerSecond = framesPerSecond;
			this.Codec = codec;
			this.Duration = TimeSpan.FromMilliseconds((double)durationMS);
			this.needsDurationHack = false;
			this.VideoSoundtrackType = soundtrackType;
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00020F94 File Offset: 0x0001F194
		public static Video FromUriEXT(Uri uri, GraphicsDevice graphicsDevice)
		{
			string fileName;
			if (uri.IsAbsoluteUri)
			{
				if (!uri.IsFile)
				{
					throw new InvalidOperationException("Only local file URIs are supported for now");
				}
				fileName = uri.LocalPath;
			}
			else
			{
				fileName = Path.Combine(TitleLocation.Path, uri.ToString());
			}
			return new Video(fileName, graphicsDevice);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00020FDD File Offset: 0x0001F1DD
		public void SetAudioTrackEXT(int track)
		{
			this.audioTrack = track;
			if (this.parent != null)
			{
				this.parent.SetAudioTrackEXT(track);
			}
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00020FFA File Offset: 0x0001F1FA
		public void SetVideoTrackEXT(int track)
		{
			this.videoTrack = track;
			if (this.parent != null)
			{
				this.parent.SetVideoTrackEXT(track);
			}
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00021018 File Offset: 0x0001F218
		private static string GuessCodec(string filename)
		{
			filename = filename.ToLower();
			foreach (KeyValuePair<string, string> keyValuePair in VideoPlayer.codecExtensions)
			{
				if (filename.EndsWith(keyValuePair.Key))
				{
					return keyValuePair.Value;
				}
			}
			return "Theora";
		}

		// Token: 0x04000624 RID: 1572
		internal string handle;

		// Token: 0x04000625 RID: 1573
		internal bool needsDurationHack;

		// Token: 0x04000626 RID: 1574
		internal int audioTrack = -1;

		// Token: 0x04000627 RID: 1575
		internal int videoTrack = -1;

		// Token: 0x04000628 RID: 1576
		internal IVideoPlayerCodec parent;
	}
}

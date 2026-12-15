using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000004 RID: 4
	public sealed class Video
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000021B0 File Offset: 0x000003B0
		internal Video(GraphicsDevice device, string file, int duration, int width, int height, float framesPerSecond, VideoSoundtrackType soundtrackType)
		{
			this.graphicsDevice = device;
			this.filename = file;
			this.duration = new TimeSpan(0, 0, 0, 0, duration);
			this.width = width;
			this.height = height;
			this.framesPerSecond = framesPerSecond;
			this.soundtrackType = soundtrackType;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002201 File Offset: 0x00000401
		internal GraphicsDevice GraphicsDevice
		{
			get
			{
				return this.graphicsDevice;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002209 File Offset: 0x00000409
		internal string Filename
		{
			get
			{
				return this.filename;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002211 File Offset: 0x00000411
		public TimeSpan Duration
		{
			get
			{
				return this.duration;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002219 File Offset: 0x00000419
		public int Width
		{
			get
			{
				return this.width;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002221 File Offset: 0x00000421
		public int Height
		{
			get
			{
				return this.height;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002229 File Offset: 0x00000429
		public float FramesPerSecond
		{
			get
			{
				return this.framesPerSecond;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002231 File Offset: 0x00000431
		public VideoSoundtrackType VideoSoundtrackType
		{
			get
			{
				return this.soundtrackType;
			}
		}

		// Token: 0x04000005 RID: 5
		private string filename;

		// Token: 0x04000006 RID: 6
		private TimeSpan duration;

		// Token: 0x04000007 RID: 7
		private int width;

		// Token: 0x04000008 RID: 8
		private int height;

		// Token: 0x04000009 RID: 9
		private float framesPerSecond;

		// Token: 0x0400000A RID: 10
		private GraphicsDevice graphicsDevice;

		// Token: 0x0400000B RID: 11
		private VideoSoundtrackType soundtrackType;
	}
}

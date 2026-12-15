using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using Microsoft.Xna.Framework.Media;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001BC RID: 444
	public class VideoContent : ContentItem, IDisposable
	{
		// Token: 0x0600098D RID: 2445 RVA: 0x0002E8D4 File Offset: 0x0002DCD4
		public VideoContent(string filename)
		{
			this.LoadMetadata(filename);
			this.soundtrackType = VideoSoundtrackType.Music;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0002E900 File Offset: 0x0002DD00
		private VideoContent()
		{
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0002E920 File Offset: 0x0002DD20
		private void LoadMetadata(string filename)
		{
			this.filename = filename;
			UnsafeNativeMethods.AudioHelper.LoadAudioHelper();
			int num = 0;
			if (UnsafeNativeMethods.AudioHelper.GetVideoFileMetadata(filename, ref num, ref this.width, ref this.height, ref this.bitsPerSecond, ref this.framesPerSecond) != 0U)
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidVideoContent, new object[]
				{
					Path.GetFileName(filename)
				}));
			}
			this.duration = TimeSpan.FromMilliseconds((double)num);
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0002E990 File Offset: 0x0002DD90
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0002E9AC File Offset: 0x0002DDAC
		[SuppressMessage("Microsoft.Usage", "CA1801")]
		private void Dispose(bool disposing)
		{
			if (!this.IsDisposed)
			{
				UnsafeNativeMethods.AudioHelper.FreeAudioHelper();
			}
			this.disposed = true;
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0002E9D0 File Offset: 0x0002DDD0
		private bool IsDisposed
		{
			get
			{
				return this.disposed;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x0002E9E4 File Offset: 0x0002DDE4
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x0002E9F8 File Offset: 0x0002DDF8
		[ContentSerializer(ElementName = "Filename", AllowNull = false)]
		public string Filename
		{
			get
			{
				return this.filename;
			}
			private set
			{
				this.LoadMetadata(value);
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0002EA0C File Offset: 0x0002DE0C
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x0002EA20 File Offset: 0x0002DE20
		[ContentSerializer(ElementName = "VideoSoundtrackType", AllowNull = false)]
		public VideoSoundtrackType VideoSoundtrackType
		{
			get
			{
				return this.soundtrackType;
			}
			set
			{
				this.soundtrackType = value;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0002EA34 File Offset: 0x0002DE34
		public TimeSpan Duration
		{
			get
			{
				return this.duration;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0002EA48 File Offset: 0x0002DE48
		public int Width
		{
			get
			{
				return this.width;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x0002EA5C File Offset: 0x0002DE5C
		public int Height
		{
			get
			{
				return this.height;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0002EA70 File Offset: 0x0002DE70
		public int BitsPerSecond
		{
			get
			{
				return this.bitsPerSecond;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0002EA84 File Offset: 0x0002DE84
		public float FramesPerSecond
		{
			get
			{
				return this.framesPerSecond;
			}
		}

		// Token: 0x040003EB RID: 1003
		private bool disposed;

		// Token: 0x040003EC RID: 1004
		private string filename = string.Empty;

		// Token: 0x040003ED RID: 1005
		private TimeSpan duration;

		// Token: 0x040003EE RID: 1006
		private int width;

		// Token: 0x040003EF RID: 1007
		private int height;

		// Token: 0x040003F0 RID: 1008
		private int bitsPerSecond;

		// Token: 0x040003F1 RID: 1009
		private float framesPerSecond;

		// Token: 0x040003F2 RID: 1010
		private VideoSoundtrackType soundtrackType;
	}
}

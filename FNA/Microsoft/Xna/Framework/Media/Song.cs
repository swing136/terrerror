using System;
using System.IO;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000051 RID: 81
	public sealed class Song : IEquatable<Song>, IDisposable
	{
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x00020511 File Offset: 0x0001E711
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x00020519 File Offset: 0x0001E719
		public string Name { get; private set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x00020522 File Offset: 0x0001E722
		// (set) Token: 0x06000F3B RID: 3899 RVA: 0x0002052A File Offset: 0x0001E72A
		public TimeSpan Duration { get; internal set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x00020533 File Offset: 0x0001E733
		public bool IsProtected
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x00020536 File Offset: 0x0001E736
		public bool IsRated
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x00020539 File Offset: 0x0001E739
		// (set) Token: 0x06000F3F RID: 3903 RVA: 0x00020541 File Offset: 0x0001E741
		public int PlayCount { get; internal set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x0002054A File Offset: 0x0001E74A
		public int Rating
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x0002054D File Offset: 0x0001E74D
		public int TrackNumber
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x00020550 File Offset: 0x0001E750
		// (set) Token: 0x06000F43 RID: 3907 RVA: 0x00020558 File Offset: 0x0001E758
		public bool IsDisposed { get; private set; }

		// Token: 0x06000F44 RID: 3908 RVA: 0x00020561 File Offset: 0x0001E761
		internal Song(string fileName, string name = null)
		{
			if (!File.Exists(fileName))
			{
				throw new FileNotFoundException(fileName);
			}
			this.handle = fileName;
			this.Name = name;
			this.IsDisposed = false;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x0002058D File Offset: 0x0001E78D
		internal Song(string fileName, string assetName, int durationMS) : this(fileName, assetName)
		{
			this.Duration = TimeSpan.FromMilliseconds((double)durationMS);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x000205A4 File Offset: 0x0001E7A4
		~Song()
		{
			this.Dispose();
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x000205D0 File Offset: 0x0001E7D0
		public void Dispose()
		{
			this.IsDisposed = true;
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x000205D9 File Offset: 0x0001E7D9
		public bool Equals(Song song)
		{
			return song != null && this.handle == song.handle;
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x000205F1 File Offset: 0x0001E7F1
		public override bool Equals(object obj)
		{
			return obj != null && this.Equals(obj as Song);
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00020604 File Offset: 0x0001E804
		public static bool operator ==(Song song1, Song song2)
		{
			if (song1 == null)
			{
				return song2 == null;
			}
			return song1.Equals(song2);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00020615 File Offset: 0x0001E815
		public static bool operator !=(Song song1, Song song2)
		{
			return !(song1 == song2);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00020621 File Offset: 0x0001E821
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x0002062C File Offset: 0x0001E82C
		public static Song FromUri(string name, Uri uri)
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
			return new Song(fileName, name);
		}

		// Token: 0x04000600 RID: 1536
		internal string handle;
	}
}

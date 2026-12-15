using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000047 RID: 71
	public sealed class MediaQueue
	{
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x00020277 File Offset: 0x0001E477
		public Song ActiveSong
		{
			get
			{
				if (this.songs.Count == 0 || this.ActiveSongIndex < 0)
				{
					return null;
				}
				return this.songs[this.ActiveSongIndex];
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x000202A2 File Offset: 0x0001E4A2
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x000202AA File Offset: 0x0001E4AA
		public int ActiveSongIndex { get; set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x000202B3 File Offset: 0x0001E4B3
		public int Count
		{
			get
			{
				return this.songs.Count;
			}
		}

		// Token: 0x17000143 RID: 323
		public Song this[int index]
		{
			get
			{
				return this.songs[index];
			}
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x000202CE File Offset: 0x0001E4CE
		internal MediaQueue()
		{
			this.ActiveSongIndex = -1;
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x000202E8 File Offset: 0x0001E4E8
		internal void Add(Song song)
		{
			this.songs.Add(song);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000202F6 File Offset: 0x0001E4F6
		internal void Clear()
		{
			this.songs.Clear();
		}

		// Token: 0x040005F4 RID: 1524
		private List<Song> songs = new List<Song>();
	}
}

using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000052 RID: 82
	public sealed class SongCollection : IEnumerable<Song>, IEnumerable, IDisposable
	{
		// Token: 0x17000166 RID: 358
		public Song this[int index]
		{
			get
			{
				return this.innerlist[index];
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x00020683 File Offset: 0x0001E883
		public int Count
		{
			get
			{
				return this.innerlist.Count;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x00020690 File Offset: 0x0001E890
		// (set) Token: 0x06000F51 RID: 3921 RVA: 0x00020698 File Offset: 0x0001E898
		public bool IsDisposed { get; private set; }

		// Token: 0x06000F52 RID: 3922 RVA: 0x000206A1 File Offset: 0x0001E8A1
		internal SongCollection(List<Song> songs)
		{
			this.innerlist = songs;
			this.IsDisposed = false;
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000206B7 File Offset: 0x0001E8B7
		public void Dispose()
		{
			this.innerlist.Clear();
			this.IsDisposed = true;
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x000206CB File Offset: 0x0001E8CB
		public IEnumerator<Song> GetEnumerator()
		{
			return this.innerlist.GetEnumerator();
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000206DD File Offset: 0x0001E8DD
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.innerlist.GetEnumerator();
		}

		// Token: 0x04000602 RID: 1538
		private List<Song> innerlist;
	}
}

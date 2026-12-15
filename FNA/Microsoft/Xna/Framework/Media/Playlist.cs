using System;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x0200004F RID: 79
	public sealed class Playlist : IEquatable<Playlist>, IDisposable
	{
		// Token: 0x06000F25 RID: 3877 RVA: 0x00020471 File Offset: 0x0001E671
		internal Playlist()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0002047E File Offset: 0x0001E67E
		public bool Equals(Playlist other)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00020485 File Offset: 0x0001E685
		public override bool Equals(object obj)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0002048C File Offset: 0x0001E68C
		public override int GetHashCode()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00020493 File Offset: 0x0001E693
		public static bool operator ==(Playlist first, Playlist second)
		{
			if (first == null)
			{
				return first == second;
			}
			return first.Equals(second);
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x000204A4 File Offset: 0x0001E6A4
		public static bool operator !=(Playlist first, Playlist second)
		{
			return !(first == second);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x000204B0 File Offset: 0x0001E6B0
		public void Dispose()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x000204B7 File Offset: 0x0001E6B7
		public override string ToString()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x000204BE File Offset: 0x0001E6BE
		public TimeSpan Duration
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x000204C5 File Offset: 0x0001E6C5
		public bool IsDisposed
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x000204CC File Offset: 0x0001E6CC
		public string Name
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x000204D3 File Offset: 0x0001E6D3
		public SongCollection Songs
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}
}

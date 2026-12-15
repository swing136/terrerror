using System;
using System.IO;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000045 RID: 69
	public sealed class MediaLibrary : IDisposable
	{
		// Token: 0x06000EB8 RID: 3768 RVA: 0x0001FC89 File Offset: 0x0001DE89
		public MediaLibrary()
		{
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x0001FC91 File Offset: 0x0001DE91
		public MediaLibrary(MediaSource mediaSource)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0001FC9E File Offset: 0x0001DE9E
		public void Dispose()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0001FCA5 File Offset: 0x0001DEA5
		public Picture GetPictureFromToken(string token)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0001FCAC File Offset: 0x0001DEAC
		public Picture SavePicture(string name, byte[] imageBuffer)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x0001FCB3 File Offset: 0x0001DEB3
		public Picture SavePicture(string name, Stream source)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x0001FCBA File Offset: 0x0001DEBA
		public AlbumCollection Albums
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x0001FCC1 File Offset: 0x0001DEC1
		public ArtistCollection Artists
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x0001FCC8 File Offset: 0x0001DEC8
		public GenreCollection Genres
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x0001FCCF File Offset: 0x0001DECF
		public bool IsDisposed
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x0001FCD6 File Offset: 0x0001DED6
		public MediaSource MediaSource
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x0001FCDD File Offset: 0x0001DEDD
		public PictureCollection Pictures
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x0001FCE4 File Offset: 0x0001DEE4
		public PlaylistCollection Playlists
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x0001FCEB File Offset: 0x0001DEEB
		public PictureAlbum RootPictureAlbum
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x0001FCF2 File Offset: 0x0001DEF2
		public PictureCollection SavedPictures
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x0001FCF9 File Offset: 0x0001DEF9
		public SongCollection Songs
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}
}

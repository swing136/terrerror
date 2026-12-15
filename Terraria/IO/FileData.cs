using System;
using Terraria.Utilities;

namespace Terraria.IO
{
	// Token: 0x02000117 RID: 279
	public abstract class FileData
	{
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x004FF654 File Offset: 0x004FD854
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x004FF65C File Offset: 0x004FD85C
		public bool IsCloudSave
		{
			get
			{
				return this._isCloudSave;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x004FF664 File Offset: 0x004FD864
		public bool IsFavorite
		{
			get
			{
				return this._isFavorite;
			}
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x004FF66C File Offset: 0x004FD86C
		protected FileData(string type)
		{
			this.Type = type;
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x004FF67B File Offset: 0x004FD87B
		protected FileData(string type, string path, bool isCloud)
		{
			this.Type = type;
			this._path = path;
			this._isCloudSave = isCloud;
			this._isFavorite = (isCloud ? Main.CloudFavoritesData : Main.LocalFavoriteData).IsFavorite(this);
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x004FF6B3 File Offset: 0x004FD8B3
		public void ToggleFavorite()
		{
			this.SetFavorite(!this.IsFavorite, true);
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x004FF6C5 File Offset: 0x004FD8C5
		public string GetFileName(bool includeExtension = true)
		{
			return FileUtilities.GetFileName(this.Path, includeExtension);
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x004FF6D3 File Offset: 0x004FD8D3
		public void SetFavorite(bool favorite, bool saveChanges = true)
		{
			this._isFavorite = favorite;
			if (saveChanges)
			{
				(this.IsCloudSave ? Main.CloudFavoritesData : Main.LocalFavoriteData).SaveFavorite(this);
			}
		}

		// Token: 0x0600191C RID: 6428
		public abstract void SetAsActive();

		// Token: 0x0600191D RID: 6429
		public abstract void MoveToCloud();

		// Token: 0x0600191E RID: 6430
		public abstract void MoveToLocal();

		// Token: 0x04001524 RID: 5412
		protected string _path;

		// Token: 0x04001525 RID: 5413
		protected bool _isCloudSave;

		// Token: 0x04001526 RID: 5414
		public FileMetadata Metadata;

		// Token: 0x04001527 RID: 5415
		public string Name;

		// Token: 0x04001528 RID: 5416
		public readonly string Type;

		// Token: 0x04001529 RID: 5417
		protected bool _isFavorite;
	}
}

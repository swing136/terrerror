using System;
using Terraria.Utilities;

namespace Terraria.IO
{
	// Token: 0x0200033D RID: 829
	public abstract class FileData
	{
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x00537C48 File Offset: 0x00535E48
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060025CF RID: 9679 RVA: 0x00537C50 File Offset: 0x00535E50
		public bool IsCloudSave
		{
			get
			{
				return this._isCloudSave;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060025D0 RID: 9680 RVA: 0x00537C58 File Offset: 0x00535E58
		public bool IsFavorite
		{
			get
			{
				return this._isFavorite;
			}
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x00537C60 File Offset: 0x00535E60
		protected FileData(string type)
		{
			this.Type = type;
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x00537C6F File Offset: 0x00535E6F
		protected FileData(string type, string path, bool isCloud)
		{
			this.Type = type;
			this._path = path;
			this._isCloudSave = isCloud;
			this._isFavorite = (isCloud ? Main.CloudFavoritesData : Main.LocalFavoriteData).IsFavorite(this);
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x00537CA7 File Offset: 0x00535EA7
		public void ToggleFavorite()
		{
			this.SetFavorite(!this.IsFavorite, true);
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x00537CB9 File Offset: 0x00535EB9
		public string GetFileName(bool includeExtension = true)
		{
			return FileUtilities.GetFileName(this.Path, includeExtension);
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x00537CC7 File Offset: 0x00535EC7
		public void SetFavorite(bool favorite, bool saveChanges = true)
		{
			this._isFavorite = favorite;
			if (saveChanges)
			{
				(this.IsCloudSave ? Main.CloudFavoritesData : Main.LocalFavoriteData).SaveFavorite(this);
			}
		}

		// Token: 0x060025D6 RID: 9686
		public abstract void SetAsActive();

		// Token: 0x060025D7 RID: 9687
		public abstract void MoveToCloud();

		// Token: 0x060025D8 RID: 9688
		public abstract void MoveToLocal();

		// Token: 0x04001E2E RID: 7726
		protected string _path;

		// Token: 0x04001E2F RID: 7727
		protected bool _isCloudSave;

		// Token: 0x04001E30 RID: 7728
		public FileMetadata Metadata;

		// Token: 0x04001E31 RID: 7729
		public string Name;

		// Token: 0x04001E32 RID: 7730
		public readonly string Type;

		// Token: 0x04001E33 RID: 7731
		protected bool _isFavorite;
	}
}

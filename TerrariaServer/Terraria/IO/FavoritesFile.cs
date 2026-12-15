using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Terraria.Testing;
using Terraria.UI;
using Terraria.Utilities;

namespace Terraria.IO
{
	// Token: 0x0200033C RID: 828
	public class FavoritesFile
	{
		// Token: 0x060025C8 RID: 9672 RVA: 0x005379D7 File Offset: 0x00535BD7
		public FavoritesFile(string path, bool isCloud)
		{
			this.Path = path;
			this.IsCloudSave = isCloud;
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x00537A08 File Offset: 0x00535C08
		public void SaveFavorite(FileData fileData)
		{
			Invariant.Assert(fileData.IsCloudSave == this.IsCloudSave, "Cloud favorite data should be saved on the cloud, and local favorite data should be saved locally.");
			if (!this._data.ContainsKey(fileData.Type))
			{
				this._data.Add(fileData.Type, new Dictionary<string, bool>());
			}
			this._data[fileData.Type][fileData.GetFileName(true)] = fileData.IsFavorite;
			this.Save();
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x00537A80 File Offset: 0x00535C80
		public void ClearEntry(FileData fileData)
		{
			Invariant.Assert(fileData.IsCloudSave == this.IsCloudSave, "Cloud favorite data should be saved on the cloud, and local favorite data should be saved locally.");
			if (!this._data.ContainsKey(fileData.Type))
			{
				return;
			}
			this._data[fileData.Type].Remove(fileData.GetFileName(true));
			this.Save();
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x00537AE0 File Offset: 0x00535CE0
		public bool IsFavorite(FileData fileData)
		{
			if (!this._data.ContainsKey(fileData.Type))
			{
				return false;
			}
			string fileName = fileData.GetFileName(true);
			bool flag;
			return this._data[fileData.Type].TryGetValue(fileName, out flag) && flag;
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x00537B28 File Offset: 0x00535D28
		public void Save()
		{
			try
			{
				string s = JsonConvert.SerializeObject(this._data, 1);
				byte[] bytes = this._ourEncoder.GetBytes(s);
				FileUtilities.WriteAllBytes(this.Path, bytes, this.IsCloudSave);
			}
			catch (Exception exception)
			{
				FancyErrorPrinter.ShowFileSavingFailError(exception, this.Path);
				throw;
			}
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x00537B84 File Offset: 0x00535D84
		public void Load()
		{
			if (!FileUtilities.Exists(this.Path, this.IsCloudSave))
			{
				this._data.Clear();
				return;
			}
			try
			{
				byte[] bytes = FileUtilities.ReadAllBytes(this.Path, this.IsCloudSave);
				string @string;
				try
				{
					@string = this._ourEncoder.GetString(bytes);
				}
				catch
				{
					@string = Encoding.ASCII.GetString(bytes);
				}
				this._data = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, bool>>>(@string);
				if (this._data == null)
				{
					this._data = new Dictionary<string, Dictionary<string, bool>>();
				}
			}
			catch (Exception)
			{
				Console.WriteLine("Unable to load favorites.json file ({0} : {1})", this.Path, this.IsCloudSave ? "Cloud Save" : "Local Save");
			}
		}

		// Token: 0x04001E2A RID: 7722
		public readonly string Path;

		// Token: 0x04001E2B RID: 7723
		public readonly bool IsCloudSave;

		// Token: 0x04001E2C RID: 7724
		private Dictionary<string, Dictionary<string, bool>> _data = new Dictionary<string, Dictionary<string, bool>>();

		// Token: 0x04001E2D RID: 7725
		private UTF8Encoding _ourEncoder = new UTF8Encoding(true, true);
	}
}

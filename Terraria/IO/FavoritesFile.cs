using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Terraria.Testing;
using Terraria.UI;
using Terraria.Utilities;

namespace Terraria.IO
{
	// Token: 0x02000116 RID: 278
	public class FavoritesFile
	{
		// Token: 0x0600190E RID: 6414 RVA: 0x004FF3E3 File Offset: 0x004FD5E3
		public FavoritesFile(string path, bool isCloud)
		{
			this.Path = path;
			this.IsCloudSave = isCloud;
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x004FF414 File Offset: 0x004FD614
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

		// Token: 0x06001910 RID: 6416 RVA: 0x004FF48C File Offset: 0x004FD68C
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

		// Token: 0x06001911 RID: 6417 RVA: 0x004FF4EC File Offset: 0x004FD6EC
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

		// Token: 0x06001912 RID: 6418 RVA: 0x004FF534 File Offset: 0x004FD734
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

		// Token: 0x06001913 RID: 6419 RVA: 0x004FF590 File Offset: 0x004FD790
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

		// Token: 0x04001520 RID: 5408
		public readonly string Path;

		// Token: 0x04001521 RID: 5409
		public readonly bool IsCloudSave;

		// Token: 0x04001522 RID: 5410
		private Dictionary<string, Dictionary<string, bool>> _data = new Dictionary<string, Dictionary<string, bool>>();

		// Token: 0x04001523 RID: 5411
		private UTF8Encoding _ourEncoder = new UTF8Encoding(true, true);
	}
}

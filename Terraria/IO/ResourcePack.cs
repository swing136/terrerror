using System;
using System.IO;
using Ionic.Zip;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json.Linq;
using ReLogic.Content;
using ReLogic.Content.Sources;
using ReLogic.Utilities;
using Terraria.GameContent;

namespace Terraria.IO
{
	// Token: 0x0200010D RID: 269
	public class ResourcePack
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x004FE8BD File Offset: 0x004FCABD
		public Texture2D Icon
		{
			get
			{
				if (this._icon == null)
				{
					this._icon = this.CreateIcon();
				}
				return this._icon;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x004FE8D9 File Offset: 0x004FCAD9
		// (set) Token: 0x060018CC RID: 6348 RVA: 0x004FE8E1 File Offset: 0x004FCAE1
		public string Name { get; private set; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x004FE8EA File Offset: 0x004FCAEA
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x004FE8F2 File Offset: 0x004FCAF2
		public string Description { get; private set; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x004FE8FB File Offset: 0x004FCAFB
		// (set) Token: 0x060018D0 RID: 6352 RVA: 0x004FE903 File Offset: 0x004FCB03
		public string Author { get; private set; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x004FE90C File Offset: 0x004FCB0C
		// (set) Token: 0x060018D2 RID: 6354 RVA: 0x004FE914 File Offset: 0x004FCB14
		public ResourcePackVersion Version { get; private set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x004FE91D File Offset: 0x004FCB1D
		// (set) Token: 0x060018D4 RID: 6356 RVA: 0x004FE925 File Offset: 0x004FCB25
		public bool IsEnabled { get; set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x004FE92E File Offset: 0x004FCB2E
		// (set) Token: 0x060018D6 RID: 6358 RVA: 0x004FE936 File Offset: 0x004FCB36
		public int SortingOrder { get; set; }

		// Token: 0x060018D7 RID: 6359 RVA: 0x004FE940 File Offset: 0x004FCB40
		public ResourcePack(IServiceProvider services, string path, ResourcePack.BrandingType branding = ResourcePack.BrandingType.None)
		{
			if (File.Exists(path))
			{
				this.IsCompressed = true;
			}
			else if (!Directory.Exists(path))
			{
				throw new FileNotFoundException("Unable to find file or folder for resource pack at: " + path);
			}
			this.FileName = Path.GetFileName(path);
			this._services = services;
			this.FullPath = path;
			this.Branding = branding;
			if (this.IsCompressed)
			{
				this._zipFile = ZipFile.Read(path);
			}
			this.LoadManifest();
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x004FE9B8 File Offset: 0x004FCBB8
		public IContentSource GetContentSource()
		{
			if (this._contentSource == null)
			{
				if (this.IsCompressed)
				{
					this._contentSource = new ZipContentSource(this.FullPath, "Content");
				}
				else
				{
					this._contentSource = new FileSystemContentSource(Path.Combine(this.FullPath, "Content"));
				}
				this._contentSource.ContentValidator = VanillaContentValidator.Instance;
			}
			return this._contentSource;
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x004FEA20 File Offset: 0x004FCC20
		private Texture2D CreateIcon()
		{
			if (!this.HasFile("icon.png"))
			{
				return XnaExtensions.Get<IAssetRepository>(this._services).Request<Texture2D>("Images/UI/DefaultResourcePackIcon", 1).Value;
			}
			Texture2D result;
			using (Stream stream = this.OpenStream("icon.png"))
			{
				result = XnaExtensions.Get<AssetReaderCollection>(this._services).Read<Texture2D>(stream, ".png");
			}
			return result;
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x004FEA98 File Offset: 0x004FCC98
		private void LoadManifest()
		{
			if (!this.HasFile("pack.json"))
			{
				throw new FileNotFoundException(string.Format("Resource Pack at \"{0}\" must contain a {1} file.", this.FullPath, "pack.json"));
			}
			JObject jobject;
			using (Stream stream = this.OpenStream("pack.json"))
			{
				using (StreamReader streamReader = new StreamReader(stream))
				{
					jobject = JObject.Parse(streamReader.ReadToEnd());
				}
			}
			this.Name = Extensions.Value<string>(jobject["Name"]);
			this.Description = Extensions.Value<string>(jobject["Description"]);
			this.Author = Extensions.Value<string>(jobject["Author"]);
			this.Version = jobject["Version"].ToObject<ResourcePackVersion>();
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x004FEB78 File Offset: 0x004FCD78
		private Stream OpenStream(string fileName)
		{
			if (!this.IsCompressed)
			{
				return File.OpenRead(Path.Combine(this.FullPath, fileName));
			}
			ZipEntry zipEntry = this._zipFile[fileName];
			MemoryStream memoryStream = new MemoryStream((int)zipEntry.UncompressedSize);
			zipEntry.Extract(memoryStream);
			memoryStream.Position = 0L;
			return memoryStream;
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x004FEBC7 File Offset: 0x004FCDC7
		private bool HasFile(string fileName)
		{
			if (!this.IsCompressed)
			{
				return File.Exists(Path.Combine(this.FullPath, fileName));
			}
			return this._zipFile.ContainsEntry(fileName);
		}

		// Token: 0x040014F6 RID: 5366
		public readonly string FullPath;

		// Token: 0x040014F7 RID: 5367
		public readonly string FileName;

		// Token: 0x040014FE RID: 5374
		private readonly IServiceProvider _services;

		// Token: 0x040014FF RID: 5375
		public readonly bool IsCompressed;

		// Token: 0x04001500 RID: 5376
		public readonly ResourcePack.BrandingType Branding;

		// Token: 0x04001501 RID: 5377
		private readonly ZipFile _zipFile;

		// Token: 0x04001502 RID: 5378
		private Texture2D _icon;

		// Token: 0x04001503 RID: 5379
		private IContentSource _contentSource;

		// Token: 0x04001504 RID: 5380
		private const string ICON_FILE_NAME = "icon.png";

		// Token: 0x04001505 RID: 5381
		private const string PACK_FILE_NAME = "pack.json";

		// Token: 0x0200010E RID: 270
		public enum BrandingType
		{
			// Token: 0x04001507 RID: 5383
			None,
			// Token: 0x04001508 RID: 5384
			SteamWorkshop
		}
	}
}

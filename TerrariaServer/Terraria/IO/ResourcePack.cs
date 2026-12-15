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
	// Token: 0x02000333 RID: 819
	public class ResourcePack
	{
		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06002584 RID: 9604 RVA: 0x00536EB2 File Offset: 0x005350B2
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

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06002585 RID: 9605 RVA: 0x00536ECE File Offset: 0x005350CE
		// (set) Token: 0x06002586 RID: 9606 RVA: 0x00536ED6 File Offset: 0x005350D6
		public string Name { get; private set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06002587 RID: 9607 RVA: 0x00536EDF File Offset: 0x005350DF
		// (set) Token: 0x06002588 RID: 9608 RVA: 0x00536EE7 File Offset: 0x005350E7
		public string Description { get; private set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x00536EF0 File Offset: 0x005350F0
		// (set) Token: 0x0600258A RID: 9610 RVA: 0x00536EF8 File Offset: 0x005350F8
		public string Author { get; private set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600258B RID: 9611 RVA: 0x00536F01 File Offset: 0x00535101
		// (set) Token: 0x0600258C RID: 9612 RVA: 0x00536F09 File Offset: 0x00535109
		public ResourcePackVersion Version { get; private set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600258D RID: 9613 RVA: 0x00536F12 File Offset: 0x00535112
		// (set) Token: 0x0600258E RID: 9614 RVA: 0x00536F1A File Offset: 0x0053511A
		public bool IsEnabled { get; set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600258F RID: 9615 RVA: 0x00536F23 File Offset: 0x00535123
		// (set) Token: 0x06002590 RID: 9616 RVA: 0x00536F2B File Offset: 0x0053512B
		public int SortingOrder { get; set; }

		// Token: 0x06002591 RID: 9617 RVA: 0x00536F34 File Offset: 0x00535134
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

		// Token: 0x06002592 RID: 9618 RVA: 0x00536FAC File Offset: 0x005351AC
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

		// Token: 0x06002593 RID: 9619 RVA: 0x00537014 File Offset: 0x00535214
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

		// Token: 0x06002594 RID: 9620 RVA: 0x0053708C File Offset: 0x0053528C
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

		// Token: 0x06002595 RID: 9621 RVA: 0x0053716C File Offset: 0x0053536C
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

		// Token: 0x06002596 RID: 9622 RVA: 0x005371BB File Offset: 0x005353BB
		private bool HasFile(string fileName)
		{
			if (!this.IsCompressed)
			{
				return File.Exists(Path.Combine(this.FullPath, fileName));
			}
			return this._zipFile.ContainsEntry(fileName);
		}

		// Token: 0x04001E00 RID: 7680
		public readonly string FullPath;

		// Token: 0x04001E01 RID: 7681
		public readonly string FileName;

		// Token: 0x04001E08 RID: 7688
		private readonly IServiceProvider _services;

		// Token: 0x04001E09 RID: 7689
		public readonly bool IsCompressed;

		// Token: 0x04001E0A RID: 7690
		public readonly ResourcePack.BrandingType Branding;

		// Token: 0x04001E0B RID: 7691
		private readonly ZipFile _zipFile;

		// Token: 0x04001E0C RID: 7692
		private Texture2D _icon;

		// Token: 0x04001E0D RID: 7693
		private IContentSource _contentSource;

		// Token: 0x04001E0E RID: 7694
		private const string ICON_FILE_NAME = "icon.png";

		// Token: 0x04001E0F RID: 7695
		private const string PACK_FILE_NAME = "pack.json";

		// Token: 0x02000334 RID: 820
		public enum BrandingType
		{
			// Token: 0x04001E11 RID: 7697
			None,
			// Token: 0x04001E12 RID: 7698
			SteamWorkshop
		}
	}
}

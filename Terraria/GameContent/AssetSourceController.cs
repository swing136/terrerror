using System;
using System.Collections.Generic;
using System.Linq;
using ReLogic.Content;
using ReLogic.Content.Sources;
using Terraria.Audio;
using Terraria.IO;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x0200058B RID: 1419
	public class AssetSourceController
	{
		// Token: 0x14000046 RID: 70
		// (add) Token: 0x0600320C RID: 12812 RVA: 0x005CC890 File Offset: 0x005CAA90
		// (remove) Token: 0x0600320D RID: 12813 RVA: 0x005CC8C8 File Offset: 0x005CAAC8
		public event Action<ResourcePackList> OnResourcePackChange;

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600320E RID: 12814 RVA: 0x005CC8FD File Offset: 0x005CAAFD
		// (set) Token: 0x0600320F RID: 12815 RVA: 0x005CC905 File Offset: 0x005CAB05
		public ResourcePackList ActiveResourcePackList { get; private set; }

		// Token: 0x06003210 RID: 12816 RVA: 0x005CC90E File Offset: 0x005CAB0E
		public AssetSourceController(IAssetRepository assetRepository, IEnumerable<IContentSource> staticSources)
		{
			this._assetRepository = assetRepository;
			this._staticSources = staticSources.ToList<IContentSource>();
			this.ActiveResourcePackList = new ResourcePackList();
		}

		// Token: 0x06003211 RID: 12817 RVA: 0x005CC934 File Offset: 0x005CAB34
		public void Refresh()
		{
			foreach (ResourcePack resourcePack in this.ActiveResourcePackList.AllPacks)
			{
				resourcePack.GetContentSource().Refresh();
			}
			this.UseResourcePacks(this.ActiveResourcePackList);
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x005CC994 File Offset: 0x005CAB94
		public void UseResourcePacks(ResourcePackList resourcePacks)
		{
			if (this.OnResourcePackChange != null)
			{
				this.OnResourcePackChange(resourcePacks);
			}
			this.ActiveResourcePackList = resourcePacks;
			List<IContentSource> list = new List<IContentSource>(from pack in resourcePacks.EnabledPacks
			orderby pack.SortingOrder
			select pack.GetContentSource());
			list.AddRange(this._staticSources);
			foreach (IContentSource contentSource in list)
			{
				contentSource.ClearRejections();
			}
			List<IContentSource> list2 = new List<IContentSource>();
			for (int i = list.Count - 1; i >= 0; i--)
			{
				list2.Add(list[i]);
			}
			this._assetRepository.SetSources(list, 1);
			LanguageManager.Instance.UseSources(list2);
			Main.audioSystem.UseSources(list2);
			SoundEngine.Reload();
			Main.changeTheTitle = true;
		}

		// Token: 0x04006194 RID: 24980
		private readonly List<IContentSource> _staticSources;

		// Token: 0x04006195 RID: 24981
		private readonly IAssetRepository _assetRepository;
	}
}

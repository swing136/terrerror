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
	// Token: 0x02000575 RID: 1397
	public class AssetSourceController
	{
		// Token: 0x14000046 RID: 70
		// (add) Token: 0x060031BF RID: 12735 RVA: 0x005C8258 File Offset: 0x005C6458
		// (remove) Token: 0x060031C0 RID: 12736 RVA: 0x005C8290 File Offset: 0x005C6490
		public event Action<ResourcePackList> OnResourcePackChange;

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060031C1 RID: 12737 RVA: 0x005C82C5 File Offset: 0x005C64C5
		// (set) Token: 0x060031C2 RID: 12738 RVA: 0x005C82CD File Offset: 0x005C64CD
		public ResourcePackList ActiveResourcePackList { get; private set; }

		// Token: 0x060031C3 RID: 12739 RVA: 0x005C82D6 File Offset: 0x005C64D6
		public AssetSourceController(IAssetRepository assetRepository, IEnumerable<IContentSource> staticSources)
		{
			this._assetRepository = assetRepository;
			this._staticSources = staticSources.ToList<IContentSource>();
			this.ActiveResourcePackList = new ResourcePackList();
		}

		// Token: 0x060031C4 RID: 12740 RVA: 0x005C82FC File Offset: 0x005C64FC
		public void Refresh()
		{
			foreach (ResourcePack resourcePack in this.ActiveResourcePackList.AllPacks)
			{
				resourcePack.GetContentSource().Refresh();
			}
			this.UseResourcePacks(this.ActiveResourcePackList);
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x005C835C File Offset: 0x005C655C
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

		// Token: 0x04006116 RID: 24854
		private readonly List<IContentSource> _staticSources;

		// Token: 0x04006117 RID: 24855
		private readonly IAssetRepository _assetRepository;
	}
}

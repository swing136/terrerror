using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Terraria.Social;
using Terraria.Social.Base;

namespace Terraria.IO
{
	// Token: 0x02000335 RID: 821
	public class ResourcePackList
	{
		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x005371E4 File Offset: 0x005353E4
		public IEnumerable<ResourcePack> EnabledPacks
		{
			get
			{
				return from pack in this._resourcePacks
				where pack.IsEnabled
				orderby pack.SortingOrder, pack.Name, pack.Version, pack.FileName
				select pack;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06002598 RID: 9624 RVA: 0x005372AC File Offset: 0x005354AC
		public IEnumerable<ResourcePack> DisabledPacks
		{
			get
			{
				return from pack in this._resourcePacks
				where !pack.IsEnabled
				orderby pack.Name, pack.Version, pack.FileName
				select pack;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x00537350 File Offset: 0x00535550
		public IEnumerable<ResourcePack> AllPacks
		{
			get
			{
				return from pack in this._resourcePacks
				orderby pack.Name, pack.Version, pack.FileName
				select pack;
			}
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x005373CF File Offset: 0x005355CF
		public ResourcePackList()
		{
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x005373E2 File Offset: 0x005355E2
		public ResourcePackList(IEnumerable<ResourcePack> resourcePacks)
		{
			this._resourcePacks.AddRange(resourcePacks);
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x00537404 File Offset: 0x00535604
		public JArray ToJson()
		{
			List<ResourcePackList.ResourcePackEntry> list = new List<ResourcePackList.ResourcePackEntry>(this._resourcePacks.Count);
			list.AddRange(from pack in this._resourcePacks
			select new ResourcePackList.ResourcePackEntry(pack.FileName, pack.IsEnabled, pack.SortingOrder));
			return JArray.FromObject(list);
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x00537458 File Offset: 0x00535658
		public static ResourcePackList FromJson(JArray serializedState, IServiceProvider services, string searchPath)
		{
			if (!Directory.Exists(searchPath))
			{
				return new ResourcePackList();
			}
			List<ResourcePack> resourcePacks = new List<ResourcePack>();
			ResourcePackList.CreatePacksFromSavedJson(serializedState, services, searchPath, resourcePacks);
			ResourcePackList.CreatePacksFromZips(services, searchPath, resourcePacks);
			ResourcePackList.CreatePacksFromDirectories(services, searchPath, resourcePacks);
			ResourcePackList.CreatePacksFromWorkshopFolders(services, resourcePacks);
			return new ResourcePackList(resourcePacks);
		}

		// Token: 0x0600259E RID: 9630 RVA: 0x005374A0 File Offset: 0x005356A0
		public static ResourcePackList Publishable(JArray serializedState, IServiceProvider services, string searchPath)
		{
			if (!Directory.Exists(searchPath))
			{
				return new ResourcePackList();
			}
			List<ResourcePack> resourcePacks = new List<ResourcePack>();
			ResourcePackList.CreatePacksFromZips(services, searchPath, resourcePacks);
			ResourcePackList.CreatePacksFromDirectories(services, searchPath, resourcePacks);
			return new ResourcePackList(resourcePacks);
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x005374D8 File Offset: 0x005356D8
		private static void CreatePacksFromSavedJson(JArray serializedState, IServiceProvider services, string searchPath, List<ResourcePack> resourcePacks)
		{
			foreach (ResourcePackList.ResourcePackEntry resourcePackEntry in ResourcePackList.CreatePackEntryListFromJson(serializedState))
			{
				if (resourcePackEntry.FileName != null)
				{
					string text = Path.Combine(searchPath, resourcePackEntry.FileName);
					try
					{
						bool flag = File.Exists(text) || Directory.Exists(text);
						ResourcePack.BrandingType branding = ResourcePack.BrandingType.None;
						string text2;
						if (!flag && SocialAPI.Workshop != null && SocialAPI.Workshop.TryGetPath(resourcePackEntry.FileName, out text2))
						{
							text = text2;
							flag = true;
							branding = SocialAPI.Workshop.Branding.ResourcePackBrand;
						}
						if (flag)
						{
							ResourcePack item = new ResourcePack(services, text, branding)
							{
								IsEnabled = resourcePackEntry.Enabled,
								SortingOrder = resourcePackEntry.SortingOrder
							};
							resourcePacks.Add(item);
						}
					}
					catch (Exception arg)
					{
						Console.WriteLine("Failed to read resource pack {0}: {1}", text, arg);
					}
				}
			}
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x005375D4 File Offset: 0x005357D4
		private static void CreatePacksFromDirectories(IServiceProvider services, string searchPath, List<ResourcePack> resourcePacks)
		{
			foreach (string text in Directory.GetDirectories(searchPath))
			{
				try
				{
					string folderName = Path.GetFileName(text);
					if (resourcePacks.All((ResourcePack pack) => pack.FileName != folderName))
					{
						resourcePacks.Add(new ResourcePack(services, text, ResourcePack.BrandingType.None));
					}
				}
				catch (Exception arg)
				{
					Console.WriteLine("Failed to read resource pack {0}: {1}", text, arg);
				}
			}
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x00537654 File Offset: 0x00535854
		private static void CreatePacksFromZips(IServiceProvider services, string searchPath, List<ResourcePack> resourcePacks)
		{
			foreach (string text in Directory.GetFiles(searchPath, "*.zip"))
			{
				try
				{
					string fileName = Path.GetFileName(text);
					if (resourcePacks.All((ResourcePack pack) => pack.FileName != fileName))
					{
						resourcePacks.Add(new ResourcePack(services, text, ResourcePack.BrandingType.None));
					}
				}
				catch (Exception arg)
				{
					Console.WriteLine("Failed to read resource pack {0}: {1}", text, arg);
				}
			}
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x005376D8 File Offset: 0x005358D8
		private static void CreatePacksFromWorkshopFolders(IServiceProvider services, List<ResourcePack> resourcePacks)
		{
			WorkshopSocialModule workshop = SocialAPI.Workshop;
			if (workshop == null)
			{
				return;
			}
			List<string> listOfSubscribedResourcePackPaths = workshop.GetListOfSubscribedResourcePackPaths();
			ResourcePack.BrandingType resourcePackBrand = workshop.Branding.ResourcePackBrand;
			foreach (string text in listOfSubscribedResourcePackPaths)
			{
				try
				{
					string folderName = Path.GetFileName(text);
					if (resourcePacks.All((ResourcePack pack) => pack.FileName != folderName))
					{
						resourcePacks.Add(new ResourcePack(services, text, resourcePackBrand));
					}
				}
				catch (Exception arg)
				{
					Console.WriteLine("Failed to read resource pack {0}: {1}", text, arg);
				}
			}
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x00537798 File Offset: 0x00535998
		private static IEnumerable<ResourcePackList.ResourcePackEntry> CreatePackEntryListFromJson(JArray serializedState)
		{
			try
			{
				if (serializedState != null && serializedState.Count != 0)
				{
					return serializedState.ToObject<List<ResourcePackList.ResourcePackEntry>>();
				}
			}
			catch (JsonReaderException arg)
			{
				Console.WriteLine("Failed to parse configuration entry for resource pack list. {0}", arg);
			}
			return new List<ResourcePackList.ResourcePackEntry>();
		}

		// Token: 0x04001E13 RID: 7699
		private readonly List<ResourcePack> _resourcePacks = new List<ResourcePack>();

		// Token: 0x02000336 RID: 822
		private struct ResourcePackEntry
		{
			// Token: 0x060025A4 RID: 9636 RVA: 0x005377E0 File Offset: 0x005359E0
			public ResourcePackEntry(string name, bool enabled, int sortingOrder)
			{
				this.FileName = name;
				this.Enabled = enabled;
				this.SortingOrder = sortingOrder;
			}

			// Token: 0x04001E14 RID: 7700
			public string FileName;

			// Token: 0x04001E15 RID: 7701
			public bool Enabled;

			// Token: 0x04001E16 RID: 7702
			public int SortingOrder;
		}
	}
}

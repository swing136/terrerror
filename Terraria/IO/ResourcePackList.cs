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
	// Token: 0x0200010F RID: 271
	public class ResourcePackList
	{
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x004FEBF0 File Offset: 0x004FCDF0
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

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x004FECB8 File Offset: 0x004FCEB8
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

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x004FED5C File Offset: 0x004FCF5C
		public IEnumerable<ResourcePack> AllPacks
		{
			get
			{
				return from pack in this._resourcePacks
				orderby pack.Name, pack.Version, pack.FileName
				select pack;
			}
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x004FEDDB File Offset: 0x004FCFDB
		public ResourcePackList()
		{
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x004FEDEE File Offset: 0x004FCFEE
		public ResourcePackList(IEnumerable<ResourcePack> resourcePacks)
		{
			this._resourcePacks.AddRange(resourcePacks);
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x004FEE10 File Offset: 0x004FD010
		public JArray ToJson()
		{
			List<ResourcePackList.ResourcePackEntry> list = new List<ResourcePackList.ResourcePackEntry>(this._resourcePacks.Count);
			list.AddRange(from pack in this._resourcePacks
			select new ResourcePackList.ResourcePackEntry(pack.FileName, pack.IsEnabled, pack.SortingOrder));
			return JArray.FromObject(list);
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x004FEE64 File Offset: 0x004FD064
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

		// Token: 0x060018E4 RID: 6372 RVA: 0x004FEEAC File Offset: 0x004FD0AC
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

		// Token: 0x060018E5 RID: 6373 RVA: 0x004FEEE4 File Offset: 0x004FD0E4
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

		// Token: 0x060018E6 RID: 6374 RVA: 0x004FEFE0 File Offset: 0x004FD1E0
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

		// Token: 0x060018E7 RID: 6375 RVA: 0x004FF060 File Offset: 0x004FD260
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

		// Token: 0x060018E8 RID: 6376 RVA: 0x004FF0E4 File Offset: 0x004FD2E4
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

		// Token: 0x060018E9 RID: 6377 RVA: 0x004FF1A4 File Offset: 0x004FD3A4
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

		// Token: 0x04001509 RID: 5385
		private readonly List<ResourcePack> _resourcePacks = new List<ResourcePack>();

		// Token: 0x02000110 RID: 272
		private struct ResourcePackEntry
		{
			// Token: 0x060018EA RID: 6378 RVA: 0x004FF1EC File Offset: 0x004FD3EC
			public ResourcePackEntry(string name, bool enabled, int sortingOrder)
			{
				this.FileName = name;
				this.Enabled = enabled;
				this.SortingOrder = sortingOrder;
			}

			// Token: 0x0400150A RID: 5386
			public string FileName;

			// Token: 0x0400150B RID: 5387
			public bool Enabled;

			// Token: 0x0400150C RID: 5388
			public int SortingOrder;
		}
	}
}

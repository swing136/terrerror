using System;
using System.Collections.Generic;
using Terraria.IO;

namespace Terraria.Social.Base
{
	// Token: 0x0200031B RID: 795
	public abstract class WorkshopSocialModule : ISocialModule
	{
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06002485 RID: 9349 RVA: 0x00534F1D File Offset: 0x0053311D
		// (set) Token: 0x06002486 RID: 9350 RVA: 0x00534F25 File Offset: 0x00533125
		public WorkshopBranding Branding { get; protected set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x00534F2E File Offset: 0x0053312E
		// (set) Token: 0x06002488 RID: 9352 RVA: 0x00534F36 File Offset: 0x00533136
		public AWorkshopProgressReporter ProgressReporter { get; protected set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06002489 RID: 9353 RVA: 0x00534F3F File Offset: 0x0053313F
		// (set) Token: 0x0600248A RID: 9354 RVA: 0x00534F47 File Offset: 0x00533147
		public AWorkshopTagsCollection SupportedTags { get; protected set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600248B RID: 9355 RVA: 0x00534F50 File Offset: 0x00533150
		// (set) Token: 0x0600248C RID: 9356 RVA: 0x00534F58 File Offset: 0x00533158
		public WorkshopIssueReporter IssueReporter { get; protected set; }

		// Token: 0x0600248D RID: 9357
		public abstract void Initialize();

		// Token: 0x0600248E RID: 9358
		public abstract void Shutdown();

		// Token: 0x0600248F RID: 9359
		public abstract void PublishWorld(WorldFileData world, WorkshopItemPublishSettings settings);

		// Token: 0x06002490 RID: 9360
		public abstract void PublishResourcePack(ResourcePack resourcePack, WorkshopItemPublishSettings settings);

		// Token: 0x06002491 RID: 9361
		public abstract bool TryGetInfoForWorld(WorldFileData world, out FoundWorkshopEntryInfo info);

		// Token: 0x06002492 RID: 9362
		public abstract bool TryGetInfoForResourcePack(ResourcePack resourcePack, out FoundWorkshopEntryInfo info);

		// Token: 0x06002493 RID: 9363
		public abstract void LoadEarlyContent();

		// Token: 0x06002494 RID: 9364
		public abstract List<string> GetListOfSubscribedResourcePackPaths();

		// Token: 0x06002495 RID: 9365
		public abstract List<string> GetListOfSubscribedWorldPaths();

		// Token: 0x06002496 RID: 9366
		public abstract bool TryGetPath(string pathEnd, out string fullPathFound);

		// Token: 0x06002497 RID: 9367
		public abstract void ImportDownloadedWorldToLocalSaves(WorldFileData world, string newDisplayName, Action onCompleted);
	}
}

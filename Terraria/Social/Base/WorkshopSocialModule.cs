using System;
using System.Collections.Generic;
using Terraria.IO;

namespace Terraria.Social.Base
{
	// Token: 0x0200036C RID: 876
	public abstract class WorkshopSocialModule : ISocialModule
	{
		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06002830 RID: 10288 RVA: 0x0055C59D File Offset: 0x0055A79D
		// (set) Token: 0x06002831 RID: 10289 RVA: 0x0055C5A5 File Offset: 0x0055A7A5
		public WorkshopBranding Branding { get; protected set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06002832 RID: 10290 RVA: 0x0055C5AE File Offset: 0x0055A7AE
		// (set) Token: 0x06002833 RID: 10291 RVA: 0x0055C5B6 File Offset: 0x0055A7B6
		public AWorkshopProgressReporter ProgressReporter { get; protected set; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06002834 RID: 10292 RVA: 0x0055C5BF File Offset: 0x0055A7BF
		// (set) Token: 0x06002835 RID: 10293 RVA: 0x0055C5C7 File Offset: 0x0055A7C7
		public AWorkshopTagsCollection SupportedTags { get; protected set; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06002836 RID: 10294 RVA: 0x0055C5D0 File Offset: 0x0055A7D0
		// (set) Token: 0x06002837 RID: 10295 RVA: 0x0055C5D8 File Offset: 0x0055A7D8
		public WorkshopIssueReporter IssueReporter { get; protected set; }

		// Token: 0x06002838 RID: 10296
		public abstract void Initialize();

		// Token: 0x06002839 RID: 10297
		public abstract void Shutdown();

		// Token: 0x0600283A RID: 10298
		public abstract void PublishWorld(WorldFileData world, WorkshopItemPublishSettings settings);

		// Token: 0x0600283B RID: 10299
		public abstract void PublishResourcePack(ResourcePack resourcePack, WorkshopItemPublishSettings settings);

		// Token: 0x0600283C RID: 10300
		public abstract bool TryGetInfoForWorld(WorldFileData world, out FoundWorkshopEntryInfo info);

		// Token: 0x0600283D RID: 10301
		public abstract bool TryGetInfoForResourcePack(ResourcePack resourcePack, out FoundWorkshopEntryInfo info);

		// Token: 0x0600283E RID: 10302
		public abstract void LoadEarlyContent();

		// Token: 0x0600283F RID: 10303
		public abstract List<string> GetListOfSubscribedResourcePackPaths();

		// Token: 0x06002840 RID: 10304
		public abstract List<string> GetListOfSubscribedWorldPaths();

		// Token: 0x06002841 RID: 10305
		public abstract bool TryGetPath(string pathEnd, out string fullPathFound);

		// Token: 0x06002842 RID: 10306
		public abstract void ImportDownloadedWorldToLocalSaves(WorldFileData world, string newDisplayName, Action onCompleted);
	}
}

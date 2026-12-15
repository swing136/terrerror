using System;
using System.Collections.Generic;
using Terraria.IO;
using Terraria.Social;
using Terraria.Social.Base;
using Terraria.UI;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020005DD RID: 1501
	public class WorkshopPublishInfoStateForWorld : AWorkshopPublishInfoState<WorldFileData>
	{
		// Token: 0x06003462 RID: 13410 RVA: 0x005DEE78 File Offset: 0x005DD078
		public WorkshopPublishInfoStateForWorld(UIState stateToGoBackTo, WorldFileData world) : base(stateToGoBackTo, world)
		{
			this._instructionsTextKey = "Workshop.WorldPublishDescription";
			this._publishedObjectNameDescriptorTexKey = "Workshop.WorldName";
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x005DEE98 File Offset: 0x005DD098
		protected override string GetPublishedObjectDisplayName()
		{
			if (this._dataObject == null)
			{
				return "null";
			}
			return this._dataObject.Name;
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x005DEEB4 File Offset: 0x005DD0B4
		protected override void GoToPublishConfirmation()
		{
			if (SocialAPI.Workshop != null && this._dataObject != null)
			{
				SocialAPI.Workshop.PublishWorld(this._dataObject, base.GetPublishSettings());
			}
			Main.menuMode = 888;
			Main.MenuUI.SetState(this._previousUIState);
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x005DEF00 File Offset: 0x005DD100
		protected override List<WorkshopTagOption> GetTagsToShow()
		{
			return SocialAPI.Workshop.SupportedTags.WorldTags;
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x005DEF11 File Offset: 0x005DD111
		protected override bool TryFindingTags(out FoundWorkshopEntryInfo info)
		{
			return SocialAPI.Workshop.TryGetInfoForWorld(this._dataObject, out info);
		}
	}
}

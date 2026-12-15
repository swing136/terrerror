using System;
using System.Collections.Generic;
using Terraria.IO;
using Terraria.Social;
using Terraria.Social.Base;
using Terraria.UI;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020007EA RID: 2026
	public class WorkshopPublishInfoStateForResourcePack : AWorkshopPublishInfoState<ResourcePack>
	{
		// Token: 0x06003E77 RID: 15991 RVA: 0x0061E51C File Offset: 0x0061C71C
		public WorkshopPublishInfoStateForResourcePack(UIState stateToGoBackTo, ResourcePack resourcePack) : base(stateToGoBackTo, resourcePack)
		{
			this._instructionsTextKey = "Workshop.ResourcePackPublishDescription";
			this._publishedObjectNameDescriptorTexKey = "Workshop.ResourcePackName";
		}

		// Token: 0x06003E78 RID: 15992 RVA: 0x0061E53C File Offset: 0x0061C73C
		protected override string GetPublishedObjectDisplayName()
		{
			if (this._dataObject == null)
			{
				return "null";
			}
			return this._dataObject.Name;
		}

		// Token: 0x06003E79 RID: 15993 RVA: 0x0061E558 File Offset: 0x0061C758
		protected override void GoToPublishConfirmation()
		{
			if (SocialAPI.Workshop != null && this._dataObject != null)
			{
				SocialAPI.Workshop.PublishResourcePack(this._dataObject, base.GetPublishSettings());
			}
			Main.menuMode = 888;
			Main.MenuUI.SetState(this._previousUIState);
		}

		// Token: 0x06003E7A RID: 15994 RVA: 0x0061E5A4 File Offset: 0x0061C7A4
		protected override List<WorkshopTagOption> GetTagsToShow()
		{
			return SocialAPI.Workshop.SupportedTags.ResourcePackTags;
		}

		// Token: 0x06003E7B RID: 15995 RVA: 0x0061E5B5 File Offset: 0x0061C7B5
		protected override bool TryFindingTags(out FoundWorkshopEntryInfo info)
		{
			return SocialAPI.Workshop.TryGetInfoForResourcePack(this._dataObject, out info);
		}
	}
}

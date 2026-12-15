using System;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.IO;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x0200064D RID: 1613
	public class PlayerResourceSetsManager2 : SelectionHolder<IPlayerResourcesDisplaySet>
	{
		// Token: 0x0600394F RID: 14671 RVA: 0x0060C6E3 File Offset: 0x0060A8E3
		protected override void Configuration_Save(Preferences obj)
		{
			obj.Put("PlayerResourcesSet", this.ActiveSelectionConfigKey);
		}

		// Token: 0x06003950 RID: 14672 RVA: 0x0060C6F6 File Offset: 0x0060A8F6
		protected override void Configuration_OnLoad(Preferences obj)
		{
			this.ActiveSelectionConfigKey = Main.Configuration.Get<string>("PlayerResourcesSet", "New");
		}

		// Token: 0x06003951 RID: 14673 RVA: 0x0060C714 File Offset: 0x0060A914
		protected override void PopulateOptionsAndLoadContent(AssetRequestMode mode)
		{
			this.Options["New"] = new FancyClassicPlayerResourcesDisplaySet("New", "New", "FancyClassic", mode);
			this.Options["Default"] = new ClassicPlayerResourcesDisplaySet("Default", "Default");
			this.Options["HorizontalBarsWithFullText"] = new HorizontalBarsPlayerResourcesDisplaySet("HorizontalBarsWithFullText", "HorizontalBarsWithFullText", "HorizontalBars", mode);
			this.Options["HorizontalBarsWithText"] = new HorizontalBarsPlayerResourcesDisplaySet("HorizontalBarsWithText", "HorizontalBarsWithText", "HorizontalBars", mode);
			this.Options["HorizontalBars"] = new HorizontalBarsPlayerResourcesDisplaySet("HorizontalBars", "HorizontalBars", "HorizontalBars", mode);
			this.Options["NewWithText"] = new FancyClassicPlayerResourcesDisplaySet("NewWithText", "NewWithText", "FancyClassic", mode);
		}

		// Token: 0x06003952 RID: 14674 RVA: 0x0060C7F9 File Offset: 0x0060A9F9
		public void TryToHoverOverResources()
		{
			this.ActiveSelection.TryToHover();
		}

		// Token: 0x06003953 RID: 14675 RVA: 0x0060C806 File Offset: 0x0060AA06
		public void Draw()
		{
			this.ActiveSelection.Draw();
		}
	}
}

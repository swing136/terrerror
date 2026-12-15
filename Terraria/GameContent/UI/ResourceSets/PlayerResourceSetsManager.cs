using System;
using System.Collections.Generic;
using System.Linq;
using ReLogic.Content;
using Terraria.IO;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x0200082D RID: 2093
	public class PlayerResourceSetsManager
	{
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06004194 RID: 16788 RVA: 0x0063B04F File Offset: 0x0063924F
		// (set) Token: 0x06004195 RID: 16789 RVA: 0x0063B057 File Offset: 0x00639257
		public string ActiveSetKeyName { get; private set; }

		// Token: 0x06004196 RID: 16790 RVA: 0x0063B060 File Offset: 0x00639260
		public void BindTo(Preferences preferences)
		{
			preferences.OnLoad += this.Configuration_OnLoad;
			preferences.OnSave += this.Configuration_OnSave;
		}

		// Token: 0x06004197 RID: 16791 RVA: 0x0063B086 File Offset: 0x00639286
		private void Configuration_OnLoad(Preferences obj)
		{
			this._activeSetConfigKey = obj.Get<string>("PlayerResourcesSet", "New");
			if (this._loadedContent)
			{
				this.SetActiveFromLoadedConfigKey();
			}
		}

		// Token: 0x06004198 RID: 16792 RVA: 0x0063B0AC File Offset: 0x006392AC
		private void Configuration_OnSave(Preferences obj)
		{
			obj.Put("PlayerResourcesSet", this._activeSetConfigKey);
		}

		// Token: 0x06004199 RID: 16793 RVA: 0x0063B0C0 File Offset: 0x006392C0
		public void LoadContent(AssetRequestMode mode)
		{
			this._sets["New"] = new FancyClassicPlayerResourcesDisplaySet("New", "New", "FancyClassic", mode);
			this._sets["Default"] = new ClassicPlayerResourcesDisplaySet("Default", "Default");
			this._sets["HorizontalBarsWithFullText"] = new HorizontalBarsPlayerResourcesDisplaySet("HorizontalBarsWithFullText", "HorizontalBarsWithFullText", "HorizontalBars", mode);
			this._sets["HorizontalBarsWithText"] = new HorizontalBarsPlayerResourcesDisplaySet("HorizontalBarsWithText", "HorizontalBarsWithText", "HorizontalBars", mode);
			this._sets["HorizontalBars"] = new HorizontalBarsPlayerResourcesDisplaySet("HorizontalBars", "HorizontalBars", "HorizontalBars", mode);
			this._sets["NewWithText"] = new FancyClassicPlayerResourcesDisplaySet("NewWithText", "NewWithText", "FancyClassic", mode);
			this._loadedContent = true;
			this.SetActiveFromLoadedConfigKey();
		}

		// Token: 0x0600419A RID: 16794 RVA: 0x0063B1B2 File Offset: 0x006393B2
		public void SetActiveFromLoadedConfigKey()
		{
			this.SetActive(this._activeSetConfigKey);
		}

		// Token: 0x0600419B RID: 16795 RVA: 0x0063B1C0 File Offset: 0x006393C0
		private void SetActive(string name)
		{
			IPlayerResourcesDisplaySet playerResourcesDisplaySet = this._sets.FirstOrDefault((KeyValuePair<string, IPlayerResourcesDisplaySet> pair) => pair.Key == name).Value;
			if (playerResourcesDisplaySet == null)
			{
				playerResourcesDisplaySet = this._sets.Values.First<IPlayerResourcesDisplaySet>();
			}
			this.SetActiveFrame(playerResourcesDisplaySet);
		}

		// Token: 0x0600419C RID: 16796 RVA: 0x0063B215 File Offset: 0x00639415
		private void SetActiveFrame(IPlayerResourcesDisplaySet set)
		{
			this._activeSet = set;
			this._activeSetConfigKey = set.ConfigKey;
			this.ActiveSetKeyName = set.NameKey;
		}

		// Token: 0x0600419D RID: 16797 RVA: 0x0063B236 File Offset: 0x00639436
		public void TryToHoverOverResources()
		{
			this._activeSet.TryToHover();
		}

		// Token: 0x0600419E RID: 16798 RVA: 0x0063B243 File Offset: 0x00639443
		public void Draw()
		{
			this._activeSet.Draw();
		}

		// Token: 0x0600419F RID: 16799 RVA: 0x0063B250 File Offset: 0x00639450
		public void CycleResourceSet()
		{
			IPlayerResourcesDisplaySet lastFrame = null;
			this._sets.Values.FirstOrDefault(delegate(IPlayerResourcesDisplaySet frame)
			{
				if (frame == this._activeSet)
				{
					return true;
				}
				lastFrame = frame;
				return false;
			});
			if (lastFrame == null)
			{
				lastFrame = this._sets.Values.Last<IPlayerResourcesDisplaySet>();
			}
			this.SetActiveFrame(lastFrame);
		}

		// Token: 0x04006D04 RID: 27908
		private Dictionary<string, IPlayerResourcesDisplaySet> _sets = new Dictionary<string, IPlayerResourcesDisplaySet>();

		// Token: 0x04006D05 RID: 27909
		private IPlayerResourcesDisplaySet _activeSet;

		// Token: 0x04006D06 RID: 27910
		private string _activeSetConfigKey;

		// Token: 0x04006D07 RID: 27911
		private bool _loadedContent;
	}
}

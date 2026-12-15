using System;
using System.Collections.Generic;
using System.Linq;
using ReLogic.Content;
using Terraria.IO;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x0200064E RID: 1614
	public class PlayerResourceSetsManager
	{
		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06003955 RID: 14677 RVA: 0x0060C81B File Offset: 0x0060AA1B
		// (set) Token: 0x06003956 RID: 14678 RVA: 0x0060C823 File Offset: 0x0060AA23
		public string ActiveSetKeyName { get; private set; }

		// Token: 0x06003957 RID: 14679 RVA: 0x0060C82C File Offset: 0x0060AA2C
		public void BindTo(Preferences preferences)
		{
			preferences.OnLoad += this.Configuration_OnLoad;
			preferences.OnSave += this.Configuration_OnSave;
		}

		// Token: 0x06003958 RID: 14680 RVA: 0x0060C852 File Offset: 0x0060AA52
		private void Configuration_OnLoad(Preferences obj)
		{
			this._activeSetConfigKey = obj.Get<string>("PlayerResourcesSet", "New");
			if (this._loadedContent)
			{
				this.SetActiveFromLoadedConfigKey();
			}
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x0060C878 File Offset: 0x0060AA78
		private void Configuration_OnSave(Preferences obj)
		{
			obj.Put("PlayerResourcesSet", this._activeSetConfigKey);
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x0060C88C File Offset: 0x0060AA8C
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

		// Token: 0x0600395B RID: 14683 RVA: 0x0060C97E File Offset: 0x0060AB7E
		public void SetActiveFromLoadedConfigKey()
		{
			this.SetActive(this._activeSetConfigKey);
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x0060C98C File Offset: 0x0060AB8C
		private void SetActive(string name)
		{
			IPlayerResourcesDisplaySet playerResourcesDisplaySet = this._sets.FirstOrDefault((KeyValuePair<string, IPlayerResourcesDisplaySet> pair) => pair.Key == name).Value;
			if (playerResourcesDisplaySet == null)
			{
				playerResourcesDisplaySet = this._sets.Values.First<IPlayerResourcesDisplaySet>();
			}
			this.SetActiveFrame(playerResourcesDisplaySet);
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x0060C9E1 File Offset: 0x0060ABE1
		private void SetActiveFrame(IPlayerResourcesDisplaySet set)
		{
			this._activeSet = set;
			this._activeSetConfigKey = set.ConfigKey;
			this.ActiveSetKeyName = set.NameKey;
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x0060CA02 File Offset: 0x0060AC02
		public void TryToHoverOverResources()
		{
			this._activeSet.TryToHover();
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x0060CA0F File Offset: 0x0060AC0F
		public void Draw()
		{
			this._activeSet.Draw();
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x0060CA1C File Offset: 0x0060AC1C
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

		// Token: 0x04006874 RID: 26740
		private Dictionary<string, IPlayerResourcesDisplaySet> _sets = new Dictionary<string, IPlayerResourcesDisplaySet>();

		// Token: 0x04006875 RID: 26741
		private IPlayerResourcesDisplaySet _activeSet;

		// Token: 0x04006876 RID: 26742
		private string _activeSetConfigKey;

		// Token: 0x04006877 RID: 26743
		private bool _loadedContent;
	}
}

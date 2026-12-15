using System;
using System.Collections.Generic;
using System.Linq;
using ReLogic.Content;
using Terraria.IO;

namespace Terraria.DataStructures
{
	// Token: 0x02000A9D RID: 2717
	public abstract class SelectionHolder<TCycleType> where TCycleType : class, IConfigKeyHolder
	{
		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06004F9B RID: 20379 RVA: 0x006D68B2 File Offset: 0x006D4AB2
		// (set) Token: 0x06004F9C RID: 20380 RVA: 0x006D68BA File Offset: 0x006D4ABA
		public string ActiveSelectionKeyName { get; private set; }

		// Token: 0x06004F9D RID: 20381 RVA: 0x006D68C3 File Offset: 0x006D4AC3
		public void BindTo(Preferences preferences)
		{
			preferences.OnLoad += this.Wrapped_Configuration_OnLoad;
			preferences.OnSave += this.Configuration_Save;
		}

		// Token: 0x06004F9E RID: 20382
		protected abstract void Configuration_Save(Preferences obj);

		// Token: 0x06004F9F RID: 20383
		protected abstract void Configuration_OnLoad(Preferences obj);

		// Token: 0x06004FA0 RID: 20384 RVA: 0x006D68EA File Offset: 0x006D4AEA
		protected void Wrapped_Configuration_OnLoad(Preferences obj)
		{
			this.Configuration_OnLoad(obj);
			if (this.LoadedContent)
			{
				this.SetActiveMinimapFromLoadedConfigKey();
			}
		}

		// Token: 0x06004FA1 RID: 20385
		protected abstract void PopulateOptionsAndLoadContent(AssetRequestMode mode);

		// Token: 0x06004FA2 RID: 20386 RVA: 0x006D6901 File Offset: 0x006D4B01
		public void LoadContent(AssetRequestMode mode)
		{
			this.PopulateOptionsAndLoadContent(mode);
			this.LoadedContent = true;
			this.SetActiveMinimapFromLoadedConfigKey();
		}

		// Token: 0x06004FA3 RID: 20387 RVA: 0x006D6918 File Offset: 0x006D4B18
		public void CycleSelection()
		{
			TCycleType lastFrame = default(TCycleType);
			this.Options.Values.FirstOrDefault(delegate(TCycleType frame)
			{
				if (frame == this.ActiveSelection)
				{
					return true;
				}
				lastFrame = frame;
				return false;
			});
			if (lastFrame == null)
			{
				lastFrame = this.Options.Values.Last<TCycleType>();
			}
			this.SetActiveFrame(lastFrame);
		}

		// Token: 0x06004FA4 RID: 20388 RVA: 0x006D698A File Offset: 0x006D4B8A
		public void SetActiveMinimapFromLoadedConfigKey()
		{
			this.SetActiveFrame(this.ActiveSelectionConfigKey);
		}

		// Token: 0x06004FA5 RID: 20389 RVA: 0x006D6998 File Offset: 0x006D4B98
		private void SetActiveFrame(string frameName)
		{
			TCycleType tcycleType = this.Options.FirstOrDefault((KeyValuePair<string, TCycleType> pair) => pair.Key == frameName).Value;
			if (tcycleType == null)
			{
				tcycleType = this.Options.Values.First<TCycleType>();
			}
			this.SetActiveFrame(tcycleType);
		}

		// Token: 0x06004FA6 RID: 20390 RVA: 0x006D69F2 File Offset: 0x006D4BF2
		private void SetActiveFrame(TCycleType frame)
		{
			this.ActiveSelection = frame;
			this.ActiveSelectionConfigKey = frame.ConfigKey;
			this.ActiveSelectionKeyName = frame.NameKey;
		}

		// Token: 0x040076D4 RID: 30420
		protected Dictionary<string, TCycleType> Options = new Dictionary<string, TCycleType>();

		// Token: 0x040076D5 RID: 30421
		protected TCycleType ActiveSelection;

		// Token: 0x040076D6 RID: 30422
		protected string ActiveSelectionConfigKey;

		// Token: 0x040076D7 RID: 30423
		protected bool LoadedContent;
	}
}

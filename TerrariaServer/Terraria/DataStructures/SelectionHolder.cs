using System;
using System.Collections.Generic;
using System.Linq;
using ReLogic.Content;
using Terraria.IO;

namespace Terraria.DataStructures
{
	// Token: 0x02000AC6 RID: 2758
	public abstract class SelectionHolder<TCycleType> where TCycleType : class, IConfigKeyHolder
	{
		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06004FBE RID: 20414 RVA: 0x006D4EE8 File Offset: 0x006D30E8
		// (set) Token: 0x06004FBF RID: 20415 RVA: 0x006D4EF0 File Offset: 0x006D30F0
		public string ActiveSelectionKeyName { get; private set; }

		// Token: 0x06004FC0 RID: 20416 RVA: 0x006D4EF9 File Offset: 0x006D30F9
		public void BindTo(Preferences preferences)
		{
			preferences.OnLoad += this.Wrapped_Configuration_OnLoad;
			preferences.OnSave += this.Configuration_Save;
		}

		// Token: 0x06004FC1 RID: 20417
		protected abstract void Configuration_Save(Preferences obj);

		// Token: 0x06004FC2 RID: 20418
		protected abstract void Configuration_OnLoad(Preferences obj);

		// Token: 0x06004FC3 RID: 20419 RVA: 0x006D4F20 File Offset: 0x006D3120
		protected void Wrapped_Configuration_OnLoad(Preferences obj)
		{
			this.Configuration_OnLoad(obj);
			if (this.LoadedContent)
			{
				this.SetActiveMinimapFromLoadedConfigKey();
			}
		}

		// Token: 0x06004FC4 RID: 20420
		protected abstract void PopulateOptionsAndLoadContent(AssetRequestMode mode);

		// Token: 0x06004FC5 RID: 20421 RVA: 0x006D4F37 File Offset: 0x006D3137
		public void LoadContent(AssetRequestMode mode)
		{
			this.PopulateOptionsAndLoadContent(mode);
			this.LoadedContent = true;
			this.SetActiveMinimapFromLoadedConfigKey();
		}

		// Token: 0x06004FC6 RID: 20422 RVA: 0x006D4F50 File Offset: 0x006D3150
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

		// Token: 0x06004FC7 RID: 20423 RVA: 0x006D4FC2 File Offset: 0x006D31C2
		public void SetActiveMinimapFromLoadedConfigKey()
		{
			this.SetActiveFrame(this.ActiveSelectionConfigKey);
		}

		// Token: 0x06004FC8 RID: 20424 RVA: 0x006D4FD0 File Offset: 0x006D31D0
		private void SetActiveFrame(string frameName)
		{
			TCycleType tcycleType = this.Options.FirstOrDefault((KeyValuePair<string, TCycleType> pair) => pair.Key == frameName).Value;
			if (tcycleType == null)
			{
				tcycleType = this.Options.Values.First<TCycleType>();
			}
			this.SetActiveFrame(tcycleType);
		}

		// Token: 0x06004FC9 RID: 20425 RVA: 0x006D502A File Offset: 0x006D322A
		private void SetActiveFrame(TCycleType frame)
		{
			this.ActiveSelection = frame;
			this.ActiveSelectionConfigKey = frame.ConfigKey;
			this.ActiveSelectionKeyName = frame.NameKey;
		}

		// Token: 0x0400771E RID: 30494
		protected Dictionary<string, TCycleType> Options = new Dictionary<string, TCycleType>();

		// Token: 0x0400771F RID: 30495
		protected TCycleType ActiveSelection;

		// Token: 0x04007720 RID: 30496
		protected string ActiveSelectionConfigKey;

		// Token: 0x04007721 RID: 30497
		protected bool LoadedContent;
	}
}

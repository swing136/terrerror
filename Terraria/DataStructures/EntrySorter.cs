using System;
using System.Collections.Generic;
using Terraria.Localization;

namespace Terraria.DataStructures
{
	// Token: 0x02000A86 RID: 2694
	public class EntrySorter<TEntryType, TStepType> : IComparer<TEntryType> where TEntryType : new() where TStepType : IEntrySortStep<TEntryType>
	{
		// Token: 0x06004F5F RID: 20319 RVA: 0x006D5CB1 File Offset: 0x006D3EB1
		public void AddSortSteps(List<TStepType> sortSteps)
		{
			this.Steps.AddRange(sortSteps);
		}

		// Token: 0x06004F60 RID: 20320 RVA: 0x006D5CC0 File Offset: 0x006D3EC0
		public int Compare(TEntryType x, TEntryType y)
		{
			int num = 0;
			if (this._prioritizedStep != -1)
			{
				TStepType tstepType = this.Steps[this._prioritizedStep];
				num = tstepType.Compare(x, y);
				if (num != 0)
				{
					return num;
				}
			}
			for (int i = 0; i < this.Steps.Count; i++)
			{
				if (i != this._prioritizedStep)
				{
					TStepType tstepType = this.Steps[i];
					num = tstepType.Compare(x, y);
					if (num != 0)
					{
						return num;
					}
				}
			}
			return num;
		}

		// Token: 0x06004F61 RID: 20321 RVA: 0x006D5D41 File Offset: 0x006D3F41
		public void SetPrioritizedStepIndex(int index)
		{
			this._prioritizedStep = index;
		}

		// Token: 0x06004F62 RID: 20322 RVA: 0x006D5D4C File Offset: 0x006D3F4C
		public string GetDisplayName()
		{
			TStepType tstepType = this.Steps[this._prioritizedStep];
			return Language.GetTextValue(tstepType.GetDisplayNameKey());
		}

		// Token: 0x040076A1 RID: 30369
		public List<TStepType> Steps = new List<TStepType>();

		// Token: 0x040076A2 RID: 30370
		private int _prioritizedStep;
	}
}

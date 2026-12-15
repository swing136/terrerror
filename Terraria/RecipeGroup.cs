using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria
{
	// Token: 0x02000078 RID: 120
	public class RecipeGroup
	{
		// Token: 0x06000633 RID: 1587 RVA: 0x0013C411 File Offset: 0x0013A611
		private static Func<string> WithDefaultCombineFormat(string key)
		{
			LocalizedText text = Language.GetText(key);
			return () => RecipeGroup.DefaultCombineFormat.Format(text);
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0013C42F File Offset: 0x0013A62F
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x0013C437 File Offset: 0x0013A637
		public int RegisteredId { get; private set; }

		// Token: 0x06000636 RID: 1590 RVA: 0x0013C440 File Offset: 0x0013A640
		public RecipeGroup(string groupDescriptorKey, params int[] validItems) : this(RecipeGroup.WithDefaultCombineFormat(groupDescriptorKey), validItems)
		{
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0013C450 File Offset: 0x0013A650
		public RecipeGroup(Func<string> getName, params int[] validItems)
		{
			this.RegisteredId = -1;
			this.GetText = getName;
			foreach (int itemID in validItems)
			{
				this.Add(itemID, null);
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0013C4A4 File Offset: 0x0013A6A4
		public RecipeGroup Add(int itemID, Func<bool> isPreferred = null)
		{
			this.ValidItems.Add(itemID);
			this.Items.Add(itemID);
			return this;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0013C4C0 File Offset: 0x0013A6C0
		internal void SortDecraftingEntries()
		{
			this.DecraftItemId = (from e in this.Items
			orderby ContentSamples.ItemsByType[e].value
			select e).First<int>();
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0013C4F7 File Offset: 0x0013A6F7
		public override string ToString()
		{
			return this.GetText();
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0013C504 File Offset: 0x0013A704
		public RecipeGroup Register()
		{
			if (this.RegisteredId >= 0)
			{
				throw new Exception("Already registered");
			}
			int num = RecipeGroup.nextRecipeGroupIndex++;
			this.RegisteredId = num;
			RecipeGroup.recipeGroups.Add(num, this);
			return this;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0013C548 File Offset: 0x0013A748
		public int CountUsableItems(Dictionary<int, int> itemStacksAvailable)
		{
			int num = 0;
			foreach (int key in this.ValidItems)
			{
				int num2;
				if (itemStacksAvailable.TryGetValue(key, out num2))
				{
					num += num2;
				}
			}
			return num;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0013C5A8 File Offset: 0x0013A7A8
		public int GetGroupFakeItemId()
		{
			return this.RegisteredId + RecipeGroup.FakeItemIdOffset;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0013C5B6 File Offset: 0x0013A7B6
		public bool Contains(int itemType)
		{
			return this.ValidItems.Contains(itemType);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0013C5C4 File Offset: 0x0013A7C4
		public int GetPlaceholderItemType()
		{
			return this.Items[0];
		}

		// Token: 0x0400047B RID: 1147
		public static readonly int FakeItemIdOffset = 1000000;

		// Token: 0x0400047C RID: 1148
		public static LocalizedText DefaultCombineFormat = Language.GetText("CombineFormat.RecipeGroup");

		// Token: 0x0400047E RID: 1150
		public Func<string> GetText;

		// Token: 0x0400047F RID: 1151
		public HashSet<int> ValidItems = new HashSet<int>();

		// Token: 0x04000480 RID: 1152
		public List<int> Items = new List<int>();

		// Token: 0x04000481 RID: 1153
		public int DecraftItemId;

		// Token: 0x04000482 RID: 1154
		public static Dictionary<int, RecipeGroup> recipeGroups = new Dictionary<int, RecipeGroup>();

		// Token: 0x04000483 RID: 1155
		public static int nextRecipeGroupIndex;
	}
}

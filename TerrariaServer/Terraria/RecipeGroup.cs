using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria
{
	// Token: 0x020000BB RID: 187
	public class RecipeGroup
	{
		// Token: 0x0600113E RID: 4414 RVA: 0x003E1275 File Offset: 0x003DF475
		private static Func<string> WithDefaultCombineFormat(string key)
		{
			LocalizedText text = Language.GetText(key);
			return () => RecipeGroup.DefaultCombineFormat.Format(text);
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x003E1293 File Offset: 0x003DF493
		// (set) Token: 0x06001140 RID: 4416 RVA: 0x003E129B File Offset: 0x003DF49B
		public int RegisteredId { get; private set; }

		// Token: 0x06001141 RID: 4417 RVA: 0x003E12A4 File Offset: 0x003DF4A4
		public RecipeGroup(string groupDescriptorKey, params int[] validItems) : this(RecipeGroup.WithDefaultCombineFormat(groupDescriptorKey), validItems)
		{
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x003E12B4 File Offset: 0x003DF4B4
		public RecipeGroup(Func<string> getName, params int[] validItems)
		{
			this.RegisteredId = -1;
			this.GetText = getName;
			foreach (int itemID in validItems)
			{
				this.Add(itemID, null);
			}
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x003E1308 File Offset: 0x003DF508
		public RecipeGroup Add(int itemID, Func<bool> isPreferred = null)
		{
			this.ValidItems.Add(itemID);
			this.Items.Add(itemID);
			return this;
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x003E1324 File Offset: 0x003DF524
		internal void SortDecraftingEntries()
		{
			this.DecraftItemId = (from e in this.Items
			orderby ContentSamples.ItemsByType[e].value
			select e).First<int>();
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x003E135B File Offset: 0x003DF55B
		public override string ToString()
		{
			return this.GetText();
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x003E1368 File Offset: 0x003DF568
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

		// Token: 0x06001147 RID: 4423 RVA: 0x003E13AC File Offset: 0x003DF5AC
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

		// Token: 0x06001148 RID: 4424 RVA: 0x003E140C File Offset: 0x003DF60C
		public int GetGroupFakeItemId()
		{
			return this.RegisteredId + RecipeGroup.FakeItemIdOffset;
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x003E141A File Offset: 0x003DF61A
		public bool Contains(int itemType)
		{
			return this.ValidItems.Contains(itemType);
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x003E1428 File Offset: 0x003DF628
		public int GetPlaceholderItemType()
		{
			return this.Items[0];
		}

		// Token: 0x0400116C RID: 4460
		public static readonly int FakeItemIdOffset = 1000000;

		// Token: 0x0400116D RID: 4461
		public static LocalizedText DefaultCombineFormat = Language.GetText("CombineFormat.RecipeGroup");

		// Token: 0x0400116F RID: 4463
		public Func<string> GetText;

		// Token: 0x04001170 RID: 4464
		public HashSet<int> ValidItems = new HashSet<int>();

		// Token: 0x04001171 RID: 4465
		public List<int> Items = new List<int>();

		// Token: 0x04001172 RID: 4466
		public int DecraftItemId;

		// Token: 0x04001173 RID: 4467
		public static Dictionary<int, RecipeGroup> recipeGroups = new Dictionary<int, RecipeGroup>();

		// Token: 0x04001174 RID: 4468
		public static int nextRecipeGroupIndex;
	}
}

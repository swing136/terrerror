using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A92 RID: 2706
	public class RecipeItemCreationContext : ItemCreationContext
	{
		// Token: 0x06004F76 RID: 20342 RVA: 0x006D630B File Offset: 0x006D450B
		public RecipeItemCreationContext(Recipe recipe)
		{
			this.Recipe = recipe;
		}

		// Token: 0x040076BC RID: 30396
		public readonly Recipe Recipe;
	}
}

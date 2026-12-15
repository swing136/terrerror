using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A8D RID: 2701
	public class RecipeItemCreationContext : ItemCreationContext
	{
		// Token: 0x06004F53 RID: 20307 RVA: 0x006D4063 File Offset: 0x006D2263
		public RecipeItemCreationContext(Recipe recipe)
		{
			this.Recipe = recipe;
		}

		// Token: 0x040076A1 RID: 30369
		public readonly Recipe Recipe;
	}
}

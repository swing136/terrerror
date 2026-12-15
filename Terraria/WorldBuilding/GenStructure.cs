using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001CE RID: 462
	public abstract class GenStructure : GenBase
	{
		// Token: 0x06001D90 RID: 7568 RVA: 0x00528A06 File Offset: 0x00526C06
		public virtual bool Place(Point origin, StructureMap structures)
		{
			return this.Place(origin, structures, null);
		}

		// Token: 0x06001D91 RID: 7569
		public abstract bool Place(Point origin, StructureMap structures, GenerationProgress progress);
	}
}

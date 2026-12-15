using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000177 RID: 375
	public abstract class GenStructure : GenBase
	{
		// Token: 0x06001954 RID: 6484 RVA: 0x004F4833 File Offset: 0x004F2A33
		public virtual bool Place(Point origin, StructureMap structures)
		{
			return this.Place(origin, structures, null);
		}

		// Token: 0x06001955 RID: 6485
		public abstract bool Place(Point origin, StructureMap structures, GenerationProgress progress);
	}
}

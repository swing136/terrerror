using System;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200082A RID: 2090
	public struct TagDamageChanges
	{
		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x0600427B RID: 17019 RVA: 0x006427C4 File Offset: 0x006409C4
		public static TagDamageChanges None
		{
			get
			{
				return new TagDamageChanges
				{
					TotalDamageMultiplier = 1f
				};
			}
		}

		// Token: 0x04006DF3 RID: 28147
		public bool AddProjectileTagDamage;

		// Token: 0x04006DF4 RID: 28148
		public int AddedBaseDamage;

		// Token: 0x04006DF5 RID: 28149
		public int AddedFlatDamage;

		// Token: 0x04006DF6 RID: 28150
		public float TotalDamageMultiplier;

		// Token: 0x04006DF7 RID: 28151
		public bool? Crit;
	}
}

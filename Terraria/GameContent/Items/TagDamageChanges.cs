using System;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000931 RID: 2353
	public struct TagDamageChanges
	{
		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060048A0 RID: 18592 RVA: 0x006929C8 File Offset: 0x00690BC8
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

		// Token: 0x04007215 RID: 29205
		public bool AddProjectileTagDamage;

		// Token: 0x04007216 RID: 29206
		public int AddedBaseDamage;

		// Token: 0x04007217 RID: 29207
		public int AddedFlatDamage;

		// Token: 0x04007218 RID: 29208
		public float TotalDamageMultiplier;

		// Token: 0x04007219 RID: 29209
		public bool? Crit;
	}
}

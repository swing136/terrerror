using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Dyes
{
	// Token: 0x020005BE RID: 1470
	public class TwilightHairDyeShaderData : HairShaderData
	{
		// Token: 0x06003350 RID: 13136 RVA: 0x005D504B File Offset: 0x005D324B
		public TwilightHairDyeShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x005D5055 File Offset: 0x005D3255
		public override void Apply(Player player, DrawData? drawData = null)
		{
			if (drawData != null)
			{
				base.UseTargetPosition(Main.screenPosition + drawData.Value.position);
			}
			base.Apply(player, drawData);
		}
	}
}

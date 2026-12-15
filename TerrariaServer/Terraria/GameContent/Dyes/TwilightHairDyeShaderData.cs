using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Dyes
{
	// Token: 0x020006EF RID: 1775
	public class TwilightHairDyeShaderData : HairShaderData
	{
		// Token: 0x06003D91 RID: 15761 RVA: 0x00628294 File Offset: 0x00626494
		public TwilightHairDyeShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06003D92 RID: 15762 RVA: 0x0062829E File Offset: 0x0062649E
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

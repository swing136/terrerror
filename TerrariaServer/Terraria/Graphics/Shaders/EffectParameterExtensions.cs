using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x02000463 RID: 1123
	public static class EffectParameterExtensions
	{
		// Token: 0x06002AEF RID: 10991 RVA: 0x0058DE74 File Offset: 0x0058C074
		public static ShaderData.EffectParameter<T> GetParameter<T>(this Effect effect, string name)
		{
			return ShaderData.EffectParameter<T>.Get(effect.Parameters[name]);
		}
	}
}

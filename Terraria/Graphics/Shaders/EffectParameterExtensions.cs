using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x02000487 RID: 1159
	public static class EffectParameterExtensions
	{
		// Token: 0x06002CCB RID: 11467 RVA: 0x0059EEAC File Offset: 0x0059D0AC
		public static ShaderData.EffectParameter<T> GetParameter<T>(this Effect effect, string name)
		{
			return ShaderData.EffectParameter<T>.Get(effect.Parameters[name]);
		}
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x0200047F RID: 1151
	public class HairShaderDataSet
	{
		// Token: 0x06002C69 RID: 11369 RVA: 0x0059D2EC File Offset: 0x0059B4EC
		public T BindShader<T>(int itemId, T shaderData) where T : HairShaderData
		{
			if (this._shaderDataCount == 255)
			{
				throw new Exception("Too many shaders bound.");
			}
			Dictionary<int, short> shaderLookupDictionary = this._shaderLookupDictionary;
			byte b = this._shaderDataCount + 1;
			this._shaderDataCount = b;
			shaderLookupDictionary[itemId] = (short)b;
			this._shaderData.Add(shaderData);
			return shaderData;
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x0059D341 File Offset: 0x0059B541
		public void Apply(short shaderId, Player player, DrawData? drawData = null)
		{
			if (shaderId != 0 && shaderId <= (short)this._shaderDataCount)
			{
				this._shaderData[(int)(shaderId - 1)].Apply(player, drawData);
				return;
			}
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x0059D37F File Offset: 0x0059B57F
		public Color GetColor(short shaderId, Player player, Color lightColor)
		{
			if (shaderId != 0 && shaderId <= (short)this._shaderDataCount)
			{
				return this._shaderData[(int)(shaderId - 1)].GetColor(player, lightColor);
			}
			return new Color(lightColor.ToVector4() * player.hairColor.ToVector4());
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x0059D3BF File Offset: 0x0059B5BF
		public HairShaderData GetShaderFromItemId(int type)
		{
			if (this._shaderLookupDictionary.ContainsKey(type))
			{
				return this._shaderData[(int)(this._shaderLookupDictionary[type] - 1)];
			}
			return null;
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x0059D3EA File Offset: 0x0059B5EA
		public short GetShaderIdFromItemId(int type)
		{
			if (this._shaderLookupDictionary.ContainsKey(type))
			{
				return this._shaderLookupDictionary[type];
			}
			return -1;
		}

		// Token: 0x04005D09 RID: 23817
		protected List<HairShaderData> _shaderData = new List<HairShaderData>();

		// Token: 0x04005D0A RID: 23818
		protected Dictionary<int, short> _shaderLookupDictionary = new Dictionary<int, short>();

		// Token: 0x04005D0B RID: 23819
		protected byte _shaderDataCount;
	}
}

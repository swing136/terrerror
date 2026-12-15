using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x0200045E RID: 1118
	public class HairShaderDataSet
	{
		// Token: 0x06002AAC RID: 10924 RVA: 0x0058CBCC File Offset: 0x0058ADCC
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

		// Token: 0x06002AAD RID: 10925 RVA: 0x0058CC21 File Offset: 0x0058AE21
		public void Apply(short shaderId, Player player, DrawData? drawData = null)
		{
			if (shaderId != 0 && shaderId <= (short)this._shaderDataCount)
			{
				this._shaderData[(int)(shaderId - 1)].Apply(player, drawData);
				return;
			}
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x0058CC5F File Offset: 0x0058AE5F
		public Color GetColor(short shaderId, Player player, Color lightColor)
		{
			if (shaderId != 0 && shaderId <= (short)this._shaderDataCount)
			{
				return this._shaderData[(int)(shaderId - 1)].GetColor(player, lightColor);
			}
			return new Color(lightColor.ToVector4() * player.hairColor.ToVector4());
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x0058CC9F File Offset: 0x0058AE9F
		public HairShaderData GetShaderFromItemId(int type)
		{
			if (this._shaderLookupDictionary.ContainsKey(type))
			{
				return this._shaderData[(int)(this._shaderLookupDictionary[type] - 1)];
			}
			return null;
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x0058CCCA File Offset: 0x0058AECA
		public short GetShaderIdFromItemId(int type)
		{
			if (this._shaderLookupDictionary.ContainsKey(type))
			{
				return this._shaderLookupDictionary[type];
			}
			return -1;
		}

		// Token: 0x04005BBF RID: 23487
		protected List<HairShaderData> _shaderData = new List<HairShaderData>();

		// Token: 0x04005BC0 RID: 23488
		protected Dictionary<int, short> _shaderLookupDictionary = new Dictionary<int, short>();

		// Token: 0x04005BC1 RID: 23489
		protected byte _shaderDataCount;
	}
}

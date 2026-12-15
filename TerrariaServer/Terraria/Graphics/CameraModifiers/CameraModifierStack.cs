using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004B3 RID: 1203
	public class CameraModifierStack
	{
		// Token: 0x06002CAE RID: 11438 RVA: 0x005A2714 File Offset: 0x005A0914
		public void Add(ICameraModifier modifier)
		{
			this.RemoveIdenticalModifiers(modifier);
			if (!Main.UseScreenShake && modifier.IsAScreenShake)
			{
				return;
			}
			this._modifiers.Add(modifier);
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x005A273C File Offset: 0x005A093C
		private void RemoveIdenticalModifiers(ICameraModifier modifier)
		{
			string uniqueIdentity = modifier.UniqueIdentity;
			if (uniqueIdentity == null)
			{
				return;
			}
			for (int i = this._modifiers.Count - 1; i >= 0; i--)
			{
				if (this._modifiers[i].UniqueIdentity == uniqueIdentity)
				{
					this._modifiers.RemoveAt(i);
				}
			}
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x005A2794 File Offset: 0x005A0994
		public void ApplyTo(ref Vector2 cameraPosition)
		{
			CameraInfo cameraInfo = new CameraInfo(cameraPosition);
			this.ClearFinishedModifiers();
			for (int i = 0; i < this._modifiers.Count; i++)
			{
				this._modifiers[i].Update(ref cameraInfo);
			}
			cameraPosition = cameraInfo.CameraPosition;
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x005A27EC File Offset: 0x005A09EC
		private void ClearFinishedModifiers()
		{
			for (int i = this._modifiers.Count - 1; i >= 0; i--)
			{
				if (this._modifiers[i].Finished)
				{
					this._modifiers.RemoveAt(i);
				}
			}
		}

		// Token: 0x04005DDA RID: 24026
		private List<ICameraModifier> _modifiers = new List<ICameraModifier>();
	}
}

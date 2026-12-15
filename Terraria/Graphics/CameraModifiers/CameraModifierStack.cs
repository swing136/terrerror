using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.CameraModifiers
{
	// Token: 0x020004C7 RID: 1223
	public class CameraModifierStack
	{
		// Token: 0x06002E30 RID: 11824 RVA: 0x005AF396 File Offset: 0x005AD596
		public void Add(ICameraModifier modifier)
		{
			this.RemoveIdenticalModifiers(modifier);
			if (!Main.UseScreenShake && modifier.IsAScreenShake)
			{
				return;
			}
			this._modifiers.Add(modifier);
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x005AF3BC File Offset: 0x005AD5BC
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

		// Token: 0x06002E32 RID: 11826 RVA: 0x005AF414 File Offset: 0x005AD614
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

		// Token: 0x06002E33 RID: 11827 RVA: 0x005AF46C File Offset: 0x005AD66C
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

		// Token: 0x04005EE6 RID: 24294
		private List<ICameraModifier> _modifiers = new List<ICameraModifier>();
	}
}

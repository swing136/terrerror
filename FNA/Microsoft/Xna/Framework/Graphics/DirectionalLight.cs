using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200007C RID: 124
	public sealed class DirectionalLight
	{
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x00024BCC File Offset: 0x00022DCC
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x00024BD4 File Offset: 0x00022DD4
		public Vector3 DiffuseColor
		{
			get
			{
				return this.INTERNAL_diffuseColor;
			}
			set
			{
				this.INTERNAL_diffuseColor = value;
				if (this.Enabled && this.diffuseColorParameter != null)
				{
					this.diffuseColorParameter.SetValue(this.INTERNAL_diffuseColor);
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x00024BFE File Offset: 0x00022DFE
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x00024C06 File Offset: 0x00022E06
		public Vector3 Direction
		{
			get
			{
				return this.INTERNAL_direction;
			}
			set
			{
				this.INTERNAL_direction = value;
				if (this.directionParameter != null)
				{
					this.directionParameter.SetValue(this.INTERNAL_direction);
				}
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x00024C28 File Offset: 0x00022E28
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x00024C30 File Offset: 0x00022E30
		public Vector3 SpecularColor
		{
			get
			{
				return this.INTERNAL_specularColor;
			}
			set
			{
				this.INTERNAL_specularColor = value;
				if (this.Enabled && this.specularColorParameter != null)
				{
					this.specularColorParameter.SetValue(this.INTERNAL_specularColor);
				}
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x00024C5A File Offset: 0x00022E5A
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x00024C64 File Offset: 0x00022E64
		public bool Enabled
		{
			get
			{
				return this.INTERNAL_enabled;
			}
			set
			{
				if (this.INTERNAL_enabled != value)
				{
					this.INTERNAL_enabled = value;
					if (this.INTERNAL_enabled)
					{
						if (this.diffuseColorParameter != null)
						{
							this.diffuseColorParameter.SetValue(this.DiffuseColor);
						}
						if (this.specularColorParameter != null)
						{
							this.specularColorParameter.SetValue(this.SpecularColor);
							return;
						}
					}
					else
					{
						if (this.diffuseColorParameter != null)
						{
							this.diffuseColorParameter.SetValue(Vector3.Zero);
						}
						if (this.specularColorParameter != null)
						{
							this.specularColorParameter.SetValue(Vector3.Zero);
						}
					}
				}
			}
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x00024CEC File Offset: 0x00022EEC
		public DirectionalLight(EffectParameter directionParameter, EffectParameter diffuseColorParameter, EffectParameter specularColorParameter, DirectionalLight cloneSource)
		{
			this.diffuseColorParameter = diffuseColorParameter;
			this.directionParameter = directionParameter;
			this.specularColorParameter = specularColorParameter;
			if (cloneSource != null)
			{
				this.DiffuseColor = cloneSource.DiffuseColor;
				this.Direction = cloneSource.Direction;
				this.SpecularColor = cloneSource.SpecularColor;
				this.Enabled = cloneSource.Enabled;
			}
		}

		// Token: 0x040007C5 RID: 1989
		private Vector3 INTERNAL_diffuseColor;

		// Token: 0x040007C6 RID: 1990
		private Vector3 INTERNAL_direction;

		// Token: 0x040007C7 RID: 1991
		private Vector3 INTERNAL_specularColor;

		// Token: 0x040007C8 RID: 1992
		private bool INTERNAL_enabled;

		// Token: 0x040007C9 RID: 1993
		internal EffectParameter diffuseColorParameter;

		// Token: 0x040007CA RID: 1994
		internal EffectParameter directionParameter;

		// Token: 0x040007CB RID: 1995
		internal EffectParameter specularColorParameter;
	}
}

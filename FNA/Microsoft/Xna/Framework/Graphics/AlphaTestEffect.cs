using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000090 RID: 144
	public class AlphaTestEffect : Effect, IEffectMatrices, IEffectFog
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x0002997C File Offset: 0x00027B7C
		// (set) Token: 0x060011E4 RID: 4580 RVA: 0x00029984 File Offset: 0x00027B84
		public Matrix World
		{
			get
			{
				return this.world;
			}
			set
			{
				this.world = value;
				this.dirtyFlags |= (EffectDirtyFlags.WorldViewProj | EffectDirtyFlags.Fog);
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0002999C File Offset: 0x00027B9C
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x000299A4 File Offset: 0x00027BA4
		public Matrix View
		{
			get
			{
				return this.view;
			}
			set
			{
				this.view = value;
				this.dirtyFlags |= (EffectDirtyFlags.WorldViewProj | EffectDirtyFlags.Fog);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x000299BC File Offset: 0x00027BBC
		// (set) Token: 0x060011E8 RID: 4584 RVA: 0x000299C4 File Offset: 0x00027BC4
		public Matrix Projection
		{
			get
			{
				return this.projection;
			}
			set
			{
				this.projection = value;
				this.dirtyFlags |= EffectDirtyFlags.WorldViewProj;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x000299DB File Offset: 0x00027BDB
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x000299E3 File Offset: 0x00027BE3
		public Vector3 DiffuseColor
		{
			get
			{
				return this.diffuseColor;
			}
			set
			{
				this.diffuseColor = value;
				this.dirtyFlags |= EffectDirtyFlags.MaterialColor;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x000299FA File Offset: 0x00027BFA
		// (set) Token: 0x060011EC RID: 4588 RVA: 0x00029A02 File Offset: 0x00027C02
		public float Alpha
		{
			get
			{
				return this.alpha;
			}
			set
			{
				this.alpha = value;
				this.dirtyFlags |= EffectDirtyFlags.MaterialColor;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x00029A19 File Offset: 0x00027C19
		// (set) Token: 0x060011EE RID: 4590 RVA: 0x00029A21 File Offset: 0x00027C21
		public bool FogEnabled
		{
			get
			{
				return this.fogEnabled;
			}
			set
			{
				if (this.fogEnabled != value)
				{
					this.fogEnabled = value;
					this.dirtyFlags |= (EffectDirtyFlags.FogEnable | EffectDirtyFlags.ShaderIndex);
				}
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060011EF RID: 4591 RVA: 0x00029A45 File Offset: 0x00027C45
		// (set) Token: 0x060011F0 RID: 4592 RVA: 0x00029A4D File Offset: 0x00027C4D
		public float FogStart
		{
			get
			{
				return this.fogStart;
			}
			set
			{
				this.fogStart = value;
				this.dirtyFlags |= EffectDirtyFlags.Fog;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x00029A65 File Offset: 0x00027C65
		// (set) Token: 0x060011F2 RID: 4594 RVA: 0x00029A6D File Offset: 0x00027C6D
		public float FogEnd
		{
			get
			{
				return this.fogEnd;
			}
			set
			{
				this.fogEnd = value;
				this.dirtyFlags |= EffectDirtyFlags.Fog;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x00029A85 File Offset: 0x00027C85
		// (set) Token: 0x060011F4 RID: 4596 RVA: 0x00029A92 File Offset: 0x00027C92
		public Vector3 FogColor
		{
			get
			{
				return this.fogColorParam.GetValueVector3();
			}
			set
			{
				this.fogColorParam.SetValue(value);
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x00029AA0 File Offset: 0x00027CA0
		// (set) Token: 0x060011F6 RID: 4598 RVA: 0x00029AAD File Offset: 0x00027CAD
		public Texture2D Texture
		{
			get
			{
				return this.textureParam.GetValueTexture2D();
			}
			set
			{
				this.textureParam.SetValue(value);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x00029ABB File Offset: 0x00027CBB
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x00029AC3 File Offset: 0x00027CC3
		public bool VertexColorEnabled
		{
			get
			{
				return this.vertexColorEnabled;
			}
			set
			{
				if (this.vertexColorEnabled != value)
				{
					this.vertexColorEnabled = value;
					this.dirtyFlags |= EffectDirtyFlags.ShaderIndex;
				}
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00029AE7 File Offset: 0x00027CE7
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x00029AEF File Offset: 0x00027CEF
		public CompareFunction AlphaFunction
		{
			get
			{
				return this.alphaFunction;
			}
			set
			{
				this.alphaFunction = value;
				this.dirtyFlags |= EffectDirtyFlags.AlphaTest;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x00029B07 File Offset: 0x00027D07
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x00029B0F File Offset: 0x00027D0F
		public int ReferenceAlpha
		{
			get
			{
				return this.referenceAlpha;
			}
			set
			{
				this.referenceAlpha = value;
				this.dirtyFlags |= EffectDirtyFlags.AlphaTest;
			}
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00029B28 File Offset: 0x00027D28
		public AlphaTestEffect(GraphicsDevice device) : base(device, Resources.AlphaTestEffect)
		{
			this.CacheEffectParameters();
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00029B98 File Offset: 0x00027D98
		protected AlphaTestEffect(AlphaTestEffect cloneSource) : base(cloneSource)
		{
			this.CacheEffectParameters();
			this.fogEnabled = cloneSource.fogEnabled;
			this.vertexColorEnabled = cloneSource.vertexColorEnabled;
			this.world = cloneSource.world;
			this.view = cloneSource.view;
			this.projection = cloneSource.projection;
			this.diffuseColor = cloneSource.diffuseColor;
			this.alpha = cloneSource.alpha;
			this.fogStart = cloneSource.fogStart;
			this.fogEnd = cloneSource.fogEnd;
			this.alphaFunction = cloneSource.alphaFunction;
			this.referenceAlpha = cloneSource.referenceAlpha;
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x00029C86 File Offset: 0x00027E86
		public override Effect Clone()
		{
			return new AlphaTestEffect(this);
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x00029C90 File Offset: 0x00027E90
		private void CacheEffectParameters()
		{
			this.textureParam = base.Parameters["Texture"];
			this.diffuseColorParam = base.Parameters["DiffuseColor"];
			this.alphaTestParam = base.Parameters["AlphaTest"];
			this.fogColorParam = base.Parameters["FogColor"];
			this.fogVectorParam = base.Parameters["FogVector"];
			this.worldViewProjParam = base.Parameters["WorldViewProj"];
			this.shaderIndexParam = base.Parameters["ShaderIndex"];
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x00029D38 File Offset: 0x00027F38
		protected internal override void OnApply()
		{
			this.dirtyFlags = EffectHelpers.SetWorldViewProjAndFog(this.dirtyFlags, ref this.world, ref this.view, ref this.projection, ref this.worldView, this.fogEnabled, this.fogStart, this.fogEnd, this.worldViewProjParam, this.fogVectorParam);
			if ((this.dirtyFlags & EffectDirtyFlags.MaterialColor) != (EffectDirtyFlags)0)
			{
				this.diffuseColorParam.SetValue(new Vector4(this.diffuseColor * this.alpha, this.alpha));
				this.dirtyFlags &= ~EffectDirtyFlags.MaterialColor;
			}
			if ((this.dirtyFlags & EffectDirtyFlags.AlphaTest) != (EffectDirtyFlags)0)
			{
				Vector4 value = default(Vector4);
				bool flag = false;
				float num = (float)this.referenceAlpha / 255f;
				switch (this.alphaFunction)
				{
				case CompareFunction.Never:
					value.Z = -1f;
					value.W = -1f;
					goto IL_21D;
				case CompareFunction.Less:
					value.X = num - 0.0019607844f;
					value.Z = 1f;
					value.W = -1f;
					goto IL_21D;
				case CompareFunction.LessEqual:
					value.X = num + 0.0019607844f;
					value.Z = 1f;
					value.W = -1f;
					goto IL_21D;
				case CompareFunction.Equal:
					value.X = num;
					value.Y = 0.0019607844f;
					value.Z = 1f;
					value.W = -1f;
					flag = true;
					goto IL_21D;
				case CompareFunction.GreaterEqual:
					value.X = num - 0.0019607844f;
					value.Z = -1f;
					value.W = 1f;
					goto IL_21D;
				case CompareFunction.Greater:
					value.X = num + 0.0019607844f;
					value.Z = -1f;
					value.W = 1f;
					goto IL_21D;
				case CompareFunction.NotEqual:
					value.X = num;
					value.Y = 0.0019607844f;
					value.Z = -1f;
					value.W = 1f;
					flag = true;
					goto IL_21D;
				}
				value.Z = 1f;
				value.W = 1f;
				IL_21D:
				this.alphaTestParam.SetValue(value);
				this.dirtyFlags &= ~EffectDirtyFlags.AlphaTest;
				if (this.isEqNe != flag)
				{
					this.isEqNe = flag;
					this.dirtyFlags |= EffectDirtyFlags.ShaderIndex;
				}
			}
			if ((this.dirtyFlags & EffectDirtyFlags.ShaderIndex) != (EffectDirtyFlags)0)
			{
				int num2 = 0;
				if (!this.fogEnabled)
				{
					num2++;
				}
				if (this.vertexColorEnabled)
				{
					num2 += 2;
				}
				if (this.isEqNe)
				{
					num2 += 4;
				}
				this.shaderIndexParam.SetValue(num2);
				this.dirtyFlags &= ~EffectDirtyFlags.ShaderIndex;
			}
		}

		// Token: 0x04000820 RID: 2080
		private EffectParameter textureParam;

		// Token: 0x04000821 RID: 2081
		private EffectParameter diffuseColorParam;

		// Token: 0x04000822 RID: 2082
		private EffectParameter alphaTestParam;

		// Token: 0x04000823 RID: 2083
		private EffectParameter fogColorParam;

		// Token: 0x04000824 RID: 2084
		private EffectParameter fogVectorParam;

		// Token: 0x04000825 RID: 2085
		private EffectParameter worldViewProjParam;

		// Token: 0x04000826 RID: 2086
		private EffectParameter shaderIndexParam;

		// Token: 0x04000827 RID: 2087
		private bool fogEnabled;

		// Token: 0x04000828 RID: 2088
		private bool vertexColorEnabled;

		// Token: 0x04000829 RID: 2089
		private Matrix world = Matrix.Identity;

		// Token: 0x0400082A RID: 2090
		private Matrix view = Matrix.Identity;

		// Token: 0x0400082B RID: 2091
		private Matrix projection = Matrix.Identity;

		// Token: 0x0400082C RID: 2092
		private Matrix worldView;

		// Token: 0x0400082D RID: 2093
		private Vector3 diffuseColor = Vector3.One;

		// Token: 0x0400082E RID: 2094
		private float alpha = 1f;

		// Token: 0x0400082F RID: 2095
		private float fogStart;

		// Token: 0x04000830 RID: 2096
		private float fogEnd = 1f;

		// Token: 0x04000831 RID: 2097
		private CompareFunction alphaFunction = CompareFunction.Greater;

		// Token: 0x04000832 RID: 2098
		private int referenceAlpha;

		// Token: 0x04000833 RID: 2099
		private bool isEqNe;

		// Token: 0x04000834 RID: 2100
		private EffectDirtyFlags dirtyFlags = EffectDirtyFlags.All;
	}
}

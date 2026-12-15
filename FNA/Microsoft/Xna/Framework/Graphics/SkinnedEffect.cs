using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000096 RID: 150
	public class SkinnedEffect : Effect, IEffectMatrices, IEffectLights, IEffectFog
	{
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600127C RID: 4732 RVA: 0x0002B771 File Offset: 0x00029971
		// (set) Token: 0x0600127D RID: 4733 RVA: 0x0002B779 File Offset: 0x00029979
		public Matrix World
		{
			get
			{
				return this.world;
			}
			set
			{
				this.world = value;
				this.dirtyFlags |= (EffectDirtyFlags.WorldViewProj | EffectDirtyFlags.World | EffectDirtyFlags.Fog);
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x0002B791 File Offset: 0x00029991
		// (set) Token: 0x0600127F RID: 4735 RVA: 0x0002B799 File Offset: 0x00029999
		public Matrix View
		{
			get
			{
				return this.view;
			}
			set
			{
				this.view = value;
				this.dirtyFlags |= (EffectDirtyFlags.WorldViewProj | EffectDirtyFlags.EyePosition | EffectDirtyFlags.Fog);
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x0002B7B1 File Offset: 0x000299B1
		// (set) Token: 0x06001281 RID: 4737 RVA: 0x0002B7B9 File Offset: 0x000299B9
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

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x0002B7D0 File Offset: 0x000299D0
		// (set) Token: 0x06001283 RID: 4739 RVA: 0x0002B7D8 File Offset: 0x000299D8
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

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x0002B7EF File Offset: 0x000299EF
		// (set) Token: 0x06001285 RID: 4741 RVA: 0x0002B7F7 File Offset: 0x000299F7
		public Vector3 EmissiveColor
		{
			get
			{
				return this.emissiveColor;
			}
			set
			{
				this.emissiveColor = value;
				this.dirtyFlags |= EffectDirtyFlags.MaterialColor;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x0002B80E File Offset: 0x00029A0E
		// (set) Token: 0x06001287 RID: 4743 RVA: 0x0002B81B File Offset: 0x00029A1B
		public Vector3 SpecularColor
		{
			get
			{
				return this.specularColorParam.GetValueVector3();
			}
			set
			{
				this.specularColorParam.SetValue(value);
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x0002B829 File Offset: 0x00029A29
		// (set) Token: 0x06001289 RID: 4745 RVA: 0x0002B836 File Offset: 0x00029A36
		public float SpecularPower
		{
			get
			{
				return this.specularPowerParam.GetValueSingle();
			}
			set
			{
				this.specularPowerParam.SetValue(value);
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x0002B844 File Offset: 0x00029A44
		// (set) Token: 0x0600128B RID: 4747 RVA: 0x0002B84C File Offset: 0x00029A4C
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

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600128C RID: 4748 RVA: 0x0002B863 File Offset: 0x00029A63
		// (set) Token: 0x0600128D RID: 4749 RVA: 0x0002B86B File Offset: 0x00029A6B
		public bool PreferPerPixelLighting
		{
			get
			{
				return this.preferPerPixelLighting;
			}
			set
			{
				if (this.preferPerPixelLighting != value)
				{
					this.preferPerPixelLighting = value;
					this.dirtyFlags |= EffectDirtyFlags.ShaderIndex;
				}
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600128E RID: 4750 RVA: 0x0002B88F File Offset: 0x00029A8F
		// (set) Token: 0x0600128F RID: 4751 RVA: 0x0002B897 File Offset: 0x00029A97
		public Vector3 AmbientLightColor
		{
			get
			{
				return this.ambientLightColor;
			}
			set
			{
				this.ambientLightColor = value;
				this.dirtyFlags |= EffectDirtyFlags.MaterialColor;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x0002B8AE File Offset: 0x00029AAE
		public DirectionalLight DirectionalLight0
		{
			get
			{
				return this.light0;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x0002B8B6 File Offset: 0x00029AB6
		public DirectionalLight DirectionalLight1
		{
			get
			{
				return this.light1;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x0002B8BE File Offset: 0x00029ABE
		public DirectionalLight DirectionalLight2
		{
			get
			{
				return this.light2;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x0002B8C6 File Offset: 0x00029AC6
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x0002B8CE File Offset: 0x00029ACE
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

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x0002B8F2 File Offset: 0x00029AF2
		// (set) Token: 0x06001296 RID: 4758 RVA: 0x0002B8FA File Offset: 0x00029AFA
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

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x0002B912 File Offset: 0x00029B12
		// (set) Token: 0x06001298 RID: 4760 RVA: 0x0002B91A File Offset: 0x00029B1A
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

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x0002B932 File Offset: 0x00029B32
		// (set) Token: 0x0600129A RID: 4762 RVA: 0x0002B93F File Offset: 0x00029B3F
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

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x0002B94D File Offset: 0x00029B4D
		// (set) Token: 0x0600129C RID: 4764 RVA: 0x0002B95A File Offset: 0x00029B5A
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

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x0002B968 File Offset: 0x00029B68
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x0002B970 File Offset: 0x00029B70
		public int WeightsPerVertex
		{
			get
			{
				return this.weightsPerVertex;
			}
			set
			{
				if (value != 1 && value != 2 && value != 4)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.weightsPerVertex = value;
				this.dirtyFlags |= EffectDirtyFlags.ShaderIndex;
			}
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x0002B9A2 File Offset: 0x00029BA2
		public void SetBoneTransforms(Matrix[] boneTransforms)
		{
			if (boneTransforms == null || boneTransforms.Length == 0)
			{
				throw new ArgumentNullException("boneTransforms");
			}
			if (boneTransforms.Length > 72)
			{
				throw new ArgumentException();
			}
			this.bonesParam.SetValue(boneTransforms);
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0002B9D0 File Offset: 0x00029BD0
		public Matrix[] GetBoneTransforms(int count)
		{
			if (count <= 0 || count > 72)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			Matrix[] valueMatrixArray = this.bonesParam.GetValueMatrixArray(count);
			for (int i = 0; i < valueMatrixArray.Length; i++)
			{
				valueMatrixArray[i].M44 = 1f;
			}
			return valueMatrixArray;
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x0002BA1E File Offset: 0x00029C1E
		// (set) Token: 0x060012A2 RID: 4770 RVA: 0x0002BA21 File Offset: 0x00029C21
		bool IEffectLights.LightingEnabled
		{
			get
			{
				return true;
			}
			set
			{
				if (!value)
				{
					throw new NotSupportedException("SkinnedEffect does not support setting LightingEnabled to false.");
				}
			}
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x0002BA34 File Offset: 0x00029C34
		public SkinnedEffect(GraphicsDevice device) : base(device, Resources.SkinnedEffect)
		{
			this.CacheEffectParameters(null);
			this.DirectionalLight0.Enabled = true;
			this.SpecularColor = Vector3.One;
			this.SpecularPower = 16f;
			Matrix[] array = new Matrix[72];
			for (int i = 0; i < 72; i++)
			{
				array[i] = Matrix.Identity;
			}
			this.SetBoneTransforms(array);
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x0002BB04 File Offset: 0x00029D04
		protected SkinnedEffect(SkinnedEffect cloneSource) : base(cloneSource)
		{
			this.CacheEffectParameters(cloneSource);
			this.preferPerPixelLighting = cloneSource.preferPerPixelLighting;
			this.fogEnabled = cloneSource.fogEnabled;
			this.world = cloneSource.world;
			this.view = cloneSource.view;
			this.projection = cloneSource.projection;
			this.diffuseColor = cloneSource.diffuseColor;
			this.emissiveColor = cloneSource.emissiveColor;
			this.ambientLightColor = cloneSource.ambientLightColor;
			this.alpha = cloneSource.alpha;
			this.fogStart = cloneSource.fogStart;
			this.fogEnd = cloneSource.fogEnd;
			this.weightsPerVertex = cloneSource.weightsPerVertex;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x0002BC15 File Offset: 0x00029E15
		public override Effect Clone()
		{
			return new SkinnedEffect(this);
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x0002BC1D File Offset: 0x00029E1D
		public void EnableDefaultLighting()
		{
			this.AmbientLightColor = EffectHelpers.EnableDefaultLighting(this.light0, this.light1, this.light2);
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0002BC3C File Offset: 0x00029E3C
		private void CacheEffectParameters(SkinnedEffect cloneSource)
		{
			this.textureParam = base.Parameters["Texture"];
			this.diffuseColorParam = base.Parameters["DiffuseColor"];
			this.emissiveColorParam = base.Parameters["EmissiveColor"];
			this.specularColorParam = base.Parameters["SpecularColor"];
			this.specularPowerParam = base.Parameters["SpecularPower"];
			this.eyePositionParam = base.Parameters["EyePosition"];
			this.fogColorParam = base.Parameters["FogColor"];
			this.fogVectorParam = base.Parameters["FogVector"];
			this.worldParam = base.Parameters["World"];
			this.worldInverseTransposeParam = base.Parameters["WorldInverseTranspose"];
			this.worldViewProjParam = base.Parameters["WorldViewProj"];
			this.bonesParam = base.Parameters["Bones"];
			this.shaderIndexParam = base.Parameters["ShaderIndex"];
			this.light0 = new DirectionalLight(base.Parameters["DirLight0Direction"], base.Parameters["DirLight0DiffuseColor"], base.Parameters["DirLight0SpecularColor"], (cloneSource != null) ? cloneSource.light0 : null);
			this.light1 = new DirectionalLight(base.Parameters["DirLight1Direction"], base.Parameters["DirLight1DiffuseColor"], base.Parameters["DirLight1SpecularColor"], (cloneSource != null) ? cloneSource.light1 : null);
			this.light2 = new DirectionalLight(base.Parameters["DirLight2Direction"], base.Parameters["DirLight2DiffuseColor"], base.Parameters["DirLight2SpecularColor"], (cloneSource != null) ? cloneSource.light2 : null);
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0002BE3C File Offset: 0x0002A03C
		protected internal override void OnApply()
		{
			this.dirtyFlags = EffectHelpers.SetWorldViewProjAndFog(this.dirtyFlags, ref this.world, ref this.view, ref this.projection, ref this.worldView, this.fogEnabled, this.fogStart, this.fogEnd, this.worldViewProjParam, this.fogVectorParam);
			this.dirtyFlags = EffectHelpers.SetLightingMatrices(this.dirtyFlags, ref this.world, ref this.view, this.worldParam, this.worldInverseTransposeParam, this.eyePositionParam);
			if ((this.dirtyFlags & EffectDirtyFlags.MaterialColor) != (EffectDirtyFlags)0)
			{
				EffectHelpers.SetMaterialColor(true, this.alpha, ref this.diffuseColor, ref this.emissiveColor, ref this.ambientLightColor, this.diffuseColorParam, this.emissiveColorParam);
				this.dirtyFlags &= ~EffectDirtyFlags.MaterialColor;
			}
			bool flag = !this.light1.Enabled && !this.light2.Enabled;
			if (this.oneLight != flag)
			{
				this.oneLight = flag;
				this.dirtyFlags |= EffectDirtyFlags.ShaderIndex;
			}
			if ((this.dirtyFlags & EffectDirtyFlags.ShaderIndex) != (EffectDirtyFlags)0)
			{
				int num = 0;
				if (!this.fogEnabled)
				{
					num++;
				}
				if (this.weightsPerVertex == 2)
				{
					num += 2;
				}
				else if (this.weightsPerVertex == 4)
				{
					num += 4;
				}
				if (this.preferPerPixelLighting)
				{
					num += 12;
				}
				else if (this.oneLight)
				{
					num += 6;
				}
				this.shaderIndexParam.SetValue(num);
				this.dirtyFlags &= ~EffectDirtyFlags.ShaderIndex;
			}
		}

		// Token: 0x04000891 RID: 2193
		public const int MaxBones = 72;

		// Token: 0x04000892 RID: 2194
		private EffectParameter textureParam;

		// Token: 0x04000893 RID: 2195
		private EffectParameter diffuseColorParam;

		// Token: 0x04000894 RID: 2196
		private EffectParameter emissiveColorParam;

		// Token: 0x04000895 RID: 2197
		private EffectParameter specularColorParam;

		// Token: 0x04000896 RID: 2198
		private EffectParameter specularPowerParam;

		// Token: 0x04000897 RID: 2199
		private EffectParameter eyePositionParam;

		// Token: 0x04000898 RID: 2200
		private EffectParameter fogColorParam;

		// Token: 0x04000899 RID: 2201
		private EffectParameter fogVectorParam;

		// Token: 0x0400089A RID: 2202
		private EffectParameter worldParam;

		// Token: 0x0400089B RID: 2203
		private EffectParameter worldInverseTransposeParam;

		// Token: 0x0400089C RID: 2204
		private EffectParameter worldViewProjParam;

		// Token: 0x0400089D RID: 2205
		private EffectParameter bonesParam;

		// Token: 0x0400089E RID: 2206
		private EffectParameter shaderIndexParam;

		// Token: 0x0400089F RID: 2207
		private bool preferPerPixelLighting;

		// Token: 0x040008A0 RID: 2208
		private bool oneLight;

		// Token: 0x040008A1 RID: 2209
		private bool fogEnabled;

		// Token: 0x040008A2 RID: 2210
		private Matrix world = Matrix.Identity;

		// Token: 0x040008A3 RID: 2211
		private Matrix view = Matrix.Identity;

		// Token: 0x040008A4 RID: 2212
		private Matrix projection = Matrix.Identity;

		// Token: 0x040008A5 RID: 2213
		private Matrix worldView;

		// Token: 0x040008A6 RID: 2214
		private Vector3 diffuseColor = Vector3.One;

		// Token: 0x040008A7 RID: 2215
		private Vector3 emissiveColor = Vector3.Zero;

		// Token: 0x040008A8 RID: 2216
		private Vector3 ambientLightColor = Vector3.Zero;

		// Token: 0x040008A9 RID: 2217
		private float alpha = 1f;

		// Token: 0x040008AA RID: 2218
		private DirectionalLight light0;

		// Token: 0x040008AB RID: 2219
		private DirectionalLight light1;

		// Token: 0x040008AC RID: 2220
		private DirectionalLight light2;

		// Token: 0x040008AD RID: 2221
		private float fogStart;

		// Token: 0x040008AE RID: 2222
		private float fogEnd = 1f;

		// Token: 0x040008AF RID: 2223
		private int weightsPerVertex = 4;

		// Token: 0x040008B0 RID: 2224
		private EffectDirtyFlags dirtyFlags = EffectDirtyFlags.All;
	}
}

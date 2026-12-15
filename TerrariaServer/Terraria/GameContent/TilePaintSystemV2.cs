using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent
{
	// Token: 0x020004FB RID: 1275
	public class TilePaintSystemV2
	{
		// Token: 0x06002F2B RID: 12075 RVA: 0x005B4614 File Offset: 0x005B2814
		public void Reset()
		{
			foreach (TilePaintSystemV2.TileRenderTargetHolder tileRenderTargetHolder in this._tilesRenders.Values)
			{
				tileRenderTargetHolder.Clear();
			}
			this._tilesRenders.Clear();
			foreach (TilePaintSystemV2.CageTopRenderTargetHolder cageTopRenderTargetHolder in this._cageTopRenders.Values)
			{
				cageTopRenderTargetHolder.Clear();
			}
			this._cageTopRenders.Clear();
			foreach (TilePaintSystemV2.WallRenderTargetHolder wallRenderTargetHolder in this._wallsRenders.Values)
			{
				wallRenderTargetHolder.Clear();
			}
			this._wallsRenders.Clear();
			foreach (TilePaintSystemV2.TreeTopRenderTargetHolder treeTopRenderTargetHolder in this._treeTopRenders.Values)
			{
				treeTopRenderTargetHolder.Clear();
			}
			this._treeTopRenders.Clear();
			foreach (TilePaintSystemV2.TreeBranchTargetHolder treeBranchTargetHolder in this._treeBranchRenders.Values)
			{
				treeBranchTargetHolder.Clear();
			}
			this._treeBranchRenders.Clear();
			foreach (TilePaintSystemV2.ARenderTargetHolder arenderTargetHolder in this._requests)
			{
				arenderTargetHolder.Clear();
			}
			this._requests.Clear();
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x005B47FC File Offset: 0x005B29FC
		public void RequestTile(ref TilePaintSystemV2.TileVariationkey lookupKey)
		{
			TilePaintSystemV2.TileRenderTargetHolder tileRenderTargetHolder;
			if (!this._tilesRenders.TryGetValue(lookupKey, out tileRenderTargetHolder))
			{
				tileRenderTargetHolder = new TilePaintSystemV2.TileRenderTargetHolder
				{
					Key = lookupKey
				};
				this._tilesRenders.Add(lookupKey, tileRenderTargetHolder);
			}
			if (tileRenderTargetHolder.IsReady)
			{
				return;
			}
			this._requests.Add(tileRenderTargetHolder);
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x005B4858 File Offset: 0x005B2A58
		public void RequestCageTop(ref TilePaintSystemV2.CageTopVariationkey lookupKey)
		{
			TilePaintSystemV2.CageTopRenderTargetHolder cageTopRenderTargetHolder;
			if (!this._cageTopRenders.TryGetValue(lookupKey, out cageTopRenderTargetHolder))
			{
				cageTopRenderTargetHolder = new TilePaintSystemV2.CageTopRenderTargetHolder
				{
					Key = lookupKey
				};
				this._cageTopRenders.Add(lookupKey, cageTopRenderTargetHolder);
			}
			if (cageTopRenderTargetHolder.IsReady)
			{
				return;
			}
			this._requests.Add(cageTopRenderTargetHolder);
		}

		// Token: 0x06002F2E RID: 12078 RVA: 0x005B48B4 File Offset: 0x005B2AB4
		private void RequestTile_CheckForRelatedTileRequests(ref TilePaintSystemV2.TileVariationkey lookupKey)
		{
			if (lookupKey.TileType == 83)
			{
				TilePaintSystemV2.TileVariationkey tileVariationkey = new TilePaintSystemV2.TileVariationkey
				{
					TileType = 84,
					TileStyle = lookupKey.TileStyle,
					PaintColor = lookupKey.PaintColor
				};
				this.RequestTile(ref tileVariationkey);
			}
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x005B4900 File Offset: 0x005B2B00
		public void RequestWall(ref TilePaintSystemV2.WallVariationKey lookupKey)
		{
			TilePaintSystemV2.WallRenderTargetHolder wallRenderTargetHolder;
			if (!this._wallsRenders.TryGetValue(lookupKey, out wallRenderTargetHolder))
			{
				wallRenderTargetHolder = new TilePaintSystemV2.WallRenderTargetHolder
				{
					Key = lookupKey
				};
				this._wallsRenders.Add(lookupKey, wallRenderTargetHolder);
			}
			if (wallRenderTargetHolder.IsReady)
			{
				return;
			}
			this._requests.Add(wallRenderTargetHolder);
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x005B495C File Offset: 0x005B2B5C
		public void RequestTreeTop(ref TilePaintSystemV2.TreeFoliageVariantKey lookupKey)
		{
			TilePaintSystemV2.TreeTopRenderTargetHolder treeTopRenderTargetHolder;
			if (!this._treeTopRenders.TryGetValue(lookupKey, out treeTopRenderTargetHolder))
			{
				treeTopRenderTargetHolder = new TilePaintSystemV2.TreeTopRenderTargetHolder
				{
					Key = lookupKey
				};
				this._treeTopRenders.Add(lookupKey, treeTopRenderTargetHolder);
			}
			if (treeTopRenderTargetHolder.IsReady)
			{
				return;
			}
			this._requests.Add(treeTopRenderTargetHolder);
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x005B49B8 File Offset: 0x005B2BB8
		public void RequestTreeBranch(ref TilePaintSystemV2.TreeFoliageVariantKey lookupKey)
		{
			TilePaintSystemV2.TreeBranchTargetHolder treeBranchTargetHolder;
			if (!this._treeBranchRenders.TryGetValue(lookupKey, out treeBranchTargetHolder))
			{
				treeBranchTargetHolder = new TilePaintSystemV2.TreeBranchTargetHolder
				{
					Key = lookupKey
				};
				this._treeBranchRenders.Add(lookupKey, treeBranchTargetHolder);
			}
			if (treeBranchTargetHolder.IsReady)
			{
				return;
			}
			this._requests.Add(treeBranchTargetHolder);
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x005B4A14 File Offset: 0x005B2C14
		public Texture2D TryGetTileAndRequestIfNotReady(int tileType, int tileStyle, int paintColor)
		{
			TilePaintSystemV2.TileVariationkey key = new TilePaintSystemV2.TileVariationkey
			{
				TileType = tileType,
				TileStyle = tileStyle,
				PaintColor = paintColor
			};
			TilePaintSystemV2.TileRenderTargetHolder tileRenderTargetHolder;
			if (this._tilesRenders.TryGetValue(key, out tileRenderTargetHolder) && tileRenderTargetHolder.IsReady)
			{
				return tileRenderTargetHolder.Target;
			}
			this.RequestTile(ref key);
			return null;
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x005B4A6C File Offset: 0x005B2C6C
		public Texture2D TryGetCageTopAndRequestIfNotReady(int cageStyle, int paintColor)
		{
			TilePaintSystemV2.CageTopVariationkey key = new TilePaintSystemV2.CageTopVariationkey
			{
				CageStyle = cageStyle,
				PaintColor = paintColor
			};
			TilePaintSystemV2.CageTopRenderTargetHolder cageTopRenderTargetHolder;
			if (this._cageTopRenders.TryGetValue(key, out cageTopRenderTargetHolder) && cageTopRenderTargetHolder.IsReady)
			{
				return cageTopRenderTargetHolder.Target;
			}
			this.RequestCageTop(ref key);
			return null;
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x005B4ABC File Offset: 0x005B2CBC
		public Texture2D TryGetWallAndRequestIfNotReady(int wallType, int paintColor)
		{
			TilePaintSystemV2.WallVariationKey key = new TilePaintSystemV2.WallVariationKey
			{
				WallType = wallType,
				PaintColor = paintColor
			};
			TilePaintSystemV2.WallRenderTargetHolder wallRenderTargetHolder;
			if (this._wallsRenders.TryGetValue(key, out wallRenderTargetHolder) && wallRenderTargetHolder.IsReady)
			{
				return wallRenderTargetHolder.Target;
			}
			this.RequestWall(ref key);
			return null;
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x005B4B0C File Offset: 0x005B2D0C
		public Texture2D TryGetTreeTopAndRequestIfNotReady(int treeTopIndex, int treeTopStyle, int paintColor)
		{
			TilePaintSystemV2.TreeFoliageVariantKey key = new TilePaintSystemV2.TreeFoliageVariantKey
			{
				TextureIndex = treeTopIndex,
				TextureStyle = treeTopStyle,
				PaintColor = paintColor
			};
			TilePaintSystemV2.TreeTopRenderTargetHolder treeTopRenderTargetHolder;
			if (this._treeTopRenders.TryGetValue(key, out treeTopRenderTargetHolder) && treeTopRenderTargetHolder.IsReady)
			{
				return treeTopRenderTargetHolder.Target;
			}
			this.RequestTreeTop(ref key);
			return null;
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x005B4B64 File Offset: 0x005B2D64
		public Texture2D TryGetTreeBranchAndRequestIfNotReady(int treeTopIndex, int treeTopStyle, int paintColor)
		{
			TilePaintSystemV2.TreeFoliageVariantKey key = new TilePaintSystemV2.TreeFoliageVariantKey
			{
				TextureIndex = treeTopIndex,
				TextureStyle = treeTopStyle,
				PaintColor = paintColor
			};
			TilePaintSystemV2.TreeBranchTargetHolder treeBranchTargetHolder;
			if (this._treeBranchRenders.TryGetValue(key, out treeBranchTargetHolder) && treeBranchTargetHolder.IsReady)
			{
				return treeBranchTargetHolder.Target;
			}
			this.RequestTreeBranch(ref key);
			return null;
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x005B4BBC File Offset: 0x005B2DBC
		public void PrepareAllRequests()
		{
			if (this._requests.Count == 0)
			{
				return;
			}
			for (int i = 0; i < this._requests.Count; i++)
			{
				this._requests[i].Prepare();
			}
			this._requests.Clear();
		}

		// Token: 0x04005FAD RID: 24493
		private Dictionary<TilePaintSystemV2.CageTopVariationkey, TilePaintSystemV2.CageTopRenderTargetHolder> _cageTopRenders = new Dictionary<TilePaintSystemV2.CageTopVariationkey, TilePaintSystemV2.CageTopRenderTargetHolder>();

		// Token: 0x04005FAE RID: 24494
		private Dictionary<TilePaintSystemV2.TileVariationkey, TilePaintSystemV2.TileRenderTargetHolder> _tilesRenders = new Dictionary<TilePaintSystemV2.TileVariationkey, TilePaintSystemV2.TileRenderTargetHolder>();

		// Token: 0x04005FAF RID: 24495
		private Dictionary<TilePaintSystemV2.WallVariationKey, TilePaintSystemV2.WallRenderTargetHolder> _wallsRenders = new Dictionary<TilePaintSystemV2.WallVariationKey, TilePaintSystemV2.WallRenderTargetHolder>();

		// Token: 0x04005FB0 RID: 24496
		private Dictionary<TilePaintSystemV2.TreeFoliageVariantKey, TilePaintSystemV2.TreeTopRenderTargetHolder> _treeTopRenders = new Dictionary<TilePaintSystemV2.TreeFoliageVariantKey, TilePaintSystemV2.TreeTopRenderTargetHolder>();

		// Token: 0x04005FB1 RID: 24497
		private Dictionary<TilePaintSystemV2.TreeFoliageVariantKey, TilePaintSystemV2.TreeBranchTargetHolder> _treeBranchRenders = new Dictionary<TilePaintSystemV2.TreeFoliageVariantKey, TilePaintSystemV2.TreeBranchTargetHolder>();

		// Token: 0x04005FB2 RID: 24498
		private List<TilePaintSystemV2.ARenderTargetHolder> _requests = new List<TilePaintSystemV2.ARenderTargetHolder>();

		// Token: 0x020004FC RID: 1276
		public abstract class ARenderTargetHolder
		{
			// Token: 0x17000409 RID: 1033
			// (get) Token: 0x06002F39 RID: 12089 RVA: 0x005B4C61 File Offset: 0x005B2E61
			public bool IsReady
			{
				get
				{
					return this._wasPrepared;
				}
			}

			// Token: 0x06002F3A RID: 12090
			public abstract void Prepare();

			// Token: 0x06002F3B RID: 12091
			public abstract void PrepareShader();

			// Token: 0x06002F3C RID: 12092 RVA: 0x005B4C69 File Offset: 0x005B2E69
			public void Clear()
			{
				if (this.Target != null && !this.Target.IsDisposed)
				{
					this.Target.Dispose();
				}
			}

			// Token: 0x06002F3D RID: 12093 RVA: 0x005B4C8C File Offset: 0x005B2E8C
			protected void PrepareTextureIfNecessary(Texture2D originalTexture, Rectangle? sourceRect = null)
			{
				if (this.Target != null && !this.Target.IsContentLost)
				{
					return;
				}
				Main instance = Main.instance;
				if (sourceRect == null)
				{
					sourceRect = new Rectangle?(originalTexture.Frame(1, 1, 0, 0, 0, 0));
				}
				this.Target = new RenderTarget2D(instance.GraphicsDevice, sourceRect.Value.Width, sourceRect.Value.Height, false, instance.GraphicsDevice.PresentationParameters.BackBufferFormat, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
				this.Target.ContentLost += this.Target_ContentLost;
				this.Target.Disposing += this.Target_Disposing;
				this.Target.Name = originalTexture.Name;
				instance.GraphicsDevice.SetRenderTarget(this.Target);
				instance.GraphicsDevice.Clear(Color.Transparent);
				Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);
				this.PrepareShader();
				Rectangle value = sourceRect.Value;
				value.X = 0;
				value.Y = 0;
				Main.spriteBatch.Draw(originalTexture, value, Color.White);
				Main.spriteBatch.End();
				instance.GraphicsDevice.SetRenderTarget(null);
				this._wasPrepared = true;
			}

			// Token: 0x06002F3E RID: 12094 RVA: 0x005B4DCA File Offset: 0x005B2FCA
			private void Target_Disposing(object sender, EventArgs e)
			{
				this._wasPrepared = false;
				this.Target = null;
			}

			// Token: 0x06002F3F RID: 12095 RVA: 0x005B4DDA File Offset: 0x005B2FDA
			private void Target_ContentLost(object sender, EventArgs e)
			{
				this._wasPrepared = false;
			}

			// Token: 0x06002F40 RID: 12096 RVA: 0x005B4DE4 File Offset: 0x005B2FE4
			protected void PrepareShader(int paintColor, TreePaintingSettings settings)
			{
				Effect tileShader = Main.tileShader;
				tileShader.Parameters["leafHueTestOffset"].SetValue(settings.HueTestOffset);
				tileShader.Parameters["leafMinHue"].SetValue(settings.SpecialGroupMinimalHueValue);
				tileShader.Parameters["leafMaxHue"].SetValue(settings.SpecialGroupMaximumHueValue);
				tileShader.Parameters["leafMinSat"].SetValue(settings.SpecialGroupMinimumSaturationValue);
				tileShader.Parameters["leafMaxSat"].SetValue(settings.SpecialGroupMaximumSaturationValue);
				tileShader.Parameters["invertSpecialGroupResult"].SetValue(settings.InvertSpecialGroupResult);
				int index = Main.ConvertPaintIdToTileShaderIndex(paintColor, settings.UseSpecialGroups, settings.UseWallShaderHacks);
				tileShader.CurrentTechnique.Passes[index].Apply();
				RenderTarget2D target = this.Target;
				target.Name = target.Name + " paint: " + paintColor;
			}

			// Token: 0x04005FB3 RID: 24499
			public RenderTarget2D Target;

			// Token: 0x04005FB4 RID: 24500
			protected bool _wasPrepared;
		}

		// Token: 0x020004FD RID: 1277
		public class TreeTopRenderTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x06002F42 RID: 12098 RVA: 0x005B4EE4 File Offset: 0x005B30E4
			public override void Prepare()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(TextureAssets.TreeTop[this.Key.TextureIndex].Name, 1);
				base.PrepareTextureIfNecessary(asset.Value, null);
			}

			// Token: 0x06002F43 RID: 12099 RVA: 0x005B4F28 File Offset: 0x005B3128
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetTreeFoliageSettings(this.Key.TextureIndex, this.Key.TextureStyle));
			}

			// Token: 0x04005FB5 RID: 24501
			public TilePaintSystemV2.TreeFoliageVariantKey Key;
		}

		// Token: 0x020004FE RID: 1278
		public class TreeBranchTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x06002F45 RID: 12101 RVA: 0x005B4F60 File Offset: 0x005B3160
			public override void Prepare()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(TextureAssets.TreeBranch[this.Key.TextureIndex].Name, 1);
				base.PrepareTextureIfNecessary(asset.Value, null);
			}

			// Token: 0x06002F46 RID: 12102 RVA: 0x005B4FA4 File Offset: 0x005B31A4
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetTreeFoliageSettings(this.Key.TextureIndex, this.Key.TextureStyle));
			}

			// Token: 0x04005FB6 RID: 24502
			public TilePaintSystemV2.TreeFoliageVariantKey Key;
		}

		// Token: 0x020004FF RID: 1279
		public class TileRenderTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x06002F48 RID: 12104 RVA: 0x005B4FD4 File Offset: 0x005B31D4
			public override void Prepare()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(TextureAssets.Tile[this.Key.TileType].Name, 1);
				base.PrepareTextureIfNecessary(asset.Value, null);
			}

			// Token: 0x06002F49 RID: 12105 RVA: 0x005B5018 File Offset: 0x005B3218
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetTileSettings(this.Key.TileType, this.Key.TileStyle));
			}

			// Token: 0x04005FB7 RID: 24503
			public TilePaintSystemV2.TileVariationkey Key;
		}

		// Token: 0x02000500 RID: 1280
		public class CageTopRenderTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x06002F4B RID: 12107 RVA: 0x005B5048 File Offset: 0x005B3248
			public override void Prepare()
			{
				base.PrepareTextureIfNecessary(TextureAssets.CageTop[this.Key.CageStyle].Value, null);
			}

			// Token: 0x06002F4C RID: 12108 RVA: 0x005B507A File Offset: 0x005B327A
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetCageTopSettings());
			}

			// Token: 0x04005FB8 RID: 24504
			public TilePaintSystemV2.CageTopVariationkey Key;
		}

		// Token: 0x02000501 RID: 1281
		public class WallRenderTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x06002F4E RID: 12110 RVA: 0x005B5094 File Offset: 0x005B3294
			public override void Prepare()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(TextureAssets.Wall[this.Key.WallType].Name, 1);
				base.PrepareTextureIfNecessary(asset.Value, null);
			}

			// Token: 0x06002F4F RID: 12111 RVA: 0x005B50D8 File Offset: 0x005B32D8
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetWallSettings(this.Key.WallType));
			}

			// Token: 0x04005FB9 RID: 24505
			public TilePaintSystemV2.WallVariationKey Key;
		}

		// Token: 0x02000502 RID: 1282
		public struct TileVariationkey : IEquatable<TilePaintSystemV2.TileVariationkey>
		{
			// Token: 0x06002F51 RID: 12113 RVA: 0x005B50FB File Offset: 0x005B32FB
			public bool Equals(TilePaintSystemV2.TileVariationkey other)
			{
				return this.TileType == other.TileType && this.TileStyle == other.TileStyle && this.PaintColor == other.PaintColor;
			}

			// Token: 0x06002F52 RID: 12114 RVA: 0x005B5129 File Offset: 0x005B3329
			public override bool Equals(object obj)
			{
				return obj is TilePaintSystemV2.TileVariationkey && this.Equals((TilePaintSystemV2.TileVariationkey)obj);
			}

			// Token: 0x06002F53 RID: 12115 RVA: 0x005B5141 File Offset: 0x005B3341
			public override int GetHashCode()
			{
				return (this.TileType * 397 ^ this.TileStyle) * 397 ^ this.PaintColor;
			}

			// Token: 0x06002F54 RID: 12116 RVA: 0x005B5163 File Offset: 0x005B3363
			public static bool operator ==(TilePaintSystemV2.TileVariationkey left, TilePaintSystemV2.TileVariationkey right)
			{
				return left.Equals(right);
			}

			// Token: 0x06002F55 RID: 12117 RVA: 0x005B516D File Offset: 0x005B336D
			public static bool operator !=(TilePaintSystemV2.TileVariationkey left, TilePaintSystemV2.TileVariationkey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x04005FBA RID: 24506
			public int TileType;

			// Token: 0x04005FBB RID: 24507
			public int TileStyle;

			// Token: 0x04005FBC RID: 24508
			public int PaintColor;
		}

		// Token: 0x02000503 RID: 1283
		public struct WallVariationKey : IEquatable<TilePaintSystemV2.WallVariationKey>
		{
			// Token: 0x06002F56 RID: 12118 RVA: 0x005B517A File Offset: 0x005B337A
			public bool Equals(TilePaintSystemV2.WallVariationKey other)
			{
				return this.WallType == other.WallType && this.PaintColor == other.PaintColor;
			}

			// Token: 0x06002F57 RID: 12119 RVA: 0x005B519A File Offset: 0x005B339A
			public override bool Equals(object obj)
			{
				return obj is TilePaintSystemV2.WallVariationKey && this.Equals((TilePaintSystemV2.WallVariationKey)obj);
			}

			// Token: 0x06002F58 RID: 12120 RVA: 0x005B51B2 File Offset: 0x005B33B2
			public override int GetHashCode()
			{
				return this.WallType * 397 ^ this.PaintColor;
			}

			// Token: 0x06002F59 RID: 12121 RVA: 0x005B51C7 File Offset: 0x005B33C7
			public static bool operator ==(TilePaintSystemV2.WallVariationKey left, TilePaintSystemV2.WallVariationKey right)
			{
				return left.Equals(right);
			}

			// Token: 0x06002F5A RID: 12122 RVA: 0x005B51D1 File Offset: 0x005B33D1
			public static bool operator !=(TilePaintSystemV2.WallVariationKey left, TilePaintSystemV2.WallVariationKey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x04005FBD RID: 24509
			public int WallType;

			// Token: 0x04005FBE RID: 24510
			public int PaintColor;
		}

		// Token: 0x02000504 RID: 1284
		public struct TreeFoliageVariantKey : IEquatable<TilePaintSystemV2.TreeFoliageVariantKey>
		{
			// Token: 0x06002F5B RID: 12123 RVA: 0x005B51DE File Offset: 0x005B33DE
			public bool Equals(TilePaintSystemV2.TreeFoliageVariantKey other)
			{
				return this.TextureIndex == other.TextureIndex && this.TextureStyle == other.TextureStyle && this.PaintColor == other.PaintColor;
			}

			// Token: 0x06002F5C RID: 12124 RVA: 0x005B520C File Offset: 0x005B340C
			public override bool Equals(object obj)
			{
				return obj is TilePaintSystemV2.TreeFoliageVariantKey && this.Equals((TilePaintSystemV2.TreeFoliageVariantKey)obj);
			}

			// Token: 0x06002F5D RID: 12125 RVA: 0x005B5224 File Offset: 0x005B3424
			public override int GetHashCode()
			{
				return (this.TextureIndex * 397 ^ this.TextureStyle) * 397 ^ this.PaintColor;
			}

			// Token: 0x06002F5E RID: 12126 RVA: 0x005B5246 File Offset: 0x005B3446
			public static bool operator ==(TilePaintSystemV2.TreeFoliageVariantKey left, TilePaintSystemV2.TreeFoliageVariantKey right)
			{
				return left.Equals(right);
			}

			// Token: 0x06002F5F RID: 12127 RVA: 0x005B5250 File Offset: 0x005B3450
			public static bool operator !=(TilePaintSystemV2.TreeFoliageVariantKey left, TilePaintSystemV2.TreeFoliageVariantKey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x04005FBF RID: 24511
			public int TextureIndex;

			// Token: 0x04005FC0 RID: 24512
			public int TextureStyle;

			// Token: 0x04005FC1 RID: 24513
			public int PaintColor;
		}

		// Token: 0x02000505 RID: 1285
		public struct CageTopVariationkey
		{
			// Token: 0x06002F60 RID: 12128 RVA: 0x005B525D File Offset: 0x005B345D
			public bool Equals(TilePaintSystemV2.CageTopVariationkey other)
			{
				return this.CageStyle == other.CageStyle && this.PaintColor == other.PaintColor;
			}

			// Token: 0x06002F61 RID: 12129 RVA: 0x005B527D File Offset: 0x005B347D
			public override bool Equals(object obj)
			{
				return obj is TilePaintSystemV2.CageTopVariationkey && this.Equals((TilePaintSystemV2.CageTopVariationkey)obj);
			}

			// Token: 0x06002F62 RID: 12130 RVA: 0x005B5295 File Offset: 0x005B3495
			public override int GetHashCode()
			{
				return this.CageStyle * 397 ^ this.PaintColor;
			}

			// Token: 0x06002F63 RID: 12131 RVA: 0x005B52AA File Offset: 0x005B34AA
			public static bool operator ==(TilePaintSystemV2.CageTopVariationkey left, TilePaintSystemV2.CageTopVariationkey right)
			{
				return left.Equals(right);
			}

			// Token: 0x06002F64 RID: 12132 RVA: 0x005B52B4 File Offset: 0x005B34B4
			public static bool operator !=(TilePaintSystemV2.CageTopVariationkey left, TilePaintSystemV2.CageTopVariationkey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x04005FC2 RID: 24514
			public int CageStyle;

			// Token: 0x04005FC3 RID: 24515
			public int PaintColor;
		}
	}
}

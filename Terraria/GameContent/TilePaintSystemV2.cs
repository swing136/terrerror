using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent
{
	// Token: 0x02000557 RID: 1367
	public class TilePaintSystemV2
	{
		// Token: 0x060030D6 RID: 12502 RVA: 0x005BDDAC File Offset: 0x005BBFAC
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

		// Token: 0x060030D7 RID: 12503 RVA: 0x005BDF94 File Offset: 0x005BC194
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

		// Token: 0x060030D8 RID: 12504 RVA: 0x005BDFF0 File Offset: 0x005BC1F0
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

		// Token: 0x060030D9 RID: 12505 RVA: 0x005BE04C File Offset: 0x005BC24C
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

		// Token: 0x060030DA RID: 12506 RVA: 0x005BE098 File Offset: 0x005BC298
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

		// Token: 0x060030DB RID: 12507 RVA: 0x005BE0F4 File Offset: 0x005BC2F4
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

		// Token: 0x060030DC RID: 12508 RVA: 0x005BE150 File Offset: 0x005BC350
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

		// Token: 0x060030DD RID: 12509 RVA: 0x005BE1AC File Offset: 0x005BC3AC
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

		// Token: 0x060030DE RID: 12510 RVA: 0x005BE204 File Offset: 0x005BC404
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

		// Token: 0x060030DF RID: 12511 RVA: 0x005BE254 File Offset: 0x005BC454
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

		// Token: 0x060030E0 RID: 12512 RVA: 0x005BE2A4 File Offset: 0x005BC4A4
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

		// Token: 0x060030E1 RID: 12513 RVA: 0x005BE2FC File Offset: 0x005BC4FC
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

		// Token: 0x060030E2 RID: 12514 RVA: 0x005BE354 File Offset: 0x005BC554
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

		// Token: 0x040060D2 RID: 24786
		private Dictionary<TilePaintSystemV2.CageTopVariationkey, TilePaintSystemV2.CageTopRenderTargetHolder> _cageTopRenders = new Dictionary<TilePaintSystemV2.CageTopVariationkey, TilePaintSystemV2.CageTopRenderTargetHolder>();

		// Token: 0x040060D3 RID: 24787
		private Dictionary<TilePaintSystemV2.TileVariationkey, TilePaintSystemV2.TileRenderTargetHolder> _tilesRenders = new Dictionary<TilePaintSystemV2.TileVariationkey, TilePaintSystemV2.TileRenderTargetHolder>();

		// Token: 0x040060D4 RID: 24788
		private Dictionary<TilePaintSystemV2.WallVariationKey, TilePaintSystemV2.WallRenderTargetHolder> _wallsRenders = new Dictionary<TilePaintSystemV2.WallVariationKey, TilePaintSystemV2.WallRenderTargetHolder>();

		// Token: 0x040060D5 RID: 24789
		private Dictionary<TilePaintSystemV2.TreeFoliageVariantKey, TilePaintSystemV2.TreeTopRenderTargetHolder> _treeTopRenders = new Dictionary<TilePaintSystemV2.TreeFoliageVariantKey, TilePaintSystemV2.TreeTopRenderTargetHolder>();

		// Token: 0x040060D6 RID: 24790
		private Dictionary<TilePaintSystemV2.TreeFoliageVariantKey, TilePaintSystemV2.TreeBranchTargetHolder> _treeBranchRenders = new Dictionary<TilePaintSystemV2.TreeFoliageVariantKey, TilePaintSystemV2.TreeBranchTargetHolder>();

		// Token: 0x040060D7 RID: 24791
		private List<TilePaintSystemV2.ARenderTargetHolder> _requests = new List<TilePaintSystemV2.ARenderTargetHolder>();

		// Token: 0x02000558 RID: 1368
		public abstract class ARenderTargetHolder
		{
			// Token: 0x17000430 RID: 1072
			// (get) Token: 0x060030E4 RID: 12516 RVA: 0x005BE3F9 File Offset: 0x005BC5F9
			public bool IsReady
			{
				get
				{
					return this._wasPrepared;
				}
			}

			// Token: 0x060030E5 RID: 12517
			public abstract void Prepare();

			// Token: 0x060030E6 RID: 12518
			public abstract void PrepareShader();

			// Token: 0x060030E7 RID: 12519 RVA: 0x005BE401 File Offset: 0x005BC601
			public void Clear()
			{
				if (this.Target != null && !this.Target.IsDisposed)
				{
					this.Target.Dispose();
				}
			}

			// Token: 0x060030E8 RID: 12520 RVA: 0x005BE424 File Offset: 0x005BC624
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

			// Token: 0x060030E9 RID: 12521 RVA: 0x005BE562 File Offset: 0x005BC762
			private void Target_Disposing(object sender, EventArgs e)
			{
				this._wasPrepared = false;
				this.Target = null;
			}

			// Token: 0x060030EA RID: 12522 RVA: 0x005BE572 File Offset: 0x005BC772
			private void Target_ContentLost(object sender, EventArgs e)
			{
				this._wasPrepared = false;
			}

			// Token: 0x060030EB RID: 12523 RVA: 0x005BE57C File Offset: 0x005BC77C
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

			// Token: 0x040060D8 RID: 24792
			public RenderTarget2D Target;

			// Token: 0x040060D9 RID: 24793
			protected bool _wasPrepared;
		}

		// Token: 0x02000559 RID: 1369
		public class TreeTopRenderTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x060030ED RID: 12525 RVA: 0x005BE67C File Offset: 0x005BC87C
			public override void Prepare()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(TextureAssets.TreeTop[this.Key.TextureIndex].Name, 1);
				base.PrepareTextureIfNecessary(asset.Value, null);
			}

			// Token: 0x060030EE RID: 12526 RVA: 0x005BE6C0 File Offset: 0x005BC8C0
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetTreeFoliageSettings(this.Key.TextureIndex, this.Key.TextureStyle));
			}

			// Token: 0x040060DA RID: 24794
			public TilePaintSystemV2.TreeFoliageVariantKey Key;
		}

		// Token: 0x0200055A RID: 1370
		public class TreeBranchTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x060030F0 RID: 12528 RVA: 0x005BE6F8 File Offset: 0x005BC8F8
			public override void Prepare()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(TextureAssets.TreeBranch[this.Key.TextureIndex].Name, 1);
				base.PrepareTextureIfNecessary(asset.Value, null);
			}

			// Token: 0x060030F1 RID: 12529 RVA: 0x005BE73C File Offset: 0x005BC93C
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetTreeFoliageSettings(this.Key.TextureIndex, this.Key.TextureStyle));
			}

			// Token: 0x040060DB RID: 24795
			public TilePaintSystemV2.TreeFoliageVariantKey Key;
		}

		// Token: 0x0200055B RID: 1371
		public class TileRenderTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x060030F3 RID: 12531 RVA: 0x005BE76C File Offset: 0x005BC96C
			public override void Prepare()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(TextureAssets.Tile[this.Key.TileType].Name, 1);
				base.PrepareTextureIfNecessary(asset.Value, null);
			}

			// Token: 0x060030F4 RID: 12532 RVA: 0x005BE7B0 File Offset: 0x005BC9B0
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetTileSettings(this.Key.TileType, this.Key.TileStyle));
			}

			// Token: 0x040060DC RID: 24796
			public TilePaintSystemV2.TileVariationkey Key;
		}

		// Token: 0x0200055C RID: 1372
		public class CageTopRenderTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x060030F6 RID: 12534 RVA: 0x005BE7E0 File Offset: 0x005BC9E0
			public override void Prepare()
			{
				base.PrepareTextureIfNecessary(TextureAssets.CageTop[this.Key.CageStyle].Value, null);
			}

			// Token: 0x060030F7 RID: 12535 RVA: 0x005BE812 File Offset: 0x005BCA12
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetCageTopSettings());
			}

			// Token: 0x040060DD RID: 24797
			public TilePaintSystemV2.CageTopVariationkey Key;
		}

		// Token: 0x0200055D RID: 1373
		public class WallRenderTargetHolder : TilePaintSystemV2.ARenderTargetHolder
		{
			// Token: 0x060030F9 RID: 12537 RVA: 0x005BE82C File Offset: 0x005BCA2C
			public override void Prepare()
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>(TextureAssets.Wall[this.Key.WallType].Name, 1);
				base.PrepareTextureIfNecessary(asset.Value, null);
			}

			// Token: 0x060030FA RID: 12538 RVA: 0x005BE870 File Offset: 0x005BCA70
			public override void PrepareShader()
			{
				base.PrepareShader(this.Key.PaintColor, TreePaintSystemData.GetWallSettings(this.Key.WallType));
			}

			// Token: 0x040060DE RID: 24798
			public TilePaintSystemV2.WallVariationKey Key;
		}

		// Token: 0x0200055E RID: 1374
		public struct TileVariationkey : IEquatable<TilePaintSystemV2.TileVariationkey>
		{
			// Token: 0x060030FC RID: 12540 RVA: 0x005BE893 File Offset: 0x005BCA93
			public bool Equals(TilePaintSystemV2.TileVariationkey other)
			{
				return this.TileType == other.TileType && this.TileStyle == other.TileStyle && this.PaintColor == other.PaintColor;
			}

			// Token: 0x060030FD RID: 12541 RVA: 0x005BE8C1 File Offset: 0x005BCAC1
			public override bool Equals(object obj)
			{
				return obj is TilePaintSystemV2.TileVariationkey && this.Equals((TilePaintSystemV2.TileVariationkey)obj);
			}

			// Token: 0x060030FE RID: 12542 RVA: 0x005BE8D9 File Offset: 0x005BCAD9
			public override int GetHashCode()
			{
				return (this.TileType * 397 ^ this.TileStyle) * 397 ^ this.PaintColor;
			}

			// Token: 0x060030FF RID: 12543 RVA: 0x005BE8FB File Offset: 0x005BCAFB
			public static bool operator ==(TilePaintSystemV2.TileVariationkey left, TilePaintSystemV2.TileVariationkey right)
			{
				return left.Equals(right);
			}

			// Token: 0x06003100 RID: 12544 RVA: 0x005BE905 File Offset: 0x005BCB05
			public static bool operator !=(TilePaintSystemV2.TileVariationkey left, TilePaintSystemV2.TileVariationkey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040060DF RID: 24799
			public int TileType;

			// Token: 0x040060E0 RID: 24800
			public int TileStyle;

			// Token: 0x040060E1 RID: 24801
			public int PaintColor;
		}

		// Token: 0x0200055F RID: 1375
		public struct WallVariationKey : IEquatable<TilePaintSystemV2.WallVariationKey>
		{
			// Token: 0x06003101 RID: 12545 RVA: 0x005BE912 File Offset: 0x005BCB12
			public bool Equals(TilePaintSystemV2.WallVariationKey other)
			{
				return this.WallType == other.WallType && this.PaintColor == other.PaintColor;
			}

			// Token: 0x06003102 RID: 12546 RVA: 0x005BE932 File Offset: 0x005BCB32
			public override bool Equals(object obj)
			{
				return obj is TilePaintSystemV2.WallVariationKey && this.Equals((TilePaintSystemV2.WallVariationKey)obj);
			}

			// Token: 0x06003103 RID: 12547 RVA: 0x005BE94A File Offset: 0x005BCB4A
			public override int GetHashCode()
			{
				return this.WallType * 397 ^ this.PaintColor;
			}

			// Token: 0x06003104 RID: 12548 RVA: 0x005BE95F File Offset: 0x005BCB5F
			public static bool operator ==(TilePaintSystemV2.WallVariationKey left, TilePaintSystemV2.WallVariationKey right)
			{
				return left.Equals(right);
			}

			// Token: 0x06003105 RID: 12549 RVA: 0x005BE969 File Offset: 0x005BCB69
			public static bool operator !=(TilePaintSystemV2.WallVariationKey left, TilePaintSystemV2.WallVariationKey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040060E2 RID: 24802
			public int WallType;

			// Token: 0x040060E3 RID: 24803
			public int PaintColor;
		}

		// Token: 0x02000560 RID: 1376
		public struct TreeFoliageVariantKey : IEquatable<TilePaintSystemV2.TreeFoliageVariantKey>
		{
			// Token: 0x06003106 RID: 12550 RVA: 0x005BE976 File Offset: 0x005BCB76
			public bool Equals(TilePaintSystemV2.TreeFoliageVariantKey other)
			{
				return this.TextureIndex == other.TextureIndex && this.TextureStyle == other.TextureStyle && this.PaintColor == other.PaintColor;
			}

			// Token: 0x06003107 RID: 12551 RVA: 0x005BE9A4 File Offset: 0x005BCBA4
			public override bool Equals(object obj)
			{
				return obj is TilePaintSystemV2.TreeFoliageVariantKey && this.Equals((TilePaintSystemV2.TreeFoliageVariantKey)obj);
			}

			// Token: 0x06003108 RID: 12552 RVA: 0x005BE9BC File Offset: 0x005BCBBC
			public override int GetHashCode()
			{
				return (this.TextureIndex * 397 ^ this.TextureStyle) * 397 ^ this.PaintColor;
			}

			// Token: 0x06003109 RID: 12553 RVA: 0x005BE9DE File Offset: 0x005BCBDE
			public static bool operator ==(TilePaintSystemV2.TreeFoliageVariantKey left, TilePaintSystemV2.TreeFoliageVariantKey right)
			{
				return left.Equals(right);
			}

			// Token: 0x0600310A RID: 12554 RVA: 0x005BE9E8 File Offset: 0x005BCBE8
			public static bool operator !=(TilePaintSystemV2.TreeFoliageVariantKey left, TilePaintSystemV2.TreeFoliageVariantKey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040060E4 RID: 24804
			public int TextureIndex;

			// Token: 0x040060E5 RID: 24805
			public int TextureStyle;

			// Token: 0x040060E6 RID: 24806
			public int PaintColor;
		}

		// Token: 0x02000561 RID: 1377
		public struct CageTopVariationkey
		{
			// Token: 0x0600310B RID: 12555 RVA: 0x005BE9F5 File Offset: 0x005BCBF5
			public bool Equals(TilePaintSystemV2.CageTopVariationkey other)
			{
				return this.CageStyle == other.CageStyle && this.PaintColor == other.PaintColor;
			}

			// Token: 0x0600310C RID: 12556 RVA: 0x005BEA15 File Offset: 0x005BCC15
			public override bool Equals(object obj)
			{
				return obj is TilePaintSystemV2.CageTopVariationkey && this.Equals((TilePaintSystemV2.CageTopVariationkey)obj);
			}

			// Token: 0x0600310D RID: 12557 RVA: 0x005BEA2D File Offset: 0x005BCC2D
			public override int GetHashCode()
			{
				return this.CageStyle * 397 ^ this.PaintColor;
			}

			// Token: 0x0600310E RID: 12558 RVA: 0x005BEA42 File Offset: 0x005BCC42
			public static bool operator ==(TilePaintSystemV2.CageTopVariationkey left, TilePaintSystemV2.CageTopVariationkey right)
			{
				return left.Equals(right);
			}

			// Token: 0x0600310F RID: 12559 RVA: 0x005BEA4C File Offset: 0x005BCC4C
			public static bool operator !=(TilePaintSystemV2.CageTopVariationkey left, TilePaintSystemV2.CageTopVariationkey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040060E7 RID: 24807
			public int CageStyle;

			// Token: 0x040060E8 RID: 24808
			public int PaintColor;
		}
	}
}

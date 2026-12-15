using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.GameContent.UI;
using Terraria.Graphics.Shaders;
using Terraria.Localization;
using Terraria.UI.Chat;

namespace Terraria.GameContent.Animations
{
	// Token: 0x02000A0A RID: 2570
	public class Segments
	{
		// Token: 0x0400748D RID: 29837
		private const float PixelsToRollUpPerFrame = 0.75f;

		// Token: 0x02000A0B RID: 2571
		public class LocalizedTextSegment : IAnimationSegment
		{
			// Token: 0x170005A0 RID: 1440
			// (get) Token: 0x06004CC9 RID: 19657 RVA: 0x006BEF31 File Offset: 0x006BD131
			public float DedicatedTimeNeeded
			{
				get
				{
					return 160f;
				}
			}

			// Token: 0x06004CCA RID: 19658 RVA: 0x006BEF38 File Offset: 0x006BD138
			public LocalizedTextSegment(float timeInAnimation, string textKey)
			{
				this._text = Language.GetText(textKey);
				this._timeToShowPeak = timeInAnimation;
			}

			// Token: 0x06004CCB RID: 19659 RVA: 0x006BEF53 File Offset: 0x006BD153
			public LocalizedTextSegment(float timeInAnimation, LocalizedText textObject, Vector2 anchorOffset)
			{
				this._text = textObject;
				this._timeToShowPeak = timeInAnimation;
				this._anchorOffset = anchorOffset;
			}

			// Token: 0x06004CCC RID: 19660 RVA: 0x006BEF70 File Offset: 0x006BD170
			public void Draw(ref GameAnimationSegment info)
			{
				float num = 250f;
				float num2 = 250f;
				int timeInAnimation = info.TimeInAnimation;
				float num3 = Utils.GetLerpValue(this._timeToShowPeak - num, this._timeToShowPeak, (float)timeInAnimation, true) * Utils.GetLerpValue(this._timeToShowPeak + num2, this._timeToShowPeak, (float)timeInAnimation, true);
				if (num3 <= 0f)
				{
					return;
				}
				float num4 = this._timeToShowPeak - (float)timeInAnimation;
				Vector2 vector = info.AnchorPositionOnScreen + new Vector2(0f, num4 * 0.75f);
				vector += this._anchorOffset;
				Vector2 baseScale = new Vector2(0.7f);
				float num5 = Main.GlobalTimeWrappedHourly * 0.02f % 1f;
				if (num5 < 0f)
				{
					num5 += 1f;
				}
				Color value = Main.hslToRgb(num5, 1f, 0.5f, byte.MaxValue);
				string value2 = this._text.Value;
				Vector2 vector2 = FontAssets.DeathText.Value.MeasureString(value2);
				vector2 *= 0.5f;
				float scale = 1f - (1f - num3) * (1f - num3);
				ChatManager.DrawColorCodedStringShadow(info.SpriteBatch, FontAssets.DeathText.Value, value2, vector, value * scale * scale * 0.25f * info.DisplayOpacity, 0f, vector2, baseScale, -1f, 2f);
				ChatManager.DrawColorCodedString(info.SpriteBatch, FontAssets.DeathText.Value, value2, vector, Color.White * scale * info.DisplayOpacity, 0f, vector2, baseScale, -1f, false);
			}

			// Token: 0x0400748E RID: 29838
			private const int PixelsForALine = 120;

			// Token: 0x0400748F RID: 29839
			private LocalizedText _text;

			// Token: 0x04007490 RID: 29840
			private float _timeToShowPeak;

			// Token: 0x04007491 RID: 29841
			private Vector2 _anchorOffset;
		}

		// Token: 0x02000A0C RID: 2572
		public abstract class AnimationSegmentWithActions<T> : IAnimationSegment
		{
			// Token: 0x170005A1 RID: 1441
			// (get) Token: 0x06004CCD RID: 19661 RVA: 0x006BF120 File Offset: 0x006BD320
			public float DedicatedTimeNeeded
			{
				get
				{
					return (float)this._dedicatedTimeNeeded;
				}
			}

			// Token: 0x06004CCE RID: 19662 RVA: 0x006BF129 File Offset: 0x006BD329
			public AnimationSegmentWithActions(int targetTime)
			{
				this._targetTime = targetTime;
				this._dedicatedTimeNeeded = 0;
			}

			// Token: 0x06004CCF RID: 19663 RVA: 0x006BF14C File Offset: 0x006BD34C
			protected void ProcessActions(T obj, float localTimeForObject)
			{
				for (int i = 0; i < this._actions.Count; i++)
				{
					this._actions[i].ApplyTo(obj, localTimeForObject);
				}
			}

			// Token: 0x06004CD0 RID: 19664 RVA: 0x006BF184 File Offset: 0x006BD384
			public Segments.AnimationSegmentWithActions<T> Then(IAnimationSegmentAction<T> act)
			{
				this.Bind(act);
				act.SetDelay((float)this._dedicatedTimeNeeded);
				this._actions.Add(act);
				this._lastDedicatedTimeNeeded = this._dedicatedTimeNeeded;
				this._dedicatedTimeNeeded += act.ExpectedLengthOfActionInFrames;
				return this;
			}

			// Token: 0x06004CD1 RID: 19665 RVA: 0x006BF1D1 File Offset: 0x006BD3D1
			public Segments.AnimationSegmentWithActions<T> With(IAnimationSegmentAction<T> act)
			{
				this.Bind(act);
				act.SetDelay((float)this._lastDedicatedTimeNeeded);
				this._actions.Add(act);
				return this;
			}

			// Token: 0x06004CD2 RID: 19666
			protected abstract void Bind(IAnimationSegmentAction<T> act);

			// Token: 0x06004CD3 RID: 19667
			public abstract void Draw(ref GameAnimationSegment info);

			// Token: 0x04007492 RID: 29842
			private int _dedicatedTimeNeeded;

			// Token: 0x04007493 RID: 29843
			private int _lastDedicatedTimeNeeded;

			// Token: 0x04007494 RID: 29844
			protected int _targetTime;

			// Token: 0x04007495 RID: 29845
			private List<IAnimationSegmentAction<T>> _actions = new List<IAnimationSegmentAction<T>>();
		}

		// Token: 0x02000A0D RID: 2573
		public class PlayerSegment : Segments.AnimationSegmentWithActions<Player>
		{
			// Token: 0x06004CD4 RID: 19668 RVA: 0x006BF1F4 File Offset: 0x006BD3F4
			public PlayerSegment(int targetTime, Vector2 anchorOffset, Vector2 normalizedHitboxOrigin) : base(targetTime)
			{
				this._player = new Player();
				this._anchorOffset = anchorOffset;
				this._normalizedOriginForHitbox = normalizedHitboxOrigin;
			}

			// Token: 0x06004CD5 RID: 19669 RVA: 0x006BF216 File Offset: 0x006BD416
			public Segments.PlayerSegment UseShaderEffect(Segments.PlayerSegment.IShaderEffect shaderEffect)
			{
				this._shaderEffect = shaderEffect;
				return this;
			}

			// Token: 0x06004CD6 RID: 19670 RVA: 0x006BF220 File Offset: 0x006BD420
			protected override void Bind(IAnimationSegmentAction<Player> act)
			{
				act.BindTo(this._player);
			}

			// Token: 0x06004CD7 RID: 19671 RVA: 0x006BF230 File Offset: 0x006BD430
			public override void Draw(ref GameAnimationSegment info)
			{
				if ((float)info.TimeInAnimation > (float)this._targetTime + base.DedicatedTimeNeeded)
				{
					return;
				}
				if (info.TimeInAnimation < this._targetTime)
				{
					return;
				}
				this.ResetPlayerAnimation(ref info);
				float localTimeForObject = (float)(info.TimeInAnimation - this._targetTime);
				base.ProcessActions(this._player, localTimeForObject);
				if (info.DisplayOpacity == 0f)
				{
					return;
				}
				this._player.ResetEffects();
				this._player.ResetVisibleAccessories();
				this._player.UpdateMiscCounter();
				this._player.UpdateDyes();
				this._player.PlayerFrame();
				this._player.socialIgnoreLight = true;
				this._player.position += Main.screenPosition;
				this._player.position -= new Vector2((float)(this._player.width / 2), (float)this._player.height);
				this._player.opacityForAnimation *= info.DisplayOpacity;
				Item item = this._player.inventory[this._player.selectedItem];
				this._player.inventory[this._player.selectedItem] = Segments.PlayerSegment._blankItem;
				float shadow = 1f - this._player.opacityForAnimation;
				shadow = 0f;
				if (this._shaderEffect != null)
				{
					this._shaderEffect.BeforeDrawing(ref info);
				}
				Main.PlayerRenderer.DrawPlayer(Main.Camera, this._player, this._player.position, 0f, this._player.fullRotationOrigin, shadow, 1f);
				if (this._shaderEffect != null)
				{
					this._shaderEffect.AfterDrawing(ref info);
				}
				this._player.inventory[this._player.selectedItem] = item;
			}

			// Token: 0x06004CD8 RID: 19672 RVA: 0x006BF402 File Offset: 0x006BD602
			private void ResetPlayerAnimation(ref GameAnimationSegment info)
			{
				this._player.CopyVisuals(Main.LocalPlayer);
				this._player.position = info.AnchorPositionOnScreen + this._anchorOffset;
				this._player.opacityForAnimation = 1f;
			}

			// Token: 0x04007496 RID: 29846
			private Player _player;

			// Token: 0x04007497 RID: 29847
			private Vector2 _anchorOffset;

			// Token: 0x04007498 RID: 29848
			private Vector2 _normalizedOriginForHitbox;

			// Token: 0x04007499 RID: 29849
			private Segments.PlayerSegment.IShaderEffect _shaderEffect;

			// Token: 0x0400749A RID: 29850
			private static Item _blankItem = new Item();

			// Token: 0x02000A0E RID: 2574
			public interface IShaderEffect
			{
				// Token: 0x06004CDA RID: 19674
				void BeforeDrawing(ref GameAnimationSegment info);

				// Token: 0x06004CDB RID: 19675
				void AfterDrawing(ref GameAnimationSegment info);
			}

			// Token: 0x02000A0F RID: 2575
			public class ImmediateSpritebatchForPlayerDyesEffect : Segments.PlayerSegment.IShaderEffect
			{
				// Token: 0x06004CDC RID: 19676 RVA: 0x006BF44C File Offset: 0x006BD64C
				public void BeforeDrawing(ref GameAnimationSegment info)
				{
					info.SpriteBatch.End();
					info.SpriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.CurrentFrameFlags.Hacks.CurrentBackgroundMatrixForCreditsRoll);
				}

				// Token: 0x06004CDD RID: 19677 RVA: 0x006BF47F File Offset: 0x006BD67F
				public void AfterDrawing(ref GameAnimationSegment info)
				{
					info.SpriteBatch.End();
					info.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.CurrentFrameFlags.Hacks.CurrentBackgroundMatrixForCreditsRoll);
				}
			}
		}

		// Token: 0x02000A10 RID: 2576
		public class NPCSegment : Segments.AnimationSegmentWithActions<NPC>
		{
			// Token: 0x06004CDF RID: 19679 RVA: 0x006BF4B4 File Offset: 0x006BD6B4
			public NPCSegment(int targetTime, int npcId, Vector2 anchorOffset, Vector2 normalizedNPCHitboxOrigin) : base(targetTime)
			{
				this._npc = new NPC();
				this._npc.IsABestiaryIconDummy = true;
				this._npc.SetDefaults(npcId, new NPCSpawnParams
				{
					playerCountForMultiplayerDifficultyOverride = new int?(1),
					difficultyOverride = new float?(GameDifficultyLevel.Classic)
				});
				this._anchorOffset = anchorOffset;
				this._normalizedOriginForHitbox = normalizedNPCHitboxOrigin;
			}

			// Token: 0x06004CE0 RID: 19680 RVA: 0x006BF521 File Offset: 0x006BD721
			protected override void Bind(IAnimationSegmentAction<NPC> act)
			{
				act.BindTo(this._npc);
			}

			// Token: 0x06004CE1 RID: 19681 RVA: 0x006BF530 File Offset: 0x006BD730
			public override void Draw(ref GameAnimationSegment info)
			{
				if ((float)info.TimeInAnimation > (float)this._targetTime + base.DedicatedTimeNeeded)
				{
					return;
				}
				if (info.TimeInAnimation < this._targetTime)
				{
					return;
				}
				this.ResetNPCAnimation(ref info);
				float localTimeForObject = (float)(info.TimeInAnimation - this._targetTime);
				base.ProcessActions(this._npc, localTimeForObject);
				if (this._npc.alpha >= 255)
				{
					return;
				}
				this._npc.FindFrame();
				ITownNPCProfile townNPCProfile;
				if (TownNPCProfiles.Instance.GetProfile(this._npc.type, out townNPCProfile))
				{
					TextureAssets.Npc[this._npc.type] = townNPCProfile.GetTextureNPCShouldUse(this._npc);
				}
				this._npc.Opacity *= info.DisplayOpacity;
				Main.instance.DrawNPCDirect(info.SpriteBatch, this._npc, this._npc.behindTiles, Vector2.Zero);
			}

			// Token: 0x06004CE2 RID: 19682 RVA: 0x006BF61C File Offset: 0x006BD81C
			private void ResetNPCAnimation(ref GameAnimationSegment info)
			{
				this._npc.position = info.AnchorPositionOnScreen + this._anchorOffset - this._npc.Size * this._normalizedOriginForHitbox;
				this._npc.alpha = 0;
				this._npc.velocity = Vector2.Zero;
			}

			// Token: 0x0400749B RID: 29851
			private NPC _npc;

			// Token: 0x0400749C RID: 29852
			private Vector2 _anchorOffset;

			// Token: 0x0400749D RID: 29853
			private Vector2 _normalizedOriginForHitbox;
		}

		// Token: 0x02000A11 RID: 2577
		public class LooseSprite
		{
			// Token: 0x06004CE3 RID: 19683 RVA: 0x006BF67C File Offset: 0x006BD87C
			public LooseSprite(DrawData data, Asset<Texture2D> asset)
			{
				this._originalDrawData = data;
				this._asset = asset;
				this.Reset();
			}

			// Token: 0x06004CE4 RID: 19684 RVA: 0x006BF698 File Offset: 0x006BD898
			public void Reset()
			{
				this._originalDrawData.texture = this._asset.Value;
				this.CurrentDrawData = this._originalDrawData;
				this.CurrentOpacity = 1f;
			}

			// Token: 0x0400749E RID: 29854
			private DrawData _originalDrawData;

			// Token: 0x0400749F RID: 29855
			private Asset<Texture2D> _asset;

			// Token: 0x040074A0 RID: 29856
			public DrawData CurrentDrawData;

			// Token: 0x040074A1 RID: 29857
			public float CurrentOpacity;
		}

		// Token: 0x02000A12 RID: 2578
		public class SpriteSegment : Segments.AnimationSegmentWithActions<Segments.LooseSprite>
		{
			// Token: 0x06004CE5 RID: 19685 RVA: 0x006BF6C7 File Offset: 0x006BD8C7
			public SpriteSegment(Asset<Texture2D> asset, int targetTime, DrawData data, Vector2 anchorOffset) : base(targetTime)
			{
				this._sprite = new Segments.LooseSprite(data, asset);
				this._anchorOffset = anchorOffset;
			}

			// Token: 0x06004CE6 RID: 19686 RVA: 0x006BF6E5 File Offset: 0x006BD8E5
			protected override void Bind(IAnimationSegmentAction<Segments.LooseSprite> act)
			{
				act.BindTo(this._sprite);
			}

			// Token: 0x06004CE7 RID: 19687 RVA: 0x006BF6F3 File Offset: 0x006BD8F3
			public Segments.SpriteSegment UseShaderEffect(Segments.SpriteSegment.IShaderEffect shaderEffect)
			{
				this._shaderEffect = shaderEffect;
				return this;
			}

			// Token: 0x06004CE8 RID: 19688 RVA: 0x006BF700 File Offset: 0x006BD900
			public override void Draw(ref GameAnimationSegment info)
			{
				if ((float)info.TimeInAnimation > (float)this._targetTime + base.DedicatedTimeNeeded)
				{
					return;
				}
				if (info.TimeInAnimation < this._targetTime)
				{
					return;
				}
				this.ResetSpriteAnimation(ref info);
				float localTimeForObject = (float)(info.TimeInAnimation - this._targetTime);
				base.ProcessActions(this._sprite, localTimeForObject);
				DrawData currentDrawData = this._sprite.CurrentDrawData;
				currentDrawData.position += info.AnchorPositionOnScreen + this._anchorOffset;
				currentDrawData.color *= this._sprite.CurrentOpacity * info.DisplayOpacity;
				if (this._shaderEffect != null)
				{
					this._shaderEffect.BeforeDrawing(ref info, ref currentDrawData);
				}
				currentDrawData.Draw(info.SpriteBatch);
				if (this._shaderEffect != null)
				{
					this._shaderEffect.AfterDrawing(ref info, ref currentDrawData);
				}
			}

			// Token: 0x06004CE9 RID: 19689 RVA: 0x006BF7ED File Offset: 0x006BD9ED
			private void ResetSpriteAnimation(ref GameAnimationSegment info)
			{
				this._sprite.Reset();
			}

			// Token: 0x040074A2 RID: 29858
			private Segments.LooseSprite _sprite;

			// Token: 0x040074A3 RID: 29859
			private Vector2 _anchorOffset;

			// Token: 0x040074A4 RID: 29860
			private Segments.SpriteSegment.IShaderEffect _shaderEffect;

			// Token: 0x02000A13 RID: 2579
			public interface IShaderEffect
			{
				// Token: 0x06004CEA RID: 19690
				void BeforeDrawing(ref GameAnimationSegment info, ref DrawData drawData);

				// Token: 0x06004CEB RID: 19691
				void AfterDrawing(ref GameAnimationSegment info, ref DrawData drawData);
			}

			// Token: 0x02000A14 RID: 2580
			public class MaskedFadeEffect : Segments.SpriteSegment.IShaderEffect
			{
				// Token: 0x06004CEC RID: 19692 RVA: 0x006BF7FC File Offset: 0x006BD9FC
				public MaskedFadeEffect(Segments.SpriteSegment.MaskedFadeEffect.GetMatrixAction fetchMatrixMethod = null, string shaderKey = "MaskedFade", int verticalFrameCount = 1, int verticalFrameWait = 1)
				{
					this._fetchMatrix = fetchMatrixMethod;
					this._shaderKey = shaderKey;
					this._verticalFrameCount = verticalFrameCount;
					if (verticalFrameWait < 1)
					{
						verticalFrameWait = 1;
					}
					this._verticalFrameWait = verticalFrameWait;
					if (this._fetchMatrix == null)
					{
						this._fetchMatrix = new Segments.SpriteSegment.MaskedFadeEffect.GetMatrixAction(this.DefaultFetchMatrix);
					}
				}

				// Token: 0x06004CED RID: 19693 RVA: 0x006BF84E File Offset: 0x006BDA4E
				private Matrix DefaultFetchMatrix()
				{
					return Main.CurrentFrameFlags.Hacks.CurrentBackgroundMatrixForCreditsRoll;
				}

				// Token: 0x06004CEE RID: 19694 RVA: 0x006BF858 File Offset: 0x006BDA58
				public void BeforeDrawing(ref GameAnimationSegment info, ref DrawData drawData)
				{
					info.SpriteBatch.End();
					info.SpriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, this._fetchMatrix());
					MiscShaderData miscShaderData = GameShaders.Misc[this._shaderKey];
					int num = info.TimeInAnimation / this._verticalFrameWait % this._verticalFrameCount;
					miscShaderData.UseShaderSpecificData(new Vector4(1f / (float)this._verticalFrameCount, (float)num / (float)this._verticalFrameCount, this._panX.GetPanAmount((float)info.TimeInAnimation), this._panY.GetPanAmount((float)info.TimeInAnimation)));
					miscShaderData.Apply(new DrawData?(drawData));
				}

				// Token: 0x06004CEF RID: 19695 RVA: 0x006BF918 File Offset: 0x006BDB18
				public Segments.SpriteSegment.MaskedFadeEffect WithPanX(Segments.Panning panning)
				{
					this._panX = panning;
					return this;
				}

				// Token: 0x06004CF0 RID: 19696 RVA: 0x006BF922 File Offset: 0x006BDB22
				public Segments.SpriteSegment.MaskedFadeEffect WithPanY(Segments.Panning panning)
				{
					this._panY = panning;
					return this;
				}

				// Token: 0x06004CF1 RID: 19697 RVA: 0x006BF92C File Offset: 0x006BDB2C
				public void AfterDrawing(ref GameAnimationSegment info, ref DrawData drawData)
				{
					Main.pixelShader.CurrentTechnique.Passes[0].Apply();
					info.SpriteBatch.End();
					info.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, this._fetchMatrix());
				}

				// Token: 0x040074A5 RID: 29861
				private readonly string _shaderKey;

				// Token: 0x040074A6 RID: 29862
				private readonly int _verticalFrameCount;

				// Token: 0x040074A7 RID: 29863
				private readonly int _verticalFrameWait;

				// Token: 0x040074A8 RID: 29864
				private Segments.Panning _panX;

				// Token: 0x040074A9 RID: 29865
				private Segments.Panning _panY;

				// Token: 0x040074AA RID: 29866
				private Segments.SpriteSegment.MaskedFadeEffect.GetMatrixAction _fetchMatrix;

				// Token: 0x02000A15 RID: 2581
				// (Invoke) Token: 0x06004CF3 RID: 19699
				public delegate Matrix GetMatrixAction();
			}
		}

		// Token: 0x02000A16 RID: 2582
		public struct Panning
		{
			// Token: 0x06004CF6 RID: 19702 RVA: 0x006BF98C File Offset: 0x006BDB8C
			public float GetPanAmount(float time)
			{
				float num = MathHelper.Clamp((time - this.Delay) / this.Duration, 0f, 1f);
				return this.StartAmount + num * this.AmountOverTime;
			}

			// Token: 0x040074AB RID: 29867
			public float AmountOverTime;

			// Token: 0x040074AC RID: 29868
			public float StartAmount;

			// Token: 0x040074AD RID: 29869
			public float Delay;

			// Token: 0x040074AE RID: 29870
			public float Duration;
		}

		// Token: 0x02000A17 RID: 2583
		public class EmoteSegment : IAnimationSegment
		{
			// Token: 0x170005A2 RID: 1442
			// (get) Token: 0x06004CF7 RID: 19703 RVA: 0x006BF9C7 File Offset: 0x006BDBC7
			// (set) Token: 0x06004CF8 RID: 19704 RVA: 0x006BF9CF File Offset: 0x006BDBCF
			public float DedicatedTimeNeeded { get; private set; }

			// Token: 0x06004CF9 RID: 19705 RVA: 0x006BF9D8 File Offset: 0x006BDBD8
			public EmoteSegment(int emoteId, int targetTime, int timeToPlay, Vector2 position, SpriteEffects drawEffect, Vector2 velocity = default(Vector2))
			{
				this._emoteId = emoteId;
				this._targetTime = targetTime;
				this._effect = drawEffect;
				this._offset = position;
				this._velocity = velocity;
				this.DedicatedTimeNeeded = (float)timeToPlay;
			}

			// Token: 0x06004CFA RID: 19706 RVA: 0x006BFA10 File Offset: 0x006BDC10
			public void Draw(ref GameAnimationSegment info)
			{
				int num = info.TimeInAnimation - this._targetTime;
				if (num < 0)
				{
					return;
				}
				if ((float)num >= this.DedicatedTimeNeeded)
				{
					return;
				}
				Vector2 vector = info.AnchorPositionOnScreen + this._offset + this._velocity * (float)num;
				vector = vector.Floor();
				bool flag = num < 6 || (float)num >= this.DedicatedTimeNeeded - 6f;
				Texture2D value = TextureAssets.Extra[48].Value;
				Rectangle rectangle = value.Frame(8, EmoteBubble.EMOTE_SHEET_VERTICAL_FRAMES, flag ? 0 : 1, 0, 0, 0);
				Vector2 origin = new Vector2((float)(rectangle.Width / 2), (float)rectangle.Height);
				SpriteEffects spriteEffects = this._effect;
				info.SpriteBatch.Draw(value, vector, new Rectangle?(rectangle), Color.White * info.DisplayOpacity, 0f, origin, 1f, spriteEffects, 0f);
				if (!flag)
				{
					int emoteId = this._emoteId;
					if ((emoteId == 87 || emoteId == 89) && (spriteEffects & SpriteEffects.FlipHorizontally) != SpriteEffects.None)
					{
						spriteEffects &= ~SpriteEffects.FlipHorizontally;
						vector.X += 4f;
					}
					info.SpriteBatch.Draw(value, vector, new Rectangle?(this.GetFrame(num % 20)), Color.White, 0f, origin, 1f, spriteEffects, 0f);
				}
			}

			// Token: 0x06004CFB RID: 19707 RVA: 0x006BFB68 File Offset: 0x006BDD68
			private Rectangle GetFrame(int wrappedTime)
			{
				int num = (wrappedTime >= 10) ? 1 : 0;
				return TextureAssets.Extra[48].Value.Frame(8, EmoteBubble.EMOTE_SHEET_VERTICAL_FRAMES, this._emoteId % 4 * 2 + num, this._emoteId / 4 + 1, 0, 0);
			}

			// Token: 0x040074B0 RID: 29872
			private int _targetTime;

			// Token: 0x040074B1 RID: 29873
			private Vector2 _offset;

			// Token: 0x040074B2 RID: 29874
			private SpriteEffects _effect;

			// Token: 0x040074B3 RID: 29875
			private int _emoteId;

			// Token: 0x040074B4 RID: 29876
			private Vector2 _velocity;
		}
	}
}

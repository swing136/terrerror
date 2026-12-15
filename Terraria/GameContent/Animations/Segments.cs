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
	// Token: 0x02000A33 RID: 2611
	public class Segments
	{
		// Token: 0x040075C8 RID: 30152
		private const float PixelsToRollUpPerFrame = 0.75f;

		// Token: 0x02000A34 RID: 2612
		public class LocalizedTextSegment : IAnimationSegment
		{
			// Token: 0x17000592 RID: 1426
			// (get) Token: 0x06004DB4 RID: 19892 RVA: 0x006D0B9B File Offset: 0x006CED9B
			public float DedicatedTimeNeeded
			{
				get
				{
					return 160f;
				}
			}

			// Token: 0x06004DB5 RID: 19893 RVA: 0x006D0BA2 File Offset: 0x006CEDA2
			public LocalizedTextSegment(float timeInAnimation, string textKey)
			{
				this._text = Language.GetText(textKey);
				this._timeToShowPeak = timeInAnimation;
			}

			// Token: 0x06004DB6 RID: 19894 RVA: 0x006D0BBD File Offset: 0x006CEDBD
			public LocalizedTextSegment(float timeInAnimation, LocalizedText textObject, Vector2 anchorOffset)
			{
				this._text = textObject;
				this._timeToShowPeak = timeInAnimation;
				this._anchorOffset = anchorOffset;
			}

			// Token: 0x06004DB7 RID: 19895 RVA: 0x006D0BDC File Offset: 0x006CEDDC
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

			// Token: 0x040075C9 RID: 30153
			private const int PixelsForALine = 120;

			// Token: 0x040075CA RID: 30154
			private LocalizedText _text;

			// Token: 0x040075CB RID: 30155
			private float _timeToShowPeak;

			// Token: 0x040075CC RID: 30156
			private Vector2 _anchorOffset;
		}

		// Token: 0x02000A35 RID: 2613
		public abstract class AnimationSegmentWithActions<T> : IAnimationSegment
		{
			// Token: 0x17000593 RID: 1427
			// (get) Token: 0x06004DB8 RID: 19896 RVA: 0x006D0D8C File Offset: 0x006CEF8C
			public float DedicatedTimeNeeded
			{
				get
				{
					return (float)this._dedicatedTimeNeeded;
				}
			}

			// Token: 0x06004DB9 RID: 19897 RVA: 0x006D0D95 File Offset: 0x006CEF95
			public AnimationSegmentWithActions(int targetTime)
			{
				this._targetTime = targetTime;
				this._dedicatedTimeNeeded = 0;
			}

			// Token: 0x06004DBA RID: 19898 RVA: 0x006D0DB8 File Offset: 0x006CEFB8
			protected void ProcessActions(T obj, float localTimeForObject)
			{
				for (int i = 0; i < this._actions.Count; i++)
				{
					this._actions[i].ApplyTo(obj, localTimeForObject);
				}
			}

			// Token: 0x06004DBB RID: 19899 RVA: 0x006D0DF0 File Offset: 0x006CEFF0
			public Segments.AnimationSegmentWithActions<T> Then(IAnimationSegmentAction<T> act)
			{
				this.Bind(act);
				act.SetDelay((float)this._dedicatedTimeNeeded);
				this._actions.Add(act);
				this._lastDedicatedTimeNeeded = this._dedicatedTimeNeeded;
				this._dedicatedTimeNeeded += act.ExpectedLengthOfActionInFrames;
				return this;
			}

			// Token: 0x06004DBC RID: 19900 RVA: 0x006D0E3D File Offset: 0x006CF03D
			public Segments.AnimationSegmentWithActions<T> With(IAnimationSegmentAction<T> act)
			{
				this.Bind(act);
				act.SetDelay((float)this._lastDedicatedTimeNeeded);
				this._actions.Add(act);
				return this;
			}

			// Token: 0x06004DBD RID: 19901
			protected abstract void Bind(IAnimationSegmentAction<T> act);

			// Token: 0x06004DBE RID: 19902
			public abstract void Draw(ref GameAnimationSegment info);

			// Token: 0x040075CD RID: 30157
			private int _dedicatedTimeNeeded;

			// Token: 0x040075CE RID: 30158
			private int _lastDedicatedTimeNeeded;

			// Token: 0x040075CF RID: 30159
			protected int _targetTime;

			// Token: 0x040075D0 RID: 30160
			private List<IAnimationSegmentAction<T>> _actions = new List<IAnimationSegmentAction<T>>();
		}

		// Token: 0x02000A36 RID: 2614
		public class PlayerSegment : Segments.AnimationSegmentWithActions<Player>
		{
			// Token: 0x06004DBF RID: 19903 RVA: 0x006D0E60 File Offset: 0x006CF060
			public PlayerSegment(int targetTime, Vector2 anchorOffset, Vector2 normalizedHitboxOrigin) : base(targetTime)
			{
				this._player = new Player();
				this._anchorOffset = anchorOffset;
				this._normalizedOriginForHitbox = normalizedHitboxOrigin;
			}

			// Token: 0x06004DC0 RID: 19904 RVA: 0x006D0E82 File Offset: 0x006CF082
			public Segments.PlayerSegment UseShaderEffect(Segments.PlayerSegment.IShaderEffect shaderEffect)
			{
				this._shaderEffect = shaderEffect;
				return this;
			}

			// Token: 0x06004DC1 RID: 19905 RVA: 0x006D0E8C File Offset: 0x006CF08C
			protected override void Bind(IAnimationSegmentAction<Player> act)
			{
				act.BindTo(this._player);
			}

			// Token: 0x06004DC2 RID: 19906 RVA: 0x006D0E9C File Offset: 0x006CF09C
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

			// Token: 0x06004DC3 RID: 19907 RVA: 0x006D106E File Offset: 0x006CF26E
			private void ResetPlayerAnimation(ref GameAnimationSegment info)
			{
				this._player.CopyVisuals(Main.LocalPlayer);
				this._player.position = info.AnchorPositionOnScreen + this._anchorOffset;
				this._player.opacityForAnimation = 1f;
			}

			// Token: 0x040075D1 RID: 30161
			private Player _player;

			// Token: 0x040075D2 RID: 30162
			private Vector2 _anchorOffset;

			// Token: 0x040075D3 RID: 30163
			private Vector2 _normalizedOriginForHitbox;

			// Token: 0x040075D4 RID: 30164
			private Segments.PlayerSegment.IShaderEffect _shaderEffect;

			// Token: 0x040075D5 RID: 30165
			private static Item _blankItem = new Item();

			// Token: 0x02000A37 RID: 2615
			public interface IShaderEffect
			{
				// Token: 0x06004DC5 RID: 19909
				void BeforeDrawing(ref GameAnimationSegment info);

				// Token: 0x06004DC6 RID: 19910
				void AfterDrawing(ref GameAnimationSegment info);
			}

			// Token: 0x02000A38 RID: 2616
			public class ImmediateSpritebatchForPlayerDyesEffect : Segments.PlayerSegment.IShaderEffect
			{
				// Token: 0x06004DC7 RID: 19911 RVA: 0x006D10B8 File Offset: 0x006CF2B8
				public void BeforeDrawing(ref GameAnimationSegment info)
				{
					info.SpriteBatch.End();
					info.SpriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.CurrentFrameFlags.Hacks.CurrentBackgroundMatrixForCreditsRoll);
				}

				// Token: 0x06004DC8 RID: 19912 RVA: 0x006D10EB File Offset: 0x006CF2EB
				public void AfterDrawing(ref GameAnimationSegment info)
				{
					info.SpriteBatch.End();
					info.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.CurrentFrameFlags.Hacks.CurrentBackgroundMatrixForCreditsRoll);
				}
			}
		}

		// Token: 0x02000A39 RID: 2617
		public class NPCSegment : Segments.AnimationSegmentWithActions<NPC>
		{
			// Token: 0x06004DCA RID: 19914 RVA: 0x006D1120 File Offset: 0x006CF320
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

			// Token: 0x06004DCB RID: 19915 RVA: 0x006D118D File Offset: 0x006CF38D
			protected override void Bind(IAnimationSegmentAction<NPC> act)
			{
				act.BindTo(this._npc);
			}

			// Token: 0x06004DCC RID: 19916 RVA: 0x006D119C File Offset: 0x006CF39C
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

			// Token: 0x06004DCD RID: 19917 RVA: 0x006D1288 File Offset: 0x006CF488
			private void ResetNPCAnimation(ref GameAnimationSegment info)
			{
				this._npc.position = info.AnchorPositionOnScreen + this._anchorOffset - this._npc.Size * this._normalizedOriginForHitbox;
				this._npc.alpha = 0;
				this._npc.velocity = Vector2.Zero;
			}

			// Token: 0x040075D6 RID: 30166
			private NPC _npc;

			// Token: 0x040075D7 RID: 30167
			private Vector2 _anchorOffset;

			// Token: 0x040075D8 RID: 30168
			private Vector2 _normalizedOriginForHitbox;
		}

		// Token: 0x02000A3A RID: 2618
		public class LooseSprite
		{
			// Token: 0x06004DCE RID: 19918 RVA: 0x006D12E8 File Offset: 0x006CF4E8
			public LooseSprite(DrawData data, Asset<Texture2D> asset)
			{
				this._originalDrawData = data;
				this._asset = asset;
				this.Reset();
			}

			// Token: 0x06004DCF RID: 19919 RVA: 0x006D1304 File Offset: 0x006CF504
			public void Reset()
			{
				this._originalDrawData.texture = this._asset.Value;
				this.CurrentDrawData = this._originalDrawData;
				this.CurrentOpacity = 1f;
			}

			// Token: 0x040075D9 RID: 30169
			private DrawData _originalDrawData;

			// Token: 0x040075DA RID: 30170
			private Asset<Texture2D> _asset;

			// Token: 0x040075DB RID: 30171
			public DrawData CurrentDrawData;

			// Token: 0x040075DC RID: 30172
			public float CurrentOpacity;
		}

		// Token: 0x02000A3B RID: 2619
		public class SpriteSegment : Segments.AnimationSegmentWithActions<Segments.LooseSprite>
		{
			// Token: 0x06004DD0 RID: 19920 RVA: 0x006D1333 File Offset: 0x006CF533
			public SpriteSegment(Asset<Texture2D> asset, int targetTime, DrawData data, Vector2 anchorOffset) : base(targetTime)
			{
				this._sprite = new Segments.LooseSprite(data, asset);
				this._anchorOffset = anchorOffset;
			}

			// Token: 0x06004DD1 RID: 19921 RVA: 0x006D1351 File Offset: 0x006CF551
			protected override void Bind(IAnimationSegmentAction<Segments.LooseSprite> act)
			{
				act.BindTo(this._sprite);
			}

			// Token: 0x06004DD2 RID: 19922 RVA: 0x006D135F File Offset: 0x006CF55F
			public Segments.SpriteSegment UseShaderEffect(Segments.SpriteSegment.IShaderEffect shaderEffect)
			{
				this._shaderEffect = shaderEffect;
				return this;
			}

			// Token: 0x06004DD3 RID: 19923 RVA: 0x006D136C File Offset: 0x006CF56C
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

			// Token: 0x06004DD4 RID: 19924 RVA: 0x006D1459 File Offset: 0x006CF659
			private void ResetSpriteAnimation(ref GameAnimationSegment info)
			{
				this._sprite.Reset();
			}

			// Token: 0x040075DD RID: 30173
			private Segments.LooseSprite _sprite;

			// Token: 0x040075DE RID: 30174
			private Vector2 _anchorOffset;

			// Token: 0x040075DF RID: 30175
			private Segments.SpriteSegment.IShaderEffect _shaderEffect;

			// Token: 0x02000A3C RID: 2620
			public interface IShaderEffect
			{
				// Token: 0x06004DD5 RID: 19925
				void BeforeDrawing(ref GameAnimationSegment info, ref DrawData drawData);

				// Token: 0x06004DD6 RID: 19926
				void AfterDrawing(ref GameAnimationSegment info, ref DrawData drawData);
			}

			// Token: 0x02000A3D RID: 2621
			public class MaskedFadeEffect : Segments.SpriteSegment.IShaderEffect
			{
				// Token: 0x06004DD7 RID: 19927 RVA: 0x006D1468 File Offset: 0x006CF668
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

				// Token: 0x06004DD8 RID: 19928 RVA: 0x006D14BA File Offset: 0x006CF6BA
				private Matrix DefaultFetchMatrix()
				{
					return Main.CurrentFrameFlags.Hacks.CurrentBackgroundMatrixForCreditsRoll;
				}

				// Token: 0x06004DD9 RID: 19929 RVA: 0x006D14C4 File Offset: 0x006CF6C4
				public void BeforeDrawing(ref GameAnimationSegment info, ref DrawData drawData)
				{
					info.SpriteBatch.End();
					info.SpriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, this._fetchMatrix());
					MiscShaderData miscShaderData = GameShaders.Misc[this._shaderKey];
					int num = info.TimeInAnimation / this._verticalFrameWait % this._verticalFrameCount;
					miscShaderData.UseShaderSpecificData(new Vector4(1f / (float)this._verticalFrameCount, (float)num / (float)this._verticalFrameCount, this._panX.GetPanAmount((float)info.TimeInAnimation), this._panY.GetPanAmount((float)info.TimeInAnimation)));
					miscShaderData.Apply(new DrawData?(drawData));
				}

				// Token: 0x06004DDA RID: 19930 RVA: 0x006D1584 File Offset: 0x006CF784
				public Segments.SpriteSegment.MaskedFadeEffect WithPanX(Segments.Panning panning)
				{
					this._panX = panning;
					return this;
				}

				// Token: 0x06004DDB RID: 19931 RVA: 0x006D158E File Offset: 0x006CF78E
				public Segments.SpriteSegment.MaskedFadeEffect WithPanY(Segments.Panning panning)
				{
					this._panY = panning;
					return this;
				}

				// Token: 0x06004DDC RID: 19932 RVA: 0x006D1598 File Offset: 0x006CF798
				public void AfterDrawing(ref GameAnimationSegment info, ref DrawData drawData)
				{
					Main.pixelShader.CurrentTechnique.Passes[0].Apply();
					info.SpriteBatch.End();
					info.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, this._fetchMatrix());
				}

				// Token: 0x040075E0 RID: 30176
				private readonly string _shaderKey;

				// Token: 0x040075E1 RID: 30177
				private readonly int _verticalFrameCount;

				// Token: 0x040075E2 RID: 30178
				private readonly int _verticalFrameWait;

				// Token: 0x040075E3 RID: 30179
				private Segments.Panning _panX;

				// Token: 0x040075E4 RID: 30180
				private Segments.Panning _panY;

				// Token: 0x040075E5 RID: 30181
				private Segments.SpriteSegment.MaskedFadeEffect.GetMatrixAction _fetchMatrix;

				// Token: 0x02000A3E RID: 2622
				// (Invoke) Token: 0x06004DDE RID: 19934
				public delegate Matrix GetMatrixAction();
			}
		}

		// Token: 0x02000A3F RID: 2623
		public struct Panning
		{
			// Token: 0x06004DE1 RID: 19937 RVA: 0x006D15F8 File Offset: 0x006CF7F8
			public float GetPanAmount(float time)
			{
				float num = MathHelper.Clamp((time - this.Delay) / this.Duration, 0f, 1f);
				return this.StartAmount + num * this.AmountOverTime;
			}

			// Token: 0x040075E6 RID: 30182
			public float AmountOverTime;

			// Token: 0x040075E7 RID: 30183
			public float StartAmount;

			// Token: 0x040075E8 RID: 30184
			public float Delay;

			// Token: 0x040075E9 RID: 30185
			public float Duration;
		}

		// Token: 0x02000A40 RID: 2624
		public class EmoteSegment : IAnimationSegment
		{
			// Token: 0x17000594 RID: 1428
			// (get) Token: 0x06004DE2 RID: 19938 RVA: 0x006D1633 File Offset: 0x006CF833
			// (set) Token: 0x06004DE3 RID: 19939 RVA: 0x006D163B File Offset: 0x006CF83B
			public float DedicatedTimeNeeded { get; private set; }

			// Token: 0x06004DE4 RID: 19940 RVA: 0x006D1644 File Offset: 0x006CF844
			public EmoteSegment(int emoteId, int targetTime, int timeToPlay, Vector2 position, SpriteEffects drawEffect, Vector2 velocity = default(Vector2))
			{
				this._emoteId = emoteId;
				this._targetTime = targetTime;
				this._effect = drawEffect;
				this._offset = position;
				this._velocity = velocity;
				this.DedicatedTimeNeeded = (float)timeToPlay;
			}

			// Token: 0x06004DE5 RID: 19941 RVA: 0x006D167C File Offset: 0x006CF87C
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

			// Token: 0x06004DE6 RID: 19942 RVA: 0x006D17D4 File Offset: 0x006CF9D4
			private Rectangle GetFrame(int wrappedTime)
			{
				int num = (wrappedTime >= 10) ? 1 : 0;
				return TextureAssets.Extra[48].Value.Frame(8, EmoteBubble.EMOTE_SHEET_VERTICAL_FRAMES, this._emoteId % 4 * 2 + num, this._emoteId / 4 + 1, 0, 0);
			}

			// Token: 0x040075EB RID: 30187
			private int _targetTime;

			// Token: 0x040075EC RID: 30188
			private Vector2 _offset;

			// Token: 0x040075ED RID: 30189
			private SpriteEffects _effect;

			// Token: 0x040075EE RID: 30190
			private int _emoteId;

			// Token: 0x040075EF RID: 30191
			private Vector2 _velocity;
		}
	}
}

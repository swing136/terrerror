using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Animations
{
	// Token: 0x02000A43 RID: 2627
	public class Actions
	{
		// Token: 0x02000A44 RID: 2628
		public class Players
		{
			// Token: 0x02000A45 RID: 2629
			public interface IPlayerAction : IAnimationSegmentAction<Player>
			{
			}

			// Token: 0x02000A46 RID: 2630
			public class Fade : Actions.Players.IPlayerAction, IAnimationSegmentAction<Player>
			{
				// Token: 0x06004DF1 RID: 19953 RVA: 0x006D1B44 File Offset: 0x006CFD44
				public Fade(float opacityTarget)
				{
					this._duration = 0;
					this._opacityTarget = opacityTarget;
				}

				// Token: 0x06004DF2 RID: 19954 RVA: 0x006D1B5A File Offset: 0x006CFD5A
				public Fade(float opacityTarget, int duration)
				{
					this._duration = duration;
					this._opacityTarget = opacityTarget;
				}

				// Token: 0x06004DF3 RID: 19955 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Player obj)
				{
				}

				// Token: 0x17000596 RID: 1430
				// (get) Token: 0x06004DF4 RID: 19956 RVA: 0x006D1B70 File Offset: 0x006CFD70
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004DF5 RID: 19957 RVA: 0x006D1B78 File Offset: 0x006CFD78
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004DF6 RID: 19958 RVA: 0x006D1B84 File Offset: 0x006CFD84
				public void ApplyTo(Player obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					if (this._duration == 0)
					{
						obj.opacityForAnimation = this._opacityTarget;
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					obj.opacityForAnimation = MathHelper.Lerp(obj.opacityForAnimation, this._opacityTarget, Utils.GetLerpValue(0f, (float)this._duration, num, true));
				}

				// Token: 0x040075F1 RID: 30193
				private int _duration;

				// Token: 0x040075F2 RID: 30194
				private float _opacityTarget;

				// Token: 0x040075F3 RID: 30195
				private float _delay;
			}

			// Token: 0x02000A47 RID: 2631
			public class Wait : Actions.Players.IPlayerAction, IAnimationSegmentAction<Player>
			{
				// Token: 0x06004DF7 RID: 19959 RVA: 0x006D1BF5 File Offset: 0x006CFDF5
				public Wait(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004DF8 RID: 19960 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Player obj)
				{
				}

				// Token: 0x17000597 RID: 1431
				// (get) Token: 0x06004DF9 RID: 19961 RVA: 0x006D1C04 File Offset: 0x006CFE04
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004DFA RID: 19962 RVA: 0x006D1C0C File Offset: 0x006CFE0C
				public void ApplyTo(Player obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					obj.velocity = Vector2.Zero;
				}

				// Token: 0x06004DFB RID: 19963 RVA: 0x006D1C23 File Offset: 0x006CFE23
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x040075F4 RID: 30196
				private int _duration;

				// Token: 0x040075F5 RID: 30197
				private float _delay;
			}

			// Token: 0x02000A48 RID: 2632
			public class LookAt : Actions.Players.IPlayerAction, IAnimationSegmentAction<Player>
			{
				// Token: 0x06004DFC RID: 19964 RVA: 0x006D1C2C File Offset: 0x006CFE2C
				public LookAt(int direction)
				{
					this._direction = direction;
				}

				// Token: 0x06004DFD RID: 19965 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Player obj)
				{
				}

				// Token: 0x17000598 RID: 1432
				// (get) Token: 0x06004DFE RID: 19966 RVA: 0x001EA4A7 File Offset: 0x001E86A7
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004DFF RID: 19967 RVA: 0x006D1C3B File Offset: 0x006CFE3B
				public void ApplyTo(Player obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					obj.direction = this._direction;
				}

				// Token: 0x06004E00 RID: 19968 RVA: 0x006D1C53 File Offset: 0x006CFE53
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x040075F6 RID: 30198
				private int _direction;

				// Token: 0x040075F7 RID: 30199
				private float _delay;
			}

			// Token: 0x02000A49 RID: 2633
			public class MoveWithAcceleration : Actions.Players.IPlayerAction, IAnimationSegmentAction<Player>
			{
				// Token: 0x06004E01 RID: 19969 RVA: 0x006D1C5C File Offset: 0x006CFE5C
				public MoveWithAcceleration(Vector2 offsetPerFrame, Vector2 accelerationPerFrame, int durationInFrames)
				{
					this._accelerationPerFrame = accelerationPerFrame;
					this._offsetPerFrame = offsetPerFrame;
					this._duration = durationInFrames;
				}

				// Token: 0x06004E02 RID: 19970 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Player obj)
				{
				}

				// Token: 0x17000599 RID: 1433
				// (get) Token: 0x06004E03 RID: 19971 RVA: 0x006D1C79 File Offset: 0x006CFE79
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E04 RID: 19972 RVA: 0x006D1C81 File Offset: 0x006CFE81
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E05 RID: 19973 RVA: 0x006D1C8C File Offset: 0x006CFE8C
				public void ApplyTo(Player obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					Vector2 value = this._offsetPerFrame * num + this._accelerationPerFrame * (num * num * 0.5f);
					obj.position += value;
					obj.velocity = this._offsetPerFrame + this._accelerationPerFrame * num;
					if (this._offsetPerFrame.X != 0f)
					{
						obj.direction = ((this._offsetPerFrame.X > 0f) ? 1 : -1);
					}
				}

				// Token: 0x040075F8 RID: 30200
				private Vector2 _offsetPerFrame;

				// Token: 0x040075F9 RID: 30201
				private Vector2 _accelerationPerFrame;

				// Token: 0x040075FA RID: 30202
				private int _duration;

				// Token: 0x040075FB RID: 30203
				private float _delay;
			}
		}

		// Token: 0x02000A4A RID: 2634
		public class NPCs
		{
			// Token: 0x02000A4B RID: 2635
			public interface INPCAction : IAnimationSegmentAction<NPC>
			{
			}

			// Token: 0x02000A4C RID: 2636
			public class Fade : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E07 RID: 19975 RVA: 0x006D1D41 File Offset: 0x006CFF41
				public Fade(int alphaPerFrame)
				{
					this._duration = 0;
					this._alphaPerFrame = alphaPerFrame;
				}

				// Token: 0x06004E08 RID: 19976 RVA: 0x006D1D57 File Offset: 0x006CFF57
				public Fade(int alphaPerFrame, int duration)
				{
					this._duration = duration;
					this._alphaPerFrame = alphaPerFrame;
				}

				// Token: 0x06004E09 RID: 19977 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700059A RID: 1434
				// (get) Token: 0x06004E0A RID: 19978 RVA: 0x006D1D6D File Offset: 0x006CFF6D
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E0B RID: 19979 RVA: 0x006D1D75 File Offset: 0x006CFF75
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E0C RID: 19980 RVA: 0x006D1D80 File Offset: 0x006CFF80
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					if (this._duration == 0)
					{
						obj.alpha = Utils.Clamp<int>(obj.alpha + this._alphaPerFrame, 0, 255);
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					obj.alpha = Utils.Clamp<int>(obj.alpha + (int)num * this._alphaPerFrame, 0, 255);
				}

				// Token: 0x040075FC RID: 30204
				private int _duration;

				// Token: 0x040075FD RID: 30205
				private int _alphaPerFrame;

				// Token: 0x040075FE RID: 30206
				private float _delay;
			}

			// Token: 0x02000A4D RID: 2637
			public class ShowItem : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E0D RID: 19981 RVA: 0x006D1DFA File Offset: 0x006CFFFA
				public ShowItem(int durationInFrames, int itemIdToShow)
				{
					this._duration = durationInFrames;
					this._itemIdToShow = itemIdToShow;
				}

				// Token: 0x06004E0E RID: 19982 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700059B RID: 1435
				// (get) Token: 0x06004E0F RID: 19983 RVA: 0x006D1E10 File Offset: 0x006D0010
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E10 RID: 19984 RVA: 0x006D1E18 File Offset: 0x006D0018
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E11 RID: 19985 RVA: 0x006D1E24 File Offset: 0x006D0024
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						this.FixNPCIfWasHoldingItem(obj);
						return;
					}
					obj.velocity = Vector2.Zero;
					obj.frameCounter = (double)num;
					obj.ai[0] = 23f;
					obj.ai[1] = (float)this._duration - num;
					obj.ai[2] = (float)this._itemIdToShow;
				}

				// Token: 0x06004E12 RID: 19986 RVA: 0x006D1E98 File Offset: 0x006D0098
				private void FixNPCIfWasHoldingItem(NPC obj)
				{
					if (obj.ai[0] == 23f)
					{
						obj.frameCounter = 0.0;
						obj.ai[0] = 0f;
						obj.ai[1] = 0f;
						obj.ai[2] = 0f;
					}
				}

				// Token: 0x040075FF RID: 30207
				private int _itemIdToShow;

				// Token: 0x04007600 RID: 30208
				private int _duration;

				// Token: 0x04007601 RID: 30209
				private float _delay;
			}

			// Token: 0x02000A4E RID: 2638
			public class Move : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E13 RID: 19987 RVA: 0x006D1EEA File Offset: 0x006D00EA
				public Move(Vector2 offsetPerFrame, int durationInFrames)
				{
					this._offsetPerFrame = offsetPerFrame;
					this._duration = durationInFrames;
				}

				// Token: 0x06004E14 RID: 19988 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700059C RID: 1436
				// (get) Token: 0x06004E15 RID: 19989 RVA: 0x006D1F00 File Offset: 0x006D0100
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E16 RID: 19990 RVA: 0x006D1F08 File Offset: 0x006D0108
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E17 RID: 19991 RVA: 0x006D1F14 File Offset: 0x006D0114
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					obj.position += this._offsetPerFrame * num;
					obj.velocity = this._offsetPerFrame;
					if (this._offsetPerFrame.X != 0f)
					{
						obj.direction = (obj.spriteDirection = ((this._offsetPerFrame.X > 0f) ? 1 : -1));
					}
				}

				// Token: 0x04007602 RID: 30210
				private Vector2 _offsetPerFrame;

				// Token: 0x04007603 RID: 30211
				private int _duration;

				// Token: 0x04007604 RID: 30212
				private float _delay;
			}

			// Token: 0x02000A4F RID: 2639
			public class MoveWithAcceleration : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E18 RID: 19992 RVA: 0x006D1FA6 File Offset: 0x006D01A6
				public MoveWithAcceleration(Vector2 offsetPerFrame, Vector2 accelerationPerFrame, int durationInFrames)
				{
					this._accelerationPerFrame = accelerationPerFrame;
					this._offsetPerFrame = offsetPerFrame;
					this._duration = durationInFrames;
				}

				// Token: 0x06004E19 RID: 19993 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700059D RID: 1437
				// (get) Token: 0x06004E1A RID: 19994 RVA: 0x006D1FC3 File Offset: 0x006D01C3
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E1B RID: 19995 RVA: 0x006D1FCB File Offset: 0x006D01CB
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E1C RID: 19996 RVA: 0x006D1FD4 File Offset: 0x006D01D4
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					Vector2 value = this._offsetPerFrame * num + this._accelerationPerFrame * (num * num * 0.5f);
					obj.position += value;
					obj.velocity = this._offsetPerFrame + this._accelerationPerFrame * num;
					if (this._offsetPerFrame.X != 0f)
					{
						obj.direction = (obj.spriteDirection = ((this._offsetPerFrame.X > 0f) ? 1 : -1));
					}
				}

				// Token: 0x04007605 RID: 30213
				private Vector2 _offsetPerFrame;

				// Token: 0x04007606 RID: 30214
				private Vector2 _accelerationPerFrame;

				// Token: 0x04007607 RID: 30215
				private int _duration;

				// Token: 0x04007608 RID: 30216
				private float _delay;
			}

			// Token: 0x02000A50 RID: 2640
			public class MoveWithRotor : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E1D RID: 19997 RVA: 0x006D2092 File Offset: 0x006D0292
				public MoveWithRotor(Vector2 radialOffset, float rotationPerFrame, Vector2 resultMultiplier, int durationInFrames)
				{
					this._radialOffset = rotationPerFrame;
					this._offsetPerFrame = radialOffset;
					this._resultMultiplier = resultMultiplier;
					this._duration = durationInFrames;
				}

				// Token: 0x06004E1E RID: 19998 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700059E RID: 1438
				// (get) Token: 0x06004E1F RID: 19999 RVA: 0x006D20B7 File Offset: 0x006D02B7
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E20 RID: 20000 RVA: 0x006D20BF File Offset: 0x006D02BF
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E21 RID: 20001 RVA: 0x006D20C8 File Offset: 0x006D02C8
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					Vector2 value = this._offsetPerFrame.RotatedBy((double)(this._radialOffset * num), default(Vector2)) * this._resultMultiplier;
					obj.position += value;
				}

				// Token: 0x04007609 RID: 30217
				private Vector2 _offsetPerFrame;

				// Token: 0x0400760A RID: 30218
				private Vector2 _resultMultiplier;

				// Token: 0x0400760B RID: 30219
				private float _radialOffset;

				// Token: 0x0400760C RID: 30220
				private int _duration;

				// Token: 0x0400760D RID: 30221
				private float _delay;
			}

			// Token: 0x02000A51 RID: 2641
			public class DoBunnyRestAnimation : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E22 RID: 20002 RVA: 0x006D2135 File Offset: 0x006D0335
				public DoBunnyRestAnimation(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004E23 RID: 20003 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700059F RID: 1439
				// (get) Token: 0x06004E24 RID: 20004 RVA: 0x006D2144 File Offset: 0x006D0344
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E25 RID: 20005 RVA: 0x006D214C File Offset: 0x006D034C
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E26 RID: 20006 RVA: 0x006D2158 File Offset: 0x006D0358
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					Rectangle frame = obj.frame;
					int num2 = 10;
					int i = (int)num;
					while (i > 4)
					{
						i -= 4;
						num2++;
						if (num2 > 13)
						{
							num2 = 13;
						}
					}
					obj.ai[0] = 21f;
					obj.ai[1] = 31f;
					obj.frameCounter = (double)i;
					obj.frame.Y = num2 * frame.Height;
				}

				// Token: 0x0400760E RID: 30222
				private int _duration;

				// Token: 0x0400760F RID: 30223
				private float _delay;
			}

			// Token: 0x02000A52 RID: 2642
			public class Wait : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E27 RID: 20007 RVA: 0x006D21E2 File Offset: 0x006D03E2
				public Wait(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004E28 RID: 20008 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x170005A0 RID: 1440
				// (get) Token: 0x06004E29 RID: 20009 RVA: 0x006D21F1 File Offset: 0x006D03F1
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E2A RID: 20010 RVA: 0x006D21F9 File Offset: 0x006D03F9
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					obj.velocity = Vector2.Zero;
				}

				// Token: 0x06004E2B RID: 20011 RVA: 0x006D2210 File Offset: 0x006D0410
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007610 RID: 30224
				private int _duration;

				// Token: 0x04007611 RID: 30225
				private float _delay;
			}

			// Token: 0x02000A53 RID: 2643
			public class Blink : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E2C RID: 20012 RVA: 0x006D2219 File Offset: 0x006D0419
				public Blink(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004E2D RID: 20013 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x170005A1 RID: 1441
				// (get) Token: 0x06004E2E RID: 20014 RVA: 0x006D2228 File Offset: 0x006D0428
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E2F RID: 20015 RVA: 0x006D2230 File Offset: 0x006D0430
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					obj.velocity = Vector2.Zero;
					obj.ai[0] = 0f;
					if (localTimeForObj > this._delay + (float)this._duration)
					{
						return;
					}
					obj.ai[0] = 1001f;
				}

				// Token: 0x06004E30 RID: 20016 RVA: 0x006D227E File Offset: 0x006D047E
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007612 RID: 30226
				private int _duration;

				// Token: 0x04007613 RID: 30227
				private float _delay;
			}

			// Token: 0x02000A54 RID: 2644
			public class LookAt : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E31 RID: 20017 RVA: 0x006D2287 File Offset: 0x006D0487
				public LookAt(int direction)
				{
					this._direction = direction;
				}

				// Token: 0x06004E32 RID: 20018 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x170005A2 RID: 1442
				// (get) Token: 0x06004E33 RID: 20019 RVA: 0x001EA4A7 File Offset: 0x001E86A7
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004E34 RID: 20020 RVA: 0x006D2298 File Offset: 0x006D0498
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					obj.direction = (obj.spriteDirection = this._direction);
				}

				// Token: 0x06004E35 RID: 20021 RVA: 0x006D22C4 File Offset: 0x006D04C4
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007614 RID: 30228
				private int _direction;

				// Token: 0x04007615 RID: 30229
				private float _delay;
			}

			// Token: 0x02000A55 RID: 2645
			public class PartyHard : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E37 RID: 20023 RVA: 0x006D22CD File Offset: 0x006D04CD
				public void BindTo(NPC obj)
				{
					obj.ForcePartyHatOn = true;
					obj.UpdateAltTexture();
				}

				// Token: 0x170005A3 RID: 1443
				// (get) Token: 0x06004E38 RID: 20024 RVA: 0x001EA4A7 File Offset: 0x001E86A7
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004E39 RID: 20025 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
				}

				// Token: 0x06004E3A RID: 20026 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void SetDelay(float delay)
				{
				}
			}

			// Token: 0x02000A56 RID: 2646
			public class ForceAltTexture : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E3B RID: 20027 RVA: 0x006D22DC File Offset: 0x006D04DC
				public ForceAltTexture(int altTexture)
				{
					this._altTexture = altTexture;
				}

				// Token: 0x06004E3C RID: 20028 RVA: 0x006D22EB File Offset: 0x006D04EB
				public void BindTo(NPC obj)
				{
					obj.altTexture = this._altTexture;
				}

				// Token: 0x170005A4 RID: 1444
				// (get) Token: 0x06004E3D RID: 20029 RVA: 0x001EA4A7 File Offset: 0x001E86A7
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004E3E RID: 20030 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
				}

				// Token: 0x06004E3F RID: 20031 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void SetDelay(float delay)
				{
				}

				// Token: 0x04007616 RID: 30230
				private int _altTexture;
			}

			// Token: 0x02000A57 RID: 2647
			public class Variant : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E40 RID: 20032 RVA: 0x006D22F9 File Offset: 0x006D04F9
				public Variant(int variant)
				{
					this._variant = variant;
				}

				// Token: 0x06004E41 RID: 20033 RVA: 0x006D2308 File Offset: 0x006D0508
				public void BindTo(NPC obj)
				{
					obj.townNpcVariationIndex = this._variant;
				}

				// Token: 0x170005A5 RID: 1445
				// (get) Token: 0x06004E42 RID: 20034 RVA: 0x001EA4A7 File Offset: 0x001E86A7
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004E43 RID: 20035 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
				}

				// Token: 0x06004E44 RID: 20036 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void SetDelay(float delay)
				{
				}

				// Token: 0x04007617 RID: 30231
				private int _variant;
			}

			// Token: 0x02000A58 RID: 2648
			public class ZombieKnockOnDoor : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004E45 RID: 20037 RVA: 0x006D2316 File Offset: 0x006D0516
				public ZombieKnockOnDoor(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004E46 RID: 20038 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x170005A6 RID: 1446
				// (get) Token: 0x06004E47 RID: 20039 RVA: 0x006D234F File Offset: 0x006D054F
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E48 RID: 20040 RVA: 0x006D2357 File Offset: 0x006D0557
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E49 RID: 20041 RVA: 0x006D2360 File Offset: 0x006D0560
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					if ((int)num % 60 / 4 <= 3)
					{
						obj.position += this.bumpOffset;
						obj.velocity = this.bumpVelocity;
						return;
					}
					obj.position -= this.bumpOffset;
					obj.velocity = Vector2.Zero;
				}

				// Token: 0x04007618 RID: 30232
				private int _duration;

				// Token: 0x04007619 RID: 30233
				private float _delay;

				// Token: 0x0400761A RID: 30234
				private Vector2 bumpOffset = new Vector2(-1f, 0f);

				// Token: 0x0400761B RID: 30235
				private Vector2 bumpVelocity = new Vector2(0.75f, 0f);
			}
		}

		// Token: 0x02000A59 RID: 2649
		public class Sprites
		{
			// Token: 0x02000A5A RID: 2650
			public interface ISpriteAction : IAnimationSegmentAction<Segments.LooseSprite>
			{
			}

			// Token: 0x02000A5B RID: 2651
			public class Fade : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004E4B RID: 20043 RVA: 0x006D23E2 File Offset: 0x006D05E2
				public Fade(float opacityTarget)
				{
					this._duration = 0;
					this._opacityTarget = opacityTarget;
				}

				// Token: 0x06004E4C RID: 20044 RVA: 0x006D23F8 File Offset: 0x006D05F8
				public Fade(float opacityTarget, int duration)
				{
					this._duration = duration;
					this._opacityTarget = opacityTarget;
				}

				// Token: 0x06004E4D RID: 20045 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x170005A7 RID: 1447
				// (get) Token: 0x06004E4E RID: 20046 RVA: 0x006D240E File Offset: 0x006D060E
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E4F RID: 20047 RVA: 0x006D2416 File Offset: 0x006D0616
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E50 RID: 20048 RVA: 0x006D2420 File Offset: 0x006D0620
				public void ApplyTo(Segments.LooseSprite obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					if (this._duration == 0)
					{
						obj.CurrentOpacity = this._opacityTarget;
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					obj.CurrentOpacity = MathHelper.Lerp(obj.CurrentOpacity, this._opacityTarget, Utils.GetLerpValue(0f, (float)this._duration, num, true));
				}

				// Token: 0x0400761C RID: 30236
				private int _duration;

				// Token: 0x0400761D RID: 30237
				private float _opacityTarget;

				// Token: 0x0400761E RID: 30238
				private float _delay;
			}

			// Token: 0x02000A5C RID: 2652
			public abstract class AScale : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004E51 RID: 20049 RVA: 0x006D2491 File Offset: 0x006D0691
				public AScale(Vector2 scaleTarget)
				{
					this.Duration = 0;
					this._scaleTarget = scaleTarget;
				}

				// Token: 0x06004E52 RID: 20050 RVA: 0x006D24A7 File Offset: 0x006D06A7
				public AScale(Vector2 scaleTarget, int duration)
				{
					this.Duration = duration;
					this._scaleTarget = scaleTarget;
				}

				// Token: 0x06004E53 RID: 20051 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x170005A8 RID: 1448
				// (get) Token: 0x06004E54 RID: 20052 RVA: 0x006D24BD File Offset: 0x006D06BD
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this.Duration;
					}
				}

				// Token: 0x06004E55 RID: 20053 RVA: 0x006D24C5 File Offset: 0x006D06C5
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E56 RID: 20054 RVA: 0x006D24D0 File Offset: 0x006D06D0
				public void ApplyTo(Segments.LooseSprite obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					if (this.Duration == 0)
					{
						obj.CurrentDrawData.scale = this._scaleTarget;
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this.Duration)
					{
						num = (float)this.Duration;
					}
					float progress = this.GetProgress(num);
					obj.CurrentDrawData.scale = Vector2.Lerp(obj.CurrentDrawData.scale, this._scaleTarget, progress);
				}

				// Token: 0x06004E57 RID: 20055
				protected abstract float GetProgress(float durationInFramesToApply);

				// Token: 0x0400761F RID: 30239
				protected int Duration;

				// Token: 0x04007620 RID: 30240
				private Vector2 _scaleTarget;

				// Token: 0x04007621 RID: 30241
				private float _delay;
			}

			// Token: 0x02000A5D RID: 2653
			public class LinearScale : Actions.Sprites.AScale
			{
				// Token: 0x06004E58 RID: 20056 RVA: 0x006D2546 File Offset: 0x006D0746
				public LinearScale(Vector2 scaleTarget) : base(scaleTarget)
				{
				}

				// Token: 0x06004E59 RID: 20057 RVA: 0x006D254F File Offset: 0x006D074F
				public LinearScale(Vector2 scaleTarget, int duration) : base(scaleTarget, duration)
				{
				}

				// Token: 0x06004E5A RID: 20058 RVA: 0x006D2559 File Offset: 0x006D0759
				protected override float GetProgress(float durationInFramesToApply)
				{
					return Utils.GetLerpValue(0f, (float)this.Duration, durationInFramesToApply, true);
				}
			}

			// Token: 0x02000A5E RID: 2654
			public class OutCircleScale : Actions.Sprites.AScale
			{
				// Token: 0x06004E5B RID: 20059 RVA: 0x006D2546 File Offset: 0x006D0746
				public OutCircleScale(Vector2 scaleTarget) : base(scaleTarget)
				{
				}

				// Token: 0x06004E5C RID: 20060 RVA: 0x006D254F File Offset: 0x006D074F
				public OutCircleScale(Vector2 scaleTarget, int duration) : base(scaleTarget, duration)
				{
				}

				// Token: 0x06004E5D RID: 20061 RVA: 0x006D2570 File Offset: 0x006D0770
				protected override float GetProgress(float durationInFramesToApply)
				{
					float num = Utils.GetLerpValue(0f, (float)this.Duration, durationInFramesToApply, true);
					num -= 1f;
					return (float)Math.Sqrt((double)(1f - num * num));
				}
			}

			// Token: 0x02000A5F RID: 2655
			public class Wait : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004E5E RID: 20062 RVA: 0x006D25A9 File Offset: 0x006D07A9
				public Wait(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004E5F RID: 20063 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x170005A9 RID: 1449
				// (get) Token: 0x06004E60 RID: 20064 RVA: 0x006D25B8 File Offset: 0x006D07B8
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E61 RID: 20065 RVA: 0x006D25C0 File Offset: 0x006D07C0
				public void ApplyTo(Segments.LooseSprite obj, float localTimeForObj)
				{
					float delay = this._delay;
				}

				// Token: 0x06004E62 RID: 20066 RVA: 0x006D25CB File Offset: 0x006D07CB
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007622 RID: 30242
				private int _duration;

				// Token: 0x04007623 RID: 30243
				private float _delay;
			}

			// Token: 0x02000A60 RID: 2656
			public class SimulateGravity : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004E63 RID: 20067 RVA: 0x006D25D4 File Offset: 0x006D07D4
				public SimulateGravity(Vector2 initialVelocity, Vector2 gravityPerFrame, float rotationPerFrame, int duration)
				{
					this._duration = duration;
					this._initialVelocity = initialVelocity;
					this._gravityPerFrame = gravityPerFrame;
					this._rotationPerFrame = rotationPerFrame;
				}

				// Token: 0x06004E64 RID: 20068 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x170005AA RID: 1450
				// (get) Token: 0x06004E65 RID: 20069 RVA: 0x006D25F9 File Offset: 0x006D07F9
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E66 RID: 20070 RVA: 0x006D2601 File Offset: 0x006D0801
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E67 RID: 20071 RVA: 0x006D260C File Offset: 0x006D080C
				public void ApplyTo(Segments.LooseSprite obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					float num = localTimeForObj - this._delay;
					if (num > (float)this._duration)
					{
						num = (float)this._duration;
					}
					Vector2 value = this._initialVelocity * num + this._gravityPerFrame * (num * num);
					obj.CurrentDrawData.position = obj.CurrentDrawData.position + value;
					obj.CurrentDrawData.rotation = obj.CurrentDrawData.rotation + this._rotationPerFrame * num;
				}

				// Token: 0x04007624 RID: 30244
				private int _duration;

				// Token: 0x04007625 RID: 30245
				private float _delay;

				// Token: 0x04007626 RID: 30246
				private Vector2 _initialVelocity;

				// Token: 0x04007627 RID: 30247
				private Vector2 _gravityPerFrame;

				// Token: 0x04007628 RID: 30248
				private float _rotationPerFrame;
			}

			// Token: 0x02000A61 RID: 2657
			public class SetFrame : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004E68 RID: 20072 RVA: 0x006D2691 File Offset: 0x006D0891
				public SetFrame(int frameX, int frameY, int paddingX = 2, int paddingY = 2)
				{
					this._targetFrameX = frameX;
					this._targetFrameY = frameY;
					this._paddingX = paddingX;
					this._paddingY = paddingY;
				}

				// Token: 0x06004E69 RID: 20073 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x170005AB RID: 1451
				// (get) Token: 0x06004E6A RID: 20074 RVA: 0x001EA4A7 File Offset: 0x001E86A7
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004E6B RID: 20075 RVA: 0x006D26B6 File Offset: 0x006D08B6
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E6C RID: 20076 RVA: 0x006D26C0 File Offset: 0x006D08C0
				public void ApplyTo(Segments.LooseSprite obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					Rectangle value = obj.CurrentDrawData.sourceRect.Value;
					value.X = (value.Width + this._paddingX) * this._targetFrameX;
					value.Y = (value.Height + this._paddingY) * this._targetFrameY;
					obj.CurrentDrawData.sourceRect = new Rectangle?(value);
				}

				// Token: 0x04007629 RID: 30249
				private int _targetFrameX;

				// Token: 0x0400762A RID: 30250
				private int _targetFrameY;

				// Token: 0x0400762B RID: 30251
				private int _paddingX;

				// Token: 0x0400762C RID: 30252
				private int _paddingY;

				// Token: 0x0400762D RID: 30253
				private float _delay;
			}

			// Token: 0x02000A62 RID: 2658
			public class SetFrameSequence : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004E6D RID: 20077 RVA: 0x006D272F File Offset: 0x006D092F
				public SetFrameSequence(int duration, Point[] frameIndices, int timePerFrame, int paddingX = 2, int paddingY = 2) : this(frameIndices, timePerFrame, paddingX, paddingY)
				{
					this._duration = duration;
					this._loop = true;
				}

				// Token: 0x06004E6E RID: 20078 RVA: 0x006D274B File Offset: 0x006D094B
				public SetFrameSequence(Point[] frameIndices, int timePerFrame, int paddingX = 2, int paddingY = 2)
				{
					this._frameIndices = frameIndices;
					this._timePerFrame = timePerFrame;
					this._paddingX = paddingX;
					this._paddingY = paddingY;
					this._duration = this._timePerFrame * this._frameIndices.Length;
				}

				// Token: 0x06004E6F RID: 20079 RVA: 0x0000B7AA File Offset: 0x000099AA
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x170005AC RID: 1452
				// (get) Token: 0x06004E70 RID: 20080 RVA: 0x006D2785 File Offset: 0x006D0985
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004E71 RID: 20081 RVA: 0x006D278D File Offset: 0x006D098D
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004E72 RID: 20082 RVA: 0x006D2798 File Offset: 0x006D0998
				public void ApplyTo(Segments.LooseSprite obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					Rectangle value = obj.CurrentDrawData.sourceRect.Value;
					int num2;
					if (this._loop)
					{
						int num = this._frameIndices.Length;
						num2 = (int)(localTimeForObj % (float)(this._timePerFrame * num)) / this._timePerFrame;
						if (num2 >= num)
						{
							num2 = num - 1;
						}
					}
					else
					{
						float num3 = localTimeForObj - this._delay;
						if (num3 > (float)this._duration)
						{
							num3 = (float)this._duration;
						}
						num2 = (int)(num3 / (float)this._timePerFrame);
						if (num2 >= this._frameIndices.Length)
						{
							num2 = this._frameIndices.Length - 1;
						}
					}
					Point point = this._frameIndices[num2];
					value.X = (value.Width + this._paddingX) * point.X;
					value.Y = (value.Height + this._paddingY) * point.Y;
					obj.CurrentDrawData.sourceRect = new Rectangle?(value);
				}

				// Token: 0x0400762E RID: 30254
				private Point[] _frameIndices;

				// Token: 0x0400762F RID: 30255
				private int _timePerFrame;

				// Token: 0x04007630 RID: 30256
				private int _paddingX;

				// Token: 0x04007631 RID: 30257
				private int _paddingY;

				// Token: 0x04007632 RID: 30258
				private float _delay;

				// Token: 0x04007633 RID: 30259
				private int _duration;

				// Token: 0x04007634 RID: 30260
				private bool _loop;
			}
		}
	}
}

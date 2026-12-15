using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Animations
{
	// Token: 0x020009E7 RID: 2535
	public class Actions
	{
		// Token: 0x020009E8 RID: 2536
		public class Players
		{
			// Token: 0x020009E9 RID: 2537
			public interface IPlayerAction : IAnimationSegmentAction<Player>
			{
			}

			// Token: 0x020009EA RID: 2538
			public class Fade : Actions.Players.IPlayerAction, IAnimationSegmentAction<Player>
			{
				// Token: 0x06004C44 RID: 19524 RVA: 0x006BE1F2 File Offset: 0x006BC3F2
				public Fade(float opacityTarget)
				{
					this._duration = 0;
					this._opacityTarget = opacityTarget;
				}

				// Token: 0x06004C45 RID: 19525 RVA: 0x006BE208 File Offset: 0x006BC408
				public Fade(float opacityTarget, int duration)
				{
					this._duration = duration;
					this._opacityTarget = opacityTarget;
				}

				// Token: 0x06004C46 RID: 19526 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Player obj)
				{
				}

				// Token: 0x17000588 RID: 1416
				// (get) Token: 0x06004C47 RID: 19527 RVA: 0x006BE21E File Offset: 0x006BC41E
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C48 RID: 19528 RVA: 0x006BE226 File Offset: 0x006BC426
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004C49 RID: 19529 RVA: 0x006BE230 File Offset: 0x006BC430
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

				// Token: 0x04007444 RID: 29764
				private int _duration;

				// Token: 0x04007445 RID: 29765
				private float _opacityTarget;

				// Token: 0x04007446 RID: 29766
				private float _delay;
			}

			// Token: 0x020009EB RID: 2539
			public class Wait : Actions.Players.IPlayerAction, IAnimationSegmentAction<Player>
			{
				// Token: 0x06004C4A RID: 19530 RVA: 0x006BE2A1 File Offset: 0x006BC4A1
				public Wait(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004C4B RID: 19531 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Player obj)
				{
				}

				// Token: 0x17000589 RID: 1417
				// (get) Token: 0x06004C4C RID: 19532 RVA: 0x006BE2B0 File Offset: 0x006BC4B0
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C4D RID: 19533 RVA: 0x006BE2B8 File Offset: 0x006BC4B8
				public void ApplyTo(Player obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					obj.velocity = Vector2.Zero;
				}

				// Token: 0x06004C4E RID: 19534 RVA: 0x006BE2CF File Offset: 0x006BC4CF
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007447 RID: 29767
				private int _duration;

				// Token: 0x04007448 RID: 29768
				private float _delay;
			}

			// Token: 0x020009EC RID: 2540
			public class LookAt : Actions.Players.IPlayerAction, IAnimationSegmentAction<Player>
			{
				// Token: 0x06004C4F RID: 19535 RVA: 0x006BE2D8 File Offset: 0x006BC4D8
				public LookAt(int direction)
				{
					this._direction = direction;
				}

				// Token: 0x06004C50 RID: 19536 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Player obj)
				{
				}

				// Token: 0x1700058A RID: 1418
				// (get) Token: 0x06004C51 RID: 19537 RVA: 0x001D13AB File Offset: 0x001CF5AB
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004C52 RID: 19538 RVA: 0x006BE2E7 File Offset: 0x006BC4E7
				public void ApplyTo(Player obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					obj.direction = this._direction;
				}

				// Token: 0x06004C53 RID: 19539 RVA: 0x006BE2FF File Offset: 0x006BC4FF
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007449 RID: 29769
				private int _direction;

				// Token: 0x0400744A RID: 29770
				private float _delay;
			}

			// Token: 0x020009ED RID: 2541
			public class MoveWithAcceleration : Actions.Players.IPlayerAction, IAnimationSegmentAction<Player>
			{
				// Token: 0x06004C54 RID: 19540 RVA: 0x006BE308 File Offset: 0x006BC508
				public MoveWithAcceleration(Vector2 offsetPerFrame, Vector2 accelerationPerFrame, int durationInFrames)
				{
					this._accelerationPerFrame = accelerationPerFrame;
					this._offsetPerFrame = offsetPerFrame;
					this._duration = durationInFrames;
				}

				// Token: 0x06004C55 RID: 19541 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Player obj)
				{
				}

				// Token: 0x1700058B RID: 1419
				// (get) Token: 0x06004C56 RID: 19542 RVA: 0x006BE325 File Offset: 0x006BC525
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C57 RID: 19543 RVA: 0x006BE32D File Offset: 0x006BC52D
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004C58 RID: 19544 RVA: 0x006BE338 File Offset: 0x006BC538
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

				// Token: 0x0400744B RID: 29771
				private Vector2 _offsetPerFrame;

				// Token: 0x0400744C RID: 29772
				private Vector2 _accelerationPerFrame;

				// Token: 0x0400744D RID: 29773
				private int _duration;

				// Token: 0x0400744E RID: 29774
				private float _delay;
			}
		}

		// Token: 0x020009EE RID: 2542
		public class NPCs
		{
			// Token: 0x020009EF RID: 2543
			public interface INPCAction : IAnimationSegmentAction<NPC>
			{
			}

			// Token: 0x020009F0 RID: 2544
			public class Fade : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C5A RID: 19546 RVA: 0x006BE3ED File Offset: 0x006BC5ED
				public Fade(int alphaPerFrame)
				{
					this._duration = 0;
					this._alphaPerFrame = alphaPerFrame;
				}

				// Token: 0x06004C5B RID: 19547 RVA: 0x006BE403 File Offset: 0x006BC603
				public Fade(int alphaPerFrame, int duration)
				{
					this._duration = duration;
					this._alphaPerFrame = alphaPerFrame;
				}

				// Token: 0x06004C5C RID: 19548 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700058C RID: 1420
				// (get) Token: 0x06004C5D RID: 19549 RVA: 0x006BE419 File Offset: 0x006BC619
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C5E RID: 19550 RVA: 0x006BE421 File Offset: 0x006BC621
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004C5F RID: 19551 RVA: 0x006BE42C File Offset: 0x006BC62C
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

				// Token: 0x0400744F RID: 29775
				private int _duration;

				// Token: 0x04007450 RID: 29776
				private int _alphaPerFrame;

				// Token: 0x04007451 RID: 29777
				private float _delay;
			}

			// Token: 0x020009F1 RID: 2545
			public class ShowItem : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C60 RID: 19552 RVA: 0x006BE4A6 File Offset: 0x006BC6A6
				public ShowItem(int durationInFrames, int itemIdToShow)
				{
					this._duration = durationInFrames;
					this._itemIdToShow = itemIdToShow;
				}

				// Token: 0x06004C61 RID: 19553 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700058D RID: 1421
				// (get) Token: 0x06004C62 RID: 19554 RVA: 0x006BE4BC File Offset: 0x006BC6BC
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C63 RID: 19555 RVA: 0x006BE4C4 File Offset: 0x006BC6C4
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004C64 RID: 19556 RVA: 0x006BE4D0 File Offset: 0x006BC6D0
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

				// Token: 0x06004C65 RID: 19557 RVA: 0x006BE544 File Offset: 0x006BC744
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

				// Token: 0x04007452 RID: 29778
				private int _itemIdToShow;

				// Token: 0x04007453 RID: 29779
				private int _duration;

				// Token: 0x04007454 RID: 29780
				private float _delay;
			}

			// Token: 0x020009F2 RID: 2546
			public class Move : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C66 RID: 19558 RVA: 0x006BE596 File Offset: 0x006BC796
				public Move(Vector2 offsetPerFrame, int durationInFrames)
				{
					this._offsetPerFrame = offsetPerFrame;
					this._duration = durationInFrames;
				}

				// Token: 0x06004C67 RID: 19559 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700058E RID: 1422
				// (get) Token: 0x06004C68 RID: 19560 RVA: 0x006BE5AC File Offset: 0x006BC7AC
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C69 RID: 19561 RVA: 0x006BE5B4 File Offset: 0x006BC7B4
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004C6A RID: 19562 RVA: 0x006BE5C0 File Offset: 0x006BC7C0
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

				// Token: 0x04007455 RID: 29781
				private Vector2 _offsetPerFrame;

				// Token: 0x04007456 RID: 29782
				private int _duration;

				// Token: 0x04007457 RID: 29783
				private float _delay;
			}

			// Token: 0x020009F3 RID: 2547
			public class MoveWithAcceleration : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C6B RID: 19563 RVA: 0x006BE652 File Offset: 0x006BC852
				public MoveWithAcceleration(Vector2 offsetPerFrame, Vector2 accelerationPerFrame, int durationInFrames)
				{
					this._accelerationPerFrame = accelerationPerFrame;
					this._offsetPerFrame = offsetPerFrame;
					this._duration = durationInFrames;
				}

				// Token: 0x06004C6C RID: 19564 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x1700058F RID: 1423
				// (get) Token: 0x06004C6D RID: 19565 RVA: 0x006BE66F File Offset: 0x006BC86F
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C6E RID: 19566 RVA: 0x006BE677 File Offset: 0x006BC877
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004C6F RID: 19567 RVA: 0x006BE680 File Offset: 0x006BC880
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

				// Token: 0x04007458 RID: 29784
				private Vector2 _offsetPerFrame;

				// Token: 0x04007459 RID: 29785
				private Vector2 _accelerationPerFrame;

				// Token: 0x0400745A RID: 29786
				private int _duration;

				// Token: 0x0400745B RID: 29787
				private float _delay;
			}

			// Token: 0x020009F4 RID: 2548
			public class MoveWithRotor : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C70 RID: 19568 RVA: 0x006BE73E File Offset: 0x006BC93E
				public MoveWithRotor(Vector2 radialOffset, float rotationPerFrame, Vector2 resultMultiplier, int durationInFrames)
				{
					this._radialOffset = rotationPerFrame;
					this._offsetPerFrame = radialOffset;
					this._resultMultiplier = resultMultiplier;
					this._duration = durationInFrames;
				}

				// Token: 0x06004C71 RID: 19569 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x17000590 RID: 1424
				// (get) Token: 0x06004C72 RID: 19570 RVA: 0x006BE763 File Offset: 0x006BC963
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C73 RID: 19571 RVA: 0x006BE76B File Offset: 0x006BC96B
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004C74 RID: 19572 RVA: 0x006BE774 File Offset: 0x006BC974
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

				// Token: 0x0400745C RID: 29788
				private Vector2 _offsetPerFrame;

				// Token: 0x0400745D RID: 29789
				private Vector2 _resultMultiplier;

				// Token: 0x0400745E RID: 29790
				private float _radialOffset;

				// Token: 0x0400745F RID: 29791
				private int _duration;

				// Token: 0x04007460 RID: 29792
				private float _delay;
			}

			// Token: 0x020009F5 RID: 2549
			public class DoBunnyRestAnimation : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C75 RID: 19573 RVA: 0x006BE7E1 File Offset: 0x006BC9E1
				public DoBunnyRestAnimation(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004C76 RID: 19574 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x17000591 RID: 1425
				// (get) Token: 0x06004C77 RID: 19575 RVA: 0x006BE7F0 File Offset: 0x006BC9F0
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C78 RID: 19576 RVA: 0x006BE7F8 File Offset: 0x006BC9F8
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004C79 RID: 19577 RVA: 0x006BE804 File Offset: 0x006BCA04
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

				// Token: 0x04007461 RID: 29793
				private int _duration;

				// Token: 0x04007462 RID: 29794
				private float _delay;
			}

			// Token: 0x020009F6 RID: 2550
			public class Wait : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C7A RID: 19578 RVA: 0x006BE88E File Offset: 0x006BCA8E
				public Wait(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004C7B RID: 19579 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x17000592 RID: 1426
				// (get) Token: 0x06004C7C RID: 19580 RVA: 0x006BE89D File Offset: 0x006BCA9D
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C7D RID: 19581 RVA: 0x006BE8A5 File Offset: 0x006BCAA5
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					obj.velocity = Vector2.Zero;
				}

				// Token: 0x06004C7E RID: 19582 RVA: 0x006BE8BC File Offset: 0x006BCABC
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007463 RID: 29795
				private int _duration;

				// Token: 0x04007464 RID: 29796
				private float _delay;
			}

			// Token: 0x020009F7 RID: 2551
			public class Blink : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C7F RID: 19583 RVA: 0x006BE8C5 File Offset: 0x006BCAC5
				public Blink(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004C80 RID: 19584 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x17000593 RID: 1427
				// (get) Token: 0x06004C81 RID: 19585 RVA: 0x006BE8D4 File Offset: 0x006BCAD4
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C82 RID: 19586 RVA: 0x006BE8DC File Offset: 0x006BCADC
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

				// Token: 0x06004C83 RID: 19587 RVA: 0x006BE92A File Offset: 0x006BCB2A
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007465 RID: 29797
				private int _duration;

				// Token: 0x04007466 RID: 29798
				private float _delay;
			}

			// Token: 0x020009F8 RID: 2552
			public class LookAt : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C84 RID: 19588 RVA: 0x006BE933 File Offset: 0x006BCB33
				public LookAt(int direction)
				{
					this._direction = direction;
				}

				// Token: 0x06004C85 RID: 19589 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x17000594 RID: 1428
				// (get) Token: 0x06004C86 RID: 19590 RVA: 0x001D13AB File Offset: 0x001CF5AB
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004C87 RID: 19591 RVA: 0x006BE944 File Offset: 0x006BCB44
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
					if (localTimeForObj < this._delay)
					{
						return;
					}
					obj.direction = (obj.spriteDirection = this._direction);
				}

				// Token: 0x06004C88 RID: 19592 RVA: 0x006BE970 File Offset: 0x006BCB70
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007467 RID: 29799
				private int _direction;

				// Token: 0x04007468 RID: 29800
				private float _delay;
			}

			// Token: 0x020009F9 RID: 2553
			public class PartyHard : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C8A RID: 19594 RVA: 0x006BE979 File Offset: 0x006BCB79
				public void BindTo(NPC obj)
				{
					obj.ForcePartyHatOn = true;
					obj.UpdateAltTexture();
				}

				// Token: 0x17000595 RID: 1429
				// (get) Token: 0x06004C8B RID: 19595 RVA: 0x001D13AB File Offset: 0x001CF5AB
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004C8C RID: 19596 RVA: 0x0001997E File Offset: 0x00017B7E
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
				}

				// Token: 0x06004C8D RID: 19597 RVA: 0x0001997E File Offset: 0x00017B7E
				public void SetDelay(float delay)
				{
				}
			}

			// Token: 0x020009FA RID: 2554
			public class ForceAltTexture : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C8E RID: 19598 RVA: 0x006BE988 File Offset: 0x006BCB88
				public ForceAltTexture(int altTexture)
				{
					this._altTexture = altTexture;
				}

				// Token: 0x06004C8F RID: 19599 RVA: 0x006BE997 File Offset: 0x006BCB97
				public void BindTo(NPC obj)
				{
					obj.altTexture = this._altTexture;
				}

				// Token: 0x17000596 RID: 1430
				// (get) Token: 0x06004C90 RID: 19600 RVA: 0x001D13AB File Offset: 0x001CF5AB
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004C91 RID: 19601 RVA: 0x0001997E File Offset: 0x00017B7E
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
				}

				// Token: 0x06004C92 RID: 19602 RVA: 0x0001997E File Offset: 0x00017B7E
				public void SetDelay(float delay)
				{
				}

				// Token: 0x04007469 RID: 29801
				private int _altTexture;
			}

			// Token: 0x020009FB RID: 2555
			public class Variant : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C93 RID: 19603 RVA: 0x006BE9A5 File Offset: 0x006BCBA5
				public Variant(int variant)
				{
					this._variant = variant;
				}

				// Token: 0x06004C94 RID: 19604 RVA: 0x006BE9B4 File Offset: 0x006BCBB4
				public void BindTo(NPC obj)
				{
					obj.townNpcVariationIndex = this._variant;
				}

				// Token: 0x17000597 RID: 1431
				// (get) Token: 0x06004C95 RID: 19605 RVA: 0x001D13AB File Offset: 0x001CF5AB
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004C96 RID: 19606 RVA: 0x0001997E File Offset: 0x00017B7E
				public void ApplyTo(NPC obj, float localTimeForObj)
				{
				}

				// Token: 0x06004C97 RID: 19607 RVA: 0x0001997E File Offset: 0x00017B7E
				public void SetDelay(float delay)
				{
				}

				// Token: 0x0400746A RID: 29802
				private int _variant;
			}

			// Token: 0x020009FC RID: 2556
			public class ZombieKnockOnDoor : Actions.NPCs.INPCAction, IAnimationSegmentAction<NPC>
			{
				// Token: 0x06004C98 RID: 19608 RVA: 0x006BE9C2 File Offset: 0x006BCBC2
				public ZombieKnockOnDoor(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004C99 RID: 19609 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(NPC obj)
				{
				}

				// Token: 0x17000598 RID: 1432
				// (get) Token: 0x06004C9A RID: 19610 RVA: 0x006BE9FB File Offset: 0x006BCBFB
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004C9B RID: 19611 RVA: 0x006BEA03 File Offset: 0x006BCC03
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004C9C RID: 19612 RVA: 0x006BEA0C File Offset: 0x006BCC0C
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

				// Token: 0x0400746B RID: 29803
				private int _duration;

				// Token: 0x0400746C RID: 29804
				private float _delay;

				// Token: 0x0400746D RID: 29805
				private Vector2 bumpOffset = new Vector2(-1f, 0f);

				// Token: 0x0400746E RID: 29806
				private Vector2 bumpVelocity = new Vector2(0.75f, 0f);
			}
		}

		// Token: 0x020009FD RID: 2557
		public class Sprites
		{
			// Token: 0x020009FE RID: 2558
			public interface ISpriteAction : IAnimationSegmentAction<Segments.LooseSprite>
			{
			}

			// Token: 0x020009FF RID: 2559
			public class Fade : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004C9E RID: 19614 RVA: 0x006BEA8E File Offset: 0x006BCC8E
				public Fade(float opacityTarget)
				{
					this._duration = 0;
					this._opacityTarget = opacityTarget;
				}

				// Token: 0x06004C9F RID: 19615 RVA: 0x006BEAA4 File Offset: 0x006BCCA4
				public Fade(float opacityTarget, int duration)
				{
					this._duration = duration;
					this._opacityTarget = opacityTarget;
				}

				// Token: 0x06004CA0 RID: 19616 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x17000599 RID: 1433
				// (get) Token: 0x06004CA1 RID: 19617 RVA: 0x006BEABA File Offset: 0x006BCCBA
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004CA2 RID: 19618 RVA: 0x006BEAC2 File Offset: 0x006BCCC2
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004CA3 RID: 19619 RVA: 0x006BEACC File Offset: 0x006BCCCC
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

				// Token: 0x0400746F RID: 29807
				private int _duration;

				// Token: 0x04007470 RID: 29808
				private float _opacityTarget;

				// Token: 0x04007471 RID: 29809
				private float _delay;
			}

			// Token: 0x02000A00 RID: 2560
			public abstract class AScale : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004CA4 RID: 19620 RVA: 0x006BEB3D File Offset: 0x006BCD3D
				public AScale(Vector2 scaleTarget)
				{
					this.Duration = 0;
					this._scaleTarget = scaleTarget;
				}

				// Token: 0x06004CA5 RID: 19621 RVA: 0x006BEB53 File Offset: 0x006BCD53
				public AScale(Vector2 scaleTarget, int duration)
				{
					this.Duration = duration;
					this._scaleTarget = scaleTarget;
				}

				// Token: 0x06004CA6 RID: 19622 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x1700059A RID: 1434
				// (get) Token: 0x06004CA7 RID: 19623 RVA: 0x006BEB69 File Offset: 0x006BCD69
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this.Duration;
					}
				}

				// Token: 0x06004CA8 RID: 19624 RVA: 0x006BEB71 File Offset: 0x006BCD71
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004CA9 RID: 19625 RVA: 0x006BEB7C File Offset: 0x006BCD7C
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

				// Token: 0x06004CAA RID: 19626
				protected abstract float GetProgress(float durationInFramesToApply);

				// Token: 0x04007472 RID: 29810
				protected int Duration;

				// Token: 0x04007473 RID: 29811
				private Vector2 _scaleTarget;

				// Token: 0x04007474 RID: 29812
				private float _delay;
			}

			// Token: 0x02000A01 RID: 2561
			public class LinearScale : Actions.Sprites.AScale
			{
				// Token: 0x06004CAB RID: 19627 RVA: 0x006BEBF2 File Offset: 0x006BCDF2
				public LinearScale(Vector2 scaleTarget) : base(scaleTarget)
				{
				}

				// Token: 0x06004CAC RID: 19628 RVA: 0x006BEBFB File Offset: 0x006BCDFB
				public LinearScale(Vector2 scaleTarget, int duration) : base(scaleTarget, duration)
				{
				}

				// Token: 0x06004CAD RID: 19629 RVA: 0x006BEC05 File Offset: 0x006BCE05
				protected override float GetProgress(float durationInFramesToApply)
				{
					return Utils.GetLerpValue(0f, (float)this.Duration, durationInFramesToApply, true);
				}
			}

			// Token: 0x02000A02 RID: 2562
			public class OutCircleScale : Actions.Sprites.AScale
			{
				// Token: 0x06004CAE RID: 19630 RVA: 0x006BEBF2 File Offset: 0x006BCDF2
				public OutCircleScale(Vector2 scaleTarget) : base(scaleTarget)
				{
				}

				// Token: 0x06004CAF RID: 19631 RVA: 0x006BEBFB File Offset: 0x006BCDFB
				public OutCircleScale(Vector2 scaleTarget, int duration) : base(scaleTarget, duration)
				{
				}

				// Token: 0x06004CB0 RID: 19632 RVA: 0x006BEC1C File Offset: 0x006BCE1C
				protected override float GetProgress(float durationInFramesToApply)
				{
					float num = Utils.GetLerpValue(0f, (float)this.Duration, durationInFramesToApply, true);
					num -= 1f;
					return (float)Math.Sqrt((double)(1f - num * num));
				}
			}

			// Token: 0x02000A03 RID: 2563
			public class Wait : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004CB1 RID: 19633 RVA: 0x006BEC55 File Offset: 0x006BCE55
				public Wait(int durationInFrames)
				{
					this._duration = durationInFrames;
				}

				// Token: 0x06004CB2 RID: 19634 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x1700059B RID: 1435
				// (get) Token: 0x06004CB3 RID: 19635 RVA: 0x006BEC64 File Offset: 0x006BCE64
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004CB4 RID: 19636 RVA: 0x006BEC6C File Offset: 0x006BCE6C
				public void ApplyTo(Segments.LooseSprite obj, float localTimeForObj)
				{
					float delay = this._delay;
				}

				// Token: 0x06004CB5 RID: 19637 RVA: 0x006BEC77 File Offset: 0x006BCE77
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x04007475 RID: 29813
				private int _duration;

				// Token: 0x04007476 RID: 29814
				private float _delay;
			}

			// Token: 0x02000A04 RID: 2564
			public class SimulateGravity : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004CB6 RID: 19638 RVA: 0x006BEC80 File Offset: 0x006BCE80
				public SimulateGravity(Vector2 initialVelocity, Vector2 gravityPerFrame, float rotationPerFrame, int duration)
				{
					this._duration = duration;
					this._initialVelocity = initialVelocity;
					this._gravityPerFrame = gravityPerFrame;
					this._rotationPerFrame = rotationPerFrame;
				}

				// Token: 0x06004CB7 RID: 19639 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x1700059C RID: 1436
				// (get) Token: 0x06004CB8 RID: 19640 RVA: 0x006BECA5 File Offset: 0x006BCEA5
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004CB9 RID: 19641 RVA: 0x006BECAD File Offset: 0x006BCEAD
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004CBA RID: 19642 RVA: 0x006BECB8 File Offset: 0x006BCEB8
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

				// Token: 0x04007477 RID: 29815
				private int _duration;

				// Token: 0x04007478 RID: 29816
				private float _delay;

				// Token: 0x04007479 RID: 29817
				private Vector2 _initialVelocity;

				// Token: 0x0400747A RID: 29818
				private Vector2 _gravityPerFrame;

				// Token: 0x0400747B RID: 29819
				private float _rotationPerFrame;
			}

			// Token: 0x02000A05 RID: 2565
			public class SetFrame : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004CBB RID: 19643 RVA: 0x006BED3D File Offset: 0x006BCF3D
				public SetFrame(int frameX, int frameY, int paddingX = 2, int paddingY = 2)
				{
					this._targetFrameX = frameX;
					this._targetFrameY = frameY;
					this._paddingX = paddingX;
					this._paddingY = paddingY;
				}

				// Token: 0x06004CBC RID: 19644 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x1700059D RID: 1437
				// (get) Token: 0x06004CBD RID: 19645 RVA: 0x001D13AB File Offset: 0x001CF5AB
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06004CBE RID: 19646 RVA: 0x006BED62 File Offset: 0x006BCF62
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004CBF RID: 19647 RVA: 0x006BED6C File Offset: 0x006BCF6C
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

				// Token: 0x0400747C RID: 29820
				private int _targetFrameX;

				// Token: 0x0400747D RID: 29821
				private int _targetFrameY;

				// Token: 0x0400747E RID: 29822
				private int _paddingX;

				// Token: 0x0400747F RID: 29823
				private int _paddingY;

				// Token: 0x04007480 RID: 29824
				private float _delay;
			}

			// Token: 0x02000A06 RID: 2566
			public class SetFrameSequence : Actions.Sprites.ISpriteAction, IAnimationSegmentAction<Segments.LooseSprite>
			{
				// Token: 0x06004CC0 RID: 19648 RVA: 0x006BEDDB File Offset: 0x006BCFDB
				public SetFrameSequence(int duration, Point[] frameIndices, int timePerFrame, int paddingX = 2, int paddingY = 2) : this(frameIndices, timePerFrame, paddingX, paddingY)
				{
					this._duration = duration;
					this._loop = true;
				}

				// Token: 0x06004CC1 RID: 19649 RVA: 0x006BEDF7 File Offset: 0x006BCFF7
				public SetFrameSequence(Point[] frameIndices, int timePerFrame, int paddingX = 2, int paddingY = 2)
				{
					this._frameIndices = frameIndices;
					this._timePerFrame = timePerFrame;
					this._paddingX = paddingX;
					this._paddingY = paddingY;
					this._duration = this._timePerFrame * this._frameIndices.Length;
				}

				// Token: 0x06004CC2 RID: 19650 RVA: 0x0001997E File Offset: 0x00017B7E
				public void BindTo(Segments.LooseSprite obj)
				{
				}

				// Token: 0x1700059E RID: 1438
				// (get) Token: 0x06004CC3 RID: 19651 RVA: 0x006BEE31 File Offset: 0x006BD031
				public int ExpectedLengthOfActionInFrames
				{
					get
					{
						return this._duration;
					}
				}

				// Token: 0x06004CC4 RID: 19652 RVA: 0x006BEE39 File Offset: 0x006BD039
				public void SetDelay(float delay)
				{
					this._delay = delay;
				}

				// Token: 0x06004CC5 RID: 19653 RVA: 0x006BEE44 File Offset: 0x006BD044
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

				// Token: 0x04007481 RID: 29825
				private Point[] _frameIndices;

				// Token: 0x04007482 RID: 29826
				private int _timePerFrame;

				// Token: 0x04007483 RID: 29827
				private int _paddingX;

				// Token: 0x04007484 RID: 29828
				private int _paddingY;

				// Token: 0x04007485 RID: 29829
				private float _delay;

				// Token: 0x04007486 RID: 29830
				private int _duration;

				// Token: 0x04007487 RID: 29831
				private bool _loop;
			}
		}
	}
}

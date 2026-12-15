using System;

namespace Terraria.GameContent
{
	// Token: 0x0200056B RID: 1387
	public struct PlayerEyeHelper
	{
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06003149 RID: 12617 RVA: 0x005C0210 File Offset: 0x005BE410
		// (set) Token: 0x0600314A RID: 12618 RVA: 0x005C0218 File Offset: 0x005BE418
		public int EyeFrameToShow { get; private set; }

		// Token: 0x0600314B RID: 12619 RVA: 0x005C0221 File Offset: 0x005BE421
		public void Update(Player player)
		{
			this.SetStateByPlayerInfo(player);
			this.UpdateEyeFrameToShow(player);
			this._timeInState++;
		}

		// Token: 0x0600314C RID: 12620 RVA: 0x005C0240 File Offset: 0x005BE440
		private void UpdateEyeFrameToShow(Player player)
		{
			PlayerEyeHelper.EyeFrame eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeOpen;
			switch (this._state)
			{
			case PlayerEyeHelper.EyeState.NormalBlinking:
			{
				int num = this._timeInState % 240 - 234;
				if (num >= 4)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				else if (num >= 2)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				}
				else if (num >= 0)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				else
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeOpen;
				}
				break;
			}
			case PlayerEyeHelper.EyeState.InStorm:
			case PlayerEyeHelper.EyeState.LowMana:
				if (this._timeInState % 120 - 114 >= 0)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				}
				else
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				break;
			case PlayerEyeHelper.EyeState.InBed:
			{
				PlayerEyeHelper.EyeFrame eyeFrame = this.DoesPlayerCountAsModeratelyDamaged(player) ? PlayerEyeHelper.EyeFrame.EyeHalfClosed : PlayerEyeHelper.EyeFrame.EyeOpen;
				this._timeInState = player.sleeping.timeSleeping;
				if (this._timeInState < 60)
				{
					eyeFrameToShow = eyeFrame;
				}
				else if (this._timeInState < 120)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				else
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				}
				break;
			}
			case PlayerEyeHelper.EyeState.JustTookDamage:
				eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				break;
			case PlayerEyeHelper.EyeState.IsModeratelyDamaged:
			case PlayerEyeHelper.EyeState.IsTipsy:
			case PlayerEyeHelper.EyeState.IsPoisoned:
				if (this._timeInState % 120 - 100 >= 0)
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				}
				else
				{
					eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeHalfClosed;
				}
				break;
			case PlayerEyeHelper.EyeState.IsBlind:
				eyeFrameToShow = PlayerEyeHelper.EyeFrame.EyeClosed;
				break;
			}
			this.EyeFrameToShow = (int)eyeFrameToShow;
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x005C0334 File Offset: 0x005BE534
		private void SetStateByPlayerInfo(Player player)
		{
			if (player.blackout || player.blind)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.IsBlind, false);
				return;
			}
			if (this._state == PlayerEyeHelper.EyeState.JustTookDamage && this._timeInState < 20)
			{
				return;
			}
			if (player.sleeping.isSleeping)
			{
				bool resetStateTimerEvenIfAlreadyInState = player.itemAnimation > 0;
				this.SwitchToState(PlayerEyeHelper.EyeState.InBed, resetStateTimerEvenIfAlreadyInState);
				return;
			}
			if (this.DoesPlayerCountAsModeratelyDamaged(player))
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.IsModeratelyDamaged, false);
				return;
			}
			if (player.tipsy)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.IsTipsy, false);
				return;
			}
			if (player.poisoned || player.venom || player.starving || player.chlorophyteSpore)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.IsPoisoned, false);
				return;
			}
			if (player.statMana == 0)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.LowMana, false);
				return;
			}
			bool flag = player.ZoneSandstorm || (player.ZoneSnow && Main.IsItRaining);
			if (player.behindBackWall)
			{
				flag = false;
			}
			if (flag)
			{
				this.SwitchToState(PlayerEyeHelper.EyeState.InStorm, false);
				return;
			}
			this.SwitchToState(PlayerEyeHelper.EyeState.NormalBlinking, false);
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x005C0425 File Offset: 0x005BE625
		private void SwitchToState(PlayerEyeHelper.EyeState newState, bool resetStateTimerEvenIfAlreadyInState = false)
		{
			if (this._state == newState && !resetStateTimerEvenIfAlreadyInState)
			{
				return;
			}
			this._state = newState;
			this._timeInState = 0;
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x005C0442 File Offset: 0x005BE642
		private bool DoesPlayerCountAsModeratelyDamaged(Player player)
		{
			return (float)player.statLife <= (float)player.statLifeMax2 * 0.25f;
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x005C045D File Offset: 0x005BE65D
		public void BlinkBecausePlayerGotHurt()
		{
			this.SwitchToState(PlayerEyeHelper.EyeState.JustTookDamage, true);
		}

		// Token: 0x04006101 RID: 24833
		private PlayerEyeHelper.EyeState _state;

		// Token: 0x04006102 RID: 24834
		private int _timeInState;

		// Token: 0x04006104 RID: 24836
		private const int TimeToActDamaged = 20;

		// Token: 0x0200056C RID: 1388
		private enum EyeFrame
		{
			// Token: 0x04006106 RID: 24838
			EyeOpen,
			// Token: 0x04006107 RID: 24839
			EyeHalfClosed,
			// Token: 0x04006108 RID: 24840
			EyeClosed
		}

		// Token: 0x0200056D RID: 1389
		private enum EyeState
		{
			// Token: 0x0400610A RID: 24842
			NormalBlinking,
			// Token: 0x0400610B RID: 24843
			InStorm,
			// Token: 0x0400610C RID: 24844
			InBed,
			// Token: 0x0400610D RID: 24845
			JustTookDamage,
			// Token: 0x0400610E RID: 24846
			IsModeratelyDamaged,
			// Token: 0x0400610F RID: 24847
			IsBlind,
			// Token: 0x04006110 RID: 24848
			IsTipsy,
			// Token: 0x04006111 RID: 24849
			IsPoisoned,
			// Token: 0x04006112 RID: 24850
			LowMana
		}
	}
}

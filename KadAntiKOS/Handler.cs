using CustomPlayerEffects;
using InventorySystem.Items;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApiExtensions.Extensions;
using MEC;
using UnityEngine;

namespace KadAntiKOS;

/// <summary>
/// Represent a event handler for anti kos.
/// </summary>
internal sealed class Handler : CustomEventsHandler
{
	private static void NotOwnedDetaineeInteractedWith(PlayerUncuffingEventArgs ev)
	{
		ev.Target.DisarmedBy = ev.Player;
		ev.Player.SendHint($"<i>You have gained ownership of <b>{ev.Target.Nickname}</b> as your detainee</i>", 5f);
		ev.Player.SendHint($"<i><b>{ev.Player.Nickname}</b> has gained ownership of you as a detainee</i>", 5f);
	}

	/// <inheritdoc/>
	public override void OnPlayerHurting(PlayerHurtingEventArgs ev)
	{
		if (ev.Player == null)
		{
			return;
		}

		if (ev.Attacker == null)
		{
			return;
		}

		if (ev.Attacker.IsSCP)
		{
			return;
		}

		if (ev.Player.IsDisarmed)
		{
			if (ev.Player.DisarmedBy == ev.Attacker)
			{
				CL.Info("Disarmer attacking");
				return;
			}

			if (ev.Player.DisarmedBy == null)
			{
				return;
			}

			CL.Info("Disarmed player attacked, reducing damage");

			float damage = ev.DamageHandler.GetDamageValue();
			float distance = Vector3.Distance(ev.Player.Position, ev.Player.DisarmedBy.Position);
			float finalDamage = Mathf.Clamp(damage * (distance / Main.Cfg.DisarmMaxDistance), damage * Main.Cfg.DamageResistance, damage);
			CL.Info($"Damage {damage} | Distance {distance} | FinalDamage {finalDamage}");

			ev.DamageHandler.SetDamageValue(finalDamage);
		}
	}

	/// <inheritdoc/>
	public override void OnPlayerDroppingItem(PlayerDroppingItemEventArgs ev)
	{
		CL.Info($"Player {ev.Player.Nickname} dropping item {ev.Item.Type}");
		if (ev.Item.Type == ItemType.SCP1344 && ev.Player.IsDisarmed)
		{
			ev.IsAllowed = false;
		}

		base.OnPlayerDroppingItem(ev);
	}

	/// <inheritdoc/>
	public override void OnPlayerUncuffing(PlayerUncuffingEventArgs ev)
	{
		if (ev.Target == null)
		{
			return;
		}

		if (!ev.Target.IsDisarmed)
		{
			return;
		}

		if (ev.Player == null)
		{
			return;
		}

		if (ev.Target.DisarmedBy == null)
		{
			// NotOwnedDetaineeInteractedWith(ev);
			return;
		}

		if (ev.Target.DisarmedBy == ev.Player)
		{
			return;
		}

		if (Vector3.Distance(ev.Target.DisarmedBy.Position, ev.Target.Position) > Main.Cfg.UnDisarmMaxDistance)
		{
			return;
		}

		if (ev.Target.DisarmedBy.Faction == ev.Player.Faction)
		{
			ev.Player.SendHint($"<i>You cannot uncuff someone detained by your team whilst their cuffer (<b>{ev.Target.DisarmedBy.Nickname}</b>) is near-by</i>", 5f);
			ev.IsAllowed = false;
			base.OnPlayerUncuffing(ev);
		}
	}

	/// <inheritdoc/>
	public override void OnPlayerCuffed(PlayerCuffedEventArgs ev)
	{
		Timing.CallDelayed(1f, () =>
		{
			ev.Target.DisableEffect<SeveredEyes>();
			ev.Target.DisableEffect<Blindness>();
		});
	}
}

using InventorySystem.Items;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApiExtensions.Extensions;
using MEC;
using PlayerRoles;

namespace KadAntiKOS;

/// <summary>
/// Represent a event handler for grace.
/// </summary>
internal sealed class GraceHandler : CustomEventsHandler
{
	private static readonly List<RoleTypeId> AffectedRoles =
	[
		RoleTypeId.Scientist,
		RoleTypeId.ClassD,
	];

	private static readonly List<ItemType> IllegalItems =
	[
		ItemType.GunCrossvec,
		ItemType.GunE11SR,
		ItemType.GunFSP9,
		ItemType.GunRevolver,
		ItemType.GunAK,
		ItemType.GunLogicer,
		ItemType.GunA7,
		ItemType.GunCOM15,
		ItemType.GunCOM18,
		ItemType.GunCom45,
		ItemType.GunFRMG0,
		ItemType.GunSCP127,
		ItemType.GunShotgun,
		ItemType.GrenadeHE,
		ItemType.SCP1509,
		ItemType.Jailbird,
		ItemType.SCP018,
		ItemType.ParticleDisruptor,
	];

	private static readonly List<string> SafePlayers = [];

	private static void RemoveFromGrace(Player player)
	{
		if (!Main.Cfg.Grace.Enabled)
		{
			return;
		}

		if (player == null)
		{
			return;
		}

		if (!SafePlayers.Contains(player.UserId))
		{
			return;
		}

		SafePlayers.Remove(player.UserId);
	}

	/// <inheritdoc/>
	public override void OnServerRoundStarted()
	{
		if (!Main.Cfg.Grace.Enabled)
		{
			return;
		}

		SafePlayers.Clear();
	}

	/// <inheritdoc/>
	public override void OnPlayerSpawned(PlayerSpawnedEventArgs ev)
	{
		if (!Main.Cfg.Grace.Enabled)
		{
			return;
		}

		Timing.CallDelayed(5f, () =>
		{
			if (ev.Player == null)
			{
				return;
			}

			if (Round.Duration.Minutes > Main.Cfg.Grace.Period)
			{
				return;
			}

			if (!AffectedRoles.Contains(ev.Player.Role))
			{
				return;
			}

			if (SafePlayers.Contains(ev.Player.UserId))
			{
				return;
			}

			if (ev.Player.Items.Any(i => IllegalItems.Contains(i.Type)))
			{
				return;
			}

			CL.Info("Safe player added");
			SafePlayers.Add(ev.Player.UserId);
		});
	}

	/// <inheritdoc/>
	public override void OnPlayerPickedUpItem(PlayerPickedUpItemEventArgs ev)
	{
		if (ev.Item == null)
		{
			return;
		}

		if (!IllegalItems.Contains(ev.Item.Type))
		{
			return;
		}

		RemoveFromGrace(ev.Player);
	}

	/// <inheritdoc/>
	public override void OnPlayerDying(PlayerDyingEventArgs ev)
		=> RemoveFromGrace(ev.Player);

	/// <inheritdoc/>
	public override void OnPlayerChangedRole(PlayerChangedRoleEventArgs ev)
	{
		if (ev.NewRole.RoleTypeId == RoleTypeId.None)
		{
			return;
		}

		if (ev.NewRole.RoleTypeId == RoleTypeId.Destroyed)
		{
			return;
		}

		RemoveFromGrace(ev.Player);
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

		if (!AffectedRoles.Contains(ev.Player.Role))
		{
			return;
		}

		if (!ev.Player.IsDisarmed)
		{
			if (!Main.Cfg.Grace.Enabled)
			{
				return;
			}

			if (Round.Duration.Minutes > Main.Cfg.Grace.Period)
			{
				return;
			}

			if (!SafePlayers.Contains(ev.Player.UserId.ToString()))
			{
				return;
			}

			CL.Info("Safe player attacked, reducing damage");
			ev.DamageHandler.SetDamageValue(ev.DamageHandler.GetDamageValue() * Main.Cfg.Grace.DamageResistance);
		}
	}
}

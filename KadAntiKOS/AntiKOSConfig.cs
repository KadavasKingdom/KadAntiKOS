namespace KadAntiKOS;

/// <summary>
/// Represent the configuration for anti kos.
/// </summary>
public sealed class AntiKOSConfig
{
	/// <summary>
	/// Gets or sets the grace config.
	/// </summary>
	public GraceConfig Grace { get; set; } = new();

	/// <summary>
	/// Gets or sets the damage resistance once cuffed.
	/// </summary>
	public float DamageResistance { get; set; } = 0.4f;

	/// <summary>
	/// Gets or sets the distance to drop off the damage.
	/// </summary>
	public float DisarmMaxDistance { get; set; } = 20;

	/// <summary>
	/// Gets or sets the distance that checks for nearby owner.
	/// </summary>
	public float UnDisarmMaxDistance { get; set; } = 13;
}

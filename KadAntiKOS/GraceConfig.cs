namespace KadAntiKOS;

/// <summary>
/// Represent a WIP grace config.
/// </summary>
public sealed class GraceConfig
{
	/// <summary>
	/// Gets or sets a value indicating whether the grace period is enabled.
	/// </summary>
	public bool Enabled { get; set; }

	/// <summary>
	/// Gets or sets the grace period.
	/// </summary>
	public int Period { get; set; } = 5;

	/// <summary>
	/// Gets or sets the damage resistance while period is active.
	/// </summary>
	public float DamageResistance { get; set; } = 0.7f;
}

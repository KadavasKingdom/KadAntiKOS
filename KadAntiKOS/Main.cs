using LabApi.Events.CustomHandlers;
using LabApi.Loader.Features.Plugins;

namespace KadAntiKOS;

/// <summary>
/// The main entry point for KadAntiKOS.
/// </summary>
internal sealed class Main : Plugin<AntiKOSConfig>
{
	private static readonly List<CustomEventsHandler> Handers =
	[
		new Handler(), new GraceHandler(),
	];

	/// <summary>
	/// Gets the plugin configuration.
	/// </summary>
	public static AntiKOSConfig Cfg { get; private set; } = new();

	/// <inheritdoc/>
	public override string Name => "KadAntiKOS";

	/// <inheritdoc/>
	public override string Description => "AntiKOS passives";

	/// <inheritdoc/>
	public override string Author => "KadavasKingdom";

	/// <inheritdoc/>
	public override Version Version => Versioning.Version;

	/// <inheritdoc/>
	public override Version RequiredApiVersion => LabApi.Features.LabApiProperties.CurrentVersion;

	/// <inheritdoc/>
	public override void Enable()
	{
		Cfg = Config;
		foreach (CustomEventsHandler handler in Handers)
		{
			CustomHandlersManager.RegisterEventsHandler(handler);
		}
	}

	/// <inheritdoc/>
	public override void Disable()
	{
		foreach (CustomEventsHandler handler in Handers)
		{
			CustomHandlersManager.UnregisterEventsHandler(handler);
		}
	}
}

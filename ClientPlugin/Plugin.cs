using HarmonyLib;
using System.Reflection;
using VRage.Plugins;

// Define assembly version when compiled by Pulsar
#if !LOCAL_BUILD
[assembly: AssemblyVersion("1.0.3.0")]
[assembly: AssemblyFileVersion("1.0.3.0")]
#endif

namespace ClientPlugin;

// ReSharper disable once UnusedType.Global
public class Main : IPlugin
{
	public Main()
	{
		Harmony harmony = new Harmony("InGameWorldLoading");
		harmony.PatchAll(Assembly.GetExecutingAssembly());
	}

	public void Dispose()
	{

	}

	public void Init(object gameInstance)
	{

	}

	public void Update()
	{

	}
}


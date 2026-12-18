using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace PickUpAndHaul.Tests;

// Loads Assembly-CSharp, UnityStubs and 0Harmony from the installed game at run time,
// so tests run real game code without copying game files into the repo.
static class GameAssemblies
{
	[ModuleInitializer]
	internal static void Init()
	{
		var game = typeof(GameAssemblies).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().First(a => a.Key == "RimWorldDir").Value;
		var dirs = new[] { game, Path.Combine(game, "Mods", "Harmony", "1.7", "Assemblies") };
		AppDomain.CurrentDomain.AssemblyResolve += (_, args) =>
		{
			var file = new AssemblyName(args.Name).Name + ".dll";
			return dirs.Select(d => Path.Combine(d, file)).Where(File.Exists).Select(Assembly.LoadFrom).FirstOrDefault();
		};
	}
}

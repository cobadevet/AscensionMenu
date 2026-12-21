using System.Reflection;
using System.Runtime.Loader;
namespace AscensionMenu;
public static class Boot {
 public static void Load()=>AssemblyLoadContext.GetLoadContext(Assembly.GetExecutingAssembly()).LoadFromAssemblyPath(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),"../Mod/AscensionMenu.dll")));
}

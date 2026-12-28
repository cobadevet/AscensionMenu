using Meridian.ApkPatch;
using Mono.Cecil;
using AscensionMobile;
using System.IO.Compression;
var info=MobileGame.Check(args[0]);Console.WriteLine(info);
if(args.Length==2){
 Directory.CreateDirectory(args[1]);
 using var zip=ZipFile.OpenRead(args[0]);
 foreach(var e in zip.Entries.Where(e=>e.FullName.StartsWith(info.PublishDir+"/")&&e.Name.EndsWith(".dll")))e.ExtractToFile(Path.Combine(args[1],e.Name),true);
 using var resolver=new DefaultAssemblyResolver();
 resolver.AddSearchDirectory(args[1]);
 using var sim=ModuleDefinition.ReadModule(Path.Combine(args[1],"Cultivation.Sim.dll"),new ReaderParameters{AssemblyResolver=resolver});
 Weave.Contract(sim);
 sim.Write(Path.Combine(args[1],"Contract.dll"));
 using var module=ModuleDefinition.ReadModule(Path.Combine(args[1],"SandboxCultivation.dll"));Console.WriteLine(string.Join(" ",module.Types.Single(t=>t.Name=="GameScreen").Methods.Where(x=>x.Name.Contains("Ready")||x.Name.Contains("Build")).Select(x=>x.Name)));
 return;
}
using var key=SigningKey.Generate("Ascension QA");
if(args.Length==6){
 Console.WriteLine(ApkPatcher.Patch(new(){InputApk=args[0],OutputApk=args[2],Editor=File.ReadAllBytes(args[1]),Key=key,
 MeridianSource=args[3],Bridge=File.ReadAllBytes(args[4]),BridgeManifest=File.ReadAllBytes(args[5]),
 PackageSuffix=".ascensionbridge",Label="Ascension Sandbox (AM + Meridian)"}));
 var result=ApkInfo.Read(args[2]);
 if(!result.HasMeridian||result.Package!=info.Package+".ascensionbridge"||result.VersionCode!=info.VersionCode)throw new InvalidDataException("Bridge metadata mismatch");
 Console.WriteLine(result);
 return;
}
Console.WriteLine(ApkPatcher.Patch(new(){InputApk=args[0],OutputApk=args[2],Editor=File.ReadAllBytes(args[1]),Key=key}));
Console.WriteLine(ApkInfo.Read(args[2]));

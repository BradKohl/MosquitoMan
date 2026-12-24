using UnrealBuildTool;
public class MosquitoManTarget : TargetRules {
 public MosquitoManTarget(TargetInfo target):base(target){
  Type=TargetType.Game;
  DefaultBuildSettings=BuildSettingsVersion.Latest;
  ExtraModuleNames.Add("MosquitoMan");
 }
}

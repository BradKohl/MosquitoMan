using UnrealBuildTool;
public class MosquitoManEditorTarget : TargetRules {
 public MosquitoManEditorTarget(TargetInfo target):base(target){
  Type=TargetType.Editor;
  DefaultBuildSettings=BuildSettingsVersion.Latest;
  ExtraModuleNames.Add("MosquitoMan");
 }
}

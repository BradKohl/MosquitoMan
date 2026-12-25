using UnrealBuildTool;
public class MosquitoMan : ModuleRules {
 public MosquitoMan(ReadOnlyTargetRules target):base(target){
  PCHUsage=PCHUsageMode.UseExplicitOrSharedPCHs;
  PublicDependencyModuleNames.AddRange(new[]{"Core","CoreUObject","Engine","InputCore","PhysicsCore","MeshDescription","StaticMeshDescription","MeshConversion","ProceduralMeshComponent"});
 }
}



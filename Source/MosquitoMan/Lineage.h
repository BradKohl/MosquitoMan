#pragma once
#include "CoreMinimal.h"
namespace Lineage {
 inline constexpr int Family[]={1,2,0,0,3,3,0,2,1,1,2};
 inline constexpr int Core[]={0,1,3,2};
 inline constexpr int Fusion[]={2,0,3,2};
 inline const TCHAR* Label(int I){
  static const TCHAR* Names[]={TEXT("Mobility"),TEXT("Resilience"),TEXT("Stealth"),TEXT("Senses")};
  return Names[I];
 }
 inline FLinearColor Pigment(int Index){
  static const FColor Colors[]={FColor(118,233,170),FColor(230,171,104),FColor(197,147,255),FColor(97,221,238)};
  return FLinearColor::FromSRGBColor(Colors[Index]);
 }
}

#pragma once
#include "CoreMinimal.h"

struct FFlightOptions {
 int32 WalkSpeed=200,FootSpeed=9,SensorySlow=25,RainFrequency=50,FlightSpeed=100,Deprivation=50,Hardware=0,Detected=1,Preset=1,Power=0,Mouse=14,StickSpeed=150,Bank=4,Motion=0,Gain=100,Axis=0;
 int32 Tab=0,Row=0,LastWidth=-1,Cap=0,Detail=0,SampleCount=0;
 bool Invert=false,InvertGyro=false,Clean=false,OnBattery=false,Dirty=true,Calibrating=false;
 float Scale=100.f,Poll=0,Signal=0,Elapsed=0,Roll=0;
 FVector Bias=FVector::ZeroVector,Sum=FVector::ZeroVector;
 FString Status;
 int32 Device() const {return Hardware?Hardware:Detected;}
 void Load();
 void Save() const;
 void Apply(class AMosquitoPawn& Pilot,float Dt);
 void Sample(class APlayerController* PC,float Dt,float& Yaw,float& Pitch);
 void Adjust(class AMosquitoPawn& Pilot,int32 Step);
 FString Value(const class AMosquitoPawn& Pilot,int32 Index)const;
};

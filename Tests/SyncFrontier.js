const fs=require('fs'),root=__dirname+'/../'
let s=fs.readFileSync(root+'FlightTest/Frontier.cs','utf8').replace('using System;','#pragma once\n#include "CoreMinimal.h"').replace('static class Frontier','struct Frontier').replaceAll('public static','static').replaceAll('Math.Floor','FMath::FloorToDouble').replaceAll('Math.','FMath::').replaceAll('Max(0,','Max(0.,').replaceAll('Min(1,','Min(1.,').replaceAll('),3)', '),3.)').replaceAll(',2))',',2.))')
fs.writeFileSync(root+'Source/MosquitoMan/Frontier.h',s.trim()+';\n')

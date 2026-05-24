# Optimization Guide

## Target
- Mobile-friendly runtime
- ~60 FPS target

## Current Optimizations
- Object pooling for segments/obstacles/coins/props
- No repetitive runtime Instantiate/Destroy in active loop
- Lightweight primitive meshes/materials
- Simplified mobile lighting setup
- Limited per-frame UI updates

## Recommended Profiling Flow
1. Unity Profiler (Device)
2. GPU profiler for overdraw / shading cost
3. Memory profiler for allocations
4. Frame Debugger for draw calls

## Quick Wins If Needed
- Reduce segment density
- Lower obstacle/coin spawn density
- Reduce UI animation frequency
- Lower particle count in coin FX
- Use fewer material variations

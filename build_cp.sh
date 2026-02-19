#!/bin/bash

# Build the project
if ! dotnet.exe build ./ElevatedTramStationEnhancedVisual.csproj; then
  echo "Build failed. Exiting."
  exit 1
fi

# Copy the output files to the Mods directory
MODS_DIR="/mnt/c/Users/admin/AppData/LocalLow/Colossal Order/Cities Skylines II/Mods/ElevatedTramStationEnhancedVisuals"
if [ ! -d "$MODS_DIR" ]; then
  echo "Mods directory does not exist: $MODS_DIR"
  exit 1
fi

cp -r ./bin/Debug/net472/* "$MODS_DIR" && echo "Files copied successfully."
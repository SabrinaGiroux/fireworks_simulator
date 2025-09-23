# Fireworks

## Description

This project is meant to be a fireworks simulator in C#. It has five C# projects involved to do so:

- **FireworksSimulator**: used to visualize the fireworks 
- **Fireworks**: class used to create Fireworks
- **DrawingLibrary**: class library for drawing to custom screen + custom mouse
- **ShapeLibrary**: class used to create shapes
- **ShapeLibraryTests**: mstest project for testing ShapeLibrary

# Branches

- ProjectSetup: created the five main projects + sln file and created the Colour class
- Vectors: created the Vectors class, using operator overloading

## Setup

1. Download the artifact on a computer with dotnet9.0 installed
2. Execute the command ```dotnet run```

If there are any issues, the following commands should fix them:
```
    dotnet restore
    dotnet clean
    dotnet build
```

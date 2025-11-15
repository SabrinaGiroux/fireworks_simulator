# Fireworks

## Description

This project is meant to be a fireworks simulator in C#. When you click spacebar, a firework launcher particle will appear and launch into the sky. Once its lifespan has expired, it will explode 60-100 particles in different directions. 

![Fireworks Demo](fireworksDemo.mov)

It has five C# projects involved to do so:

### FireworksSimulator  
A Monogame project used to visualize the fireworks 
- **FireworksSimulator.cs**


### Fireworks
A class library used to create Fireworks

- **ExplosionPattern.cs**
- **Firework.cs**
- **Particle.cs**


### DrawingLibrary
A class library for drawing to custom screen + custom mouse

Graphics:
- **Screen.cs**
- **SpritesRenderer.cs**
- **ShapesRenderer.cs**

Input:
- **CustomKeyboard.cs**
- **CustomMouse.cs**

### ShapeLibrary
A class library used to create shapes

- **Circle.cs** and **Rectangle.cs**
- **Vector.cs**
- **Colour.cs**


### ShapeLibraryTests: 
An MStest project for testing ShapeLibrary

# Branches

- ProjectSetup: created the five main projects + sln file and created the Colour class
- Vectors: created the Vectors class, using operator overloading
- Rectangle: created Rectangle class, which creates a rectangle based on the top left coordinate
- Shapes: created Shape and Circle class, with math down to get points of a circle
- Particles: created internal Particle class, with ParticleFactory to create them
- ShapeExplosionPattern: created Circle and Rectangle shaped fireworks
- CustomPattern:
  - For the heart pattern, I found this math to create the shape: 
    https://mathworld.wolfram.com/HeartCurve.html

## Setup

1. Download the artifact on a computer with dotnet9.0 installed
2. Execute the command ```dotnet run```

If there are any issues, the following commands should fix them:
```
    dotnet restore
    dotnet clean
    dotnet build
```

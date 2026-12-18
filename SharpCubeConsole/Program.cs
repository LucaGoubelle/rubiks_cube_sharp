// See https://aka.ms/new-console-template for more information
using SharpCube.data;
using SharpCube.display;
using SharpCube.moves;

CubeBuilder builder = new();
CubePrinter printer = new();
CubeMover mover = new();

Cube cube = builder.Build(3);
printer.PrintCube(cube);
cube = mover.SimpleMove(cube, "Uw2");
printer.PrintCube(cube);

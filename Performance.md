## Performance


### Changes to make:

InitializeVertices: should use a parallel forEach . Currently takes 1132ms of the time. ‘

ShapeRenderer: draw unfilled shapes and lots of the methods that use it takes lots of ms, about 20000ms! I’ll try to improve this by adding a parallel for loop

FireworksSimulator: takes up the most at 12498ms! To change this ill go through it and modify and nested loops

![Performance profile](image.png)


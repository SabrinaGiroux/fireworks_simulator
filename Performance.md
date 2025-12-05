## Performance


### Changes to make:

InitializeVertices: should use a parallel forEach . Currently takes 1132ms of the time. ‘

ShapeRenderer: draw unfilled shapes and lots of the methods that use it takes lots of ms, about 20000ms! I’ll try to improve this by adding a parallel for loop

FireworksSimulator: takes up the most at 12498ms! To change this ill go through it and modify any nested loops

![Performance profile](image.png)

### Changes

1. Changed to parallel forEach in initializeVertices

This changes makes sense since

2. Change drawUnfilledShape's for loop to parallel

This didn't work because it is called on the main thread and not UI thread. We haven't learned how to switch threads so I kept the function as is. I got this error:

```
System.AggregateException: One or more errors occurred. (Operation not called on UI thread.) 
```

3. Modify loops in Fireworks Simulator

I got the same issue when trying to change the loops to Parallel, I think it's because it's happening in the Draw method which is on the main thread by default.
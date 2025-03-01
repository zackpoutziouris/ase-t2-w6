module Shapes where

data Shape = Circle Double
           | Rectangle Double Double
           | EquilateralTriangle Double

area :: Shape -> Double
area (Circle radius) = pi * radius ^ 2
area (Rectangle height width) = height * width
area (EquilateralTriangle length) = sqrt 3 / 4 * length * length

perimeter :: Shape -> Double
perimeter (Circle radius) = pi * 2 * radius
perimeter (Rectangle height width) = 2 * (height + width)
perimeter (EquilateralTriangle length) = 3 * length

sides :: Shape -> Double
sides (Circle radius) = 1
sides (Rectangle height width) = 4
sides (EquilateralTriangle length) = 3
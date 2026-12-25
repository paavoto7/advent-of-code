#!/bin/bash

for i in {1..9}
do
    mv day$i/day$i.cpp day$i/day0$i.cpp 
    mv day$i/ day0$i
done

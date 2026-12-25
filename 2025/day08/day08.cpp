#include <vector>
#include <string>

#include "../../utils/helper.h"
#include "../../utils/timer.h"
#include "../../utils/gridPrinter.h"

using namespace std;
using namespace utils;

// This is a template file

struct Coordinate {
    int x;
    int y;
    int z;

    Coordinate(int x, int y, int z): x(x), y(y), z(z) {}
    
};

vector<Coordinate> createNodes(const vector<string>& input) {
    vector<Coordinate> nodes;

    int current = 0;
    for (auto& line: input) {
        Coordinate currentNode = {0, 0, 0};
        for (auto c = line.data(); c != '\0'; ++c) {
            
        }
    }
    
}

int part1(const vector<string>& input) {
    return 0;
}

int part2(const vector<string>& input) {
    return 0;
}


int main(int argc, char *argv[]) {
    string filepath = argc == 2 ? argv[1] : "../inputs/day.txt";

    // Pass the already parsed input for both
    vector<string> input = getStringInput(filepath);

    timer(part1, input, "Part 1: ");
    timer(part2, input, "Part 2: ");
}

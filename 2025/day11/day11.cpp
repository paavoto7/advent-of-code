#include <vector>
#include <string>
#include <unordered_map>
#include <queue>
#include <stack>
#include "../../utils/helper.h"
#include "../../utils/timer.h"
#include "../../utils/gridPrinter.h"

using namespace std;
using namespace utils;

// Very simple and naive dfs without memoization
// Works well as the search space for the first part is small
int Search(const unordered_map<string, vector<string>>& graph,
           const string& start = "you", const string& target = "out"
    ) {
    stack<string> s;
    s.push(start);

    int outCounter = 0;
    while (!s.empty()) {
        auto node = s.top();
        s.pop();

        if (node == target) {
            outCounter++;
            continue;
        }
        
        for (auto& neighbour: graph.at(node)) {
            s.push(neighbour);
        }
    }

    return outCounter;
}

int part1(const vector<string>& input) {
    unordered_map<string, vector<string>> graph;

    for (auto& line: input) {
        auto nodes = tokenizer(line, ' ');

        graph.try_emplace(nodes[0].substr(0, 3), nodes.begin() + 1, nodes.end());
    }
    
    return Search(graph);
}

long long Search2(const unordered_map<string, vector<string>>& graph,
           const string& start = "you", const string& target = "out"
           
    ) {
    stack<string> q;

    unordered_map<string, long long> memo;

    for (auto& [k, v]: graph) {
        auto& bucket = memo[k];
        bucket = 0;
        for (auto& n: v) {
            //bucket[n] = 0;
        }
    }
    
    q.push(start);

    long long outCounter = 0;
    string prev;
    while (!q.empty()) {
        auto node = q.top();
        q.pop();

        if (node == target) {
            memo[node]++;
            outCounter++;
            continue;
        }

        //cout << node << endl;
        
        for (auto& neighbour: graph.at(node)) {
            if (memo[neighbour] > 0) {
                outCounter += memo[neighbour];
                memo[node] += memo[neighbour];
                continue;
            }
            q.push(neighbour);
        }
        prev = node;
        
    }


    return outCounter;
    
}

int part2(const vector<string>& input) {

    unordered_map<string, vector<string>> graph;

    for (auto& line: input) {
        auto nodes = tokenizer(line, ' ');

        vector<string> connections;
        for (size_t i = 1; i < nodes.size(); ++i) {
            connections.push_back(nodes[i]);
        }
        graph[nodes[0].substr(0, 3)] = connections;
        
    }

    return Search2(graph, "you");

    return 0;
}


int main(int argc, char *argv[]) {
    string filepath = argc == 2 ? argv[1] : "../inputs/day.txt";

    // Pass the already parsed input for both
    vector<string> input = getStringInput(filepath);

    timer(part1, input, "Part 1: ");
    //timer(part2, input, "Part 2: ");
}

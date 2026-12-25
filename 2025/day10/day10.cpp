#include <vector>
#include <string>
#include <unordered_set>
#include "../../utils/helper.h"
#include "../../utils/timer.h"
#include "../../utils/gridPrinter.h"

using namespace std;
using namespace utils;

// This is a template file

struct Button {
    unordered_set<int> lights;

    Button(const unordered_set<int>& lights): lights(lights) {}
    

};

struct Light {
    unsigned int on = 0;
    
};

struct Machine {
    unsigned int light = 0;
    vector<unsigned int> buttons;

    Machine(unsigned int light, const vector<unsigned int>& buttons)
        : light(light), buttons(buttons) {}
};

int part1(const vector<string>& input) {
    vector<Machine> machines;
    
    for (auto& line: input) {
        unsigned int light = 0;
        vector<unsigned int> buttons;

        auto splitted = tokenizer(line, ' ');
        auto first = splitted[0].substr(1, splitted[0].length() - 1);
        for (size_t i = 0; i < first.length(); ++i) {
            if (first[i] == '#') light |= 1 << i;
        }
        //light = stoul("1");
        cout << light << endl;

        for (size_t j = 1; j < splitted.size() - 1; ++j) {
            auto first = splitted[j].substr(1, splitted[j].length() - 1);
            unsigned int btn = 0;
            for (size_t k = 0; k < first.length(); k += 2) {
                btn |= 1 << (first[k] - '0');
            }
            buttons.push_back(btn);
            //cout << "bnt: " << btn << endl;
        }

        machines.emplace_back(light, buttons);
        
    }
    
    int totalPresses = 0;
    for (const auto& machine: machines) {
        int presses = 1000000;
        
        for (auto& btn: machine.buttons) {
            int i = 0;
            unsigned int current = btn;
            for (auto& btn2: machine.buttons) {
                if (btn == btn2) continue;
                current |= btn2;
                i++;
                cout << btn << " " << btn2 << " " << current << " " << machine.light << endl;
                if (machine.light == current) {
                    if (i < presses) {
                        presses = i;
                    }
                    break;
                }
            }
        }
        cout << endl;
        totalPresses += presses;
        
    }

    return totalPresses;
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

#include <algorithm>
#include <iostream>
#include <fstream>
#include <sstream>
#include <vector>
#include <set>
#include <string>
#include <charconv>
bool sort_numbers(std::istream& in, std::ostream& out) {
    std::vector<long long> numbers;
    std::string token;
    while (in >> token) {
        long long value;
        auto first = token.data();
        if (token.size() > 1 && token[0] == '+') ++first;
        auto parsed = std::from_chars(first, token.data() + token.size(), value);
        if (parsed.ec != std::errc() || parsed.ptr != token.data() + token.size()) return false;
        numbers.push_back(value);
    }
    if (in.bad()) return false;
    std::sort(numbers.begin(), numbers.end());
    for (size_t i = 0; i < numbers.size(); ++i) out << (i ? " " : "") << numbers[i];
    return true;
}
int main(int argc, char** argv) {
    if (argc == 1) {
        std::ostringstream result;
        if (!sort_numbers(std::cin, result)) { std::cerr << "Invalid integer input\n"; return 1; }
        std::cout << result.str() << '\n';
        return 0;
    }
    if (argc != 3) { std::cerr << "Usage: Project.exe tasks.txt answers.txt\n"; return 1; }
    std::ifstream input(argv[1]);
    if (!input) { std::cerr << "Cannot open tasks\n"; return 1; }
    std::set<std::string> completed;
    std::ifstream old(argv[2]);
    std::string line;
    while (std::getline(old,line)) completed.insert(line.substr(0,line.find('|')));
    old.close();
    std::ofstream output(argv[2],std::ios::app);
    if (!output) { std::cerr << "Cannot write answers\n";return 1; }
    while (std::getline(input,line)) {
        auto pos=line.find('|');
        if (pos==std::string::npos || pos==0) {std::cerr << "Invalid task line\n";return 1;}
        auto id=line.substr(0,pos);
        if (completed.count(id)) continue;
        std::istringstream data(line.substr(pos+1));
        std::ostringstream result;
        bool ok=sort_numbers(data,result);
        output << id << '|' << (ok ? result.str() : "ERROR") << '\n';
        if(!output) {std::cerr << "Write failed\n";return 1;}
        completed.insert(id);
    }
}

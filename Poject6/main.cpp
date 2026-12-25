#include <filesystem>
#include <iostream>
#include <chrono>
#include <algorithm>
#include <set>
#include <string>
#include <cctype>
namespace fs = std::filesystem;
int main(int argc,char** argv) {
    if(argc!=3){std::cout << "Usage: Project.exe source_folder output_folder\nCopies PDF, DOCX, PNG and JPG without replacing files.\n";return 1;}
    try {
        fs::path source=fs::weakly_canonical(argv[1]), target=fs::weakly_canonical(argv[2]);
        if(!fs::is_directory(source)){std::cerr << "Source is not a directory\n";return 1;}
        if(source==target){std::cerr << "Use a different output directory\n";return 1;}
        fs::create_directories(target);
        std::set<std::string> allowed={".pdf",".docx",".png",".jpg",".jpeg"};
        int copied=0, skipped=0, failed=0;
        auto start=std::chrono::steady_clock::now();
        for(const auto& item:fs::directory_iterator(source)) {
            if(!item.is_regular_file() || item.is_symlink()) continue;
            auto ext=item.path().extension().string();
            std::transform(ext.begin(),ext.end(),ext.begin(),[](unsigned char c){return std::tolower(c);});
            if(!allowed.count(ext))continue;
            auto destination=target/item.path().filename();
            if(fs::exists(destination)){++skipped;std::cout << "Already exists: " << item.path().filename() << '\n';continue;}
            std::error_code error;
            if(fs::copy_file(item.path(),destination,fs::copy_options::none,error))++copied;
            else{++failed;std::cerr << item.path().filename() << ": " << error.message() << '\n';}
        }
        auto seconds=std::chrono::duration<double>(std::chrono::steady_clock::now()-start).count();
        std::cout << "Copied: " << copied << ", skipped: " << skipped << ", errors: " << failed << "\nSeconds: " << seconds << '\n';
        return failed?2:0;
    }catch(const std::exception& e){std::cerr << e.what() << '\n';return 1;}
}

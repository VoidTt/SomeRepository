# C++ и Python

Программа сортирует целые числа. В одном режиме Python запускает C++ и передаёт числа через стандартный ввод. Во втором режиме программы запускаются отдельно и обмениваются текстовыми файлами.

Откройте CMakeLists.txt в CLion и соберите цель Project в профиле Debug. Обычно готовый файл появляется в cmake-build-debug. Дальше команды выполняются в PowerShell на вкладке Terminal, из папки с main.py.

Для текущей установки CLion с MinGW добавьте его библиотеки в путь поиска на время работы этого терминала:

```powershell
cd 'D:\TTT\SomeRepository\С++'
$env:Path = 'D:\CLion 2026.3.2.1\bin\mingw\bin;' + $env:Path
```

Обмен через стандартный ввод и сравнение времени:

```powershell
.\.venv\Scripts\python.exe main.py compare
```

Обмен через файлы:

```powershell
.\.venv\Scripts\python.exe main.py prepare
.\cmake-build-debug\Project.exe tasks.txt answers.txt
.\.venv\Scripts\python.exe main.py check
```

Если CLion собрал Project.exe в другую папку, укажите её в команде запуска C++. Для сравнения используйте `main.py compare --exe "путь\к\Project.exe"`. На другом компьютере вместо пути в .venv можно использовать установленный Python. Дополнительные пакеты Python не нужны.

В режиме compare замер C++ включает запуск процесса и передачу данных. В файловом режиме каждый запуск prepare добавляет задачи с новыми ID, а повторный запуск C++ пропускает задачи, на которые уже записаны ответы.

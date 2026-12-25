import argparse
import random
import subprocess
import time
import uuid
from pathlib import Path

BASE = Path(__file__).resolve().parent
parser = argparse.ArgumentParser()
parser.add_argument("mode", choices=["compare", "prepare", "check"], default="compare", nargs="?")
args = parser.parse_args()
tasks = BASE / "tasks.txt"
answers = BASE / "answers.txt"
if args.mode == "compare":
    rng = random.Random(42)
    numbers = [rng.randint(-100000, 100000) for _ in range(10000)]
    start = time.perf_counter()
    expected = sorted(numbers)
    python_time = time.perf_counter() - start
    start = time.perf_counter()
    result = subprocess.run([str(BASE / "Project.exe")], input=" ".join(map(str,numbers)), text=True, capture_output=True, check=True)
    cpp_time = time.perf_counter() - start
    actual = list(map(int,result.stdout.split()))
    print(f"Python: {python_time:.6f} seconds")
    print(f"C++ with process startup and data transfer: {cpp_time:.6f} seconds")
    print("Results match:", actual == expected)
    if actual != expected: raise SystemExit(1)
elif args.mode == "prepare":
    prefix = uuid.uuid4().hex[:8]
    with tasks.open("a",encoding="utf-8") as file:
        for i, data in enumerate([[5,1,3],[-1,0,-1,8],[],[9]]):
            file.write(f"{prefix}-{i}|{' '.join(map(str,data))}\n")
    print("Tasks added. Run Project.exe tasks.txt answers.txt separately, then python main.py check")
else:
    received = {}
    if answers.exists():
        for line in answers.read_text().splitlines():
            task_id, value = line.split("|",1)
            if task_id in received: raise ValueError("Duplicate result: " + task_id)
            received[task_id] = value
    good = True
    for line in tasks.read_text().splitlines():
        task_id, source = line.split("|",1)
        expected = " ".join(map(str,sorted(map(int,source.split()))))
        actual = received.get(task_id)
        matches = actual == expected
        good = good and matches
        print(task_id, "input:", source, "C++:", actual, "Python:", expected, "OK" if matches else "FAIL")
    if not good: raise SystemExit(1)

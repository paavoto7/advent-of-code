"""Create an Advent of Code day folder and copy the C# template into it.

Usage:
    python init_day_cs.py 7                 # -> Day07/Day07.cs
    python init_day_cs.py 7 --name "Lab"    # also fills in the puzzle name
    python init_day_cs.py 7 --year 2025     # for another year's template
"""
import argparse
from datetime import date
from pathlib import Path

ROOT: Path = Path(__file__).resolve().parent                 # where day folders go
TEMPLATE: str = "{year}/Template.cs"                         # your template file
DAY_DIR: str = "Day{day:02d}"                                # folder name per day
OUT_FILE: str = "Day{day:02d}.cs"                            # name of the copied file
INPUT_DIR: str = "inputs"                                    # folder name for input files
DAY_INPUT_FILE: str = "day{day:02d}.txt"                     # name of the input file
TEST_INPUT_FILE: str = "test.txt"                            # name of the input file


def fill(text: str, day: int, year: int, name: str) -> str:
    """Fill in the blanks in the template."""
    return (text
            .replace("namespace AoC2026;", f"namespace AoC{year}.Day{day:02d};")
            .replace("// Day n: Name", f"// Day {day}: {name}".rstrip(": "))
            .replace("day .", f"day {day}.")
            .replace("AoC2026", f"AoC{year}")
            .replace("Advent of Code 2026", f"Advent of Code {year}"))


def main():
    parser = argparse.ArgumentParser(description="Set up an AoC day folder.")
    parser.add_argument("day", type=int, help="day number (1-25)")
    parser.add_argument("--name", default="", help="puzzle name (optional)")
    parser.add_argument("--year", type=int, default=date.today().year)
    args = parser.parse_args()

    if not 1 <= args.day <= 25:
        parser.error("day must be between 1 and 25")

    template_file: Path = ROOT / TEMPLATE.format(year=args.year)
    if not template_file.is_file():
        parser.error(f"template not found: {template_file}")

    year_dir: Path = ROOT / str(args.year)
    day_dir: Path = year_dir / DAY_DIR.format(day=args.day)
    day_dir.mkdir(parents=True, exist_ok=True)

    target: Path = day_dir / OUT_FILE.format(day=args.day)
    if target.exists():
        print(f"{target} already exists, not overwriting.")
    else:
        # bytes in/out keeps your line endings (CRLF/LF) exactly as they are
        text: str = template_file.read_bytes().decode("utf-8")
        filled: str = fill(text, args.day, args.year, args.name)
        target.write_bytes(filled.encode("utf-8"))
        print(f"Created {target}")

    for name in (DAY_INPUT_FILE.format(day=args.day), TEST_INPUT_FILE):
        (year_dir / INPUT_DIR / name).touch(exist_ok=True)


if __name__ == "__main__":
    main()

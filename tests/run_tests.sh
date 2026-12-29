#!/usr/bin/env bash
# Regression tests. usage: bash tests/run_tests.sh [script.cs]
cd "$(dirname "$0")/.."
bash tests/build.sh "${1:-crawl_mode.cs}" T regress tests/stub.cs || exit 1
MR=0.6 mono build/regress.exe > build/regress.txt 2>&1
grep -E '^FAIL|xception' build/regress.txt
ok=$(grep -c '^ok' build/regress.txt); bad=$(grep -c '^FAIL' build/regress.txt)
echo "$ok passed, $bad failed (106 expected; full output in build/regress.txt)"
[ "$bad" = 0 ] && [ "$ok" -ge 106 ]

# usage: build.sh <script.cs> <main class> <out name> <harness files...>   (run from the project folder)
set -e
script=$1; main=$2; out=$3; shift 3
mkdir -p build
(echo 'using System;using System.Collections.Generic;using System.Linq;using System.Text;public class Program:Base{'; cat "$script"; echo '}') > build/$out.program.cs
cat "$@" > build/$out.harness.cs
mcs -nowarn:0169,0414,0649,0219,0168,0108,0162 -langversion:6 -main:$main -out:build/$out.exe build/$out.harness.cs build/$out.program.cs

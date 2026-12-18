# https://just.systems

clean:
    rm -rf ./coverage
    find . -type d \( -name bin -o -name obj \) -exec rm -rf {} + 2>/dev/null || true
    dotnet clean

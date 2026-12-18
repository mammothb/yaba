# https://just.systems

COVERAGE_DIR  := "$(pwd)/coverage"
COVERAGE_FILE := "coverage.cobertura.xml"
COVERAGE_XML  := f"{{ COVERAGE_DIR }}/{{ COVERAGE_FILE }}"

build: restore
    dotnet build --configuration Release --no-restore

clean:
    rm -rf {{ COVERAGE_DIR }}
    find . -type d \( -name bin -o -name obj \) -exec rm -rf {} + 2>/dev/null || true
    dotnet clean

coverage: build
    mkdir -p {{ COVERAGE_DIR }}
    dotnet test \
        --configuration Release \
        --no-build \
        --coverage \
        --coverage-output-format cobertura \
        --coverage-output {{ COVERAGE_FILE }} \
        --results-directory {{ COVERAGE_DIR }}

coverage-report: coverage
    dotnet reportgenerator \
        -reports:{{ COVERAGE_XML }} \
        -targetdir:{{ COVERAGE_DIR }}/html \
        -reporttypes:Html
    dotnet reportgenerator \
        -reports:{{ COVERAGE_XML }} \
        -targetdir:{{ COVERAGE_DIR }} \
        -reporttypes:TextSummary
    @echo "Report: {{ COVERAGE_DIR }}/html/index.html"

restore:
    dotnet restore

test: build
    dotnet test --configuration Release --no-build

